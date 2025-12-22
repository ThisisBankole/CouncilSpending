using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using CouncilSpending.Infrastructure.Persistence;
using CouncilSpending.Domain.Repositories;
using MediatR;
using CouncilSpending.Domain.Enums;
using CouncilSpending.Domain.Services; 
using CouncilSpending.Application.Commands.ScrapeCouncil;
using CouncilSpending.Domain.Entities;
using CouncilSpending.Application.Commands.ProcessScrapedFile;

namespace CouncilSpending.Api.Controllers;

[ApiController]
[Route("api/admin/background-scraping")]
public class BackgroundScrapingController : ControllerBase
{
    private readonly SpendingDbContext _context;
    private readonly ICouncilRepository _councilRepository;
    private readonly IMediator _mediator;
    private readonly ILogger<BackgroundScrapingController> _logger;

    public BackgroundScrapingController(
        SpendingDbContext context,
        ICouncilRepository councilRepository,
        IMediator mediator,
        ILogger<BackgroundScrapingController> logger)
    {
        _context = context;
        _councilRepository = councilRepository;
        _mediator = mediator;
        _logger = logger;
    }

    [HttpGet("schedule")]
    public IActionResult GetSchedule()
    {
        // Currently hardcoded in background service - returns current configuration
        return Ok(new
        {
            enabled = true,
            time = "02:00",
            frequency = "daily",
            timezone = "UTC",
            nextRun = CalculateNextRun()
        });
    }

    [HttpGet("history")]
    public async Task<IActionResult> GetHistory(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        [FromQuery] string? councilSlug = null,
        [FromQuery] string? status = null,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
    {
        var query = _context.ScrapeJobs
            .Include(j => j.Council)
            .AsQueryable();

        // Filter by council
        if (!string.IsNullOrEmpty(councilSlug))
        {
            query = query.Where(j => j.Council.Slug == councilSlug);
        }

  
        if (!string.IsNullOrEmpty(status))
        {
            query = query.Where(j => j.Status.ToLower() == status.ToLower());
        }

        // Filter by date range
        if (startDate.HasValue)
        {
            query = query.Where(j => j.CreatedAt >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            query = query.Where(j => j.CreatedAt <= endDate.Value);
        }

        // Order by most recent first
        query = query.OrderByDescending(j => j.CreatedAt);

        var totalCount = await query.CountAsync();
        var jobs = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(j => new
            {
                id = j.Id,
                councilId = j.CouncilId,
                councilName = j.Council.DisplayName,
                councilSlug = j.Council.Slug,
                month = j.Month,
                year = j.Year,
                status = j.Status.ToString(),
                createdAt = j.CreatedAt,
                startedAt = j.StartedAt,
                completedAt = j.CompletedAt,
                duration = j.CompletedAt.HasValue && j.StartedAt.HasValue
                    ? (double?)(j.CompletedAt.Value - j.StartedAt.Value).TotalSeconds
                    : null,
                fileId = j.FileId,
                errorMessage = j.ErrorMessage,
                triggeredBy = j.TriggeredBy
            })
            .ToListAsync();

        return Ok(new
        {
            jobs,
            pagination = new
            {
                page,
                pageSize,
                totalCount,
                totalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
            }
        });
    }

    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        var now = DateTime.UtcNow;
        var last24Hours = now.AddHours(-24);
        var last7Days = now.AddDays(-7);
        var last30Days = now.AddDays(-30);

        var stats = new
        {
            last24Hours = await GetStatsForPeriod(last24Hours, now),
            last7Days = await GetStatsForPeriod(last7Days, now),
            last30Days = await GetStatsForPeriod(last30Days, now),
            lastRun = await GetLastRunStats(),
            councilStats = await GetCouncilStats()
        };

        return Ok(stats);
    }

    [HttpPost("run-now")]
    public async Task<IActionResult> RunNow([FromBody] RunNowRequest? request = null)
    {
        _logger.LogInformation("Manual background scrape triggered via API");

        var backgroundJobRunRepository = HttpContext.RequestServices.GetRequiredService<IBackgroundJobRunRepository>();
        var scrapeJobRepository = HttpContext.RequestServices.GetRequiredService<IScrapeJobRepository>();
        var scrapedFileRepository = HttpContext.RequestServices.GetRequiredService<IScrapedFileRepository>();
        var progressionService = HttpContext.RequestServices.GetRequiredService<ScrapingProgressionService>();
        
        var userId = User.FindFirst("sub")?.Value 
                    ?? User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")?.Value
                    ?? "manual";
        
        var backgroundJobRun = BackgroundJobRun.Create($"manual-{userId}");
        var runId = await backgroundJobRunRepository.AddAsync(backgroundJobRun);
        
        var results = new List<object>();
        var councils = await _councilRepository.GetAllAsync();

        if (request?.CouncilSlug != null)
        {
            councils = councils.Where(c => c.Slug == request.CouncilSlug).ToList();
            
            if (!councils.Any())
            {
                return NotFound(new { message = $"Council '{request.CouncilSlug}' not found" });
            }
        }

        int successCount = 0;
        int failCount = 0;
        var now = DateTime.UtcNow;
        
        foreach (var council in councils)
        {
            try
            {
               
                var latestCoverage = await scrapedFileRepository.GetLatestCoverageEndAsync(council.Id);
                
                
                string month;
                int year;
                
                if (request?.Month != null && request?.Year != null)
                {
                    
                    month = request.Month;
                    year = request.Year.Value;
                }
                else
                {
                    
                    var target = progressionService.DetermineNextTarget(council, latestCoverage, now);
                    
                    if (!target.ShouldScrape)
                    {
                        
                        var skippedJob = ScrapeJob.Create(council.Id, target.Month, target.Year, $"manual-{userId}");
                        skippedJob.SetBackgroundJobRun(runId);
                        skippedJob.SetDetectionComment(target.Reason);
                        skippedJob.Start();
                        skippedJob.Complete(null);
                        await scrapeJobRepository.AddAsync(skippedJob);
                        
                        successCount++;
                        
                        results.Add(new
                        {
                            council = council.DisplayName,
                            slug = council.Slug,
                            month = target.Month,
                            year = target.Year,
                            scrapeSuccess = true,
                            detectionComment = target.Reason,
                            skipped = true
                        });
                        
                        continue;
                    }
                    
                    month = target.Month;
                    year = target.Year;
                }

                _logger.LogInformation(
                    "Processing {Council} for {Month} {Year}",
                    council.DisplayName,
                    month,
                    year);

              
                var scrapeJob = ScrapeJob.Create(council.Id, month, year, $"manual-{userId}");
                scrapeJob.SetBackgroundJobRun(runId);
                await scrapeJobRepository.AddAsync(scrapeJob);
                
                scrapeJob.Start();
                await scrapeJobRepository.UpdateAsync(scrapeJob);

                var scrapeCommand = new ScrapeCouncilCommand
                {
                    CouncilSlug = council.Slug,
                    Month = month,
                    Year = year
                };

                var scrapeResult = await _mediator.Send(scrapeCommand);

                if (scrapeResult.Success && scrapeResult.ScrapedFileId > 0)
                {
                   
                    string monthName = char.ToUpper(month[0]) + month.Substring(1);
                    scrapeJob.SetDetectionComment($"New month detected for {monthName}");
                    
                    var processCommand = new ProcessScrapedFileCommand(scrapeResult.ScrapedFileId);
                    var processResult = await _mediator.Send(processCommand);
                    
                    scrapeJob.Complete(scrapeResult.ScrapedFileId);
                    await scrapeJobRepository.UpdateAsync(scrapeJob);
                    
                    if (processResult.Success) successCount++;
                    else failCount++;

                    results.Add(new
                    {
                        council = council.DisplayName,
                        slug = council.Slug,
                        month,
                        year,
                        scrapeSuccess = true,
                        detectionComment = $"New month detected for {monthName}",
                        processSuccess = processResult.Success,
                        processMessage = processResult.Message
                    });
                }
                else
                {
                    
                    scrapeJob.SetDetectionComment($"Data not yet available for {char.ToUpper(month[0]) + month.Substring(1)}");
                    scrapeJob.Complete(null);
                    await scrapeJobRepository.UpdateAsync(scrapeJob);
                    
                    successCount++;

                    results.Add(new
                    {
                        council = council.DisplayName,
                        slug = council.Slug,
                        month,
                        year,
                        scrapeSuccess = true,
                        detectionComment = $"Data not yet available for {char.ToUpper(month[0]) + month.Substring(1)}",
                        processSuccess = false,
                        processMessage = scrapeResult.Message
                    });
                }
            }
            catch (Exception ex)
            {
                failCount++;
                _logger.LogError(ex, "Error processing council: {Council}", council.DisplayName);
                
                results.Add(new
                {
                    council = council.DisplayName,
                    slug = council.Slug,
                    scrapeSuccess = false,
                    error = ex.Message
                });
            }
        }

      
        backgroundJobRun.Complete(councils.Count(), successCount, failCount);
        await backgroundJobRunRepository.UpdateAsync(backgroundJobRun);

        return Ok(new
        {
            message = "Manual scraping completed",
            timestamp = DateTime.UtcNow,
            runId,
            totalCouncils = councils.Count(),
            successful = successCount,
            failed = failCount,
            results
        });
    }

    private DateTime CalculateNextRun()
    {
        var now = DateTime.UtcNow;
        var next = new DateTime(now.Year, now.Month, now.Day, 2, 0, 0, DateTimeKind.Utc);
        
        if (now.Hour >= 2)
        {
            next = next.AddDays(1);
        }

        return next;
    }

    private async Task<object> GetStatsForPeriod(DateTime start, DateTime end)
    {
        var jobs = await _context.ScrapeJobs
            .Where(j => j.CreatedAt >= start && j.CreatedAt <= end)
            .ToListAsync();

        return new
        {
            total = jobs.Count,
            completed = jobs.Count(j => j.Status.ToLower() == "completed"),
            failed = jobs.Count(j => j.Status.ToLower() == "failed"),
            pending = jobs.Count(j => j.Status.ToLower() == "pending"),
            processing = jobs.Count(j => j.Status.ToLower() == "processing"),
            successRate = jobs.Any()
                ? Math.Round((double)jobs.Count(j => j.Status.ToLower() =="completed") / jobs.Count * 100, 1)
                : 0
        };
    }

    private async Task<object?> GetLastRunStats()
    {
        var lastJob = await _context.ScrapeJobs
            .OrderByDescending(j => j.CreatedAt)
            .FirstOrDefaultAsync();

        if (lastJob == null) return null;

        return new
        {
            timestamp = lastJob.CreatedAt,
            status = lastJob.Status,
            duration = lastJob.CompletedAt.HasValue && lastJob.StartedAt.HasValue
                ? (double?)(lastJob.CompletedAt.Value - lastJob.StartedAt.Value).TotalSeconds
                : null
        };
    }

    private async Task<List<object>> GetCouncilStats()
    {
        var councils = await _councilRepository.GetAllAsync();
        var councilStats = new List<object>();

        foreach (var council in councils)
        {
            var lastJob = await _context.ScrapeJobs
                .Where(j => j.CouncilId == council.Id)
                .OrderByDescending(j => j.CreatedAt)
                .FirstOrDefaultAsync();

            var last30DaysJobs = await _context.ScrapeJobs
                .Where(j => j.CouncilId == council.Id && j.CreatedAt >= DateTime.UtcNow.AddDays(-30))
                .ToListAsync();

            councilStats.Add(new
            {
                councilId = council.Id,
                councilName = council.DisplayName,
                councilSlug = council.Slug,
                lastScraped = council.LastScraped,
                lastJobStatus = lastJob?.Status.ToString(),
                last30DaysSuccess = last30DaysJobs.Any()
                    ? Math.Round((double)last30DaysJobs.Count(j => j.Status.ToLower() == "completed") / last30DaysJobs.Count * 100, 1)
                    : 0,
                totalJobs = last30DaysJobs.Count
            });
        }

        return councilStats.OrderBy(c => ((dynamic)c).councilName).ToList();
    }

    private (string month, int year) GetMonthAndYearForCouncil(Domain.Enums.TemporalPattern pattern)
    {
        var now = DateTime.UtcNow;
        var lastMonth = now.AddMonths(-1);

        var month = lastMonth.ToString("MMMM").ToLower();
        var year = lastMonth.Year;

        return (month, year);
    }
}

public record RunNowRequest
{
    public string? CouncilSlug { get; init; }
    public string? Month { get; init; }
    public int? Year { get; init; }
}
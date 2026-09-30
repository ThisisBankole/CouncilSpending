using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using CouncilSpending.Domain.Repositories;
using CouncilSpending.Domain.Enums;
using CouncilSpending.Application.Commands.ScrapeCouncil;
using CouncilSpending.Application.Commands.ProcessScrapedFile;
using CouncilSpending.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace CouncilSpending.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestingController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ICouncilRepository _councilRepository;
    private readonly IScrapedFileRepository _scrapedFileRepository;
    private readonly SpendingDbContext _context; 
    private readonly ILogger<TestingController> _logger;

    public TestingController(
        IMediator mediator,
        ICouncilRepository councilRepository,
        IScrapedFileRepository scrapedFileRepository,
        SpendingDbContext context,
        ILogger<TestingController> logger)
    {
        _mediator = mediator;
        _councilRepository = councilRepository;
        _scrapedFileRepository = scrapedFileRepository;
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Manually trigger the automated scraper process for all councils
    /// This simulates what the background service does at 2 AM
    /// </summary>
    [HttpPost("run-scraper")]
    public async Task<IActionResult> RunScraperManually()
    {
        _logger.LogInformation("Manual scraper run triggered via API");

        var results = new List<object>();
        var councils = await _councilRepository.GetAllAsync();

        foreach (var council in councils)
        {
            try
            {
                _logger.LogInformation(
                    "Processing council: {Council} (Pattern: {Pattern})",
                    council.DisplayName,
                    council.TemporalPattern);

                var councilResult = await ProcessCouncilAsync(council);
                results.Add(councilResult);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing council: {Council}", council.DisplayName);
                results.Add(new
                {
                    council = council.DisplayName,
                    success = false,
                    error = ex.Message
                });
            }
        }

        return Ok(new
        {
            message = "Manual scraper run completed",
            timestamp = DateTime.UtcNow,
            councils = results
        });
    }

    /// <summary>
    /// Manually trigger the scraper for a specific council only
    /// </summary>
    [HttpPost("run-scraper/{councilSlug}")]
    public async Task<IActionResult> RunScraperForCouncil(string councilSlug)
    {
        _logger.LogInformation("Manual scraper run triggered for council: {Council}", councilSlug);

        var council = await _councilRepository.GetBySlugAsync(councilSlug);
        
        if (council == null)
        {
            return NotFound(new { message = $"Council '{councilSlug}' not found" });
        }

        try
        {
            var result = await ProcessCouncilAsync(council);
            
            return Ok(new
            {
                message = $"Scraper run completed for {council.DisplayName}",
                timestamp = DateTime.UtcNow,
                result
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing council: {Council}", council.DisplayName);
            return StatusCode(500, new
            {
                success = false,
                error = ex.Message,
                council = council.DisplayName
            });
        }
    }

    /// <summary>
    /// Process all pending scraped files through the ETL pipeline
    /// </summary>
    [HttpPost("process-pending-files")]
    public async Task<IActionResult> ProcessPendingFiles()
    {
        _logger.LogInformation("Manual processing of pending files triggered via API");

        var pendingFiles = await _scrapedFileRepository.GetPendingFilesAsync();
        
        if (!pendingFiles.Any())
        {
            return Ok(new
            {
                message = "No pending files to process",
                timestamp = DateTime.UtcNow
            });
        }

        var results = new List<object>();

        foreach (var file in pendingFiles)
        {
            try
            {
                _logger.LogInformation(
                    "Processing file ID {FileId} for {Council}",
                    file.Id,
                    file.Council.DisplayName);

                var command = new ProcessScrapedFileCommand(file.Id);
                var result = await _mediator.Send(command);

                results.Add(new
                {
                    fileId = file.Id,
                    council = file.Council.DisplayName,
                    fileName = file.Metadata.FileName,
                    success = result.Success,
                    message = result.Message,
                    statistics = new
                    {
                        totalRows = result.TotalRows,
                        newRows = result.NewRows,
                        duplicateRows = result.DuplicateRows,
                        skippedRows = result.SkippedRows
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing file ID: {FileId}", file.Id);
                results.Add(new
                {
                    fileId = file.Id,
                    council = file.Council.DisplayName,
                    fileName = file.Metadata.FileName,
                    success = false,
                    error = ex.Message
                });
            }
        }

        return Ok(new
        {
            message = "Pending files processing completed",
            timestamp = DateTime.UtcNow,
            totalFiles = pendingFiles.Count,
            results
        });
    }

    /// <summary>
    /// Run the complete automated pipeline: scrape all councils, then process all pending files
    /// This is exactly what the background service does
    /// </summary>
    [HttpPost("run-full-pipeline")]
    public async Task<IActionResult> RunFullPipeline()
    {
        _logger.LogInformation("Full automated pipeline triggered manually via API");

        var pipelineResult = new
        {
            timestamp = DateTime.UtcNow,
            scraping = new List<object>(),
            processing = new List<object>()
        };

        // Step 1: Scrape all councils
        _logger.LogInformation("Step 1: Scraping all councils");
        var councils = await _councilRepository.GetAllAsync();

        foreach (var council in councils)
        {
            try
            {
                var councilResult = await ProcessCouncilAsync(council);
                ((List<object>)pipelineResult.scraping).Add(councilResult);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error scraping council: {Council}", council.DisplayName);
                ((List<object>)pipelineResult.scraping).Add(new
                {
                    council = council.DisplayName,
                    success = false,
                    error = ex.Message
                });
            }
        }

        // Step 2: Process all pending files
        _logger.LogInformation("Step 2: Processing pending files");
        var pendingFiles = await _scrapedFileRepository.GetPendingFilesAsync();

        foreach (var file in pendingFiles)
        {
            try
            {
                var command = new ProcessScrapedFileCommand(file.Id);
                var result = await _mediator.Send(command);

                ((List<object>)pipelineResult.processing).Add(new
                {
                    fileId = file.Id,
                    council = file.Council.DisplayName,
                    fileName = file.Metadata.FileName,
                    success = result.Success,
                    message = result.Message,
                    statistics = new
                    {
                        totalRows = result.TotalRows,
                        newRows = result.NewRows,
                        duplicateRows = result.DuplicateRows,
                        skippedRows = result.SkippedRows
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing file: {FileId}", file.Id);
                ((List<object>)pipelineResult.processing).Add(new
                {
                    fileId = file.Id,
                    council = file.Council.DisplayName,
                    fileName = file.Metadata.FileName,
                    success = false,
                    error = ex.Message
                });
            }
        }

        return Ok(new
        {
            message = "Full pipeline completed",
            pipelineResult
        });
    }

    [HttpPost("backfill")]
    public async Task<IActionResult> Backfill(
        [FromQuery] string council = "salford",
        [FromQuery] string startMonth = "april",
        [FromQuery] string endMonth = "september",
        [FromQuery] int year = 2025,
        [FromQuery] bool forceProcess = false)
    {
        var months = new[] { "january", "february", "march", "april", "may", "june", 
                            "july", "august", "september", "october", "november", "december" };
        
        var startIndex = Array.IndexOf(months, startMonth.ToLower());
        var endIndex = Array.IndexOf(months, endMonth.ToLower());
        
        if (startIndex == -1 || endIndex == -1)
        {
            return BadRequest(new { message = "Invalid month name" });
        }
        
        var results = new List<object>();
        
        for (int i = startIndex; i <= endIndex; i++)
        {
            var month = months[i];
            
            _logger.LogInformation("Processing {Council} - {Month} {Year}", council, month, year);
            
            try
            {
                var scrapeCommand = new ScrapeCouncilCommand
                {
                    CouncilSlug = council.ToLower(),
                    Month = month,
                    Year = year
                };
                
                var scrapeResult = await _mediator.Send(scrapeCommand);
                
                if (scrapeResult.ScrapedFileId > 0)
                {
                    // Get the scraped file and its council
                    var file = await _context.ScrapedFiles
                        .Include(f => f.Council)
                        .FirstOrDefaultAsync(f => f.Id == scrapeResult.ScrapedFileId);

                    if (file == null)
                    {
                        results.Add(new { council, month, year, error = "File not found after scraping" });
                        continue;
                    }
                    
                    _logger.LogInformation(
                        "File {FileId}: Status={Status}, Pattern={Pattern}, ForceProcess={Force}", 
                        file.Id, 
                        file.Status, 
                        file.Council.TemporalPattern,
                        forceProcess);

                    // For rolling cumulative, always process (different date filter each time)
                    // For monthly, only process if status is Pending
                    bool shouldProcess = file.Council.TemporalPattern == TemporalPattern.RollingCumulative
                        || file.Status == ProcessingStatus.Pending
                        || forceProcess;
                        
                    _logger.LogInformation("Should process: {ShouldProcess}", shouldProcess);
                    
                    if (shouldProcess)
                    {
                        var processCommand = new ProcessScrapedFileCommand(scrapeResult.ScrapedFileId);
                        var processResult = await _mediator.Send(processCommand);
                        
                        results.Add(new 
                        { 
                            council,
                            month, 
                            year,
                            fileId = scrapeResult.ScrapedFileId,
                            scraped = scrapeResult.Success,
                            processed = processResult.Success,
                            newTransactions = processResult.NewRows
                        });
                    }
                    else
                    {
                        results.Add(new 
                        { 
                            council,
                            month, 
                            year,
                            fileId = scrapeResult.ScrapedFileId,
                            scraped = scrapeResult.Success,
                            processed = false,
                            skipped = true,
                            reason = "File already processed"
                        });
                    }
                }
                else
                {
                    results.Add(new { council, month, year, skipped = true, reason = scrapeResult.Message });
                }
                
                await Task.Delay(2000); 
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing {Council} - {Month} {Year}", council, month, year);
                results.Add(new { council, month, year, error = ex.Message });
            }
        }
        
        return Ok(new 
        { 
            message = "Backfill complete", 
            council,
            totalMonths = results.Count,
            results 
        });
    }

    private async Task<object> ProcessCouncilAsync(Domain.Entities.Council council)
    {
        var now = DateTime.UtcNow;
        var currentMonth = now.ToString("MMMM").ToLowerInvariant();
        var currentYear = now.Year;

        // Determine what to scrape based on temporal pattern
        switch (council.TemporalPattern)
        {
            case TemporalPattern.Monthly:
                // For monthly councils, scrape the previous month
                var previousMonth = now.AddMonths(-1);
                var month = previousMonth.ToString("MMMM").ToLowerInvariant();
                var year = previousMonth.Year;

                _logger.LogInformation(
                    "Scraping {Council} for {Month} {Year}",
                    council.DisplayName,
                    month,
                    year);

                var scrapeCommand = new ScrapeCouncilCommand
                {
                    CouncilSlug = council.Slug,
                    Month = month,
                    Year = year
                };

                var scrapeResult = await _mediator.Send(scrapeCommand);

                if (scrapeResult.Success && scrapeResult.ScrapedFileId > 0)
                {
                    // Immediately process the scraped file
                    var processCommand = new ProcessScrapedFileCommand(scrapeResult.ScrapedFileId);
                    var processResult = await _mediator.Send(processCommand);

                    return new
                    {
                        council = council.DisplayName,
                        pattern = "Monthly",
                        month,
                        year,
                        scraping = new
                        {
                            success = scrapeResult.Success,
                            message = scrapeResult.Message,
                            fileId = scrapeResult.ScrapedFileId,
                            fileName = scrapeResult.FileName
                        },
                        processing = new
                        {
                            success = processResult.Success,
                            message = processResult.Message,
                            totalRows = processResult.TotalRows,
                            newRows = processResult.NewRows,
                            duplicateRows = processResult.DuplicateRows,
                            skippedRows = processResult.SkippedRows
                        }
                    };
                }

                return new
                {
                    council = council.DisplayName,
                    pattern = "Monthly",
                    month,
                    year,
                    scraping = new
                    {
                        success = scrapeResult.Success,
                        message = scrapeResult.Message
                    }
                };

            case TemporalPattern.Quarterly:
                _logger.LogInformation(
                    "{Council} uses quarterly pattern - needs special handling",
                    council.DisplayName);

                return new
                {
                    council = council.DisplayName,
                    pattern = "Quarterly",
                    message = "Quarterly scraping not yet implemented",
                    success = false
                };

            case TemporalPattern.RollingCumulative:
                _logger.LogInformation(
                    "{Council} uses rolling cumulative pattern - needs special handling",
                    council.DisplayName);

                return new
                {
                    council = council.DisplayName,
                    pattern = "RollingCumulative",
                    message = "Rolling cumulative scraping not yet implemented",
                    success = false
                };

            default:
                return new
                {
                    council = council.DisplayName,
                    pattern = council.TemporalPattern.ToString(),
                    message = "Unknown temporal pattern",
                    success = false
                };

        }
    }
}

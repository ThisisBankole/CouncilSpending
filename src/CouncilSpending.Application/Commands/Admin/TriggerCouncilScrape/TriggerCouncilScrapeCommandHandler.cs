using MediatR;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using CouncilSpending.Domain.Entities;
using CouncilSpending.Domain.Repositories;
using CouncilSpending.Application.Commands.ScrapeCouncil;
using CouncilSpending.Application.Commands.ProcessScrapedFile;

namespace CouncilSpending.Application.Commands.Admin.TriggerCouncilScrape;

public class TriggerCouncilScrapeCommandHandler 
    : IRequestHandler<TriggerCouncilScrapeCommand, TriggerCouncilScrapeResult>
{
    private readonly IScrapeJobRepository _scrapeJobRepository;
    private readonly ICouncilRepository _councilRepository;
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly ILogger<TriggerCouncilScrapeCommandHandler> _logger;

    public TriggerCouncilScrapeCommandHandler(
        IScrapeJobRepository scrapeJobRepository,
        ICouncilRepository councilRepository,
        IServiceScopeFactory serviceScopeFactory,
        ILogger<TriggerCouncilScrapeCommandHandler> logger)
    {
        _scrapeJobRepository = scrapeJobRepository;
        _councilRepository = councilRepository;
        _serviceScopeFactory = serviceScopeFactory;
        _logger = logger;
    }

    public async Task<TriggerCouncilScrapeResult> Handle(
        TriggerCouncilScrapeCommand request,
        CancellationToken cancellationToken)
    {
     
        var council = await _councilRepository.GetByIdAsync(request.CouncilId, cancellationToken);
        if (council == null)
        {
            return new TriggerCouncilScrapeResult
            {
                Success = false,
                Message = $"Council with ID {request.CouncilId} not found"
            };
        }

        
        var job = new ScrapeJob
        {
            CouncilId = request.CouncilId,
            Month = request.Month,
            Year = request.Year,
            Status = "pending",
            TriggeredBy = request.TriggeredBy,
            CreatedAt = DateTime.UtcNow
        };

        await _scrapeJobRepository.AddAsync(job, cancellationToken);

        _logger.LogInformation(
            "Created scrape job {JobId} for council {Council} triggered by {User}",
            job.Id,
            council.DisplayName,
            request.TriggeredBy);


        _ = Task.Run(async () => await ExecuteScrapeJobAsync(job.Id));

        return new TriggerCouncilScrapeResult
        {
            Success = true,
            Message = $"Scrape job created for {council.DisplayName}",
            JobId = job.Id
        };
    }

    private async Task ExecuteScrapeJobAsync(int jobId)
    {
        using var scope = _serviceScopeFactory.CreateScope();
        var scrapeJobRepository = scope.ServiceProvider.GetRequiredService<IScrapeJobRepository>();
        var councilRepository = scope.ServiceProvider.GetRequiredService<ICouncilRepository>();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<TriggerCouncilScrapeCommandHandler>>();
        
        try
        {
            var job = await scrapeJobRepository.GetByIdAsync(jobId);
            if (job == null) return;

          
            job.Status = "running";
            job.StartedAt = DateTime.UtcNow;
            await scrapeJobRepository.UpdateAsync(job);

          
            var council = await councilRepository.GetByIdAsync(job.CouncilId);
            if (council == null)
            {
                job.Status = "failed";
                job.ErrorMessage = "Council not found";
                job.CompletedAt = DateTime.UtcNow;
                await scrapeJobRepository.UpdateAsync(job);
                return;
            }

          
            var scrapeCommand = new ScrapeCouncilCommand
            {
                CouncilSlug = council.Slug,
                Month = job.Month,
                Year = job.Year
            };

            var scrapeResult = await mediator.Send(scrapeCommand);

            if (!scrapeResult.Success)
            {
                job.Status = "failed";
                job.ErrorMessage = scrapeResult.Message;
                job.CompletedAt = DateTime.UtcNow;
                await scrapeJobRepository.UpdateAsync(job);
                return;
            }

           
            if (scrapeResult.ScrapedFileId > 0)
            {
                job.FileId = scrapeResult.ScrapedFileId;
                
                var processCommand = new ProcessScrapedFileCommand(scrapeResult.ScrapedFileId);
                var processResult = await mediator.Send(processCommand);

                if (!processResult.Success)
                {
                    job.Status = "failed";
                    job.ErrorMessage = $"Processing failed: {processResult.Message}";
                }
                else
                {
                    job.Status = "completed";
                }
            }
            else
            {
                job.Status = "completed";
            }

            job.CompletedAt = DateTime.UtcNow;
            await scrapeJobRepository.UpdateAsync(job);

            logger.LogInformation(
                "Scrape job {JobId} completed with status {Status}",
                job.Id,
                job.Status);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error executing scrape job {JobId}", jobId);
            
            var job = await scrapeJobRepository.GetByIdAsync(jobId);
            if (job != null)
            {
                job.Status = "failed";
                job.ErrorMessage = ex.Message;
                job.CompletedAt = DateTime.UtcNow;
                await scrapeJobRepository.UpdateAsync(job);
            }
        }
    }
}
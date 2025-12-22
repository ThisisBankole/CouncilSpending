using System;
using System.Threading;
using System.Threading.Tasks;
using System.Diagnostics;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using MediatR;
using CouncilSpending.Domain.Repositories;
using CouncilSpending.Domain.Entities;
using CouncilSpending.Domain.Enums;
using CouncilSpending.Domain.Services; 
using CouncilSpending.Application.Commands.ScrapeCouncil;
using CouncilSpending.Application.Commands.ProcessScrapedFile;

namespace CouncilSpending.Infrastructure.Services;

public class ScraperBackgroundService : BackgroundService
{
    private readonly ILogger<ScraperBackgroundService> _logger;
    private readonly IServiceProvider _serviceProvider;

    public ScraperBackgroundService(
        ILogger<ScraperBackgroundService> logger, 
        IServiceProvider serviceProvider)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Scraper Background Service started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var now = DateTime.UtcNow;
                if (now.Hour == 2 && now.Minute < 10)
                {
                    _logger.LogInformation("Starting automated scraping job at {Timestamp}", now);
                    
                    using var scope = _serviceProvider.CreateScope();
                    var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
                    var councilRepository = scope.ServiceProvider.GetRequiredService<ICouncilRepository>();
                    var backgroundJobRunRepository = scope.ServiceProvider.GetRequiredService<IBackgroundJobRunRepository>();
                    var scrapeJobRepository = scope.ServiceProvider.GetRequiredService<IScrapeJobRepository>();
                    var scrapedFileRepository = scope.ServiceProvider.GetRequiredService<IScrapedFileRepository>();
                    var progressionService = scope.ServiceProvider.GetRequiredService<ScrapingProgressionService>();
                    
                    
                    var backgroundJobRun = BackgroundJobRun.Create("automated");
                    var runId = await backgroundJobRunRepository.AddAsync(backgroundJobRun, stoppingToken);
                    
                    _logger.LogInformation("Created background job run {RunId}", runId);
                    
                    var councils = await councilRepository.GetAllAsync(stoppingToken);
                    _logger.LogInformation("Found {CouncilCount} councils to process", councils.Count());
                    
                    int successCount = 0;
                    int failCount = 0;
                    
                    foreach (var council in councils)
                    {
                        try
                        {
                            _logger.LogInformation("Processing council {CouncilName} ({CouncilId})", 
                                council.DisplayName, council.Id);
                            
                            var stopwatch = Stopwatch.StartNew();
                            var success = await ProcessCouncilBasedOnPatternAsync(
                                council, 
                                now, 
                                mediator, 
                                scrapeJobRepository,
                                scrapedFileRepository,
                                progressionService,
                                runId,
                                stoppingToken);
                            stopwatch.Stop();
                            
                            if (success) successCount++;
                            else failCount++;
                            
                            _logger.LogInformation(
                                "Council {CouncilName} processing completed in {ElapsedMilliseconds}ms", 
                                council.DisplayName, 
                                stopwatch.ElapsedMilliseconds);
                        }
                        catch (Exception ex)
                        {
                            failCount++;
                            _logger.LogError(ex, 
                                "Error processing council {CouncilName} ({CouncilId})", 
                                council.DisplayName, council.Id);
                        }
                    }
                    
           
                    backgroundJobRun.Complete(councils.Count(), successCount, failCount);
                    await backgroundJobRunRepository.UpdateAsync(backgroundJobRun, stoppingToken);
                    
                    _logger.LogInformation(
                        "Automated scraping job completed. Total: {Total}, Success: {Success}, Failed: {Failed}", 
                        councils.Count(), successCount, failCount);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in scraper background service");
            }

            await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
        }
    }

    private async Task<bool> ProcessCouncilBasedOnPatternAsync(
    Council council, 
    DateTime now, 
    IMediator mediator,
    IScrapeJobRepository scrapeJobRepository,
    IScrapedFileRepository scrapedFileRepository,
    ScrapingProgressionService progressionService,
    int backgroundJobRunId,
    CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Processing {CouncilName} with pattern {TemporalPattern}", 
            council.DisplayName, 
            council.TemporalPattern);
        
        
        var latestCoverage = await scrapedFileRepository.GetLatestCoverageEndAsync(council.Id, cancellationToken);
        
        _logger.LogInformation(
            "Latest coverage for {CouncilName}: {LatestCoverage}",
            council.DisplayName,
            latestCoverage?.ToString("yyyy-MM-dd") ?? "None");
        
        var target = progressionService.DetermineNextTarget(council, latestCoverage, now);
        
        _logger.LogInformation(
            "Target for {CouncilName}: {Month} {Year} - Should scrape: {ShouldScrape} - Reason: {Reason}",
            council.DisplayName,
            target.Month,
            target.Year,
            target.ShouldScrape,
            target.Reason);
        
       
        if (!target.ShouldScrape)
        {
            await CreateSkippedJobEntry(
                council.Id,
                target.Month,
                target.Year,
                backgroundJobRunId,
                target.Reason,
                scrapeJobRepository,
                cancellationToken);
            
            return true; 
        }
        
     
        return await ScrapeAndProcessCouncilAsync(
            council,
            target.Month,
            target.Year,
            mediator,
            scrapeJobRepository,
            backgroundJobRunId,
            cancellationToken);
    }

    private async Task<bool> ScrapeAndProcessCouncilAsync(
        Council council,
        string month, 
        int year, 
        IMediator mediator,
        IScrapeJobRepository scrapeJobRepository,
        int backgroundJobRunId,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Starting scrape for {Council} - {Month} {Year}", 
            council.DisplayName, month, year);

        var scrapeJob = ScrapeJob.Create(council.Id, month, year, "automated");
        scrapeJob.SetBackgroundJobRun(backgroundJobRunId);
        await scrapeJobRepository.AddAsync(scrapeJob, cancellationToken);
        
        scrapeJob.Start();
        await scrapeJobRepository.UpdateAsync(scrapeJob, cancellationToken);
        
        var scrapeCommand = new ScrapeCouncilCommand
        {
            CouncilSlug = council.Slug,
            Month = month,
            Year = year
        };

        var scrapeResult = await mediator.Send(scrapeCommand, cancellationToken);

        if (scrapeResult.Success && scrapeResult.ScrapedFileId > 0)
        {
   
            string monthName = char.ToUpper(month[0]) + month.Substring(1);
            scrapeJob.SetDetectionComment($"New month detected for {monthName}");
            
            _logger.LogInformation("Starting ETL process for {Council} file {FileId}", 
                council.Slug, scrapeResult.ScrapedFileId);
                
            var processCommand = new ProcessScrapedFileCommand(scrapeResult.ScrapedFileId);
            var processResult = await mediator.Send(processCommand, cancellationToken);
            
            scrapeJob.Complete(scrapeResult.ScrapedFileId);
            await scrapeJobRepository.UpdateAsync(scrapeJob, cancellationToken);
            
            return processResult.Success;
        }
        else
        {
          
            scrapeJob.SetDetectionComment("No new month detected");
            scrapeJob.Complete(null);
            await scrapeJobRepository.UpdateAsync(scrapeJob, cancellationToken);
            
            _logger.LogInformation("No new data to process for {Council}", council.Slug);
            return true;
        }
    }

    private async Task CreateSkippedJobEntry(
    int councilId,
    string month,
    int year,
    int backgroundJobRunId,
    string comment,
    IScrapeJobRepository scrapeJobRepository,
    CancellationToken cancellationToken)
    {
        var scrapeJob = ScrapeJob.Create(councilId, month, year, "automated");
        scrapeJob.SetBackgroundJobRun(backgroundJobRunId);
        scrapeJob.SetDetectionComment(comment);
        scrapeJob.Start();
        scrapeJob.Complete(null);
        
        await scrapeJobRepository.AddAsync(scrapeJob, cancellationToken);
    }

    private string GetMonthName(int month)
    {
        return month switch
        {
            1 => "january",
            2 => "february",
            3 => "march",
            4 => "april",
            5 => "may",
            6 => "june",
            7 => "july",
            8 => "august",
            9 => "september",
            10 => "october",
            11 => "november",
            12 => "december",
            _ => throw new ArgumentException($"Invalid month number: {month}")
        };
    }
}
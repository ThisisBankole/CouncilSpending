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
                    
                    var councils = await councilRepository.GetAllAsync(stoppingToken);
                    _logger.LogInformation("Found {CouncilCount} councils to process", councils.Count());
                    
                    foreach (var council in councils)
                    {
                        try
                        {
                            _logger.LogInformation("Processing council {CouncilName} ({CouncilId})", 
                                council.DisplayName, council.Id);
                            
                            var stopwatch = Stopwatch.StartNew();
                            await ProcessCouncilBasedOnPatternAsync(council, now, mediator, stoppingToken);
                            stopwatch.Stop();
                            
                            _logger.LogInformation(
                                "Council {CouncilName} processing completed in {ElapsedMilliseconds}ms", 
                                council.DisplayName, 
                                stopwatch.ElapsedMilliseconds);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, 
                                "Error processing council {CouncilName} ({CouncilId})", 
                                council.DisplayName, council.Id);
                        }
                    }
                    
                    _logger.LogInformation("Automated scraping job completed");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in scraper background service");
            }

            await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
        }
    }

    private async Task ProcessCouncilBasedOnPatternAsync(
        Council council, DateTime now, IMediator mediator, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Processing {CouncilName} with pattern {TemporalPattern}", 
            council.DisplayName, 
            council.TemporalPattern);
        
        switch (council.TemporalPattern)
        {
            case TemporalPattern.Monthly:
                _logger.LogInformation("Using monthly processing strategy for {CouncilName}", 
                    council.DisplayName);
                    
                await ScrapeAndProcessCouncilAsync(
                    council.Slug, 
                    GetMonthName(now.Month), 
                    now.Year,
                    mediator,
                    cancellationToken);
                break;
                
            case TemporalPattern.Quarterly:
                if (now.Month == 1 || now.Month == 4 || now.Month == 7 || now.Month == 10)
                {
                    _logger.LogInformation(
                        "Using quarterly processing strategy for {CouncilName} - quarter start month", 
                        council.DisplayName);
                        
                    await ScrapeAndProcessCouncilAsync(
                        council.Slug, 
                        GetMonthName(now.Month), 
                        now.Year,
                        mediator,
                        cancellationToken);
                }
                else
                {
                    _logger.LogInformation(
                        "Skipping {CouncilName} as {Month} is not a quarterly publication month",
                        council.DisplayName,
                        GetMonthName(now.Month));
                }
                break;
                
            case TemporalPattern.RollingCumulative:
                _logger.LogInformation(
                    "Using rolling cumulative processing strategy for {CouncilName}", 
                    council.DisplayName);
                    
                await ScrapeAndProcessCouncilAsync(
                    council.Slug, 
                    GetMonthName(now.Month), 
                    now.Year,
                    mediator,
                    cancellationToken);
                break;
                
            default:
                _logger.LogWarning(
                    "Unknown temporal pattern {TemporalPattern} for {CouncilName}", 
                    council.TemporalPattern, 
                    council.DisplayName);
                break;
        }
    }

    private async Task ScrapeAndProcessCouncilAsync(
        string councilSlug, string month, int year, IMediator mediator, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Starting scrape for {Council} - {Month} {Year}", 
            councilSlug, month, year);
        
        var scrapeCommand = new ScrapeCouncilCommand
        {
            CouncilSlug = councilSlug,
            Month = month,
            Year = year
        };

        var stopwatch = Stopwatch.StartNew();
        var scrapeResult = await mediator.Send(scrapeCommand, cancellationToken);
        stopwatch.Stop();

        _logger.LogInformation(
            "Scrape for {Council} completed in {ElapsedMilliseconds}ms: {Result}", 
            councilSlug, 
            stopwatch.ElapsedMilliseconds,
            scrapeResult.Message);

        if (scrapeResult.Success && scrapeResult.ScrapedFileId > 0)
        {
            _logger.LogInformation("Starting ETL process for {Council} file {FileId}", 
                councilSlug, scrapeResult.ScrapedFileId);
                
            stopwatch.Restart();
            var processCommand = new ProcessScrapedFileCommand(scrapeResult.ScrapedFileId);
            var processResult = await mediator.Send(processCommand, cancellationToken);
            stopwatch.Stop();
            
            _logger.LogInformation(
                "ETL process for {Council} completed in {ElapsedMilliseconds}ms: {Result}", 
                councilSlug, 
                stopwatch.ElapsedMilliseconds,
                processResult.Message);
        }
        else
        {
            _logger.LogInformation("No new data to process for {Council}", councilSlug);
        }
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
using CouncilSpending.Domain.Entities;
using CouncilSpending.Domain.Repositories;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;

namespace CouncilSpending.Infrastructure.Services;

public class ContractFinderBackgroundService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<ContractFinderBackgroundService> _logger;
    private readonly TimeSpan _interval = TimeSpan.FromHours(24);

    public ContractFinderBackgroundService(
        IServiceProvider serviceProvider,
        ILogger<ContractFinderBackgroundService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Contract Finder Background Service started");

        while (!stoppingToken.IsCancellationRequested)
        {
            var now = DateTime.UtcNow;
            var scheduledTime = DateTime.UtcNow.Date.AddHours(2); // 2 AM UTC

            if (now > scheduledTime)
                scheduledTime = scheduledTime.AddDays(1);

            var delay = scheduledTime - now;
            _logger.LogInformation("Next Contract Finder import scheduled for {Time}", scheduledTime);

            await Task.Delay(delay, stoppingToken);

            if (!stoppingToken.IsCancellationRequested)
            {
                await RunImportAsync(stoppingToken);
            }
        }
    }

    private async Task RunImportAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var importer = scope.ServiceProvider.GetRequiredService<ContractFinderImporterService>();
        var jobRepo = scope.ServiceProvider.GetRequiredService<IBackgroundJobRunRepository>();

        var jobRun = BackgroundJobRun.Create("ContractFinderBackgroundService");
        await jobRepo.AddAsync(jobRun, cancellationToken);

        try
        {
            await importer.ImportContractsAsync("2024");

            jobRun.Complete(0, 0, 0); // Contract Finder doesn't have council counts
            await jobRepo.UpdateAsync(jobRun, cancellationToken);

            _logger.LogInformation("Contract Finder import completed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Contract Finder import failed");
            jobRun.Fail();
            await jobRepo.UpdateAsync(jobRun, cancellationToken);
        }
    }
}
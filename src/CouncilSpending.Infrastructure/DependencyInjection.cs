using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using CouncilSpending.Domain.Repositories;
using CouncilSpending.Domain.Services;
using CouncilSpending.Infrastructure.Persistence;
using CouncilSpending.Application.Interfaces;
using CouncilSpending.Infrastructure.Services;
using CouncilSpending.Infrastructure.Persistence.Repositories;
using CouncilSpending.Infrastructure.Services.Scrapers.London;
using CouncilSpending.Infrastructure.Services.Scrapers.Manchester;
using Serilog;
using Serilog.Events;
using CouncilSpending.Infrastructure.Repositories;


namespace CouncilSpending.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Database
        services.AddDbContext<SpendingDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("Database"),
                npgsqlOptions => npgsqlOptions.MigrationsAssembly("CouncilSpending.Infrastructure")));

        // Repositories
        services.AddScoped<ICouncilRepository, CouncilRepository>();
        services.AddScoped<ITransactionRepository, TransactionRepository>();
        services.AddScoped<IScrapedFileRepository, ScrapedFileRepository>();

        // Domain Services
        services.AddScoped<IDeduplicationService, DeduplicationService>();
        services.AddScoped<ITemporalCoverageService, TemporalCoverageService>();


        services.AddHttpClient();

        // Infrastructure Services
        services.AddScoped<IFileParserService, FileParserService>();
        services.AddScoped<IBlobStorageService, BlobStorageService>();
        services.AddScoped<IScrapeJobRepository, ScrapeJobRepository>();
        services.AddScoped<ICouncilScraperService, SalfordScraperService>();
        services.AddScoped<ICouncilScraperService, BoltonScraperService>();
        services.AddScoped<ICouncilScraperService, BuryScraperService>();
        services.AddScoped<ICouncilScraperService, ManchesterScraperService>();
        services.AddScoped<ICouncilScraperService, WiganScraperService>();
        services.AddScoped<ICouncilScraperService, TraffordScraperService>();
        services.AddScoped<ICouncilScraperService, OldhamScraperService>();
        services.AddScoped<ICouncilScraperService, TamesideScraperService>();
        services.AddScoped<ICouncilScraperService, RochdaleScraperService>();
        services.AddScoped<ICouncilScraperService, StockportScraperService>();
        services.AddScoped<ICouncilScraperService, BarkingAndDagenhamScraperService>();
        services.AddScoped<ICouncilScraperService, BarnetScraperService>();
        services.AddScoped<ICouncilScraperService, BexleyScraperService>();
        services.AddScoped<ICouncilScraperService, BrentScraperService>();
        services.AddScoped<ICouncilScraperService, BromleyScraperService>();
        services.AddScoped<ICouncilScraperService, CamdenScraperService>();



        services.AddScoped<ICouncilSeederService, CouncilSeederService>();

        services.AddHostedService<ScraperBackgroundService>();




        return services;
    }

    public static IHostBuilder AddSeqLogging(
    this IHostBuilder hostBuilder,
    string apiKey = "FriUDdzigeC5P87jZgPk")
    {
        return hostBuilder.UseSerilog((context, services, configuration) => configuration
            .MinimumLevel.Information()
            .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
            .MinimumLevel.Override("Microsoft.Hosting.Lifetime", LogEventLevel.Information)
            .MinimumLevel.Override("System", LogEventLevel.Warning)
            .Enrich.FromLogContext()
            .Enrich.WithMachineName()
            .Enrich.WithThreadId()
            .Enrich.WithProperty("Application", "CouncilSpending")
            .WriteTo.Console()
            .WriteTo.Seq("https://logs.arrakis.house", apiKey: apiKey));
    }
        
    public static IServiceCollection AddBackgroundServices(
        this IServiceCollection services)
    {
        // Register the background service
        services.AddHostedService<Services.ScraperBackgroundService>();
        
        return services;
    }

    
}
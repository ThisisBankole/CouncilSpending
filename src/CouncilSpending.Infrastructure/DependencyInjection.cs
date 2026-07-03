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
        services.AddScoped<IBlobStorageService, R2StorageService>();
        services.AddScoped<IScrapeJobRepository, ScrapeJobRepository>();
        services.AddScoped<ScrapingProgressionService>();
        services.AddScoped<IBackgroundJobRunRepository, BackgroundJobRunRepository>();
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
        services.AddScoped<ICouncilScraperService, CroydonScraperService>();
        services.AddScoped<ICouncilScraperService, EalingScraperService>();
        services.AddScoped<ICouncilScraperService, EnfieldScraperService>();
        services.AddScoped<ICouncilScraperService, GreenwichScraperService>();
        services.AddScoped<ICouncilScraperService, HackneyScraperService>();
        services.AddScoped<ICouncilScraperService, HammersmithAndFulhamScraperService>();
        services.AddScoped<ICouncilScraperService, HaringeyScraperService>();
        services.AddScoped<ICouncilScraperService, HarrowScraperService>();
        services.AddScoped<ICouncilScraperService, HaveringScraperService>();
        services.AddScoped<ICouncilScraperService, HillingdonScraperService>();
        services.AddScoped<ICouncilScraperService, HounslowScraperService>();
        services.AddScoped<ICouncilScraperService, IslingtonScraperService>();
        // services.AddScoped<ICouncilScraperService, KensingtonAndChelseaScraperService>(); 
        // TODO There has been a cyber attack on website of kensington and chelsea council. Check back later.
        services.AddScoped<ICouncilScraperService, KingstonUponThamesScraperService>();
        services.AddScoped<ICouncilScraperService, LambethScraperService>();
        services.AddScoped<ICouncilScraperService, LewishamScraperService>();
        services.AddScoped<ICouncilScraperService, MertonScraperService>();
        services.AddScoped<ICouncilScraperService, NewhamScraperService>();
        services.AddScoped<ICouncilScraperService, RedbridgeScraperService>();
        services.AddScoped<ICouncilScraperService, RichmondScraperService>();
        services.AddScoped<ICouncilScraperService, SouthwarkScraperService>();
        services.AddScoped<ICouncilScraperService, SuttonScraperService>();
        services.AddScoped<ICouncilScraperService, TowerHamletsScraperService>();
        services.AddScoped<ICouncilScraperService, WalthamForestScraperService>();
        services.AddScoped<ICouncilScraperService, WestminsterScraperService>();
        services.AddScoped<ICouncilScraperService, WandsworthScraperService>();
        services.AddScoped<ICouncilScraperService, CityOfLondonScraperService>();
        services.AddScoped<ICouncilScraperService, GmcaScraperService>();



        services.AddScoped<ICouncilSeederService, CouncilSeederService>();

        services.AddHostedService<ScraperBackgroundService>();
        services.AddSingleton<BackfillService>();
        // Scoped (not singleton like the former Azure services): they depend on the DbContext
        services.AddScoped<ISearchService, PostgresSearchService>();
        services.AddScoped<IContractSearchService, PostgresContractSearchService>();
        services.AddHttpClient<IContractFinderService, ContractFinderService>();
        services.AddScoped<ContractFinderImporterService>();
        services.AddHostedService<ContractFinderBackgroundService>();
        services.AddScoped<CouncilStatsService>();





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
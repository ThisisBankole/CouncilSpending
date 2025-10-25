using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using CouncilSpending.Domain.Repositories;
using CouncilSpending.Domain.Services;
using CouncilSpending.Infrastructure.Persistence;
using CouncilSpending.Application.Interfaces;
using CouncilSpending.Infrastructure.Services;
using CouncilSpending.Infrastructure.Persistence.Repositories;
using CouncilSpending.Infrastructure.Services.Scrapers;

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
        services.AddScoped<ICouncilScraperService, SalfordScraperService>();


    

        return services;
    }
}
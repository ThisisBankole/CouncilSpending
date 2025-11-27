
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using CouncilSpending.Application.Interfaces;
using CouncilSpending.Domain.Entities;
using CouncilSpending.Domain.Enums;
using CouncilSpending.Infrastructure.Persistence;

namespace CouncilSpending.Infrastructure.Services;

public class CouncilSeederService : ICouncilSeederService
{
    private readonly SpendingDbContext _context;
    private readonly ILogger<CouncilSeederService> _logger;

    public CouncilSeederService(SpendingDbContext context, ILogger<CouncilSeederService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task SeedCouncilsAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting council seeding process");

        var jsonPath = Path.Combine(AppContext.BaseDirectory, "database", "councils.json");
        
        if (!File.Exists(jsonPath))
        {
            _logger.LogWarning("councils.json not found at {Path}, skipping seeding", jsonPath);
            return;
        }

        var jsonContent = await File.ReadAllTextAsync(jsonPath, cancellationToken);
        var seedData = JsonSerializer.Deserialize<CouncilSeedData>(jsonContent, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        if (seedData?.Councils == null || seedData.Councils.Length == 0)
        {
            _logger.LogWarning("No councils found in JSON file");
            return;
        }

        _logger.LogInformation("Found {Count} councils in JSON", seedData.Councils.Length);

    
        var existingSlugs = await _context.Councils
            .Select(c => c.Slug)
            .ToListAsync(cancellationToken);
    
        var existingSlugSet = new HashSet<string>(existingSlugs);

        var councilsToAdd = new List<Council>();

        foreach (var councilJson in seedData.Councils)
        {
            if (existingSlugSet.Contains(councilJson.Slug))
            {
                _logger.LogInformation("Council {Slug} already exists, skipping", councilJson.Slug);
                continue;
            }

            _logger.LogInformation("Creating council: {Name}", councilJson.DisplayName);

            var council = Council.Create(
                slug: councilJson.Slug,
                displayName: councilJson.DisplayName,
                websiteUrl: councilJson.WebsiteUrl,
                temporalPattern: Enum.Parse<TemporalPattern>(councilJson.TemporalPattern),
                fileFormat: Enum.Parse<FileFormat>(councilJson.FileFormat),
                accessPattern: Enum.Parse<AccessPattern>(councilJson.AccessPattern),
                population: councilJson.Population
            );

            // Add schemas to council
            foreach (var schemaJson in councilJson.Schemas)
            {
                var schema = CouncilSchema.Create(
                    councilId: 0, // Will be set by EF after save
                    columnName: schemaJson.ColumnName,
                    displayName: schemaJson.DisplayName,
                    columnType: schemaJson.ColumnType,
                    isVendorField: schemaJson.IsVendorField,
                    isAmountField: schemaJson.IsAmountField,
                    isDateField: schemaJson.IsDateField,
                    isCategoryField: schemaJson.IsCategoryField,
                    isPurposeField: schemaJson.IsPurposeField
                );

                council.AddSchema(schema);
            }

            councilsToAdd.Add(council);
            _logger.LogInformation("Prepared council {Name} with {Count} schema fields", 
                councilJson.DisplayName, 
                councilJson.Schemas.Length);
        }

        if (councilsToAdd.Count > 0)
        {
            // Bulk insert all councils and their schemas in one transaction
            _context.Councils.AddRange(councilsToAdd);
            await _context.SaveChangesAsync(cancellationToken);
            
            _logger.LogInformation("Successfully seeded {Count} new councils", councilsToAdd.Count);
        }
        else
        {
            _logger.LogInformation("No new councils to seed");
        }
    }
}

// JSON deserialization models
public class CouncilSeedData
{
    public CouncilJson[] Councils { get; set; } = Array.Empty<CouncilJson>();
}

public class CouncilJson
{
    public string Slug { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string WebsiteUrl { get; set; } = string.Empty;
    public int Population { get; set; }
    public string FileFormat { get; set; } = string.Empty;
    public string TemporalPattern { get; set; } = string.Empty;
    public string AccessPattern { get; set; } = string.Empty;
    public SchemaJson[] Schemas { get; set; } = Array.Empty<SchemaJson>();
}

public class SchemaJson
{
    public string ColumnName { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string ColumnType { get; set; } = string.Empty;
    public bool IsVendorField { get; set; }
    public bool IsAmountField { get; set; }
    public bool IsDateField { get; set; }
    public bool IsCategoryField { get; set; }
    public bool IsPurposeField { get; set; }
}
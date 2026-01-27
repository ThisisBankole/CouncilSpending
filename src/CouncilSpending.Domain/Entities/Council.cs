

using CouncilSpending.Domain.Common;
using CouncilSpending.Domain.Enums;

namespace CouncilSpending.Domain.Entities;

public class Council : Entity
{
    public string Slug { get; private set; }
    public string DisplayName { get; private set; }
    public string WebsiteUrl { get; private set; }
    public TemporalPattern TemporalPattern { get; private set; }
    public FileFormat FileFormat { get; private set; }
    public int TransactionCount { get; set; } = 0;
    public AccessPattern AccessPattern { get; private set; }
    public DateTime? LastScraped { get; private set; }
    public int? Population { get; private set; }


    private readonly List<CouncilSchema> _schemas = new();
    public IReadOnlyCollection<CouncilSchema> Schemas => _schemas.AsReadOnly();

    private readonly List<Transaction> _transactions = new();
    public IReadOnlyCollection<Transaction> Transactions => _transactions.AsReadOnly();

    private readonly List<ScrapedFile> _scrapedFiles = new();
    public IReadOnlyCollection<ScrapedFile> ScrapedFiles => _scrapedFiles.AsReadOnly();

    private Council()
    {
        Slug = string.Empty;
        DisplayName = string.Empty;
        WebsiteUrl = string.Empty;
        TemporalPattern = default;
        FileFormat = default;
        AccessPattern = default;
        Population = null;
    }

    private Council(
        string slug,
        string displayName,
        string websiteUrl,
        TemporalPattern temporalPattern,
        FileFormat fileFormat,
        AccessPattern accessPattern,
        int? population = null)
    {
        Slug = slug;
        DisplayName = displayName;
        WebsiteUrl = websiteUrl;
        TemporalPattern = temporalPattern;
        FileFormat = fileFormat;
        AccessPattern = accessPattern;
        Population = population;
    }

    public static Council Create(
        string slug,
        string displayName,
        string websiteUrl,
        TemporalPattern temporalPattern,
        FileFormat fileFormat,
        AccessPattern accessPattern,
        int? population = null)
    {
        if (string.IsNullOrWhiteSpace(slug))
            throw new ArgumentException("Slug cannot be empty", nameof(slug));

        if (string.IsNullOrWhiteSpace(displayName))
            throw new ArgumentException("Display name cannot be empty", nameof(displayName));

        if (string.IsNullOrWhiteSpace(websiteUrl))
            throw new ArgumentException("Website URL cannot be empty", nameof(websiteUrl));

        if (population.HasValue && population.Value <= 0)
            throw new ArgumentException("Population must be positive", nameof(population));

        return new Council(
            slug.ToLowerInvariant(),
            displayName,
            websiteUrl,
            temporalPattern,
            fileFormat,
            accessPattern,
            population);
    }

    public void AddSchema(CouncilSchema schema)
    {
        if (schema == null)
            throw new ArgumentNullException(nameof(schema));

        if (_schemas.Any(s => s.ColumnName == schema.ColumnName))
            throw new InvalidOperationException($"Schema with column name '{schema.ColumnName}' already exists");

        _schemas.Add(schema);
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateLastScraped(DateTime scrapedAt)
    {
        LastScraped = scrapedAt;
        UpdatedAt = DateTime.UtcNow;
    }

    public CouncilSchema? GetVendorField()
    {
        return _schemas.FirstOrDefault(s => s.IsVendorField);
    }

    public CouncilSchema? GetAmountField()
    {
        return _schemas.FirstOrDefault(s => s.IsAmountField);
    }

    public CouncilSchema? GetDateField()
    {
        return _schemas.FirstOrDefault(s => s.IsDateField);
    }

    public CouncilSchema? GetCategoryField()
    {
        return _schemas.FirstOrDefault(s => s.IsCategoryField);
    }

    public CouncilSchema? GetPurposeField()
    {
        return _schemas.FirstOrDefault(s => s.IsPurposeField);
    }
}
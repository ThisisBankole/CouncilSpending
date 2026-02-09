using Azure;
using Azure.Search.Documents;
using Azure.Search.Documents.Indexes;
using Azure.Search.Documents.Indexes.Models;
using Azure.Search.Documents.Models;
using CouncilSpending.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace CouncilSpending.Infrastructure.Services;

public class AzureContractSearchService : IContractSearchService
{
    private readonly SearchClient _searchClient;
    private readonly SearchIndexClient _indexClient;
    private readonly ILogger<AzureContractSearchService> _logger;
    private readonly string _indexName;

    public AzureContractSearchService(
        IConfiguration configuration,
        ILogger<AzureContractSearchService> logger,
        IHostEnvironment environment)
    {
        _logger = logger;

        var searchEndpoint = configuration["AzureSearch:Endpoint"]
            ?? throw new InvalidOperationException("AzureSearch:Endpoint not configured");
        var searchApiKey = configuration["AzureSearch:ApiKey"]
            ?? throw new InvalidOperationException("AzureSearch:ApiKey not configured");

        var credential = new AzureKeyCredential(searchApiKey);
        _indexClient = new SearchIndexClient(new Uri(searchEndpoint), credential);


        _indexName = environment.IsProduction()
            ? "public-contracts-prod"
            : "public-contracts-dev";

        _logger.LogInformation("Using Azure Search index: {IndexName}", _indexName);

        _searchClient = _indexClient.GetSearchClient(_indexName);
    }

    public async Task EnsureIndexExistsAsync()
    {
        try
        {
            await _indexClient.GetIndexAsync(_indexName);
            _logger.LogInformation("Search index {IndexName} already exists", _indexName);
        }
        catch (RequestFailedException ex) when (ex.Status == 404)
        {
            _logger.LogInformation("Creating search index {IndexName}", _indexName);
            await CreateIndexAsync();
        }
    }

    private async Task CreateIndexAsync()
    {
        var index = new SearchIndex(_indexName)
        {
            Fields =
            {
                new SimpleField("Id", SearchFieldDataType.String) { IsKey = true, IsFilterable = true },
                new SimpleField("ContractId", SearchFieldDataType.Int32) { IsFilterable = true },
                new SearchableField("Title") { IsFilterable = true },
                new SearchableField("Description") { IsFilterable = true },
                new SimpleField("PublicBodyId", SearchFieldDataType.Int32) { IsFilterable = true, IsFacetable = true },
                new SearchableField("OrganisationName") { IsFilterable = true, IsFacetable = true },
                new SearchableField("AwardedSupplier") { IsFilterable = true },
                new SimpleField("AwardedValue", SearchFieldDataType.Double) { IsFilterable = true, IsSortable = true },
                new SimpleField("AwardedDate", SearchFieldDataType.DateTimeOffset) { IsFilterable = true, IsSortable = true },
                new SimpleField("PublishedDate", SearchFieldDataType.DateTimeOffset) { IsFilterable = true, IsSortable = true },
                new SearchableField("CpvDescription") { IsFilterable = true, IsFacetable = true },
                new SimpleField("AwardedToSme", SearchFieldDataType.Boolean) { IsFilterable = true, IsFacetable = true },
                new SimpleField("AwardedToVcse", SearchFieldDataType.Boolean) { IsFilterable = true, IsFacetable = true },
                new SimpleField("FiscalYear", SearchFieldDataType.Int32) { IsFilterable = true, IsFacetable = true }
            }
        };

        await _indexClient.CreateIndexAsync(index);
        _logger.LogInformation("Created search index {IndexName}", _indexName);
    }

    public async Task<ContractSearchResultsDto> SearchContractsAsync(ContractSearchQueryDto query)
    {
        try
        {
            var searchOptions = new SearchOptions
            {
                Size = query.PageSize,
                Skip = (query.Page - 1) * query.PageSize,
                IncludeTotalCount = true
            };

            searchOptions.OrderBy.Add("AwardedDate desc");

            // Build filter string
            var filters = new List<string>();

            if (!string.IsNullOrWhiteSpace(query.Organisation))
            {
                filters.Add($"OrganisationName eq '{query.Organisation.Replace("'", "''")}'");
            }

            if (query.FiscalYear.HasValue)
            {
                filters.Add($"FiscalYear eq {query.FiscalYear.Value}");
            }

            if (query.StartDate.HasValue)
            {
                var startDateOffset = new DateTimeOffset(query.StartDate.Value, TimeSpan.Zero);
                filters.Add($"AwardedDate ge {startDateOffset:O}");
            }

            if (query.EndDate.HasValue)
            {
                var endDateOffset = new DateTimeOffset(query.EndDate.Value.Date.AddDays(1).AddTicks(-1), TimeSpan.Zero);
                filters.Add($"AwardedDate le {endDateOffset:O}");
            }

            if (query.MinValue.HasValue)
            {
                filters.Add($"AwardedValue ge {(double)query.MinValue.Value}");
            }

            if (query.MaxValue.HasValue)
            {
                filters.Add($"AwardedValue le {(double)query.MaxValue.Value}");
            }

            if (filters.Any())
            {
                searchOptions.Filter = string.Join(" and ", filters);
            }


            var searchText = string.IsNullOrWhiteSpace(query.SearchText) ? "*" : query.SearchText;

            var response = await _searchClient.SearchAsync<ContractSearchDocument>(searchText, searchOptions);

            var results = new ContractSearchResultsDto
            {
                Results = new List<ContractSearchDocument>(),
                TotalCount = response.Value.TotalCount ?? 0,
                Page = query.Page,
                PageSize = query.PageSize
            };

            await foreach (var result in response.Value.GetResultsAsync())
            {
                results.Results.Add(result.Document);
            }

            return results;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to search contracts");
            throw;
        }
    }

    public async Task<bool> IndexContractAsync(ContractSearchDocument document)
    {
        try
        {
            await _searchClient.MergeOrUploadDocumentsAsync(new[] { document });
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to index contract {ContractId}", document.ContractId);
            return false;
        }
    }

    public async Task<bool> IndexContractsBatchAsync(IEnumerable<ContractSearchDocument> documents)
    {
        try
        {
            var batch = documents.ToList();
            if (!batch.Any()) return true;


            var batchSize = 1000;
            for (int i = 0; i < batch.Count; i += batchSize)
            {
                var chunk = batch.Skip(i).Take(batchSize);
                await _searchClient.MergeOrUploadDocumentsAsync(chunk);
                _logger.LogInformation("Indexed batch of {Count} contracts", chunk.Count());
            }

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to index contracts batch");
            return false;
        }
    }
}
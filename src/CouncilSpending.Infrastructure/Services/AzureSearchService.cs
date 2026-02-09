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

public class AzureSearchService : ISearchService
{
    private readonly SearchClient _searchClient;
    private readonly SearchIndexClient _indexClient;
    private readonly ILogger<AzureSearchService> _logger;
    private readonly string _indexName;

    public AzureSearchService(
        IConfiguration configuration,
        ILogger<AzureSearchService> logger,
        IHostEnvironment environment)
    {
        _logger = logger;

        var searchEndpoint = configuration["AzureSearch:Endpoint"]
            ?? throw new InvalidOperationException("AzureSearch:Endpoint not configured");
        var searchApiKey = configuration["AzureSearch:ApiKey"]
            ?? throw new InvalidOperationException("AzureSearch:ApiKey not configured");

        var credential = new AzureKeyCredential(searchApiKey);
        _indexClient = new SearchIndexClient(new Uri(searchEndpoint), credential);

        // Environment-specific index name
        _indexName = environment.IsProduction()
            ? "council-transactions-prod"
            : "council-transactions";

        _logger.LogInformation("Using Azure Search index: {IndexName}", _indexName);

        _searchClient = _indexClient.GetSearchClient(_indexName);
    }

    public async Task<bool> IndexTransactionAsync(TransactionSearchDocument document)
    {
        try
        {
            await _searchClient.MergeOrUploadDocumentsAsync(new[] { document });
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to index transaction {TransactionId}", document.Id);
            return false;
        }
    }

    public async Task<bool> IndexTransactionsBatchAsync(IEnumerable<TransactionSearchDocument> documents)
    {
        try
        {
            var batch = documents.ToList();
            if (!batch.Any()) return true;

            // Azure Search recommends batches of 1000 or less
            var batchSize = 1000;
            for (int i = 0; i < batch.Count; i += batchSize)
            {
                var chunk = batch.Skip(i).Take(batchSize);
                await _searchClient.MergeOrUploadDocumentsAsync(chunk);
                _logger.LogInformation("Indexed batch of {Count} transactions", chunk.Count());
            }

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to index transactions batch");
            return false;
        }
    }

    public async Task<SearchResultsDto> SearchTransactionsAsync(SearchQueryDto query)
    {
        try
        {
            var searchOptions = new SearchOptions
            {
                Size = query.PageSize,
                Skip = (query.Page - 1) * query.PageSize,
                IncludeTotalCount = true
            };

            searchOptions.OrderBy.Add("ExtractedDate desc");


            var filters = new List<string>();

            if (query.CouncilId.HasValue)
            {
                filters.Add($"CouncilId eq {query.CouncilId.Value}");
            }

            if (query.FiscalYear.HasValue)
            {
                filters.Add($"FiscalYear eq {query.FiscalYear.Value}");
            }

            if (query.StartDate.HasValue)
            {
                var startDateOffset = new DateTimeOffset(query.StartDate.Value, TimeSpan.Zero);
                filters.Add($"ExtractedDate ge {startDateOffset:O}");
            }

            if (query.EndDate.HasValue)
            {
                var endDateOffset = new DateTimeOffset(query.EndDate.Value.Date.AddDays(1).AddTicks(-1), TimeSpan.Zero);
                filters.Add($"ExtractedDate le {endDateOffset:O}");
            }

            if (filters.Any())
            {
                searchOptions.Filter = string.Join(" and ", filters);
            }

            // Search text (if empty, returns all matching filters)
            var searchText = string.IsNullOrWhiteSpace(query.SearchText) ? "*" : query.SearchText;

            var response = await _searchClient.SearchAsync<TransactionSearchDocument>(searchText, searchOptions);

            var results = new SearchResultsDto
            {
                Results = new List<TransactionSearchDocument>(),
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
            _logger.LogError(ex, "Failed to search transactions");
            throw;
        }
    }

    public async Task<bool> DeleteTransactionAsync(int transactionId)
    {
        try
        {
            await _searchClient.DeleteDocumentsAsync("Id", new[] { transactionId.ToString() });
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete transaction {TransactionId}", transactionId);
            return false;
        }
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
                new SimpleField("CouncilId", SearchFieldDataType.Int32) { IsFilterable = true, IsFacetable = true },
                new SearchableField("CouncilName") { IsFilterable = true, IsFacetable = true },
                new SimpleField("ExtractedDate", SearchFieldDataType.DateTimeOffset) { IsFilterable = true, IsSortable = true },
                new SearchableField("ExtractedVendor") { IsFilterable = true },
                new SimpleField("ExtractedAmount", SearchFieldDataType.Double) { IsFilterable = true, IsSortable = true },
                new SearchableField("ExtractedCategory") { IsFilterable = true, IsFacetable = true },
                new SearchableField("ExtractedPurpose") { IsFilterable = true },
                new SimpleField("FiscalYear", SearchFieldDataType.Int32) { IsFilterable = true, IsFacetable = true }
            }
        };

        await _indexClient.CreateIndexAsync(index);
        _logger.LogInformation("Created search index {IndexName}", _indexName);
    }
}
namespace CouncilSpending.Application.Interfaces;

public interface ISearchService
{
    Task<bool> IndexTransactionAsync(TransactionSearchDocument document);
    Task<bool> IndexTransactionsBatchAsync(IEnumerable<TransactionSearchDocument> documents);
    Task<SearchResultsDto> SearchTransactionsAsync(SearchQueryDto query);
    Task<bool> DeleteTransactionAsync(int transactionId);
}

public class TransactionSearchDocument
{
    public string Id { get; set; } = string.Empty;
    public int CouncilId { get; set; }
    public string CouncilName { get; set; } = string.Empty;
    public DateTimeOffset ExtractedDate { get; set; }
    public string ExtractedVendor { get; set; } = string.Empty;
    public double ExtractedAmount { get; set; }
    public string? ExtractedCategory { get; set; }
    public string? ExtractedPurpose { get; set; }
    public int FiscalYear { get; set; }
}

public class SearchQueryDto
{
    public string? SearchText { get; set; }
    public int? CouncilId { get; set; }
    public int? FiscalYear { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 50;
}

public class SearchResultsDto
{
    public List<TransactionSearchDocument> Results { get; set; } = new();
    public long TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}
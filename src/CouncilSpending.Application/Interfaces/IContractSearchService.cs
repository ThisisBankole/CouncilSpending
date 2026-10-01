namespace CouncilSpending.Application.Interfaces;

public interface IContractSearchService
{
    Task<ContractSearchResultsDto> SearchContractsAsync(ContractSearchQueryDto query);
    Task<bool> IndexContractAsync(ContractSearchDocument document);
    Task<bool> IndexContractsBatchAsync(IEnumerable<ContractSearchDocument> documents);

    Task EnsureIndexExistsAsync();
}

public class ContractSearchDocument
{
    public string Id { get; set; } = string.Empty;
    public int ContractId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int PublicBodyId { get; set; }
    public string OrganisationName { get; set; } = string.Empty;
    public string? PublishedBuyerName { get; set; }
    public string AwardedSupplier { get; set; } = string.Empty;
    public double AwardedValue { get; set; }
    public DateTimeOffset AwardedDate { get; set; }
    public DateTimeOffset? PublishedDate { get; set; }
    public string? CpvDescription { get; set; }
    public bool AwardedToSme { get; set; }
    public bool AwardedToVcse { get; set; }
    public int FiscalYear { get; set; }
}

public class ContractSearchQueryDto
{
    public string? SearchText { get; set; }
    public string? Organisation { get; set; }
    public int? OrganisationId { get; set; }
    public int? FiscalYear { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public decimal? MinValue { get; set; }
    public decimal? MaxValue { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 50;
}

public class ContractSearchResultsDto
{
    public List<ContractSearchDocument> Results { get; set; } = new();
    public long TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}

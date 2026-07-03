using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using CouncilSpending.Application.Interfaces;
using CouncilSpending.Infrastructure.Persistence;

namespace CouncilSpending.Infrastructure.Services;

/// <summary>
/// Serves transaction search directly from Postgres, replacing Azure AI Search.
/// The transactions table is the source of truth, so the Index/Delete members
/// are intentional no-ops: rows are searchable the moment they are inserted.
/// </summary>
public class PostgresSearchService : ISearchService
{
    private readonly SpendingDbContext _context;
    private readonly ILogger<PostgresSearchService> _logger;

    public PostgresSearchService(SpendingDbContext context, ILogger<PostgresSearchService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public Task<bool> IndexTransactionAsync(TransactionSearchDocument document) => Task.FromResult(true);

    public Task<bool> IndexTransactionsBatchAsync(IEnumerable<TransactionSearchDocument> documents) => Task.FromResult(true);

    public Task<bool> DeleteTransactionAsync(int transactionId) => Task.FromResult(true);

    public async Task<SearchResultsDto> SearchTransactionsAsync(SearchQueryDto query)
    {
        try
        {
            var q = _context.Transactions.AsNoTracking().AsQueryable();

            if (query.CouncilId.HasValue)
            {
                q = q.Where(t => t.CouncilId == query.CouncilId.Value);
            }

            if (query.FiscalYear.HasValue)
            {
                // UK fiscal year: April-March
                q = q.Where(t =>
                    (t.ExtractedDate.Month >= 4 ? t.ExtractedDate.Year : t.ExtractedDate.Year - 1)
                    == query.FiscalYear.Value);
            }

            if (query.StartDate.HasValue)
            {
                var start = DateTime.SpecifyKind(query.StartDate.Value, DateTimeKind.Utc);
                q = q.Where(t => t.ExtractedDate >= start);
            }

            if (query.EndDate.HasValue)
            {
                // inclusive end-of-day, matching the former Azure implementation
                var endExclusive = DateTime.SpecifyKind(query.EndDate.Value.Date.AddDays(1), DateTimeKind.Utc);
                q = q.Where(t => t.ExtractedDate < endExclusive);
            }

            if (!string.IsNullOrWhiteSpace(query.SearchText))
            {
                var pattern = $"%{EscapeLike(query.SearchText.Trim())}%";
                q = q.Where(t =>
                    EF.Functions.ILike(t.ExtractedVendor, pattern)
                    || (t.ExtractedCategory != null && EF.Functions.ILike(t.ExtractedCategory, pattern))
                    || (t.ExtractedPurpose != null && EF.Functions.ILike(t.ExtractedPurpose, pattern)));
            }

            var totalCount = await q.LongCountAsync();

            var rows = await q
                .OrderByDescending(t => t.ExtractedDate)
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .Include(t => t.Council)
                .ToListAsync();

            return new SearchResultsDto
            {
                Results = rows.Select(t => new TransactionSearchDocument
                {
                    Id = t.Id.ToString(),
                    CouncilId = t.CouncilId,
                    CouncilName = t.Council.DisplayName,
                    ExtractedDate = DateTime.SpecifyKind(t.ExtractedDate, DateTimeKind.Utc),
                    ExtractedVendor = t.ExtractedVendor,
                    ExtractedAmount = (double)t.ExtractedAmount.Amount,
                    ExtractedCategory = t.ExtractedCategory,
                    ExtractedPurpose = t.ExtractedPurpose,
                    FiscalYear = t.ExtractedDate.Month >= 4 ? t.ExtractedDate.Year : t.ExtractedDate.Year - 1
                }).ToList(),
                TotalCount = totalCount,
                Page = query.Page,
                PageSize = query.PageSize
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to search transactions");
            throw;
        }
    }

    private static string EscapeLike(string input) =>
        input.Replace(@"\", @"\\").Replace("%", @"\%").Replace("_", @"\_");
}

using Microsoft.EntityFrameworkCore;
using CouncilSpending.Domain.Entities;
using CouncilSpending.Domain.Repositories;
using CouncilSpending.Domain.ValueObjects;

namespace CouncilSpending.Infrastructure.Persistence.Repositories;

public class TransactionRepository : ITransactionRepository
{
    private readonly SpendingDbContext _context;

    public TransactionRepository(SpendingDbContext context)
    {
        _context = context;
    }

    public async Task<Transaction?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Transactions
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public async Task<Transaction?> GetByFingerprintAsync(
        TransactionFingerprint fingerprint,
        CancellationToken cancellationToken = default)
    {
        return await _context.Transactions
            .FirstOrDefaultAsync(t => t.Fingerprint == fingerprint, cancellationToken);
    }

    public async Task<List<Transaction>> GetByCouncilAsync(
        int councilId,
        DateTime? startDate = null,
        DateTime? endDate = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Transactions
            .Where(t => t.CouncilId == councilId);

        if (startDate.HasValue)
        {
            query = query.Where(t => t.ExtractedDate >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            query = query.Where(t => t.ExtractedDate <= endDate.Value);
        }

        return await query
            .OrderByDescending(t => t.ExtractedDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Transaction>> SearchByVendorAsync(
        string vendorName,
        int? councilId = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Transactions.AsQueryable();

        if (councilId.HasValue)
        {
            query = query.Where(t => t.CouncilId == councilId.Value);
        }

        query = query.Where(t => EF.Functions.ILike(t.ExtractedVendor, $"%{vendorName}%"));

        return await query
            .OrderByDescending(t => t.ExtractedDate)
            .Take(100)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Transaction transaction, CancellationToken cancellationToken = default)
    {
        await _context.Transactions.AddAsync(transaction, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task AddRangeAsync(List<Transaction> transactions, CancellationToken cancellationToken = default)
    {
        await _context.Transactions.AddRangeAsync(transactions, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> ExistsByFingerprintAsync(
        TransactionFingerprint fingerprint,
        CancellationToken cancellationToken = default)
    {
        return await _context.Transactions
            .AnyAsync(t => t.Fingerprint == fingerprint, cancellationToken);
    }

    public async Task<int> GetCountByCouncilAsync(int councilId, CancellationToken cancellationToken = default)
    {
        return await _context.Transactions
            .CountAsync(t => t.CouncilId == councilId, cancellationToken);
    }

    public async Task<decimal> GetTotalAmountByCouncilAsync(
        int councilId,
        DateTime? startDate = null,
        DateTime? endDate = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Transactions
            .Where(t => t.CouncilId == councilId);

        if (startDate.HasValue)
        {
            query = query.Where(t => t.ExtractedDate >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            query = query.Where(t => t.ExtractedDate <= endDate.Value);
        }


        return await query.SumAsync(t => t.ExtractedAmount.Amount, cancellationToken);
    }

    public async Task<(List<Transaction> transactions, int totalCount)> GetFilteredTransactionsAsync(
    List<int>? councilIds,
    DateTime? startDate,
    DateTime? endDate,
    decimal? minAmount,
    decimal? maxAmount,
    string? vendorSearch,
    string? category,
    int? fiscalYear,
    string sortBy,
    string sortOrder,
    int page,
    int pageSize)
    {
        _context.Database.SetCommandTimeout(180);

        var query = _context.Transactions
            .AsNoTracking()
            .Include(t => t.Council)
            .AsQueryable();

        if (councilIds != null && councilIds.Any())
        {
            query = query.Where(t => councilIds.Contains(t.CouncilId));
        }

        if (fiscalYear.HasValue)
        {
            var fyStart = new DateTime(fiscalYear.Value, 4, 1, 0, 0, 0, DateTimeKind.Utc);
            var fyEnd = new DateTime(fiscalYear.Value + 1, 3, 31, 23, 59, 59, DateTimeKind.Utc);
            query = query.Where(t => t.ExtractedDate >= fyStart && t.ExtractedDate <= fyEnd);
        }

        if (startDate.HasValue)
        {
            query = query.Where(t => t.ExtractedDate >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            query = query.Where(t => t.ExtractedDate <= endDate.Value);
        }

        if (minAmount.HasValue)
        {
            query = query.Where(t => t.ExtractedAmount != null && t.ExtractedAmount.Amount >= minAmount.Value);
        }

        if (maxAmount.HasValue)
        {
            query = query.Where(t => t.ExtractedAmount != null && t.ExtractedAmount.Amount <= maxAmount.Value);
        }

        if (!string.IsNullOrWhiteSpace(vendorSearch))
        {

            query = query.Where(t =>
                EF.Functions.ILike(t.ExtractedVendor ?? "", $"%{vendorSearch}%") ||
                EF.Functions.ILike(t.ExtractedCategory ?? "", $"%{vendorSearch}%") ||
                EF.Functions.ILike(t.ExtractedPurpose ?? "", $"%{vendorSearch}%")
            );

        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(t => t.ExtractedCategory == category);
        }


        query = sortBy.ToLower() switch
        {
            "amount" => sortOrder.ToLower() == "desc"
                ? query.OrderByDescending(t => t.ExtractedAmount!.Amount)
                : query.OrderBy(t => t.ExtractedAmount!.Amount),
            "vendor" => sortOrder.ToLower() == "desc"
                ? query.OrderByDescending(t => t.ExtractedVendor)
                : query.OrderBy(t => t.ExtractedVendor),
            _ => sortOrder.ToLower() == "desc"
                ? query.OrderByDescending(t => t.ExtractedDate)
                : query.OrderBy(t => t.ExtractedDate)
        };


        var totalCount = await query.CountAsync();


        var transactions = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (transactions, totalCount);
    }

    public async Task<(DateTime? MinDate, DateTime? MaxDate)> GetDateRangeByCouncilAsync(int councilId)
    {
        var dates = await _context.Transactions
            .Where(t => t.CouncilId == councilId)
            .Select(t => t.ExtractedDate)
            .ToListAsync();

        if (!dates.Any())
            return (null, null);

        return (dates.Min(), dates.Max());
    }


    public async Task<List<int>> GetAvailableFiscalYearsAsync(int? councilId = null)
    {
        var query = _context.Transactions.AsQueryable();

        if (councilId.HasValue)
        {
            query = query.Where(t => t.CouncilId == councilId.Value);
        }

        var dates = await query
            .Select(t => t.ExtractedDate)
            .Distinct()
            .ToListAsync();

        var fiscalYears = dates
            .Select(date => date.Month >= 4 ? date.Year : date.Year - 1)
            .Distinct()
            .OrderByDescending(fy => fy)
            .ToList();

        return fiscalYears;
    }
}
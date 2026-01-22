using CouncilSpending.Domain.Entities;
using CouncilSpending.Domain.ValueObjects;

namespace CouncilSpending.Domain.Repositories;

public interface ITransactionRepository
{
    Task<Transaction?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Transaction?> GetByFingerprintAsync(
        TransactionFingerprint fingerprint, 
        CancellationToken cancellationToken = default);

    Task<List<Transaction>> GetByCouncilAsync(
        int councilId, 
        DateTime? startDate = null,
        DateTime? endDate = null,
        CancellationToken cancellationToken = default);

    Task<List<Transaction>> SearchByVendorAsync(
        string vendorName, 
        int? councilId = null,
        CancellationToken cancellationToken = default);

    Task AddAsync(Transaction transaction, CancellationToken cancellationToken = default);

    Task AddRangeAsync(List<Transaction> transactions, CancellationToken cancellationToken = default);

    Task<bool> ExistsByFingerprintAsync(
        TransactionFingerprint fingerprint, 
        CancellationToken cancellationToken = default);

    Task<int> GetCountByCouncilAsync(int councilId, CancellationToken cancellationToken = default);

    Task<decimal> GetTotalAmountByCouncilAsync(
        int councilId, 
        DateTime? startDate = null,
        DateTime? endDate = null,
        CancellationToken cancellationToken = default);

    Task<(List<Transaction> transactions, int totalCount)> GetFilteredTransactionsAsync(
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
    int pageSize);

    Task<(DateTime? MinDate, DateTime? MaxDate)> GetDateRangeByCouncilAsync(int councilId);

    Task<List<int>> GetAvailableFiscalYearsAsync(int? councilId = null);
}
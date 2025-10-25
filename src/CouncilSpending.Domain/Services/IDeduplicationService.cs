

using CouncilSpending.Domain.ValueObjects;

namespace CouncilSpending.Domain.Services;

public interface IDeduplicationService
{
    Task<bool> IsTransactionDuplicateAsync(
        TransactionFingerprint fingerprint, 
        CancellationToken cancellationToken = default);
    
    Task<List<TransactionFingerprint>> FilterDuplicatesAsync(
        List<TransactionFingerprint> fingerprints, 
        CancellationToken cancellationToken = default);
    
    TransactionFingerprint CreateFingerprint(
        int councilId,
        DateTime date,
        string vendor,
        decimal amount,
        string? category = null);
}
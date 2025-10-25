using CouncilSpending.Domain.Repositories;
using CouncilSpending.Domain.ValueObjects;

namespace CouncilSpending.Domain.Services;

public class DeduplicationService : IDeduplicationService
{
    private readonly ITransactionRepository _transactionRepository;

    public DeduplicationService(ITransactionRepository transactionRepository)
    {
        _transactionRepository = transactionRepository;
    }

    public async Task<bool> IsTransactionDuplicateAsync(
        TransactionFingerprint fingerprint, 
        CancellationToken cancellationToken = default)
    {
        return await _transactionRepository.ExistsByFingerprintAsync(fingerprint, cancellationToken);
    }

    public async Task<List<TransactionFingerprint>> FilterDuplicatesAsync(
        List<TransactionFingerprint> fingerprints, 
        CancellationToken cancellationToken = default)
    {
        var newFingerprints = new List<TransactionFingerprint>();

        foreach (var fingerprint in fingerprints)
        {
            var exists = await _transactionRepository.ExistsByFingerprintAsync(
                fingerprint, 
                cancellationToken);

            if (!exists)
            {
                newFingerprints.Add(fingerprint);
            }
        }

        return newFingerprints;
    }

    public TransactionFingerprint CreateFingerprint(
        int councilId, 
        DateTime date, 
        string vendor, 
        decimal amount, 
        string? category = null)
    {
        return TransactionFingerprint.Create(councilId, date, vendor, amount, category);
    }
}
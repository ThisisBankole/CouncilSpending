
using System.Security.Cryptography;
using System.Text;
using CouncilSpending.Domain.Common;

namespace CouncilSpending.Domain.ValueObjects;

public sealed class TransactionFingerprint : ValueObject
{
    public string Value { get; }

    private TransactionFingerprint(string value)
    {
        Value = value;
    }

    public static TransactionFingerprint Create(
        int councilId,
        DateTime date,
        string vendor,
        decimal amount,
        string? category = null)
    {
        var input = $"{councilId}|{date:yyyy-MM-dd}|{vendor.Trim().ToLowerInvariant()}|{amount:F2}|{category?.Trim().ToLowerInvariant() ?? ""}";
        
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        var fingerprint = Convert.ToHexString(hash).ToLowerInvariant();

        return new TransactionFingerprint(fingerprint);
    }

    public static TransactionFingerprint FromString(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Fingerprint cannot be empty", nameof(value));

        if (value.Length != 64) // SHA256 produces 64 hex characters
            throw new ArgumentException("Invalid fingerprint format", nameof(value));

        return new TransactionFingerprint(value);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;
}
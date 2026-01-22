

using System.Text.Json;
using CouncilSpending.Domain.Common;
using CouncilSpending.Domain.ValueObjects;

namespace CouncilSpending.Domain.Entities;

public class Transaction : Entity
{
    public int CouncilId { get; private set; }
    public int ScrapedFileId { get; private set; }
    public TransactionFingerprint Fingerprint { get; private set; } = null!;
    public JsonDocument NativeData { get; private set; } = null!;
  
    public DateTime ExtractedDate { get; private set; }
    public string ExtractedVendor { get; private set; } = null!;
    public Money ExtractedAmount { get; private set; } = null!;
    public string? ExtractedCategory { get; private set; }
    public string? ExtractedPurpose { get; private set; }

    
    public Council Council { get; private set; } = null!;

    public int FiscalYear 
    { 
       get 
        {
            return ExtractedDate.Month >= 4 
                ? ExtractedDate.Year 
                : ExtractedDate.Year - 1;
        }
    }
    public ScrapedFile ScrapedFile { get; private set; } = null!;

    private Transaction() { } 

    private Transaction(
        int councilId,
        int scrapedFileId,
        TransactionFingerprint fingerprint,
        JsonDocument nativeData,
        DateTime extractedDate,
        string extractedVendor,
        Money extractedAmount,
        string? extractedCategory,
        string? extractedPurpose )
    {
        CouncilId = councilId;
        ScrapedFileId = scrapedFileId;
        Fingerprint = fingerprint;
        NativeData = nativeData;
        ExtractedDate = extractedDate;
        ExtractedVendor = extractedVendor;
        ExtractedAmount = extractedAmount;
        ExtractedCategory = extractedCategory;
        ExtractedPurpose = extractedPurpose;
    }

    public static Transaction Create(
        int councilId,
        int scrapedFileId,
        TransactionFingerprint fingerprint,
        JsonDocument nativeData,
        DateTime extractedDate,
        string extractedVendor,
        Money extractedAmount,
        string? extractedCategory = null,
        string? extractedPurpose = null
        )
    {
        if (councilId <= 0)
            throw new ArgumentException("Council ID must be positive", nameof(councilId));

        if (scrapedFileId <= 0)
            throw new ArgumentException("Scraped file ID must be positive", nameof(scrapedFileId));

        if (fingerprint == null)
            throw new ArgumentNullException(nameof(fingerprint));

        if (nativeData == null)
            throw new ArgumentNullException(nameof(nativeData));

        if (string.IsNullOrWhiteSpace(extractedVendor))
            throw new ArgumentException("Vendor cannot be empty", nameof(extractedVendor));

        if (extractedAmount == null)
            throw new ArgumentNullException(nameof(extractedAmount));

        return new Transaction(
            councilId,
            scrapedFileId,
            fingerprint,
            nativeData,
            extractedDate,
            extractedVendor,
            extractedAmount,
            extractedCategory,
            extractedPurpose);
    }

    public T? GetNativeValue<T>(string fieldName)
    {
        if (NativeData.RootElement.TryGetProperty(fieldName, out var property))
        {
            try
            {
                return JsonSerializer.Deserialize<T>(property.GetRawText());
            }
            catch
            {
                return default;
            }
        }

        return default;
    }
}
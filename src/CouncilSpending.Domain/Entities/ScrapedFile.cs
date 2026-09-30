

using CouncilSpending.Domain.Common;
using CouncilSpending.Domain.Enums;
using CouncilSpending.Domain.ValueObjects;

namespace CouncilSpending.Domain.Entities;

public class ScrapedFile : Entity
{
    public int CouncilId { get; private set; }
    public string BlobPath { get; private set; }
    public FileMetadata Metadata { get; private set; }
    public DateRange TemporalCoverage { get; private set; }
    public ProcessingStatus Status { get; private set; }
    public int RowsTotal { get; private set; }
    public int RowsNew { get; private set; }
    public int RowsDuplicate { get; private set; }
    public int RowsSkipped { get; private set; }
    public DateTime? ProcessedAt { get; private set; }
    public string? ErrorMessage { get; private set; }

   
    public Council Council { get; private set; } = null!;

    private ScrapedFile()
    {
        BlobPath = string.Empty;
        Metadata = default!;
        TemporalCoverage = default!;
    }

    private ScrapedFile(
        int councilId,
        string blobPath,
        FileMetadata metadata,
        DateRange temporalCoverage)
    {
        CouncilId = councilId;
        BlobPath = blobPath;
        Metadata = metadata;
        TemporalCoverage = temporalCoverage;
        Status = ProcessingStatus.Pending;
        RowsTotal = 0;
        RowsNew = 0;
        RowsDuplicate = 0;
        RowsSkipped = 0;
    }

    public static ScrapedFile Create(
        int councilId,
        string blobPath,
        FileMetadata metadata,
        DateRange temporalCoverage)
    {
        if (councilId <= 0)
            throw new ArgumentException("Council ID must be positive", nameof(councilId));

        if (string.IsNullOrWhiteSpace(blobPath))
            throw new ArgumentException("Blob path cannot be empty", nameof(blobPath));

        if (metadata == null)
            throw new ArgumentNullException(nameof(metadata));

        if (temporalCoverage == null)
            throw new ArgumentNullException(nameof(temporalCoverage));

        return new ScrapedFile(councilId, blobPath, metadata, temporalCoverage);
    }

    public void MarkAsProcessing()
    {
        if (Status != ProcessingStatus.Pending)
            throw new InvalidOperationException($"Cannot start processing file in {Status} status");

        Status = ProcessingStatus.Processing;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkAsCompleted(int rowsTotal, int rowsNew, int rowsDuplicate, int rowsSkipped)
    {
        if (Status != ProcessingStatus.Processing)
            throw new InvalidOperationException($"Cannot complete file in {Status} status");

        if (rowsTotal < 0)
            throw new ArgumentException("Rows total cannot be negative", nameof(rowsTotal));

        if (rowsNew < 0)
            throw new ArgumentException("Rows new cannot be negative", nameof(rowsNew));

        if (rowsDuplicate < 0)
            throw new ArgumentException("Rows duplicate cannot be negative", nameof(rowsDuplicate));

        if (rowsSkipped < 0)
            throw new ArgumentException("Rows skipped cannot be negative", nameof(rowsSkipped));

        Status = ProcessingStatus.Completed;
        RowsTotal = rowsTotal;
        RowsNew = rowsNew;
        RowsDuplicate = rowsDuplicate;
        RowsSkipped = rowsSkipped;
        ProcessedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkAsFailed(string errorMessage)
    {
        if (string.IsNullOrWhiteSpace(errorMessage))
            throw new ArgumentException("Error message cannot be empty", nameof(errorMessage));

        Status = ProcessingStatus.Failed;
        ErrorMessage = errorMessage;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Retry()
    {
        if (Status != ProcessingStatus.Failed)
            throw new InvalidOperationException("Only failed files can be retried");

        Status = ProcessingStatus.Pending;
        ErrorMessage = null;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateTemporalCoverage(DateTime start, DateTime end)
    {
        TemporalCoverage = DateRange.Create(start, end);
        UpdatedAt = DateTime.UtcNow;
    }
}

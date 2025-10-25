
using System.Security.Cryptography;
using CouncilSpending.Domain.Common;
using CouncilSpending.Domain.Enums;

namespace CouncilSpending.Domain.ValueObjects;

public sealed class FileMetadata : ValueObject
{
    public string FileName { get; }
    public string FileHash { get; }
    public long FileSizeBytes { get; }
    public FileFormat Format { get; }
    public DateTime ScrapedAt { get; }

    private FileMetadata(
        string fileName,
        string fileHash,
        long fileSizeBytes,
        FileFormat format,
        DateTime scrapedAt)
    {
        FileName = fileName;
        FileHash = fileHash;
        FileSizeBytes = fileSizeBytes;
        Format = format;
        ScrapedAt = scrapedAt;
    }

    public static FileMetadata Create(
        string fileName,
        byte[] fileContent,
        FileFormat format,
        DateTime? scrapedAt = null)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            throw new ArgumentException("File name cannot be empty", nameof(fileName));

        if (fileContent == null || fileContent.Length == 0)
            throw new ArgumentException("File content cannot be empty", nameof(fileContent));

        var hash = SHA256.HashData(fileContent);
        var hashString = Convert.ToHexString(hash).ToLowerInvariant();

        return new FileMetadata(
            fileName,
            hashString,
            fileContent.Length,
            format,
            scrapedAt ?? DateTime.UtcNow);
    }

    public static FileMetadata CreateFromHash(
        string fileName,
        string fileHash,
        long fileSizeBytes,
        FileFormat format,
        DateTime scrapedAt)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            throw new ArgumentException("File name cannot be empty", nameof(fileName));

        if (string.IsNullOrWhiteSpace(fileHash))
            throw new ArgumentException("File hash cannot be empty", nameof(fileHash));

        if (fileSizeBytes <= 0)
            throw new ArgumentException("File size must be positive", nameof(fileSizeBytes));

        return new FileMetadata(fileName, fileHash, fileSizeBytes, format, scrapedAt);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return FileHash; // Files are equal if hash is the same
    }

    public override string ToString() => $"{FileName} ({FileSizeBytes:N0} bytes)";
}
using System;

namespace CouncilSpending.Application.Commands.ScrapeCouncil;

public class ScrapeCouncilResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public int ScrapedFileId { get; set; }
    public string? BlobUrl { get; set; }
    public string? FileName { get; set; }
    public long FileSizeBytes { get; set; }
}

namespace CouncilSpending.Domain.Entities;

public class ScrapeJob
{
    public int Id { get; set; }
    public int CouncilId { get; set; }
    public string Month { get; set; } = string.Empty;
    public int Year { get; set; }
    public string Status { get; set; } = "pending";
    public string TriggeredBy { get; set; } = string.Empty;
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? ErrorMessage { get; set; }
    public int? FileId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int? BackgroundJobRunId { get; private set; }
    public string? DetectionComment { get; private set; }
    
    public BackgroundJobRun? BackgroundJobRun { get; private set; }
    
    public Council? Council { get; set; }
    public ScrapedFile? File { get; set; }


    
    public static ScrapeJob Create(int councilId, string month, int year, string triggeredBy)
    {
        return new ScrapeJob
        {
            CouncilId = councilId,
            Month = month,
            Year = year,
            TriggeredBy = triggeredBy,
            Status = "pending",
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Start()
    {
        Status = "running";
        StartedAt = DateTime.UtcNow;
    }

    public void Complete(int? fileId)
    {
        Status = "completed";
        FileId = fileId;
        CompletedAt = DateTime.UtcNow;
    }

    public void Fail(string errorMessage)
    {
        Status = "failed";
        ErrorMessage = errorMessage;
        CompletedAt = DateTime.UtcNow;
    }

    public void SetBackgroundJobRun(int backgroundJobRunId)
    {
        BackgroundJobRunId = backgroundJobRunId;
    }
    
    public void SetDetectionComment(string comment)
    {
        DetectionComment = comment;
    }
}
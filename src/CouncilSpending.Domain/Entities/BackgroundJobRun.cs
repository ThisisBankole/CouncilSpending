

namespace CouncilSpending.Domain.Entities;

public class BackgroundJobRun
{
    public int Id { get; private set; }
    public DateTime StartedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }
    public string Status { get; private set; } 
    public int TotalCouncils { get; private set; }
    public int SuccessfulCouncils { get; private set; }
    public int FailedCouncils { get; private set; }
    public string TriggeredBy { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    // Navigation property
    public ICollection<ScrapeJob> ScrapeJobs { get; private set; } = new List<ScrapeJob>();

    private BackgroundJobRun() 
    {
        Status = string.Empty;
        TriggeredBy = string.Empty;
    }

    public static BackgroundJobRun Create(string triggeredBy)
    {
        return new BackgroundJobRun
        {
            StartedAt = DateTime.UtcNow,
            Status = "running",
            TotalCouncils = 0,
            SuccessfulCouncils = 0,
            FailedCouncils = 0,
            TriggeredBy = triggeredBy,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Complete(int totalCouncils, int successfulCouncils, int failedCouncils)
    {
        Status = "completed";
        TotalCouncils = totalCouncils;
        SuccessfulCouncils = successfulCouncils;
        FailedCouncils = failedCouncils;
        CompletedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Fail()
    {
        Status = "failed";
        CompletedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }
}
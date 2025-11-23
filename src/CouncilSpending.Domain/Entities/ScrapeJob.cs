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
    
   
    public Council? Council { get; set; }
    public ScrapedFile? File { get; set; }
}
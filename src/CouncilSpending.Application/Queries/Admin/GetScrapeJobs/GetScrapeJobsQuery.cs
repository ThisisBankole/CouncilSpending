using MediatR;

namespace CouncilSpending.Application.Queries.Admin.GetScrapeJobs;

public class GetScrapeJobsQuery : IRequest<GetScrapeJobsResult>
{
    public string? Status { get; set; }
    public int? CouncilId { get; set; }
    public int Limit { get; set; } = 50;
}

public class GetScrapeJobsResult
{
    public List<ScrapeJobDto> Jobs { get; set; } = new();
}

public class ScrapeJobDto
{
    public int Id { get; set; }
    public int CouncilId { get; set; }
    public string CouncilName { get; set; } = string.Empty;
    public string Month { get; set; } = string.Empty;
    public int Year { get; set; }
    public string Status { get; set; } = string.Empty;
    public string TriggeredBy { get; set; } = string.Empty;
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? ErrorMessage { get; set; }
    public int? FileId { get; set; }
    public DateTime CreatedAt { get; set; }
}
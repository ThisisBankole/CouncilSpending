using MediatR;

namespace CouncilSpending.Application.Commands.Admin.TriggerCouncilScrape;

public class TriggerCouncilScrapeCommand : IRequest<TriggerCouncilScrapeResult>
{
    public int CouncilId { get; set; }

    public string Month { get; set; } = string.Empty;
    public int Year { get; set; }
    public string TriggeredBy { get; set; } = string.Empty;

    

  
}

public class TriggerCouncilScrapeResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public int? JobId { get; set; }
}
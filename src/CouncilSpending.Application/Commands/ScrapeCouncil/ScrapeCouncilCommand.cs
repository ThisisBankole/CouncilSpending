using MediatR;

namespace CouncilSpending.Application.Commands.ScrapeCouncil;

public class ScrapeCouncilCommand : IRequest<ScrapeCouncilResult>
{
    public string CouncilSlug { get; set; } = string.Empty;
    public string Month { get; set; } = string.Empty;
    public int Year { get; set; } = 2025;
}
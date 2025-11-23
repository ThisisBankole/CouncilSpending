using MediatR;
using CouncilSpending.Domain.Repositories;

namespace CouncilSpending.Application.Queries.Admin.GetScrapeJobs;

public class GetScrapeJobsQueryHandler 
    : IRequestHandler<GetScrapeJobsQuery, GetScrapeJobsResult>
{
    private readonly IScrapeJobRepository _scrapeJobRepository;

    public GetScrapeJobsQueryHandler(IScrapeJobRepository scrapeJobRepository)
    {
        _scrapeJobRepository = scrapeJobRepository;
    }

    public async Task<GetScrapeJobsResult> Handle(
        GetScrapeJobsQuery request,
        CancellationToken cancellationToken)
    {
        var jobs = request.Status != null
            ? await _scrapeJobRepository.GetByStatusAsync(request.Status, cancellationToken)
            : request.CouncilId.HasValue
                ? await _scrapeJobRepository.GetByCouncilAsync(request.CouncilId.Value, cancellationToken)
                : await _scrapeJobRepository.GetRecentJobsAsync(request.Limit, cancellationToken);

        var jobDtos = jobs.Select(j => new ScrapeJobDto
        {
            Id = j.Id,
            CouncilId = j.CouncilId,
            CouncilName = j.Council?.DisplayName ?? "Unknown",
            Month = j.Month,
            Year = j.Year,
            Status = j.Status,
            TriggeredBy = j.TriggeredBy,
            StartedAt = j.StartedAt,
            CompletedAt = j.CompletedAt,
            ErrorMessage = j.ErrorMessage,
            FileId = j.FileId,
            CreatedAt = j.CreatedAt
        }).ToList();

        return new GetScrapeJobsResult { Jobs = jobDtos };
    }
} 
using CouncilSpending.Domain.Entities;

namespace CouncilSpending.Domain.Repositories;

public interface IScrapeJobRepository
{
    Task<ScrapeJob?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<List<ScrapeJob>> GetRecentJobsAsync(int limit = 50, CancellationToken cancellationToken = default);
    Task<List<ScrapeJob>> GetByCouncilAsync(int councilId, CancellationToken cancellationToken = default);
    Task<List<ScrapeJob>> GetByStatusAsync(string status, CancellationToken cancellationToken = default);
    Task AddAsync(ScrapeJob job, CancellationToken cancellationToken = default);
    Task UpdateAsync(ScrapeJob job, CancellationToken cancellationToken = default);
}
using CouncilSpending.Domain.Entities; 

namespace CouncilSpending.Domain.Repositories;

public interface IBackgroundJobRunRepository
{
    Task<BackgroundJobRun?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<BackgroundJobRun?> GetByIdWithJobsAsync(int id, CancellationToken cancellationToken = default);
    Task<IEnumerable<BackgroundJobRun>> GetAllAsync(int page = 1, int pageSize = 20, CancellationToken cancellationToken = default);
    Task<int> AddAsync(BackgroundJobRun run, CancellationToken cancellationToken = default);
    Task UpdateAsync(BackgroundJobRun run, CancellationToken cancellationToken = default);
    Task<int> GetTotalCountAsync(CancellationToken cancellationToken = default);
}
using CouncilSpending.Domain.Entities;
using CouncilSpending.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CouncilSpending.Infrastructure.Persistence.Repositories;

public class BackgroundJobRunRepository : IBackgroundJobRunRepository
{
    private readonly SpendingDbContext _context;

    public BackgroundJobRunRepository(SpendingDbContext context)
    {
        _context = context;
    }

    public async Task<BackgroundJobRun?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.BackgroundJobRuns
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
    }

    public async Task<BackgroundJobRun?> GetByIdWithJobsAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.BackgroundJobRuns
            .Include(r => r.ScrapeJobs)
                .ThenInclude(j => j.Council)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<BackgroundJobRun>> GetAllAsync(
        int page = 1, 
        int pageSize = 20, 
        CancellationToken cancellationToken = default)
    {
        return await _context.BackgroundJobRuns
            .Include(r => r.ScrapeJobs)
                .ThenInclude(j => j.Council)
            .OrderByDescending(r => r.StartedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> AddAsync(BackgroundJobRun run, CancellationToken cancellationToken = default)
    {
        await _context.BackgroundJobRuns.AddAsync(run, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return run.Id;
    }

    public async Task UpdateAsync(BackgroundJobRun run, CancellationToken cancellationToken = default)
    {
        _context.BackgroundJobRuns.Update(run);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<int> GetTotalCountAsync(CancellationToken cancellationToken = default)
    {
        return await _context.BackgroundJobRuns.CountAsync(cancellationToken);
    }
}
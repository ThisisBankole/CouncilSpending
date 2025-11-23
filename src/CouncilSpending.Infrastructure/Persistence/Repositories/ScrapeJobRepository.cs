using CouncilSpending.Domain.Entities;
using CouncilSpending.Domain.Repositories;
using CouncilSpending.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CouncilSpending.Infrastructure.Repositories;

public class ScrapeJobRepository : IScrapeJobRepository
{
    private readonly SpendingDbContext _context;

    public ScrapeJobRepository(SpendingDbContext context)
    {
        _context = context;
    }

    public async Task<ScrapeJob?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.ScrapeJobs
            .Include(j => j.Council)
            .Include(j => j.File)
            .FirstOrDefaultAsync(j => j.Id == id, cancellationToken);
    }

    public async Task<List<ScrapeJob>> GetRecentJobsAsync(int limit = 50, CancellationToken cancellationToken = default)
    {
        return await _context.ScrapeJobs
            .Include(j => j.Council)
            .OrderByDescending(j => j.CreatedAt)
            .Take(limit)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<ScrapeJob>> GetByCouncilAsync(int councilId, CancellationToken cancellationToken = default)
    {
        return await _context.ScrapeJobs
            .Where(j => j.CouncilId == councilId)
            .OrderByDescending(j => j.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<ScrapeJob>> GetByStatusAsync(string status, CancellationToken cancellationToken = default)
    {
        return await _context.ScrapeJobs
            .Include(j => j.Council)
            .Where(j => j.Status == status)
            .OrderByDescending(j => j.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(ScrapeJob job, CancellationToken cancellationToken = default)
    {
        await _context.ScrapeJobs.AddAsync(job, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(ScrapeJob job, CancellationToken cancellationToken = default)
    {
        _context.ScrapeJobs.Update(job);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
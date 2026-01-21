

using Microsoft.EntityFrameworkCore;
using CouncilSpending.Domain.Entities;
using CouncilSpending.Domain.Repositories;
using CouncilSpending.Domain.Enums;

namespace CouncilSpending.Infrastructure.Persistence.Repositories;

public class ScrapedFileRepository : IScrapedFileRepository
{
    private readonly SpendingDbContext _context;

    public ScrapedFileRepository(SpendingDbContext context)
    {
        _context = context;
    }

    public async Task<ScrapedFile?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.ScrapedFiles
            .Include(f => f.Council)
            .FirstOrDefaultAsync(f => f.Id == id, cancellationToken);
    }

    public async Task<ScrapedFile?> GetByFileHashAsync(
        string fileHash, 
        CancellationToken cancellationToken = default)
    {
        return await _context.ScrapedFiles
                    .AsNoTracking() 
                    .Where(f => f.Metadata.FileHash == fileHash)
                    .Where(f => f.Status != ProcessingStatus.Failed) 
                    .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<List<ScrapedFile>> GetByCouncilAsync(
        int councilId, 
        CancellationToken cancellationToken = default)
    {
        return await _context.ScrapedFiles
            .Where(f => f.CouncilId == councilId)
            .OrderByDescending(f => f.Metadata.ScrapedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<ScrapedFile>> GetByStatusAsync(
        ProcessingStatus status, 
        CancellationToken cancellationToken = default)
    {
        return await _context.ScrapedFiles
            .Where(f => f.Status == status)
            .OrderBy(f => f.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<ScrapedFile>> GetPendingFilesAsync(CancellationToken cancellationToken = default)
    {
        return await GetByStatusAsync(ProcessingStatus.Pending, cancellationToken);
    }

    public async Task<List<ScrapedFile>> GetFailedFilesAsync(CancellationToken cancellationToken = default)
    {
        return await GetByStatusAsync(ProcessingStatus.Failed, cancellationToken);
    }

    public async Task AddAsync(ScrapedFile file, CancellationToken cancellationToken = default)
    {
        await _context.ScrapedFiles.AddAsync(file, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(ScrapedFile file, CancellationToken cancellationToken = default)
    {
        _context.ScrapedFiles.Update(file);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> ExistsByHashAsync(string fileHash, CancellationToken cancellationToken = default)
    {
        return await _context.ScrapedFiles
            .AnyAsync(f => f.Metadata.FileHash == fileHash, cancellationToken);
    }
    public async Task<DateTime?> GetLatestCoverageEndAsync(int councilId, CancellationToken cancellationToken = default)
    {
        var latestFile = await _context.ScrapedFiles
            .Where(f => f.CouncilId == councilId && f.Status == ProcessingStatus.Completed)
            .OrderByDescending(f => f.TemporalCoverage.End)
            .FirstOrDefaultAsync(cancellationToken);
        
        return latestFile?.TemporalCoverage.End;
    }
}
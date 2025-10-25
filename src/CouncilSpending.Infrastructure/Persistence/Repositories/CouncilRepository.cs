

using Microsoft.EntityFrameworkCore;
using CouncilSpending.Domain.Entities;
using CouncilSpending.Domain.Repositories;

namespace CouncilSpending.Infrastructure.Persistence.Repositories;

public class CouncilRepository : ICouncilRepository
{
    private readonly SpendingDbContext _context;

    public CouncilRepository(SpendingDbContext context)
    {
        _context = context;
    }

    public async Task<Council?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Councils
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<Council?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        return await _context.Councils
            .FirstOrDefaultAsync(c => c.Slug == slug.ToLowerInvariant(), cancellationToken);
    }

    public async Task<List<Council>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Councils
            .OrderBy(c => c.DisplayName)
            .ToListAsync(cancellationToken);
    }

    public async Task<Council?> GetWithSchemasAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Councils
            .Include(c => c.Schemas)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task AddAsync(Council council, CancellationToken cancellationToken = default)
    {
        await _context.Councils.AddAsync(council, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Council council, CancellationToken cancellationToken = default)
    {
        _context.Councils.Update(council);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> ExistsAsync(string slug, CancellationToken cancellationToken = default)
    {
        return await _context.Councils
            .AnyAsync(c => c.Slug == slug.ToLowerInvariant(), cancellationToken);
    }
}
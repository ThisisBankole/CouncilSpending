using CouncilSpending.Domain.Entities;

namespace CouncilSpending.Domain.Repositories;

public interface ICouncilRepository
{
    Task<Council?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Council?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default);
    Task<List<Council>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Council?> GetWithSchemasAsync(int id, CancellationToken cancellationToken = default);
    Task AddAsync(Council council, CancellationToken cancellationToken = default);
    Task UpdateAsync(Council council, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(string slug, CancellationToken cancellationToken = default);
}
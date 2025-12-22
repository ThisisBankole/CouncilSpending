using CouncilSpending.Domain.Entities;
using CouncilSpending.Domain.Enums;

namespace CouncilSpending.Domain.Repositories;

public interface IScrapedFileRepository
{
    Task<ScrapedFile?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<ScrapedFile?> GetByFileHashAsync(
        string fileHash, 
        CancellationToken cancellationToken = default);
    Task<List<ScrapedFile>> GetByCouncilAsync(
        int councilId, 
        CancellationToken cancellationToken = default);
    Task<List<ScrapedFile>> GetByStatusAsync(
        ProcessingStatus status, 
        CancellationToken cancellationToken = default);
    Task<List<ScrapedFile>> GetPendingFilesAsync(CancellationToken cancellationToken = default);
    Task<List<ScrapedFile>> GetFailedFilesAsync(CancellationToken cancellationToken = default);
    Task AddAsync(ScrapedFile file, CancellationToken cancellationToken = default);
    Task UpdateAsync(ScrapedFile file, CancellationToken cancellationToken = default);
    Task<bool> ExistsByHashAsync(string fileHash, CancellationToken cancellationToken = default);
    Task<DateTime?> GetLatestCoverageEndAsync(int councilId, CancellationToken cancellationToken = default);
}
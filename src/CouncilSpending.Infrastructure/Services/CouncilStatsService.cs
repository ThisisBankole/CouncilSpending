using CouncilSpending.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CouncilSpending.Infrastructure.Services;

public class CouncilStatsService
{
    private readonly SpendingDbContext _context;
    private readonly ILogger<CouncilStatsService> _logger;

    public CouncilStatsService(
        SpendingDbContext context,
        ILogger<CouncilStatsService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task UpdateTransactionCountsAsync()
    {
        _logger.LogInformation("Starting transaction count update for all councils");

        var councils = await _context.Councils.ToListAsync();

        foreach (var council in councils)
        {
            var count = await _context.Transactions
                .CountAsync(t => t.CouncilId == council.Id);

            council.TransactionCount = count;
            _logger.LogInformation("Council {CouncilName}: {Count} transactions", council.DisplayName, count);
        }

        await _context.SaveChangesAsync();
        _logger.LogInformation("Transaction count update complete");
    }
}
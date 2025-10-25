

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CouncilSpending.Infrastructure.Persistence;

public class SpendingDbContextFactory : IDesignTimeDbContextFactory<SpendingDbContext>
{
    public SpendingDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<SpendingDbContext>();
        
        // Use a default connection string for migrations
        // Change this to match your local PostgreSQL
        optionsBuilder.UseNpgsql(
            "Host=localhost;Port=5432;Database=council_spending;Username=postgres;Password=aikpokpo");

        return new SpendingDbContext(optionsBuilder.Options);
    }
}


using Microsoft.EntityFrameworkCore;
using CouncilSpending.Domain.Entities;

namespace CouncilSpending.Infrastructure.Persistence;

public class SpendingDbContext : DbContext
{
    public SpendingDbContext(DbContextOptions<SpendingDbContext> options) 
        : base(options)
    {
    }

    public DbSet<Council> Councils => Set<Council>();
    public DbSet<CouncilSchema> CouncilSchemas => Set<CouncilSchema>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<ScrapedFile> ScrapedFiles => Set<ScrapedFile>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SpendingDbContext).Assembly);
    }
}
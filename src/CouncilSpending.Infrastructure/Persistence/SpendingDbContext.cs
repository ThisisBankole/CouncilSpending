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
    public DbSet<ScrapeJob> ScrapeJobs => Set<ScrapeJob>();
    public DbSet<BackgroundJobRun> BackgroundJobRuns => Set<BackgroundJobRun>();

    public DbSet<PublicBody> PublicBodies { get; set; }
    public DbSet<AwardedContract> AwardedContracts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SpendingDbContext).Assembly);

        modelBuilder.Entity<ScrapeJob>(entity =>
        {
            entity.ToTable("scrape_jobs");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                .HasColumnName("id");

            entity.Property(e => e.CouncilId)
                .HasColumnName("council_id");

            entity.Property(e => e.Month)
                .HasMaxLength(20)
                .HasColumnName("month")
                .IsRequired();

            entity.Property(e => e.Year)
                .HasColumnName("year")
                .IsRequired();

            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasColumnName("status")
                .IsRequired();

            entity.Property(e => e.TriggeredBy)
                .HasMaxLength(100)
                .HasColumnName("triggered_by")
                .IsRequired();

            entity.Property(e => e.StartedAt)
                .HasColumnName("started_at");

            entity.Property(e => e.CompletedAt)
                .HasColumnName("completed_at");

            entity.Property(e => e.ErrorMessage)
                .HasColumnName("error_message");

            entity.Property(e => e.FileId)
                .HasColumnName("file_id");

            entity.Property(e => e.CreatedAt)
                .HasColumnName("created_at");

            entity.HasOne(e => e.Council)
                .WithMany()
                .HasForeignKey(e => e.CouncilId);

            entity.HasOne(e => e.File)
                .WithMany()
                .HasForeignKey(e => e.FileId);

            entity.Property(e => e.BackgroundJobRunId)
                .HasColumnName("background_job_run_id");

            entity.Property(e => e.DetectionComment)
                .HasMaxLength(500)
                .HasColumnName("detection_comment");
        });

        modelBuilder.Entity<PublicBody>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.ToTable(t => t.HasCheckConstraint("CK_PublicBodies_CanonicalNotSelf",
                "\"CanonicalPublicBodyId\" IS NULL OR \"CanonicalPublicBodyId\" <> \"Id\""));

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(e => e.NormalizedName)
                .HasMaxLength(500);

            entity.HasIndex(e => e.Name);
            entity.HasIndex(e => e.NormalizedName);

            entity.Property(e => e.PreferredName).HasMaxLength(500);
            entity.Property(e => e.NameVerificationSource).HasMaxLength(2000);
            entity.HasOne(e => e.CanonicalPublicBody)
                .WithMany()
                .HasForeignKey(e => e.CanonicalPublicBodyId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("NOW()");

            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("NOW()");
        });

        modelBuilder.Entity<AwardedContract>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.ExternalId)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(1000);

            entity.Property(e => e.AwardedSupplier)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(e => e.PublishedBuyerName).HasMaxLength(500);
            entity.Property(e => e.PublishedBuyerId).HasMaxLength(500);

            entity.Property(e => e.NoticeStatus)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.AwardedValue)
                .HasColumnType("decimal(18,2)");

            entity.Property(e => e.ValueLow)
                .HasColumnType("decimal(18,2)");

            entity.Property(e => e.ValueHigh)
                .HasColumnType("decimal(18,2)");

            
            entity.HasIndex(e => e.ExternalId)
                .IsUnique();

          
            entity.HasIndex(e => e.PublicBodyId);
            entity.HasIndex(e => e.AwardedSupplier);
            entity.HasIndex(e => e.AwardedDate);
            entity.HasIndex(e => e.NoticeStatus);

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("NOW()");

            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("NOW()");

      
            entity.HasOne(e => e.PublicBody)
                .WithMany(p => p.AwardedContracts)
                .HasForeignKey(e => e.PublicBodyId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<BackgroundJobRun>(entity =>
        {
            entity.ToTable("background_job_runs");

            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");

            entity.Property(e => e.StartedAt)
                .IsRequired()
                .HasColumnName("started_at");

            entity.Property(e => e.CompletedAt)
                .HasColumnName("completed_at");

            entity.Property(e => e.Status)
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnName("status");

            entity.Property(e => e.TotalCouncils)
                .HasColumnName("total_councils");

            entity.Property(e => e.SuccessfulCouncils)
                .HasColumnName("successful_councils");

            entity.Property(e => e.FailedCouncils)
                .HasColumnName("failed_councils");

            entity.Property(e => e.TriggeredBy)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnName("triggered_by");

            entity.Property(e => e.CreatedAt)
                .IsRequired()
                .HasColumnName("created_at");

            entity.Property(e => e.UpdatedAt)
                .HasColumnName("updated_at");

            entity.HasMany(e => e.ScrapeJobs)
                .WithOne(j => j.BackgroundJobRun)
                .HasForeignKey(j => j.BackgroundJobRunId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
}

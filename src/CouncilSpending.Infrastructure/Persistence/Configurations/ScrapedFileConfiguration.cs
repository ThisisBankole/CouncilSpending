

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CouncilSpending.Domain.Entities;
using CouncilSpending.Domain.ValueObjects;
using CouncilSpending.Domain.Enums;

namespace CouncilSpending.Infrastructure.Persistence.Configurations;

public class ScrapedFileConfiguration : IEntityTypeConfiguration<ScrapedFile>
{
    public void Configure(EntityTypeBuilder<ScrapedFile> builder)
    {
        builder.ToTable("scraped_files");

        builder.HasKey(f => f.Id);

        builder.Property(f => f.Id)
            .HasColumnName("id");

        builder.Property(f => f.CouncilId)
            .HasColumnName("council_id")
            .IsRequired();

        builder.Property(f => f.BlobPath)
            .HasColumnName("blob_path")
            .HasMaxLength(500)
            .IsRequired();

        // FileMetadata value object
        builder.OwnsOne(f => f.Metadata, metadata =>
        {
            metadata.Property(m => m.FileName)
                .HasColumnName("file_name")
                .HasMaxLength(255)
                .IsRequired();

            metadata.Property(m => m.FileHash)
                .HasColumnName("file_hash")
                .HasMaxLength(64)
                .IsRequired();

            metadata.Property(m => m.FileSizeBytes)
                .HasColumnName("file_size_bytes")
                .IsRequired();

            metadata.Property(m => m.Format)
                .HasColumnName("file_format")
                .HasConversion<int>()
                .IsRequired();

            metadata.Property(m => m.ScrapedAt)
                .HasColumnName("scraped_at")
                .IsRequired();
            
          
            metadata.HasIndex(m => m.FileHash)
                .HasDatabaseName("ix_scraped_files_file_hash");
        });

        // DateRange value object
        builder.OwnsOne(f => f.TemporalCoverage, range =>
        {
            range.Property(r => r.Start)
                .HasColumnName("coverage_start")
                .IsRequired();

            range.Property(r => r.End)
                .HasColumnName("coverage_end")
                .IsRequired();
        });

        builder.Property(f => f.Status)
            .HasColumnName("status")
            .HasConversion<int>()
            .IsRequired();

        builder.Property(f => f.RowsTotal)
            .HasColumnName("rows_total")
            .IsRequired();

        builder.Property(f => f.RowsNew)
            .HasColumnName("rows_new")
            .IsRequired();

        builder.Property(f => f.RowsDuplicate)
            .HasColumnName("rows_duplicate")
            .IsRequired();

        builder.Property(f => f.RowsSkipped)
            .HasColumnName("rows_skipped")
            .IsRequired();

        builder.Property(f => f.ProcessedAt)
            .HasColumnName("processed_at");

        builder.Property(f => f.ErrorMessage)
            .HasColumnName("error_message")
            .HasMaxLength(1000);

        builder.Property(f => f.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(f => f.UpdatedAt)
            .HasColumnName("updated_at");

        // Indexes on main entity
        builder.HasIndex(f => f.Status);
        builder.HasIndex(f => new { f.CouncilId, f.Status })
            .HasDatabaseName("ix_scraped_files_council_status");
    }
}

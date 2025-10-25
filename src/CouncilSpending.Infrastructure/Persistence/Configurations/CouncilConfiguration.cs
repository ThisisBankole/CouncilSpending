

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CouncilSpending.Domain.Entities;
using CouncilSpending.Domain.Enums;

namespace CouncilSpending.Infrastructure.Persistence.Configurations;

public class CouncilConfiguration : IEntityTypeConfiguration<Council>
{
    public void Configure(EntityTypeBuilder<Council> builder)
    {
        builder.ToTable("councils");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id)
            .HasColumnName("id");

        builder.Property(c => c.Slug)
            .HasColumnName("slug")
            .HasMaxLength(50)
            .IsRequired();

        builder.HasIndex(c => c.Slug)
            .IsUnique();

        builder.Property(c => c.DisplayName)
            .HasColumnName("display_name")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(c => c.WebsiteUrl)
            .HasColumnName("website_url")
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(c => c.TemporalPattern)
            .HasColumnName("temporal_pattern")
            .HasConversion<int>()
            .IsRequired();

        builder.Property(c => c.FileFormat)
            .HasColumnName("file_format")
            .HasConversion<int>()
            .IsRequired();

        builder.Property(c => c.AccessPattern)
            .HasColumnName("access_pattern")
            .HasConversion<int>()
            .IsRequired();

        builder.Property(c => c.LastScraped)
            .HasColumnName("last_scraped");

        builder.Property(c => c.Population)
            .HasColumnName("population");

        builder.Property(c => c.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(c => c.UpdatedAt)
            .HasColumnName("updated_at");

       
        builder.HasMany(c => c.Schemas)
            .WithOne(s => s.Council)
            .HasForeignKey(s => s.CouncilId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(c => c.Transactions)
            .WithOne(t => t.Council)
            .HasForeignKey(t => t.CouncilId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(c => c.ScrapedFiles)
            .WithOne(f => f.Council)
            .HasForeignKey(f => f.CouncilId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
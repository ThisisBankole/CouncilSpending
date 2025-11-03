

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CouncilSpending.Domain.Entities;
using CouncilSpending.Domain.ValueObjects;

namespace CouncilSpending.Infrastructure.Persistence.Configurations;

public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.ToTable("transactions");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Id)
            .HasColumnName("id");

        builder.Property(t => t.CouncilId)
            .HasColumnName("council_id")
            .IsRequired();

        builder.Property(t => t.ScrapedFileId)
            .HasColumnName("scraped_file_id")
            .IsRequired();

        // TransactionFingerprint value object
        builder.Property(t => t.Fingerprint)
            .HasColumnName("fingerprint")
            .HasMaxLength(64)
            .IsRequired()
            .HasConversion(
                v => v.Value,
                v => TransactionFingerprint.FromString(v));

        builder.HasIndex(t => t.Fingerprint)
            .IsUnique();

    
        builder.Property(t => t.NativeData)
            .HasColumnName("native_data")
            .HasColumnType("jsonb")
            .IsRequired();

     
        builder.HasIndex(t => t.NativeData)
            .HasMethod("gin");

       
        builder.Property(t => t.ExtractedDate)
            .HasColumnName("extracted_date")
            .IsRequired();

        builder.Property(t => t.ExtractedVendor)
            .HasColumnName("extracted_vendor")
            .HasMaxLength(500)
            .IsRequired();

     
        builder.OwnsOne(t => t.ExtractedAmount, money =>
        {
            money.Property(m => m.Amount)
                .HasColumnName("extracted_amount")
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            money.Property(m => m.Currency)
                .HasColumnName("extracted_currency")
                .HasMaxLength(3)
                .IsRequired();
        });

        builder.Property(t => t.ExtractedCategory)
            .HasColumnName("extracted_category")
            .HasMaxLength(200);

        builder.Property(t => t.ExtractedPurpose)
            .HasColumnName("extracted_purpose")
            .HasMaxLength(300);

        builder.Property(t => t.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(t => t.UpdatedAt)
            .HasColumnName("updated_at");

        // Indexes for fast queries
        builder.HasIndex(t => new { t.CouncilId, t.ExtractedDate });
        builder.HasIndex(t => t.ExtractedVendor);
        builder.HasIndex(t => t.ExtractedDate);
    }
}
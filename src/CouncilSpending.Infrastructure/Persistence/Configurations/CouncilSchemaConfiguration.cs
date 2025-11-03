

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CouncilSpending.Domain.Entities;

namespace CouncilSpending.Infrastructure.Persistence.Configurations;

public class CouncilSchemaConfiguration : IEntityTypeConfiguration<CouncilSchema>
{
    public void Configure(EntityTypeBuilder<CouncilSchema> builder)
    {
        builder.ToTable("council_schemas");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Id)
            .HasColumnName("id");

        builder.Property(s => s.CouncilId)
            .HasColumnName("council_id")
            .IsRequired();

        builder.Property(s => s.ColumnName)
            .HasColumnName("column_name")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(s => s.DisplayName)
            .HasColumnName("display_name")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(s => s.ColumnType)
            .HasColumnName("column_type")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(s => s.IsVendorField)
            .HasColumnName("is_vendor_field")
            .IsRequired();

        builder.Property(s => s.IsAmountField)
            .HasColumnName("is_amount_field")
            .IsRequired();

        builder.Property(s => s.IsDateField)
            .HasColumnName("is_date_field")
            .IsRequired();

        builder.Property(s => s.IsCategoryField)
            .HasColumnName("is_category_field")
            .IsRequired();

        builder.Property(s => s.IsPurposeField)
            .HasColumnName("is_purpose_field")
            .IsRequired();

        builder.Property(s => s.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(s => s.UpdatedAt)
            .HasColumnName("updated_at");

     
        builder.HasIndex(s => new { s.CouncilId, s.ColumnName })
            .IsUnique();
    }
}
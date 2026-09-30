using CouncilSpending.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CouncilSpending.Infrastructure.Migrations;

[DbContext(typeof(SpendingDbContext))]
[Migration("20260930080000_AddRowsSkippedAndFixBexleySchema")]
public class AddRowsSkippedAndFixBexleySchema : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "rows_skipped",
            table: "scraped_files",
            type: "integer",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.Sql("""
            UPDATE scraped_files
            SET rows_skipped = rows_duplicate,
                rows_duplicate = 0;

            UPDATE council_schemas AS schema
            SET column_name = 'DESCRIPTION',
                display_name = 'Description',
                updated_at = NOW()
            FROM councils AS council
            WHERE schema.council_id = council.id
              AND council.slug = 'bexley'
              AND schema.column_name = 'Expense Type';
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            UPDATE scraped_files
            SET rows_duplicate = rows_skipped;

            UPDATE council_schemas AS schema
            SET column_name = 'Expense Type',
                display_name = 'Expense Type',
                updated_at = NOW()
            FROM councils AS council
            WHERE schema.council_id = council.id
              AND council.slug = 'bexley'
              AND schema.column_name = 'DESCRIPTION';
            """);

        migrationBuilder.DropColumn(
            name: "rows_skipped",
            table: "scraped_files");
    }
}

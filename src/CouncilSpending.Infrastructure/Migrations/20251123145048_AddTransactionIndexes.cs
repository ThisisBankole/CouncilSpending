using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CouncilSpending.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddTransactionIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE INDEX IF NOT EXISTS idx_transactions_extracted_date 
                ON transactions (extracted_date);
            ");

            migrationBuilder.Sql(@"
                CREATE INDEX IF NOT EXISTS idx_transactions_extracted_amount 
                ON transactions (extracted_amount);
            ");

            migrationBuilder.Sql(@"
                CREATE INDEX IF NOT EXISTS idx_transactions_council_id 
                ON transactions (council_id);
            ");

            migrationBuilder.Sql(@"
                CREATE INDEX IF NOT EXISTS idx_transactions_extracted_category 
                ON transactions (extracted_category);
            ");

            migrationBuilder.Sql(@"
                CREATE INDEX IF NOT EXISTS idx_transactions_council_date 
                ON transactions (council_id, extracted_date);
            ");

            migrationBuilder.Sql(@"
                CREATE INDEX IF NOT EXISTS idx_transactions_vendor_fts 
                ON transactions 
                USING gin(to_tsvector('english', extracted_vendor));
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP INDEX IF EXISTS idx_transactions_extracted_date;");
            migrationBuilder.Sql("DROP INDEX IF EXISTS idx_transactions_extracted_amount;");
            migrationBuilder.Sql("DROP INDEX IF EXISTS idx_transactions_council_id;");
            migrationBuilder.Sql("DROP INDEX IF EXISTS idx_transactions_extracted_category;");
            migrationBuilder.Sql("DROP INDEX IF EXISTS idx_transactions_council_date;");
            migrationBuilder.Sql("DROP INDEX IF EXISTS idx_transactions_vendor_fts;");
        }
    }
}
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CouncilSpending.Infrastructure.Migrations
{
    /// <summary>
    /// Trigram GIN indexes so the Postgres-backed search services (ILIKE
    /// substring matching) stay fast as transactions/contracts grow.
    /// </summary>
    public partial class AddSearchTrigramIndexes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("CREATE EXTENSION IF NOT EXISTS pg_trgm;");

            migrationBuilder.Sql(
                "CREATE INDEX IF NOT EXISTS ix_transactions_vendor_trgm ON transactions USING gin (extracted_vendor gin_trgm_ops);");
            migrationBuilder.Sql(
                "CREATE INDEX IF NOT EXISTS ix_transactions_category_trgm ON transactions USING gin (extracted_category gin_trgm_ops);");
            migrationBuilder.Sql(
                "CREATE INDEX IF NOT EXISTS ix_transactions_purpose_trgm ON transactions USING gin (extracted_purpose gin_trgm_ops);");

            migrationBuilder.Sql(
                "CREATE INDEX IF NOT EXISTS ix_awarded_contracts_title_trgm ON \"AwardedContracts\" USING gin (\"Title\" gin_trgm_ops);");
            migrationBuilder.Sql(
                "CREATE INDEX IF NOT EXISTS ix_awarded_contracts_description_trgm ON \"AwardedContracts\" USING gin (\"Description\" gin_trgm_ops);");
            migrationBuilder.Sql(
                "CREATE INDEX IF NOT EXISTS ix_awarded_contracts_supplier_trgm ON \"AwardedContracts\" USING gin (\"AwardedSupplier\" gin_trgm_ops);");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP INDEX IF EXISTS ix_transactions_vendor_trgm;");
            migrationBuilder.Sql("DROP INDEX IF EXISTS ix_transactions_category_trgm;");
            migrationBuilder.Sql("DROP INDEX IF EXISTS ix_transactions_purpose_trgm;");
            migrationBuilder.Sql("DROP INDEX IF EXISTS ix_awarded_contracts_title_trgm;");
            migrationBuilder.Sql("DROP INDEX IF EXISTS ix_awarded_contracts_description_trgm;");
            migrationBuilder.Sql("DROP INDEX IF EXISTS ix_awarded_contracts_supplier_trgm;");
        }
    }
}

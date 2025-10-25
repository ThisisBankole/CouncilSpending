using System;
using System.Text.Json;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace CouncilSpending.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "councils",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    slug = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    display_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    website_url = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    temporal_pattern = table.Column<int>(type: "integer", nullable: false),
                    file_format = table.Column<int>(type: "integer", nullable: false),
                    access_pattern = table.Column<int>(type: "integer", nullable: false),
                    last_scraped = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    population = table.Column<int>(type: "integer", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_councils", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "council_schemas",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    council_id = table.Column<int>(type: "integer", nullable: false),
                    column_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    display_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    column_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    is_vendor_field = table.Column<bool>(type: "boolean", nullable: false),
                    is_amount_field = table.Column<bool>(type: "boolean", nullable: false),
                    is_date_field = table.Column<bool>(type: "boolean", nullable: false),
                    is_category_field = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_council_schemas", x => x.id);
                    table.ForeignKey(
                        name: "FK_council_schemas_councils_council_id",
                        column: x => x.council_id,
                        principalTable: "councils",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "scraped_files",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    council_id = table.Column<int>(type: "integer", nullable: false),
                    blob_path = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    file_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    file_hash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    file_size_bytes = table.Column<long>(type: "bigint", nullable: false),
                    file_format = table.Column<int>(type: "integer", nullable: false),
                    scraped_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    coverage_start = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    coverage_end = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    rows_total = table.Column<int>(type: "integer", nullable: false),
                    rows_new = table.Column<int>(type: "integer", nullable: false),
                    rows_duplicate = table.Column<int>(type: "integer", nullable: false),
                    processed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    error_message = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_scraped_files", x => x.id);
                    table.ForeignKey(
                        name: "FK_scraped_files_councils_council_id",
                        column: x => x.council_id,
                        principalTable: "councils",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "transactions",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    council_id = table.Column<int>(type: "integer", nullable: false),
                    scraped_file_id = table.Column<int>(type: "integer", nullable: false),
                    fingerprint = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    native_data = table.Column<JsonDocument>(type: "jsonb", nullable: false),
                    extracted_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    extracted_vendor = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    extracted_amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    extracted_currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    extracted_category = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_transactions", x => x.id);
                    table.ForeignKey(
                        name: "FK_transactions_councils_council_id",
                        column: x => x.council_id,
                        principalTable: "councils",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_transactions_scraped_files_scraped_file_id",
                        column: x => x.scraped_file_id,
                        principalTable: "scraped_files",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_council_schemas_council_id_column_name",
                table: "council_schemas",
                columns: new[] { "council_id", "column_name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_councils_slug",
                table: "councils",
                column: "slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_scraped_files_council_status",
                table: "scraped_files",
                columns: new[] { "council_id", "status" });

            migrationBuilder.CreateIndex(
                name: "ix_scraped_files_file_hash",
                table: "scraped_files",
                column: "file_hash");

            migrationBuilder.CreateIndex(
                name: "IX_scraped_files_status",
                table: "scraped_files",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "IX_transactions_council_id_extracted_date",
                table: "transactions",
                columns: new[] { "council_id", "extracted_date" });

            migrationBuilder.CreateIndex(
                name: "IX_transactions_extracted_date",
                table: "transactions",
                column: "extracted_date");

            migrationBuilder.CreateIndex(
                name: "IX_transactions_extracted_vendor",
                table: "transactions",
                column: "extracted_vendor");

            migrationBuilder.CreateIndex(
                name: "IX_transactions_fingerprint",
                table: "transactions",
                column: "fingerprint",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_transactions_native_data",
                table: "transactions",
                column: "native_data")
                .Annotation("Npgsql:IndexMethod", "gin");

            migrationBuilder.CreateIndex(
                name: "IX_transactions_scraped_file_id",
                table: "transactions",
                column: "scraped_file_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "council_schemas");

            migrationBuilder.DropTable(
                name: "transactions");

            migrationBuilder.DropTable(
                name: "scraped_files");

            migrationBuilder.DropTable(
                name: "councils");
        }
    }
}

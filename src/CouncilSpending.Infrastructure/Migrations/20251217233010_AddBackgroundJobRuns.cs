using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace CouncilSpending.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddBackgroundJobRuns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "background_job_run_id",
                table: "scrape_jobs",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "detection_comment",
                table: "scrape_jobs",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "background_job_runs",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    started_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    completed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    total_councils = table.Column<int>(type: "integer", nullable: false),
                    successful_councils = table.Column<int>(type: "integer", nullable: false),
                    failed_councils = table.Column<int>(type: "integer", nullable: false),
                    triggered_by = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_background_job_runs", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_scrape_jobs_background_job_run_id",
                table: "scrape_jobs",
                column: "background_job_run_id");

            migrationBuilder.AddForeignKey(
                name: "FK_scrape_jobs_background_job_runs_background_job_run_id",
                table: "scrape_jobs",
                column: "background_job_run_id",
                principalTable: "background_job_runs",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_scrape_jobs_background_job_runs_background_job_run_id",
                table: "scrape_jobs");

            migrationBuilder.DropTable(
                name: "background_job_runs");

            migrationBuilder.DropIndex(
                name: "IX_scrape_jobs_background_job_run_id",
                table: "scrape_jobs");

            migrationBuilder.DropColumn(
                name: "background_job_run_id",
                table: "scrape_jobs");

            migrationBuilder.DropColumn(
                name: "detection_comment",
                table: "scrape_jobs");
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace CouncilSpending.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPublicSpendingTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PublicBodies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    NormalizedName = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    OrganizationType = table.Column<string>(type: "text", nullable: true),
                    Region = table.Column<string>(type: "text", nullable: true),
                    Sector = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PublicBodies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AwardedContracts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ExternalId = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    ParentId = table.Column<string>(type: "text", nullable: true),
                    NoticeIdentifier = table.Column<string>(type: "text", nullable: true),
                    PublicBodyId = table.Column<int>(type: "integer", nullable: false),
                    Title = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    CpvDescription = table.Column<string>(type: "text", nullable: true),
                    CpvDescriptionExpanded = table.Column<string>(type: "text", nullable: true),
                    CpvCodes = table.Column<string>(type: "text", nullable: true),
                    CpvCodesExtended = table.Column<string>(type: "text", nullable: true),
                    PublishedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeadlineDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    AwardedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ApproachMarketDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ContractStart = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ContractEnd = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LastNotifiableUpdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    AwardedSupplier = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    AwardedValue = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    ValueLow = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    ValueHigh = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    Postcode = table.Column<string>(type: "text", nullable: true),
                    Coordinates = table.Column<string>(type: "text", nullable: true),
                    Region = table.Column<string>(type: "text", nullable: true),
                    RegionText = table.Column<string>(type: "text", nullable: true),
                    IsSubNotice = table.Column<bool>(type: "boolean", nullable: false),
                    NoticeType = table.Column<string>(type: "text", nullable: true),
                    NoticeStatus = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Sector = table.Column<string>(type: "text", nullable: true),
                    IsSuitableForSme = table.Column<bool>(type: "boolean", nullable: false),
                    IsSuitableForVco = table.Column<bool>(type: "boolean", nullable: false),
                    AwardedToSme = table.Column<bool>(type: "boolean", nullable: false),
                    AwardedToVcse = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AwardedContracts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AwardedContracts_PublicBodies_PublicBodyId",
                        column: x => x.PublicBodyId,
                        principalTable: "PublicBodies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AwardedContracts_AwardedDate",
                table: "AwardedContracts",
                column: "AwardedDate");

            migrationBuilder.CreateIndex(
                name: "IX_AwardedContracts_AwardedSupplier",
                table: "AwardedContracts",
                column: "AwardedSupplier");

            migrationBuilder.CreateIndex(
                name: "IX_AwardedContracts_ExternalId",
                table: "AwardedContracts",
                column: "ExternalId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AwardedContracts_NoticeStatus",
                table: "AwardedContracts",
                column: "NoticeStatus");

            migrationBuilder.CreateIndex(
                name: "IX_AwardedContracts_PublicBodyId",
                table: "AwardedContracts",
                column: "PublicBodyId");

            migrationBuilder.CreateIndex(
                name: "IX_PublicBodies_Name",
                table: "PublicBodies",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_PublicBodies_NormalizedName",
                table: "PublicBodies",
                column: "NormalizedName");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AwardedContracts");

            migrationBuilder.DropTable(
                name: "PublicBodies");
        }
    }
}

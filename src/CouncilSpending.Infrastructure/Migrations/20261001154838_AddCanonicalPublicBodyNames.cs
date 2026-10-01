using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CouncilSpending.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCanonicalPublicBodyNames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CanonicalPublicBodyId",
                table: "PublicBodies",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameVerificationSource",
                table: "PublicBodies",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NameVerifiedAt",
                table: "PublicBodies",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PreferredName",
                table: "PublicBodies",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PublishedBuyerId",
                table: "AwardedContracts",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PublishedBuyerName",
                table: "AwardedContracts",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PublicBodies_CanonicalPublicBodyId",
                table: "PublicBodies",
                column: "CanonicalPublicBodyId");

            migrationBuilder.AddCheckConstraint(
                name: "CK_PublicBodies_CanonicalNotSelf",
                table: "PublicBodies",
                sql: "\"CanonicalPublicBodyId\" IS NULL OR \"CanonicalPublicBodyId\" <> \"Id\"");

            migrationBuilder.AddForeignKey(
                name: "FK_PublicBodies_PublicBodies_CanonicalPublicBodyId",
                table: "PublicBodies",
                column: "CanonicalPublicBodyId",
                principalTable: "PublicBodies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PublicBodies_PublicBodies_CanonicalPublicBodyId",
                table: "PublicBodies");

            migrationBuilder.DropIndex(
                name: "IX_PublicBodies_CanonicalPublicBodyId",
                table: "PublicBodies");

            migrationBuilder.DropCheckConstraint(
                name: "CK_PublicBodies_CanonicalNotSelf",
                table: "PublicBodies");

            migrationBuilder.DropColumn(
                name: "CanonicalPublicBodyId",
                table: "PublicBodies");

            migrationBuilder.DropColumn(
                name: "NameVerificationSource",
                table: "PublicBodies");

            migrationBuilder.DropColumn(
                name: "NameVerifiedAt",
                table: "PublicBodies");

            migrationBuilder.DropColumn(
                name: "PreferredName",
                table: "PublicBodies");

            migrationBuilder.DropColumn(
                name: "PublishedBuyerId",
                table: "AwardedContracts");

            migrationBuilder.DropColumn(
                name: "PublishedBuyerName",
                table: "AwardedContracts");
        }
    }
}

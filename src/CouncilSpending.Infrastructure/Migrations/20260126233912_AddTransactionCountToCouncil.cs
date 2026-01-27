using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CouncilSpending.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddTransactionCountToCouncil : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TransactionCount",
                table: "councils",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TransactionCount",
                table: "councils");
        }
    }
}

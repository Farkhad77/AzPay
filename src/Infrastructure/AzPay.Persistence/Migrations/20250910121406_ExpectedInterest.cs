using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AzPay.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ExpectedInterest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "ExpectedInterest",
                table: "DepositAccounts",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExpectedInterest",
                table: "DepositAccounts");
        }
    }
}

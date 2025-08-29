using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AzPay.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateCredit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Credit_AspNetUsers_UserId",
                table: "Credit");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Credit",
                table: "Credit");

            migrationBuilder.RenameTable(
                name: "Credit",
                newName: "Credits");

            migrationBuilder.RenameIndex(
                name: "IX_Credit_UserId",
                table: "Credits",
                newName: "IX_Credits_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Credit_IssuedAtUtc",
                table: "Credits",
                newName: "IX_Credits_IssuedAtUtc");

            migrationBuilder.AddColumn<DateTime>(
                name: "LastInterestAppliedDate",
                table: "Credits",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Credits",
                table: "Credits",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Credits_AspNetUsers_UserId",
                table: "Credits",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Credits_AspNetUsers_UserId",
                table: "Credits");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Credits",
                table: "Credits");

            migrationBuilder.DropColumn(
                name: "LastInterestAppliedDate",
                table: "Credits");

            migrationBuilder.RenameTable(
                name: "Credits",
                newName: "Credit");

            migrationBuilder.RenameIndex(
                name: "IX_Credits_UserId",
                table: "Credit",
                newName: "IX_Credit_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Credits_IssuedAtUtc",
                table: "Credit",
                newName: "IX_Credit_IssuedAtUtc");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Credit",
                table: "Credit",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Credit_AspNetUsers_UserId",
                table: "Credit",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}

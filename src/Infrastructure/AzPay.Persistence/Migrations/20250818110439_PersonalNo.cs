using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AzPay.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class PersonalNo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PersonalNO",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PersonalNO",
                table: "AspNetUsers");
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AlAsma.Admin.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCreatedByToSalesAndOperations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CreatedById",
                table: "Sales",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedByName",
                table: "Sales",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreatedById",
                table: "Operations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedByName",
                table: "Operations",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "Sales");

            migrationBuilder.DropColumn(
                name: "CreatedByName",
                table: "Sales");

            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "Operations");

            migrationBuilder.DropColumn(
                name: "CreatedByName",
                table: "Operations");
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AvikLibrary.Migrations
{
    /// <inheritdoc />
    public partial class frontend : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PhysicalCondition",
                table: "BookCopies",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PhysicalCondition",
                table: "BookCopies");
        }
    }
}

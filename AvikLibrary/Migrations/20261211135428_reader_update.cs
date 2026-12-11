using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AvikLibrary.Migrations
{
    /// <inheritdoc />
    public partial class reader_update : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Readers_GroupId",
                table: "Readers",
                column: "GroupId");

            migrationBuilder.AddForeignKey(
                name: "FK_Readers_Groups_GroupId",
                table: "Readers",
                column: "GroupId",
                principalTable: "Groups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Readers_Groups_GroupId",
                table: "Readers");

            migrationBuilder.DropIndex(
                name: "IX_Readers_GroupId",
                table: "Readers");
        }
    }
}

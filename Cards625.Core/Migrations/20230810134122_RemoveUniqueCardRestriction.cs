using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cards625.Core.Migrations
{
    /// <inheritdoc />
    public partial class RemoveUniqueCardRestriction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Cards_Name",
                table: "Cards");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Cards_Name",
                table: "Cards",
                column: "Name",
                unique: true);
        }
    }
}

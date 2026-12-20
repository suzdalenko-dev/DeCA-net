using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeCa.Migrations
{
    /// <inheritdoc />
    public partial class UniqueUserIdDecaNum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Decas_UserId_DecaNum",
                table: "Decas",
                columns: new[] { "UserId", "DecaNum" },
                unique: true,
                filter: "[DecaNum] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Decas_UserId_DecaNum",
                table: "Decas");
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeCa.Migrations
{
    /// <inheritdoc />
    public partial class deca5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DecaId",
                table: "Decas",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DecaId",
                table: "Decas");
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeCa.Migrations
{
    /// <inheritdoc />
    public partial class lslslslf : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TruckNumbrer",
                table: "Trucks",
                newName: "TruckCode");

            migrationBuilder.RenameColumn(
                name: "TrailerNumbrer",
                table: "Trucks",
                newName: "TrailerCode");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TruckCode",
                table: "Trucks",
                newName: "TruckNumbrer");

            migrationBuilder.RenameColumn(
                name: "TrailerCode",
                table: "Trucks",
                newName: "TrailerNumbrer");
        }
    }
}

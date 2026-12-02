using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SikayetTakipAPI.Migrations
{
    /// <inheritdoc />
    public partial class KonumAlanlariEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "Boylam",
                table: "Sikayetler",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Enlem",
                table: "Sikayetler",
                type: "float",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Boylam",
                table: "Sikayetler");

            migrationBuilder.DropColumn(
                name: "Enlem",
                table: "Sikayetler");
        }
    }
}

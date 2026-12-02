using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SikayetTakipAPI.Migrations
{
    /// <inheritdoc />
    public partial class DepartmanKategoriEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Kategori",
                table: "Departmanlar",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Kategori",
                table: "Departmanlar");
        }
    }
}

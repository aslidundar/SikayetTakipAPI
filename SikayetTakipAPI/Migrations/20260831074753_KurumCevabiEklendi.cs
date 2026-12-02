using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SikayetTakipAPI.Migrations
{
    /// <inheritdoc />
    public partial class KurumCevabiEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Aciklama",
                table: "DurumGecmisleri",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Aciklama",
                table: "DurumGecmisleri");
        }
    }
}

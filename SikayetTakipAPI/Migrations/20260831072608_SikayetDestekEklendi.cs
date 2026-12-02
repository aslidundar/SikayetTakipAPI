using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SikayetTakipAPI.Migrations
{
    /// <inheritdoc />
    public partial class SikayetDestekEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SikayetDestekler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SikayetId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SikayetDestekler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SikayetDestekler_Sikayetler_SikayetId",
                        column: x => x.SikayetId,
                        principalTable: "Sikayetler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SikayetDestekler_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SikayetDestekler_SikayetId_UserId",
                table: "SikayetDestekler",
                columns: new[] { "SikayetId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SikayetDestekler_UserId",
                table: "SikayetDestekler",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SikayetDestekler");
        }
    }
}

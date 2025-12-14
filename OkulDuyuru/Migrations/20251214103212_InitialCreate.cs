using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OkulDuyuru.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Duyurular",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Baslik = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                    Icerik = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: false),
                    Kategori = table.Column<string>(type: "TEXT", maxLength: 60, nullable: true),
                    YayinTarihi = table.Column<DateTime>(type: "TEXT", nullable: false),
                    SabitMi = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Duyurular", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Duyurular");
        }
    }
}

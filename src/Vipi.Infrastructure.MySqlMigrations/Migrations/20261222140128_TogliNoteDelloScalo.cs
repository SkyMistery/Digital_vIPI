using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vipi.Infrastructure.MySqlMigrations.Migrations
{
    /// <summary>
    /// Via la nota dei minimi LVP (<c>AirportLvpMinima.Note</c>) e quella delle regole piste (<c>AirportRunwayRules.Note</c>)
    /// (S135, 22 dicembre 2026). Il testo è nei paragrafi delle sezioni dalla 1.71.0 (trasloco S123a, all'avvio).
    /// ⚠️ Distruttiva: prima di lanciarla le due colonne devono essere vuote (le domande in
    /// <c>docs/feature/2026-10-21-via-le-note.md</c> §5).
    /// </summary>
    public partial class TogliNoteDelloScalo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Note",
                table: "AirportRunwayRules");

            migrationBuilder.DropColumn(
                name: "Note",
                table: "AirportLvpMinima");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Note",
                table: "AirportRunwayRules",
                type: "longtext",
                nullable: true,
                collation: "utf8mb4_uca1400_as_cs")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Note",
                table: "AirportLvpMinima",
                type: "varchar(2000)",
                maxLength: 2000,
                nullable: true,
                collation: "utf8mb4_uca1400_as_cs")
                .Annotation("MySql:CharSet", "utf8mb4");
        }
    }
}

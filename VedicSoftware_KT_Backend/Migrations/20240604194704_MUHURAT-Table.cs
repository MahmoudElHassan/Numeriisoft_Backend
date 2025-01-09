using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VedicSoftware_KT_Backend.Migrations
{
    /// <inheritdoc />
    public partial class MUHURATTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MUHURAT",
                columns: table => new
                {
                    EventsName = table.Column<string>(type: "varchar(50)", nullable: true),
                    MoonNakshatra = table.Column<string>(type: "varchar(500)", nullable: true),
                    Tithi = table.Column<string>(type: "varchar(50)", nullable: true),
                    Vaara = table.Column<string>(type: "varchar(500)", nullable: true),
                    Sunzodiacsign = table.Column<string>(type: "varchar(500)", nullable: true),
                    HinduMonth = table.Column<string>(type: "varchar(500)", nullable: true),
                    Yoga = table.Column<string>(type: "varchar(500)", nullable: true),
                    Karana = table.Column<string>(type: "varchar(500)", nullable: true),
                    Specialcriteria = table.Column<string>(type: "varchar(500)", nullable: true),
                    Comments1 = table.Column<string>(type: "text", nullable: true),
                    Comments2 = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MUHURAT");
        }
    }
}

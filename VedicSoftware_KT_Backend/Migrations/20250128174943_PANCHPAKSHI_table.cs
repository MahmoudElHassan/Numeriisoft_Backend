using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VedicSoftware_KT_Backend.Migrations
{
    /// <inheritdoc />
    public partial class PANCHPAKSHI_table : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PANCHPAKSHI",
                columns: table => new
                {
                    YAMA = table.Column<int>(type: "int", nullable: false),
                    day = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Paksha = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BirdName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Activities = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PANCHPAKSHI");
        }
    }
}

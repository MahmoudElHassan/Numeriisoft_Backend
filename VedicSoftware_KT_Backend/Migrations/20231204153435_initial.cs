using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VedicSoftware_KT_Backend.Migrations
{
    /// <inheritdoc />
    public partial class initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Geographics",
                columns: table => new
                {
                    GeographicId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Latitude = table.Column<double>(type: "float", nullable: false),
                    Longitude = table.Column<double>(type: "float", nullable: false),
                    TimeZone = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Sunrise = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Sunset = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SuriseOfNextDay = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DayLenght = table.Column<int>(type: "int", nullable: false),
                    NightLenght = table.Column<int>(type: "int", nullable: false),
                    Chaugadhiya = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Hora = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Geographics", x => x.GeographicId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Geographics");
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VedicSoftware_KT_Backend.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AvakhadaChakra",
                columns: table => new
                {
                    Sno = table.Column<double>(type: "float", nullable: false),
                    ZodiacSign = table.Column<string>(name: "Zodiac Sign", type: "nvarchar(255)", maxLength: 255, nullable: true),
                    ConstellationNakshatra = table.Column<string>(name: "Constellation/Nakshatra", type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Startdegree = table.Column<string>(name: "Start degree", type: "nvarchar(255)", maxLength: 255, nullable: true),
                    EndDegree = table.Column<string>(name: "End Degree", type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Pada = table.Column<double>(type: "float", nullable: false),
                    NakshatraNametobedisplayed = table.Column<string>(name: "Nakshatra Name to be displayed", type: "nvarchar(255)", maxLength: 255, nullable: true),
                    FirstAlphabetletter = table.Column<string>(name: "First Alphabet letter", type: "nvarchar(255)", maxLength: 255, nullable: true),
                    GanaasperNakshatra = table.Column<string>(name: "Gana (as per Nakshatra)", type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Varnaasperzodiac = table.Column<string>(name: "Varna(as per zodiac)", type: "nvarchar(255)", maxLength: 255, nullable: true),
                    YoniNakshatra = table.Column<string>(name: "Yoni (Nakshatra)", type: "nvarchar(255)", maxLength: 255, nullable: true),
                    NadiNakshatra = table.Column<string>(name: "Nadi (Nakshatra)", type: "nvarchar(255)", maxLength: 255, nullable: true),
                    VasyaZodiacsign = table.Column<string>(name: "Vasya(Zodiac sign)", type: "nvarchar(255)", maxLength: 255, nullable: true),
                    ElementsTatvanakshatra = table.Column<string>(name: "Elements (Tatva) nakshatra", type: "nvarchar(255)", maxLength: 255, nullable: true),
                    ElementsTatvaZodiac = table.Column<string>(name: "Elements(Tatva) Zodiac", type: "nvarchar(255)", maxLength: 255, nullable: true),
                    LifeAim = table.Column<string>(name: "Life Aim", type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AvakhadaChakra", x => x.Sno);
                });

            migrationBuilder.CreateTable(
                name: "CHANDRABALA",
                columns: table => new
                {
                    ZodiacNum = table.Column<int>(type: "int", nullable: false),
                    MoonZodiacSign = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    ChandrabalaSign = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "HINDUMONTHS",
                columns: table => new
                {
                    YEAR = table.Column<int>(type: "int", nullable: false),
                    HinduMonth = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "HINDUSEASONS",
                columns: table => new
                {
                    YEAR = table.Column<int>(type: "int", nullable: false),
                    HinduSeasons = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                });

            migrationBuilder.CreateTable(
                name: "Panchang",
                columns: table => new
                {
                    Date = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Sun = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Moon = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Mars = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Marsdirection = table.Column<string>(name: "Mars direction", type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Mercury = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Mercdirection = table.Column<string>(name: "Merc direction", type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Jupiter = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Jupiterdirection = table.Column<string>(name: "Jupiter direction", type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Venus = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Venusdirection = table.Column<string>(name: "Venus direction", type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Saturn = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Saturndirection = table.Column<string>(name: "Saturn direction", type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Rahu = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Rahudirection = table.Column<string>(name: "Rahu direction", type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Ketu = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Ketudirection = table.Column<string>(name: "Ketu direction", type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Uranus = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Neptune = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Pluto = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Panchang", x => x.Date);
                });

            migrationBuilder.CreateTable(
                name: "PlantsAspects",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShortForm = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartDegree = table.Column<double>(type: "float", nullable: false),
                    EndDegree = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlantsAspects", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TARABALA",
                columns: table => new
                {
                    NakshatraNum = table.Column<int>(type: "int", nullable: false),
                    MoonNakshatra = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    TarabalaNakshatra = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AvakhadaChakra");

            migrationBuilder.DropTable(
                name: "CHANDRABALA");

            migrationBuilder.DropTable(
                name: "HINDUMONTHS");

            migrationBuilder.DropTable(
                name: "HINDUSEASONS");

            migrationBuilder.DropTable(
                name: "Panchang");

            migrationBuilder.DropTable(
                name: "PlantsAspects");

            migrationBuilder.DropTable(
                name: "TARABALA");
        }
    }
}

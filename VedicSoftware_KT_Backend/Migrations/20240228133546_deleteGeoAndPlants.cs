using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VedicSoftware_KT_Backend.Migrations
{
    /// <inheritdoc />
    public partial class deleteGeoAndPlants : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Geographics");

            migrationBuilder.DropTable(
                name: "JupiterAspects");

            migrationBuilder.DropTable(
                name: "KetuAspects");

            migrationBuilder.DropTable(
                name: "MarsAspects");

            migrationBuilder.DropTable(
                name: "MercuryAspects");

            migrationBuilder.DropTable(
                name: "MoonAspects");

            migrationBuilder.DropTable(
                name: "NeptuneAspects");

            migrationBuilder.DropTable(
                name: "PlutoAspects");

            migrationBuilder.DropTable(
                name: "RahuAspects");

            migrationBuilder.DropTable(
                name: "SaturnAspects");

            migrationBuilder.DropTable(
                name: "SunAspects");

            migrationBuilder.DropTable(
                name: "UranusAspects");

            migrationBuilder.DropTable(
                name: "VenusAspects");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "JupiterAspects",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Ketu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mars = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mercury = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Moon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Neptune = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Pluto = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rahu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Saturn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sun = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Uranus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Venus = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JupiterAspects", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "KetuAspects",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Jupiter = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mars = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mercury = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Moon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Neptune = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Pluto = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rahu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Saturn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sun = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Uranus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Venus = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KetuAspects", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MarsAspects",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Jupiter = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ketu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mercury = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Moon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Neptune = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Pluto = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rahu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Saturn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sun = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Uranus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Venus = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MarsAspects", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MercuryAspects",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Jupiter = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ketu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mars = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Moon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Neptune = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Pluto = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rahu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Saturn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sun = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Uranus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Venus = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MercuryAspects", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MoonAspects",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Jupiter = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ketu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mars = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mercury = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Neptune = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Pluto = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rahu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Saturn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sun = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Uranus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Venus = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MoonAspects", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NeptuneAspects",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Jupiter = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ketu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mars = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mercury = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Moon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Pluto = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rahu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Saturn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sun = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Uranus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Venus = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NeptuneAspects", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PlutoAspects",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Jupiter = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ketu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mars = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mercury = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Moon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Neptune = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rahu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Saturn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sun = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Uranus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Venus = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlutoAspects", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RahuAspects",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Jupiter = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ketu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mars = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mercury = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Moon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Neptune = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Pluto = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Saturn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sun = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Uranus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Venus = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RahuAspects", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SaturnAspects",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Jupiter = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ketu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mars = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mercury = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Moon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Neptune = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Pluto = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rahu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sun = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Uranus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Venus = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SaturnAspects", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SunAspects",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Jupiter = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ketu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mars = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mercury = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Moon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Neptune = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Pluto = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rahu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Saturn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Uranus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Venus = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SunAspects", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UranusAspects",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Jupiter = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ketu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mars = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mercury = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Moon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Neptune = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Pluto = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rahu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Saturn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sun = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Venus = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UranusAspects", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VenusAspects",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Jupiter = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ketu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mars = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mercury = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Moon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Neptune = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Pluto = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rahu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Saturn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sun = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Uranus = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VenusAspects", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Geographics",
                columns: table => new
                {
                    GeographicId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    JupiterAspectsId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    KetuAspectsId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    MarsAspectsId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    MercuryAspectsId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    MoonAspectsId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    NeptuneAspectsId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    PlutoAspectsId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    RahuAspectsId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SaturnAspectsId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SunAspectsId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UranusAspectsId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    VenusAspectsId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Chaugadhiya = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DayLenght = table.Column<int>(type: "int", nullable: false),
                    Hora = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    Karan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Latitude = table.Column<double>(type: "float", nullable: false),
                    Longitude = table.Column<double>(type: "float", nullable: false),
                    MoonDegree = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MoonLongitude = table.Column<double>(type: "float", nullable: false),
                    MoonSign = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Nakshatra = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NightLenght = table.Column<int>(type: "int", nullable: false),
                    Rahu_Kaal = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SunDegree = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SunLongitude = table.Column<double>(type: "float", nullable: false),
                    SunSign = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sunrise = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Sunset = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SuriseOfNextDay = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TimeZone = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Tithi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TithiEndTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Vara = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Yoga = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    YogaEndTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Geographics", x => x.GeographicId);
                    table.ForeignKey(
                        name: "FK_Geographics_JupiterAspects_JupiterAspectsId",
                        column: x => x.JupiterAspectsId,
                        principalTable: "JupiterAspects",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Geographics_KetuAspects_KetuAspectsId",
                        column: x => x.KetuAspectsId,
                        principalTable: "KetuAspects",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Geographics_MarsAspects_MarsAspectsId",
                        column: x => x.MarsAspectsId,
                        principalTable: "MarsAspects",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Geographics_MercuryAspects_MercuryAspectsId",
                        column: x => x.MercuryAspectsId,
                        principalTable: "MercuryAspects",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Geographics_MoonAspects_MoonAspectsId",
                        column: x => x.MoonAspectsId,
                        principalTable: "MoonAspects",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Geographics_NeptuneAspects_NeptuneAspectsId",
                        column: x => x.NeptuneAspectsId,
                        principalTable: "NeptuneAspects",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Geographics_PlutoAspects_PlutoAspectsId",
                        column: x => x.PlutoAspectsId,
                        principalTable: "PlutoAspects",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Geographics_RahuAspects_RahuAspectsId",
                        column: x => x.RahuAspectsId,
                        principalTable: "RahuAspects",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Geographics_SaturnAspects_SaturnAspectsId",
                        column: x => x.SaturnAspectsId,
                        principalTable: "SaturnAspects",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Geographics_SunAspects_SunAspectsId",
                        column: x => x.SunAspectsId,
                        principalTable: "SunAspects",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Geographics_UranusAspects_UranusAspectsId",
                        column: x => x.UranusAspectsId,
                        principalTable: "UranusAspects",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Geographics_VenusAspects_VenusAspectsId",
                        column: x => x.VenusAspectsId,
                        principalTable: "VenusAspects",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Geographics_JupiterAspectsId",
                table: "Geographics",
                column: "JupiterAspectsId");

            migrationBuilder.CreateIndex(
                name: "IX_Geographics_KetuAspectsId",
                table: "Geographics",
                column: "KetuAspectsId");

            migrationBuilder.CreateIndex(
                name: "IX_Geographics_MarsAspectsId",
                table: "Geographics",
                column: "MarsAspectsId");

            migrationBuilder.CreateIndex(
                name: "IX_Geographics_MercuryAspectsId",
                table: "Geographics",
                column: "MercuryAspectsId");

            migrationBuilder.CreateIndex(
                name: "IX_Geographics_MoonAspectsId",
                table: "Geographics",
                column: "MoonAspectsId");

            migrationBuilder.CreateIndex(
                name: "IX_Geographics_NeptuneAspectsId",
                table: "Geographics",
                column: "NeptuneAspectsId");

            migrationBuilder.CreateIndex(
                name: "IX_Geographics_PlutoAspectsId",
                table: "Geographics",
                column: "PlutoAspectsId");

            migrationBuilder.CreateIndex(
                name: "IX_Geographics_RahuAspectsId",
                table: "Geographics",
                column: "RahuAspectsId");

            migrationBuilder.CreateIndex(
                name: "IX_Geographics_SaturnAspectsId",
                table: "Geographics",
                column: "SaturnAspectsId");

            migrationBuilder.CreateIndex(
                name: "IX_Geographics_SunAspectsId",
                table: "Geographics",
                column: "SunAspectsId");

            migrationBuilder.CreateIndex(
                name: "IX_Geographics_UranusAspectsId",
                table: "Geographics",
                column: "UranusAspectsId");

            migrationBuilder.CreateIndex(
                name: "IX_Geographics_VenusAspectsId",
                table: "Geographics",
                column: "VenusAspectsId");
        }
    }
}

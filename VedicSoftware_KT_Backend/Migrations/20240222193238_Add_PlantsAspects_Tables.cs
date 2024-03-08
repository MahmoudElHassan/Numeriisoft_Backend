using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VedicSoftware_KT_Backend.Migrations
{
    /// <inheritdoc />
    public partial class Add_PlantsAspects_Tables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "JupiterAspectsId",
                table: "Geographics",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "KetuAspectsId",
                table: "Geographics",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "MarsAspectsId",
                table: "Geographics",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "MercuryAspectsId",
                table: "Geographics",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "MoonAspectsId",
                table: "Geographics",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "NeptuneAspectsId",
                table: "Geographics",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "PlutoAspectsId",
                table: "Geographics",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RahuAspectsId",
                table: "Geographics",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SaturnAspectsId",
                table: "Geographics",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SunAspectsId",
                table: "Geographics",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UranusAspectsId",
                table: "Geographics",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "VenusAspectsId",
                table: "Geographics",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "JupiterAspects",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Sun = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Moon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mars = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mercury = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Venus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Saturn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rahu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ketu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Uranus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Neptune = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Pluto = table.Column<string>(type: "nvarchar(max)", nullable: false)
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
                    Sun = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Moon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mars = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mercury = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Jupiter = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Venus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Saturn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rahu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Uranus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Neptune = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Pluto = table.Column<string>(type: "nvarchar(max)", nullable: false)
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
                    Sun = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Moon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mercury = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Jupiter = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Venus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Saturn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rahu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ketu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Uranus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Neptune = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Pluto = table.Column<string>(type: "nvarchar(max)", nullable: false)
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
                    Sun = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Moon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mars = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Jupiter = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Venus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Saturn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rahu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ketu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Uranus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Neptune = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Pluto = table.Column<string>(type: "nvarchar(max)", nullable: false)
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
                    Sun = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mars = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mercury = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Jupiter = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Venus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Saturn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rahu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ketu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Uranus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Neptune = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Pluto = table.Column<string>(type: "nvarchar(max)", nullable: false)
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
                    Sun = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Moon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mars = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mercury = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Jupiter = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Venus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Saturn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rahu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ketu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Uranus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Pluto = table.Column<string>(type: "nvarchar(max)", nullable: false)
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
                    Sun = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Moon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mars = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mercury = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Jupiter = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Venus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Saturn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rahu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ketu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Uranus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Neptune = table.Column<string>(type: "nvarchar(max)", nullable: false)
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
                    Sun = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Moon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mars = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mercury = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Jupiter = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Venus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Saturn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ketu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Uranus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Neptune = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Pluto = table.Column<string>(type: "nvarchar(max)", nullable: false)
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
                    Sun = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Moon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mars = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mercury = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Jupiter = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Venus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rahu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ketu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Uranus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Neptune = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Pluto = table.Column<string>(type: "nvarchar(max)", nullable: false)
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
                    Moon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mars = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mercury = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Jupiter = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Venus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Saturn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rahu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ketu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Uranus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Neptune = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Pluto = table.Column<string>(type: "nvarchar(max)", nullable: false)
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
                    Sun = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Moon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mars = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mercury = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Jupiter = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Venus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Saturn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rahu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ketu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Neptune = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Pluto = table.Column<string>(type: "nvarchar(max)", nullable: false)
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
                    Sun = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Moon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mars = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mercury = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Jupiter = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Saturn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rahu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ketu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Uranus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Neptune = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Pluto = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VenusAspects", x => x.Id);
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

            migrationBuilder.AddForeignKey(
                name: "FK_Geographics_JupiterAspects_JupiterAspectsId",
                table: "Geographics",
                column: "JupiterAspectsId",
                principalTable: "JupiterAspects",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Geographics_KetuAspects_KetuAspectsId",
                table: "Geographics",
                column: "KetuAspectsId",
                principalTable: "KetuAspects",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Geographics_MarsAspects_MarsAspectsId",
                table: "Geographics",
                column: "MarsAspectsId",
                principalTable: "MarsAspects",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Geographics_MercuryAspects_MercuryAspectsId",
                table: "Geographics",
                column: "MercuryAspectsId",
                principalTable: "MercuryAspects",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Geographics_MoonAspects_MoonAspectsId",
                table: "Geographics",
                column: "MoonAspectsId",
                principalTable: "MoonAspects",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Geographics_NeptuneAspects_NeptuneAspectsId",
                table: "Geographics",
                column: "NeptuneAspectsId",
                principalTable: "NeptuneAspects",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Geographics_PlutoAspects_PlutoAspectsId",
                table: "Geographics",
                column: "PlutoAspectsId",
                principalTable: "PlutoAspects",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Geographics_RahuAspects_RahuAspectsId",
                table: "Geographics",
                column: "RahuAspectsId",
                principalTable: "RahuAspects",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Geographics_SaturnAspects_SaturnAspectsId",
                table: "Geographics",
                column: "SaturnAspectsId",
                principalTable: "SaturnAspects",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Geographics_SunAspects_SunAspectsId",
                table: "Geographics",
                column: "SunAspectsId",
                principalTable: "SunAspects",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Geographics_UranusAspects_UranusAspectsId",
                table: "Geographics",
                column: "UranusAspectsId",
                principalTable: "UranusAspects",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Geographics_VenusAspects_VenusAspectsId",
                table: "Geographics",
                column: "VenusAspectsId",
                principalTable: "VenusAspects",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Geographics_JupiterAspects_JupiterAspectsId",
                table: "Geographics");

            migrationBuilder.DropForeignKey(
                name: "FK_Geographics_KetuAspects_KetuAspectsId",
                table: "Geographics");

            migrationBuilder.DropForeignKey(
                name: "FK_Geographics_MarsAspects_MarsAspectsId",
                table: "Geographics");

            migrationBuilder.DropForeignKey(
                name: "FK_Geographics_MercuryAspects_MercuryAspectsId",
                table: "Geographics");

            migrationBuilder.DropForeignKey(
                name: "FK_Geographics_MoonAspects_MoonAspectsId",
                table: "Geographics");

            migrationBuilder.DropForeignKey(
                name: "FK_Geographics_NeptuneAspects_NeptuneAspectsId",
                table: "Geographics");

            migrationBuilder.DropForeignKey(
                name: "FK_Geographics_PlutoAspects_PlutoAspectsId",
                table: "Geographics");

            migrationBuilder.DropForeignKey(
                name: "FK_Geographics_RahuAspects_RahuAspectsId",
                table: "Geographics");

            migrationBuilder.DropForeignKey(
                name: "FK_Geographics_SaturnAspects_SaturnAspectsId",
                table: "Geographics");

            migrationBuilder.DropForeignKey(
                name: "FK_Geographics_SunAspects_SunAspectsId",
                table: "Geographics");

            migrationBuilder.DropForeignKey(
                name: "FK_Geographics_UranusAspects_UranusAspectsId",
                table: "Geographics");

            migrationBuilder.DropForeignKey(
                name: "FK_Geographics_VenusAspects_VenusAspectsId",
                table: "Geographics");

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

            migrationBuilder.DropIndex(
                name: "IX_Geographics_JupiterAspectsId",
                table: "Geographics");

            migrationBuilder.DropIndex(
                name: "IX_Geographics_KetuAspectsId",
                table: "Geographics");

            migrationBuilder.DropIndex(
                name: "IX_Geographics_MarsAspectsId",
                table: "Geographics");

            migrationBuilder.DropIndex(
                name: "IX_Geographics_MercuryAspectsId",
                table: "Geographics");

            migrationBuilder.DropIndex(
                name: "IX_Geographics_MoonAspectsId",
                table: "Geographics");

            migrationBuilder.DropIndex(
                name: "IX_Geographics_NeptuneAspectsId",
                table: "Geographics");

            migrationBuilder.DropIndex(
                name: "IX_Geographics_PlutoAspectsId",
                table: "Geographics");

            migrationBuilder.DropIndex(
                name: "IX_Geographics_RahuAspectsId",
                table: "Geographics");

            migrationBuilder.DropIndex(
                name: "IX_Geographics_SaturnAspectsId",
                table: "Geographics");

            migrationBuilder.DropIndex(
                name: "IX_Geographics_SunAspectsId",
                table: "Geographics");

            migrationBuilder.DropIndex(
                name: "IX_Geographics_UranusAspectsId",
                table: "Geographics");

            migrationBuilder.DropIndex(
                name: "IX_Geographics_VenusAspectsId",
                table: "Geographics");

            migrationBuilder.DropColumn(
                name: "JupiterAspectsId",
                table: "Geographics");

            migrationBuilder.DropColumn(
                name: "KetuAspectsId",
                table: "Geographics");

            migrationBuilder.DropColumn(
                name: "MarsAspectsId",
                table: "Geographics");

            migrationBuilder.DropColumn(
                name: "MercuryAspectsId",
                table: "Geographics");

            migrationBuilder.DropColumn(
                name: "MoonAspectsId",
                table: "Geographics");

            migrationBuilder.DropColumn(
                name: "NeptuneAspectsId",
                table: "Geographics");

            migrationBuilder.DropColumn(
                name: "PlutoAspectsId",
                table: "Geographics");

            migrationBuilder.DropColumn(
                name: "RahuAspectsId",
                table: "Geographics");

            migrationBuilder.DropColumn(
                name: "SaturnAspectsId",
                table: "Geographics");

            migrationBuilder.DropColumn(
                name: "SunAspectsId",
                table: "Geographics");

            migrationBuilder.DropColumn(
                name: "UranusAspectsId",
                table: "Geographics");

            migrationBuilder.DropColumn(
                name: "VenusAspectsId",
                table: "Geographics");
        }
    }
}

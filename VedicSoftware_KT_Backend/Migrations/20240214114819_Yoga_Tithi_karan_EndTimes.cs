using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VedicSoftware_KT_Backend.Migrations
{
    /// <inheritdoc />
    public partial class Yoga_Tithi_karan_EndTimes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Karan",
                table: "Geographics",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Tithi",
                table: "Geographics",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "TithiEndTime",
                table: "Geographics",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "YogaEndTime",
                table: "Geographics",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Karan",
                table: "Geographics");

            migrationBuilder.DropColumn(
                name: "Tithi",
                table: "Geographics");

            migrationBuilder.DropColumn(
                name: "TithiEndTime",
                table: "Geographics");

            migrationBuilder.DropColumn(
                name: "YogaEndTime",
                table: "Geographics");
        }
    }
}

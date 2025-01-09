using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VedicSoftware_KT_Backend.Migrations
{
    /// <inheritdoc />
    public partial class MobileTwoDigits : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MobileTwoDigits",
                columns: table => new
                {
                    Number = table.Column<string>(type: "nvarchar(20)", nullable: true),
                    Impact = table.Column<string>(type: "nvarchar(50)", nullable: true),
                    Results = table.Column<string>(type: "nvarchar(500)", nullable: true)
                },
                constraints: table =>
                {
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MobileTwoDigits");
        }
    }
}

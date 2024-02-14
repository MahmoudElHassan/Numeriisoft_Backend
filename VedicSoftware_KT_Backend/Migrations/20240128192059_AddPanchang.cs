using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VedicSoftware_KT_Backend.Migrations
{
    /// <inheritdoc />
    public partial class AddPanchang : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Panchang",
                columns: table => new
                {
                    Date = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Sun = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Moon = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Mars = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Marsdirection = table.Column<string>(name: "Mars direction", type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Mercury = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Mercdirection = table.Column<string>(name: "Merc direction", type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Jupiter = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Jupiterdirection = table.Column<string>(name: "Jupiter direction", type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Venus = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Venusdirection = table.Column<string>(name: "Venus direction", type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Saturn = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Saturndirection = table.Column<string>(name: "Saturn direction", type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Rahu = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Rahudirection = table.Column<string>(name: "Rahu direction", type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Ketu = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Ketudirection = table.Column<string>(name: "Ketu direction", type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Uranus = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Neptune = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Pluto = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Panchang", x => x.Date);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Panchang");
        }
    }
}

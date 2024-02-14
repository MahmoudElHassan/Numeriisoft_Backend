using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VedicSoftware_KT_Backend.Migrations
{
    /// <inheritdoc />
    public partial class Add_AvakhadaChakra : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AvakhadaChakra",
                columns: table => new
                {
                    Sno = table.Column<double>(type: "float", nullable: false),
                    ZodiacSign = table.Column<string>(name: "Zodiac Sign", type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ConstellationNakshatra = table.Column<string>(name: "Constellation/Nakshatra", type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Startdegree = table.Column<string>(name: "Start degree", type: "nvarchar(255)", maxLength: 255, nullable: false),
                    EndDegree = table.Column<string>(name: "End Degree", type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Pada = table.Column<double>(type: "float", nullable: true),
                    NakshatraNametobedisplayed = table.Column<string>(name: "Nakshatra Name to be displayed", type: "nvarchar(255)", maxLength: 255, nullable: false),
                    FirstAlphabetletter = table.Column<string>(name: "First Alphabet letter", type: "nvarchar(255)", maxLength: 255, nullable: false),
                    GanaasperNakshatra = table.Column<string>(name: "Gana (as per Nakshatra)", type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Varnaasperzodiac = table.Column<string>(name: "Varna(as per zodiac)", type: "nvarchar(255)", maxLength: 255, nullable: false),
                    YoniNakshatra = table.Column<string>(name: "Yoni (Nakshatra)", type: "nvarchar(255)", maxLength: 255, nullable: false),
                    NadiNakshatra = table.Column<string>(name: "Nadi (Nakshatra)", type: "nvarchar(255)", maxLength: 255, nullable: false),
                    VasyaZodiacsign = table.Column<string>(name: "Vasya(Zodiac sign)", type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ElementsTatvanakshatra = table.Column<string>(name: "Elements (Tatva) nakshatra", type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ElementsTatvaZodiac = table.Column<string>(name: "Elements(Tatva) Zodiac", type: "nvarchar(255)", maxLength: 255, nullable: false),
                    LifeAim = table.Column<string>(name: "Life Aim", type: "nvarchar(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AvakhadaChakra", x => x.Sno);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AvakhadaChakra");
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Coopzakat.Migrations
{
    public partial class reference_ajoute_aux_donations : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "reference",
                table: "Donations",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "reference",
                table: "Donations");
        }
    }
}

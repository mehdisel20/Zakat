using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Coopzakat.Migrations
{
    public partial class addprojectinfo : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ProjectInfo",
                table: "Donations",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProjectInfo",
                table: "Donations");
        }
    }
}

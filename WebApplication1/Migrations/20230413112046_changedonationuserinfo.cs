using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Coopzakat.Migrations
{
    public partial class changedonationuserinfo : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserInfos_Donations_Id",
                table: "UserInfos");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "UserInfos",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);

            migrationBuilder.AddColumn<int>(
                name: "userInfoId",
                table: "Donations",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Donations_userInfoId",
                table: "Donations",
                column: "userInfoId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Donations_UserInfos_userInfoId",
                table: "Donations",
                column: "userInfoId",
                principalTable: "UserInfos",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Donations_UserInfos_userInfoId",
                table: "Donations");

            migrationBuilder.DropIndex(
                name: "IX_Donations_userInfoId",
                table: "Donations");

            migrationBuilder.DropColumn(
                name: "userInfoId",
                table: "Donations");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "UserInfos",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .OldAnnotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn);

            migrationBuilder.AddForeignKey(
                name: "FK_UserInfos_Donations_Id",
                table: "UserInfos",
                column: "Id",
                principalTable: "Donations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}

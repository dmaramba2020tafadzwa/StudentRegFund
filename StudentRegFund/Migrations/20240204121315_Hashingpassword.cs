using Microsoft.EntityFrameworkCore.Migrations;

namespace StudentRegFund.Migrations
{
    public partial class Hashingpassword : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Savings_Students_StudentId",
                table: "Savings");

            migrationBuilder.DropIndex(
                name: "IX_Savings_StudentId",
                table: "Savings");

            migrationBuilder.DropColumn(
                name: "Password",
                table: "AspNetUsers");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Password",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Savings_StudentId",
                table: "Savings",
                column: "StudentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Savings_Students_StudentId",
                table: "Savings",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}

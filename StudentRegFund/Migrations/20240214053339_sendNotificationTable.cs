using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace StudentRegFund.Migrations
{
    public partial class sendNotificationTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Alerts_Students_StudentId",
                table: "Alerts");

            migrationBuilder.DropIndex(
                name: "IX_Alerts_StudentId",
                table: "Alerts");

            migrationBuilder.DropColumn(
                name: "AlertDate",
                table: "Alerts");

            migrationBuilder.DropColumn(
                name: "Deleted",
                table: "Alerts");

            migrationBuilder.AddColumn<DateTime>(
                name: "DateTime",
                table: "Alerts",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Alerts",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Massage",
                table: "Alerts",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Duedates",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DateCreated = table.Column<DateTime>(nullable: false),
                    DateUpdated = table.Column<DateTime>(nullable: false),
                    UpdatedBy = table.Column<string>(nullable: true),
                    StudentId = table.Column<int>(nullable: false),
                    NumberOfDayLeft = table.Column<int>(nullable: false),
                    DateTime = table.Column<DateTime>(nullable: false),
                    IsDeleted = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Duedates", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Duedates");

            migrationBuilder.DropColumn(
                name: "DateTime",
                table: "Alerts");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Alerts");

            migrationBuilder.DropColumn(
                name: "Massage",
                table: "Alerts");

            migrationBuilder.AddColumn<DateTime>(
                name: "AlertDate",
                table: "Alerts",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Deleted",
                table: "Alerts",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_Alerts_StudentId",
                table: "Alerts",
                column: "StudentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Alerts_Students_StudentId",
                table: "Alerts",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}

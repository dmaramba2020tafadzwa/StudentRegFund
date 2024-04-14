using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace StudentRegFund.Migrations
{
    public partial class updateDuedatetable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DateTime",
                table: "Duedates");

            migrationBuilder.DropColumn(
                name: "StudentId",
                table: "Duedates");

            migrationBuilder.AddColumn<DateTime>(
                name: "SetDueDate",
                table: "Duedates",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SetDueDate",
                table: "Duedates");

            migrationBuilder.AddColumn<DateTime>(
                name: "DateTime",
                table: "Duedates",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "StudentId",
                table: "Duedates",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

namespace StudentRegFund.Migrations
{
    public partial class addingSavingToTransaction : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_PaymentMethods_MethodOfPaymentId",
                table: "Transactions");

            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_Students_StudentId",
                table: "Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Transactions_MethodOfPaymentId",
                table: "Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Transactions_StudentId",
                table: "Transactions");

            migrationBuilder.AddColumn<int>(
                name: "SavingId",
                table: "Transactions",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SavingId",
                table: "Transactions");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_MethodOfPaymentId",
                table: "Transactions",
                column: "MethodOfPaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_StudentId",
                table: "Transactions",
                column: "StudentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_PaymentMethods_MethodOfPaymentId",
                table: "Transactions",
                column: "MethodOfPaymentId",
                principalTable: "PaymentMethods",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_Students_StudentId",
                table: "Transactions",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}

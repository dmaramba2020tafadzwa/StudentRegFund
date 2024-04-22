using Microsoft.EntityFrameworkCore.Migrations;

namespace StudentRegFund.Migrations
{
    public partial class updatePaymentRecordtable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PaymentRecords_Students_StudentId",
                table: "PaymentRecords");

            migrationBuilder.DropForeignKey(
                name: "FK_PaymentRecords_Transactions_TransactionId",
                table: "PaymentRecords");

            migrationBuilder.DropIndex(
                name: "IX_PaymentRecords_StudentId",
                table: "PaymentRecords");

            migrationBuilder.DropIndex(
                name: "IX_PaymentRecords_TransactionId",
                table: "PaymentRecords");

            migrationBuilder.AddColumn<decimal>(
                name: "Amount",
                table: "PaymentRecords",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "BankAccount",
                table: "PaymentRecords",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EcocashNumber",
                table: "PaymentRecords",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "PaymentRecords",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsEquivalentToReAmount",
                table: "PaymentRecords",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Image",
                table: "PaymentCategories",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Amount",
                table: "PaymentRecords");

            migrationBuilder.DropColumn(
                name: "BankAccount",
                table: "PaymentRecords");

            migrationBuilder.DropColumn(
                name: "EcocashNumber",
                table: "PaymentRecords");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "PaymentRecords");

            migrationBuilder.DropColumn(
                name: "IsEquivalentToReAmount",
                table: "PaymentRecords");

            migrationBuilder.DropColumn(
                name: "Image",
                table: "PaymentCategories");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentRecords_StudentId",
                table: "PaymentRecords",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentRecords_TransactionId",
                table: "PaymentRecords",
                column: "TransactionId");

            migrationBuilder.AddForeignKey(
                name: "FK_PaymentRecords_Students_StudentId",
                table: "PaymentRecords",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PaymentRecords_Transactions_TransactionId",
                table: "PaymentRecords",
                column: "TransactionId",
                principalTable: "Transactions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}

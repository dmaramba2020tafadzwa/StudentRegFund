using Microsoft.EntityFrameworkCore.Migrations;

namespace StudentRegFund.Migrations
{
    public partial class updateLoanTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsRejected",
                table: "LoanApplications",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_LoanApplications_FinancialInstitutionId",
                table: "LoanApplications",
                column: "FinancialInstitutionId");

            migrationBuilder.AddForeignKey(
                name: "FK_LoanApplications_FinancialInstitutions_FinancialInstitutionId",
                table: "LoanApplications",
                column: "FinancialInstitutionId",
                principalTable: "FinancialInstitutions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LoanApplications_FinancialInstitutions_FinancialInstitutionId",
                table: "LoanApplications");

            migrationBuilder.DropIndex(
                name: "IX_LoanApplications_FinancialInstitutionId",
                table: "LoanApplications");

            migrationBuilder.DropColumn(
                name: "IsRejected",
                table: "LoanApplications");
        }
    }
}

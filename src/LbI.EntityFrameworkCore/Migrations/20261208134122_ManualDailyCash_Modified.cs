using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LbI.Migrations
{
    /// <inheritdoc />
    public partial class ManualDailyCash_Modified : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ExpenseGrandTotal",
                table: "ManualDailyCashes",
                newName: "LoanPaid");

            migrationBuilder.AddColumn<decimal>(
                name: "Balance",
                table: "ManualDailyCashes",
                type: "decimal(10,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "BankDeposit",
                table: "ManualDailyCashes",
                type: "decimal(10,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "CashDeposit",
                table: "ManualDailyCashes",
                type: "decimal(10,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Loan",
                table: "ManualDailyCashes",
                type: "decimal(10,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Balance",
                table: "ManualDailyCashes");

            migrationBuilder.DropColumn(
                name: "BankDeposit",
                table: "ManualDailyCashes");

            migrationBuilder.DropColumn(
                name: "CashDeposit",
                table: "ManualDailyCashes");

            migrationBuilder.DropColumn(
                name: "Loan",
                table: "ManualDailyCashes");

            migrationBuilder.RenameColumn(
                name: "LoanPaid",
                table: "ManualDailyCashes",
                newName: "ExpenseGrandTotal");
        }
    }
}

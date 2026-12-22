using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LbI.Migrations
{
    /// <inheritdoc />
    public partial class EmployeedId_SalaryBreakdownDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EmployeeId",
                table: "SalaryBreakdowns");

            migrationBuilder.AddColumn<int>(
                name: "EmployeeId",
                table: "SalaryBreakdownDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EmployeeId",
                table: "SalaryBreakdownDetails");

            migrationBuilder.AddColumn<int>(
                name: "EmployeeId",
                table: "SalaryBreakdowns",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}

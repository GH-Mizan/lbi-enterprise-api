using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LbI.Migrations
{
    /// <inheritdoc />
    public partial class SalaryBreakdownAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SalaryBreakdowns",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    Month = table.Column<int>(type: "int", nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    Day1 = table.Column<int>(type: "int", nullable: true),
                    Day2 = table.Column<int>(type: "int", nullable: true),
                    Day3 = table.Column<int>(type: "int", nullable: true),
                    Day4 = table.Column<int>(type: "int", nullable: true),
                    Day5 = table.Column<int>(type: "int", nullable: true),
                    Day6 = table.Column<int>(type: "int", nullable: true),
                    Day7 = table.Column<int>(type: "int", nullable: true),
                    Day8 = table.Column<int>(type: "int", nullable: true),
                    Day9 = table.Column<int>(type: "int", nullable: true),
                    Day10 = table.Column<int>(type: "int", nullable: true),
                    Day11 = table.Column<int>(type: "int", nullable: true),
                    Day12 = table.Column<int>(type: "int", nullable: true),
                    Day13 = table.Column<int>(type: "int", nullable: true),
                    Day14 = table.Column<int>(type: "int", nullable: true),
                    Day15 = table.Column<int>(type: "int", nullable: true),
                    Day16 = table.Column<int>(type: "int", nullable: true),
                    Day17 = table.Column<int>(type: "int", nullable: true),
                    Day18 = table.Column<int>(type: "int", nullable: true),
                    Day19 = table.Column<int>(type: "int", nullable: true),
                    Day20 = table.Column<int>(type: "int", nullable: true),
                    Day21 = table.Column<int>(type: "int", nullable: true),
                    Day22 = table.Column<int>(type: "int", nullable: true),
                    Day23 = table.Column<int>(type: "int", nullable: true),
                    Day24 = table.Column<int>(type: "int", nullable: true),
                    Day25 = table.Column<int>(type: "int", nullable: true),
                    Day26 = table.Column<int>(type: "int", nullable: true),
                    Day27 = table.Column<int>(type: "int", nullable: true),
                    Day28 = table.Column<int>(type: "int", nullable: true),
                    Day29 = table.Column<int>(type: "int", nullable: true),
                    Day30 = table.Column<int>(type: "int", nullable: true),
                    Day31 = table.Column<int>(type: "int", nullable: true),
                    Total = table.Column<int>(type: "int", nullable: false),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeleterUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletionTime = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalaryBreakdowns", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SalaryBreakdowns");
        }
    }
}

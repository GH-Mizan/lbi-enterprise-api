using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LbI.Migrations
{
    /// <inheritdoc />
    public partial class SalaryBrdownDetails_Added : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Day1",
                table: "SalaryBreakdowns");

            migrationBuilder.DropColumn(
                name: "Day10",
                table: "SalaryBreakdowns");

            migrationBuilder.DropColumn(
                name: "Day11",
                table: "SalaryBreakdowns");

            migrationBuilder.DropColumn(
                name: "Day12",
                table: "SalaryBreakdowns");

            migrationBuilder.DropColumn(
                name: "Day13",
                table: "SalaryBreakdowns");

            migrationBuilder.DropColumn(
                name: "Day14",
                table: "SalaryBreakdowns");

            migrationBuilder.DropColumn(
                name: "Day15",
                table: "SalaryBreakdowns");

            migrationBuilder.DropColumn(
                name: "Day16",
                table: "SalaryBreakdowns");

            migrationBuilder.DropColumn(
                name: "Day17",
                table: "SalaryBreakdowns");

            migrationBuilder.DropColumn(
                name: "Day18",
                table: "SalaryBreakdowns");

            migrationBuilder.DropColumn(
                name: "Day19",
                table: "SalaryBreakdowns");

            migrationBuilder.DropColumn(
                name: "Day2",
                table: "SalaryBreakdowns");

            migrationBuilder.DropColumn(
                name: "Day20",
                table: "SalaryBreakdowns");

            migrationBuilder.DropColumn(
                name: "Day21",
                table: "SalaryBreakdowns");

            migrationBuilder.DropColumn(
                name: "Day22",
                table: "SalaryBreakdowns");

            migrationBuilder.DropColumn(
                name: "Day23",
                table: "SalaryBreakdowns");

            migrationBuilder.DropColumn(
                name: "Day24",
                table: "SalaryBreakdowns");

            migrationBuilder.DropColumn(
                name: "Day25",
                table: "SalaryBreakdowns");

            migrationBuilder.DropColumn(
                name: "Day26",
                table: "SalaryBreakdowns");

            migrationBuilder.DropColumn(
                name: "Day27",
                table: "SalaryBreakdowns");

            migrationBuilder.DropColumn(
                name: "Day28",
                table: "SalaryBreakdowns");

            migrationBuilder.DropColumn(
                name: "Day29",
                table: "SalaryBreakdowns");

            migrationBuilder.DropColumn(
                name: "Day3",
                table: "SalaryBreakdowns");

            migrationBuilder.DropColumn(
                name: "Day30",
                table: "SalaryBreakdowns");

            migrationBuilder.DropColumn(
                name: "Day31",
                table: "SalaryBreakdowns");

            migrationBuilder.DropColumn(
                name: "Day4",
                table: "SalaryBreakdowns");

            migrationBuilder.DropColumn(
                name: "Day5",
                table: "SalaryBreakdowns");

            migrationBuilder.DropColumn(
                name: "Day6",
                table: "SalaryBreakdowns");

            migrationBuilder.DropColumn(
                name: "Day7",
                table: "SalaryBreakdowns");

            migrationBuilder.DropColumn(
                name: "Day8",
                table: "SalaryBreakdowns");

            migrationBuilder.DropColumn(
                name: "Day9",
                table: "SalaryBreakdowns");

            migrationBuilder.RenameColumn(
                name: "Total",
                table: "SalaryBreakdowns",
                newName: "GrandTotal");

            migrationBuilder.AddColumn<string>(
                name: "Remarks",
                table: "SalaryBreakdowns",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "SalaryBreakdownDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SalaryBreakdownId = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_SalaryBreakdownDetails", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SalaryBreakdownDetails");

            migrationBuilder.DropColumn(
                name: "Remarks",
                table: "SalaryBreakdowns");

            migrationBuilder.RenameColumn(
                name: "GrandTotal",
                table: "SalaryBreakdowns",
                newName: "Total");

            migrationBuilder.AddColumn<int>(
                name: "Day1",
                table: "SalaryBreakdowns",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Day10",
                table: "SalaryBreakdowns",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Day11",
                table: "SalaryBreakdowns",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Day12",
                table: "SalaryBreakdowns",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Day13",
                table: "SalaryBreakdowns",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Day14",
                table: "SalaryBreakdowns",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Day15",
                table: "SalaryBreakdowns",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Day16",
                table: "SalaryBreakdowns",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Day17",
                table: "SalaryBreakdowns",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Day18",
                table: "SalaryBreakdowns",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Day19",
                table: "SalaryBreakdowns",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Day2",
                table: "SalaryBreakdowns",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Day20",
                table: "SalaryBreakdowns",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Day21",
                table: "SalaryBreakdowns",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Day22",
                table: "SalaryBreakdowns",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Day23",
                table: "SalaryBreakdowns",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Day24",
                table: "SalaryBreakdowns",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Day25",
                table: "SalaryBreakdowns",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Day26",
                table: "SalaryBreakdowns",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Day27",
                table: "SalaryBreakdowns",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Day28",
                table: "SalaryBreakdowns",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Day29",
                table: "SalaryBreakdowns",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Day3",
                table: "SalaryBreakdowns",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Day30",
                table: "SalaryBreakdowns",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Day31",
                table: "SalaryBreakdowns",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Day4",
                table: "SalaryBreakdowns",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Day5",
                table: "SalaryBreakdowns",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Day6",
                table: "SalaryBreakdowns",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Day7",
                table: "SalaryBreakdowns",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Day8",
                table: "SalaryBreakdowns",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Day9",
                table: "SalaryBreakdowns",
                type: "int",
                nullable: true);
        }
    }
}

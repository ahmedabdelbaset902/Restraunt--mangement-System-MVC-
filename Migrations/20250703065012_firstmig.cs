using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BurgerRestaurantSystem.Migrations
{
    /// <inheritdoc />
    public partial class firstmig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TbEmployee",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                    Salary = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "DateTime", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbEmployee", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TbExpenses",
                columns: table => new
                {
                    ExpenseId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExpenseName = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(8,2)", nullable: false),
                    Date = table.Column<DateTime>(type: "DateTime", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbExpenses", x => x.ExpenseId);
                });

            migrationBuilder.CreateTable(
                name: "TbLoginPage",
                columns: table => new
                {
                    LoginId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Email = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbLoginPage", x => x.LoginId);
                });

            migrationBuilder.CreateTable(
                name: "TbProfit",
                columns: table => new
                {
                    ProfitId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PeriodType = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                    PeriodName = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                    PeriodDate = table.Column<DateTime>(type: "DateTime", nullable: false),
                    TotalSales = table.Column<decimal>(type: "decimal(8,2)", nullable: false),
                    TotalExpenses = table.Column<decimal>(type: "decimal(8,2)", nullable: false),
                    TotalSalaries = table.Column<decimal>(type: "decimal(8,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbProfit", x => x.ProfitId);
                });

            migrationBuilder.CreateTable(
                name: "TbRegisterPage",
                columns: table => new
                {
                    RegisterId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserName = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    Password = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                    Country = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    City = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    ProfilePicture = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    Message = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "DateTime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbRegisterPage", x => x.RegisterId);
                });

            migrationBuilder.CreateTable(
                name: "TbSales",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Date = table.Column<DateTime>(type: "DateTime", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(8,2)", nullable: false),
                    CashierName = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                    NumberOfOrders = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbSales", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TbEmployee");

            migrationBuilder.DropTable(
                name: "TbExpenses");

            migrationBuilder.DropTable(
                name: "TbLoginPage");

            migrationBuilder.DropTable(
                name: "TbProfit");

            migrationBuilder.DropTable(
                name: "TbRegisterPage");

            migrationBuilder.DropTable(
                name: "TbSales");
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BurgerRestaurantSystem.Migrations
{
    /// <inheritdoc />
    public partial class profit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "TotalPrice",
                table: "TbSales",
                type: "decimal(8,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TotalPrice",
                table: "TbSales");
        }
    }
}

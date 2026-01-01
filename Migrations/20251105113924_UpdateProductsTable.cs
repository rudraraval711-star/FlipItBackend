using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FlipItBackend.Migrations
{
    /// <inheritdoc />
    public partial class UpdateProductsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Product_price",
                table: "Products");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Product_price",
                table: "Products",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}

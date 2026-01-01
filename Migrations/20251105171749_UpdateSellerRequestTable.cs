using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FlipItBackend.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSellerRequestTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "Sellers");

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "SellerRequests",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "SellerRequests");

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "Sellers",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");
        }
    }
}

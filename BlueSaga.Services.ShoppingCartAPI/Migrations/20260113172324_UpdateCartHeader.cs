using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlueSaga.Services.ShoppingCartAPI.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCartHeader : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Ordered",
                schema: "bs_app",
                table: "cart_header",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Ordered",
                schema: "bs_app",
                table: "cart_header");
        }
    }
}

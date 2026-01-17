using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace BlueSaga.Services.ShoppingCartAPI.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "bs_app");

            migrationBuilder.CreateTable(
                name: "cart_header",
                schema: "bs_app",
                columns: table => new
                {
                    cart_header_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    user_id = table.Column<string>(type: "text", nullable: false),
                    coupon_code = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cart_header", x => x.cart_header_id);
                });

            migrationBuilder.CreateTable(
                name: "cart_details",
                schema: "bs_app",
                columns: table => new
                {
                    cart_detail_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    cart_header_id = table.Column<int>(type: "integer", nullable: false),
                    product_id = table.Column<int>(type: "integer", nullable: false),
                    count = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cart_details", x => x.cart_detail_id);
                    table.ForeignKey(
                        name: "FK_cart_details_cart_header_cart_header_id",
                        column: x => x.cart_header_id,
                        principalSchema: "bs_app",
                        principalTable: "cart_header",
                        principalColumn: "cart_header_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_cart_details_cart_header_id",
                schema: "bs_app",
                table: "cart_details",
                column: "cart_header_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "cart_details",
                schema: "bs_app");

            migrationBuilder.DropTable(
                name: "cart_header",
                schema: "bs_app");
        }
    }
}

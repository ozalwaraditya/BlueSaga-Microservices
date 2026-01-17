using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlueSaga.Services.CouponAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueIndexToMyEntityName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_coupons_coupon_name",
                schema: "bs_app",
                table: "coupons",
                column: "coupon_name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_coupons_coupon_name",
                schema: "bs_app",
                table: "coupons");
        }
    }
}

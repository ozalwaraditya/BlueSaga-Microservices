using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlueSaga.Services.AuthAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddNameToAspNetUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Name",
                schema: "bs",
                table: "AspNetUsers",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Name",
                schema: "bs",
                table: "AspNetUsers");
        }
    }
}

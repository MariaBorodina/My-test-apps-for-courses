using Microsoft.EntityFrameworkCore.Migrations;

namespace WebApp1.Migrations
{
    public partial class SeedFullImages : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Tales",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImageUrl",
                value: "/Images/baby-alpaca.jpg");

            migrationBuilder.UpdateData(
                table: "Tales",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImageUrl",
                value: "/Images/chicken.jpg");

            migrationBuilder.UpdateData(
                table: "Tales",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImageUrl",
                value: "/Images/husky-puppy.jpg");

            migrationBuilder.UpdateData(
                table: "Tales",
                keyColumn: "Id",
                keyValue: 4,
                column: "ImageUrl",
                value: "/Images/spitz-puppy.jpg");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Tales",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImageUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tales",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImageUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tales",
                keyColumn: "Id",
                keyValue: 3,
                column: "ImageUrl",
                value: null);

            migrationBuilder.UpdateData(
                table: "Tales",
                keyColumn: "Id",
                keyValue: 4,
                column: "ImageUrl",
                value: null);
        }
    }
}

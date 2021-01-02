using Microsoft.EntityFrameworkCore.Migrations;

namespace WebApp1.Migrations
{
    public partial class SeedDataAndAddCategoryIDField : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tales_Categories_CategoryId",
                table: "Tales");

            migrationBuilder.AlterColumn<int>(
                name: "CategoryId",
                table: "Tales",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[] { 1, "Slow and calming", "Sleeping" });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[] { 2, "About food", "Eating" });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[] { 3, "With game design", "Entertaining" });

            migrationBuilder.InsertData(
                table: "Tales",
                columns: new[] { "Id", "CategoryId", "ImageThumbnailUrl", "ImageUrl", "LongDescription", "Name", "Price", "ShortDescription" },
                values: new object[,]
                {
                    { 1, 1, "/Images/baby-alpaca-thumb.jpg", null, null, "Tale1", 0.2m, "tale 1 description" },
                    { 2, 2, "/Images/chicken-thumb.jpg", null, null, "Tale2", 1.3m, "tale 2 description" },
                    { 3, 2, "/Images/husky-puppy-thumb.jpg", null, null, "Tale3", 0.5m, "tale 3 description" },
                    { 4, 3, "/Images/spitz-puppy-thumb.jpg", null, null, "Tale4", 1.9m, "tale 4 description" }
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Tales_Categories_CategoryId",
                table: "Tales",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tales_Categories_CategoryId",
                table: "Tales");

            migrationBuilder.DeleteData(
                table: "Tales",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Tales",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Tales",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Tales",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.AlterColumn<int>(
                name: "CategoryId",
                table: "Tales",
                type: "int",
                nullable: true,
                oldClrType: typeof(int));

            migrationBuilder.AddForeignKey(
                name: "FK_Tales_Categories_CategoryId",
                table: "Tales",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CZ.CalZone.PL.Migrations
{
    /// <inheritdoc />
    public partial class DBResetRemote : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tblFood",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductBrand = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Calories = table.Column<double>(type: "float", nullable: false),
                    Protein = table.Column<double>(type: "float", nullable: false),
                    Carbs = table.Column<double>(type: "float", nullable: false),
                    Fats = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblFood_Id", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblUser",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Username = table.Column<string>(type: "varchar(25)", unicode: false, maxLength: 25, nullable: false),
                    Password = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblUser_Id", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblCustomer",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FirstName = table.Column<string>(type: "varchar(25)", unicode: false, maxLength: 25, nullable: false),
                    LastName = table.Column<string>(type: "varchar(25)", unicode: false, maxLength: 25, nullable: false),
                    Weight = table.Column<int>(type: "int", nullable: false),
                    Height = table.Column<int>(type: "int", nullable: false),
                    Gender = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Birthdate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Email = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Phone = table.Column<string>(type: "varchar(15)", unicode: false, maxLength: 15, nullable: false),
                    ActivityLevel = table.Column<int>(type: "int", nullable: false),
                    WeightGoal = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCustomer_Id", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblCustomer_tblUser_UserId",
                        column: x => x.UserId,
                        principalTable: "tblUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblEntry",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CustomerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FoodId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Meal = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblEntry_Id", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblEntry_tblCustomer_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "tblCustomer",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tblEntry_tblFood_FoodId",
                        column: x => x.FoodId,
                        principalTable: "tblFood",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "tblFood",
                columns: new[] { "Id", "Calories", "Carbs", "Description", "Fats", "ProductBrand", "Protein" },
                values: new object[,]
                {
                    { new Guid("121822db-c564-4ad2-b4ed-1321d275f42f"), 140.0, 8.0, "Greek Yogurt", 3.0, "Chobani", 20.0 },
                    { new Guid("414497af-3a26-4bae-9755-7237c4d070ff"), 280.0, 41.0, "Frozen Waffles", 9.0, "Eggo", 8.0 },
                    { new Guid("4dc0e585-007d-4ef5-b9e9-b934b5a2ac70"), 110.0, 23.0, "Honey Nut Cheerios", 2.0, "General Mills", 2.0 },
                    { new Guid("7299782e-7867-4e10-8d60-c9c49187fca2"), 280.0, 2.0, "Beef Hot Dogs", 25.0, "Oscar Mayer", 12.0 },
                    { new Guid("a9921b4e-def6-4aef-8b20-b4fe49b3ebdc"), 100.0, 15.0, "Other Food", 5.0, "Other", 5.0 }
                });

            migrationBuilder.InsertData(
                table: "tblUser",
                columns: new[] { "Id", "Password", "Username" },
                values: new object[,]
                {
                    { new Guid("0cc74943-d76e-4411-bf01-c97b2a543159"), "SerSsQZr2h4Sf2rgvRY3eNCFh+PpfZ7VjozJmXJGChw=", "bfoote" },
                    { new Guid("155cd130-7c1e-4f79-b511-28c96203547b"), "+X6doOO4efCp35ea4mCl9+E3HtsSfBhi1PhhmBFmzcE=", "Other" },
                    { new Guid("d727600a-76e1-4cbd-8090-b25504452476"), "jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=", "admin" },
                    { new Guid("d935828e-a455-4e19-8187-0213169aa071"), "EeN+N2JchX7TzmGBOj3ZXEKLIM6Ocnc0nN8YT/JTpjs=", "JordanJF" },
                    { new Guid("ee2ab640-a218-4225-9eb6-184c151c3ade"), "SerSsQZr2h4Sf2rgvRY3eNCFh+PpfZ7VjozJmXJGChw=", "smarin" }
                });

            migrationBuilder.InsertData(
                table: "tblCustomer",
                columns: new[] { "Id", "ActivityLevel", "Birthdate", "Email", "FirstName", "Gender", "Height", "LastName", "Phone", "UserId", "Weight", "WeightGoal" },
                values: new object[,]
                {
                    { new Guid("2667237c-3052-4086-85ef-e7d415ad89b7"), 2, new DateTime(1995, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "steve.marin@example.com", "Steve", "Male", 75, "Marin", "9205879797", new Guid("ee2ab640-a218-4225-9eb6-184c151c3ade"), 213, 1 },
                    { new Guid("462c054b-04f1-4f59-8ab2-0ad1aaa68f9e"), 2, new DateTime(1990, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "admin@admin.com", "admin", "Female", 70, "admin", "9209999999", new Guid("d727600a-76e1-4cbd-8090-b25504452476"), 180, 0 },
                    { new Guid("7f1f425c-a3d9-4e8a-839a-6e66b56108bf"), 2, new DateTime(2000, 7, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "jordan.fredericks@example.com", "Jordan", "Male", 69, "Fredericks", "9201234567", new Guid("d935828e-a455-4e19-8187-0213169aa071"), 224, 1 },
                    { new Guid("ed8e662d-978b-4821-9146-b730ac9fcefd"), 2, new DateTime(1990, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "other.other@example.com", "Other", "Female", 70, "Other", "9209876543", new Guid("0cc74943-d76e-4411-bf01-c97b2a543159"), 180, 0 }
                });

            migrationBuilder.InsertData(
                table: "tblEntry",
                columns: new[] { "Id", "CustomerId", "Date", "FoodId", "Meal", "Quantity" },
                values: new object[,]
                {
                    { new Guid("087b6ef5-60d0-46a2-8e48-519a06903fe3"), new Guid("2667237c-3052-4086-85ef-e7d415ad89b7"), new DateTime(2026, 9, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("4dc0e585-007d-4ef5-b9e9-b934b5a2ac70"), "Breakfast", 3 },
                    { new Guid("1adace5e-7a79-4596-9dfa-1e8b7947d675"), new Guid("2667237c-3052-4086-85ef-e7d415ad89b7"), new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("7299782e-7867-4e10-8d60-c9c49187fca2"), "Other", 2 },
                    { new Guid("49bf2a8b-50dd-46bd-991f-081aad8e10b5"), new Guid("7f1f425c-a3d9-4e8a-839a-6e66b56108bf"), new DateTime(2026, 9, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("121822db-c564-4ad2-b4ed-1321d275f42f"), "Lunch", 2 },
                    { new Guid("709207ec-a0e1-4c42-8e23-9a7586fb8b77"), new Guid("2667237c-3052-4086-85ef-e7d415ad89b7"), new DateTime(2026, 9, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("7299782e-7867-4e10-8d60-c9c49187fca2"), "Lunch", 1 },
                    { new Guid("96169c1b-4af7-47bf-bc90-cedb882e19df"), new Guid("462c054b-04f1-4f59-8ab2-0ad1aaa68f9e"), new DateTime(2026, 9, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("414497af-3a26-4bae-9755-7237c4d070ff"), "Breakfast", 2 },
                    { new Guid("98513340-0cae-41f5-af01-157ef45a807b"), new Guid("462c054b-04f1-4f59-8ab2-0ad1aaa68f9e"), new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("4dc0e585-007d-4ef5-b9e9-b934b5a2ac70"), "Dinner", 1 },
                    { new Guid("a6ffeee5-8e29-4a92-83d1-a150b59556b0"), new Guid("7f1f425c-a3d9-4e8a-839a-6e66b56108bf"), new DateTime(2026, 9, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("414497af-3a26-4bae-9755-7237c4d070ff"), "Breakfast", 1 },
                    { new Guid("d2006088-2806-4357-9032-51e36609e2d3"), new Guid("462c054b-04f1-4f59-8ab2-0ad1aaa68f9e"), new DateTime(2026, 9, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("121822db-c564-4ad2-b4ed-1321d275f42f"), "Snack", 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblCustomer_UserId",
                table: "tblCustomer",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_tblEntry_CustomerId",
                table: "tblEntry",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_tblEntry_FoodId",
                table: "tblEntry",
                column: "FoodId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblEntry");

            migrationBuilder.DropTable(
                name: "tblCustomer");

            migrationBuilder.DropTable(
                name: "tblFood");

            migrationBuilder.DropTable(
                name: "tblUser");
        }
    }
}

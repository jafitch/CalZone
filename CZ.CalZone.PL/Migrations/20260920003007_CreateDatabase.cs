using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CZ.CalZone.PL.Migrations
{
    /// <inheritdoc />
    public partial class CreateDb : Migration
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
                    Calories = table.Column<int>(type: "int", nullable: false),
                    Protein = table.Column<int>(type: "int", nullable: false),
                    Carbs = table.Column<int>(type: "int", nullable: false),
                    Fats = table.Column<int>(type: "int", nullable: false)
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
                    Birthdate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Email = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Phone = table.Column<string>(type: "varchar(15)", unicode: false, maxLength: 15, nullable: false),
                    ActivityLevel = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCustomer_Id", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblCustomer_tblUser_UserId",
                        column: x => x.UserId,
                        principalTable: "tblUser",
                        principalColumn: "Id");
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
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_tblEntry_tblFood_FoodId",
                        column: x => x.FoodId,
                        principalTable: "tblFood",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "tblFood",
                columns: new[] { "Id", "Calories", "Carbs", "Description", "Fats", "ProductBrand", "Protein" },
                values: new object[,]
                {
                    { new Guid("549c8657-45a9-442d-a2f3-1bf8f56fc113"), 280, 41, "Frozen Waffles", 9, "Eggo", 8 },
                    { new Guid("6ec465f0-dbf3-4739-8898-8a69cfddf28b"), 110, 23, "Honey Nut Cheerios", 2, "General Mills", 2 },
                    { new Guid("9366bba2-572d-4070-b7e2-75bc16212f9d"), 140, 8, "Greek Yogurt", 3, "Chobani", 20 },
                    { new Guid("9f74379c-0042-43ac-b0c9-19c870d5a242"), 280, 2, "Beef Hot Dogs", 25, "Oscar Mayer", 12 }
                });

            migrationBuilder.InsertData(
                table: "tblUser",
                columns: new[] { "Id", "Password", "Username" },
                values: new object[,]
                {
                    { new Guid("09b44c55-8aae-432c-b820-4eddc691d4f2"), "SerSsQZr2h4Sf2rgvRY3eNCFh+PpfZ7VjozJmXJGChw=", "smarin" },
                    { new Guid("1827b8df-f113-4eef-ab53-32ef792f00c2"), "+X6doOO4efCp35ea4mCl9+E3HtsSfBhi1PhhmBFmzcE=", "Other" },
                    { new Guid("40e0dc8d-a9c6-4555-83d3-7e5d1005ee48"), "EeN+N2JchX7TzmGBOj3ZXEKLIM6Ocnc0nN8YT/JTpjs=", "JordanJF" },
                    { new Guid("7c6cfd40-647d-4d82-b1d0-3ae46fcc9a89"), "jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=", "admin" },
                    { new Guid("d9535929-9953-4980-9ee0-5041311b78ce"), "SerSsQZr2h4Sf2rgvRY3eNCFh+PpfZ7VjozJmXJGChw=", "bfoote" }
                });

            migrationBuilder.InsertData(
                table: "tblCustomer",
                columns: new[] { "Id", "ActivityLevel", "Birthdate", "Email", "FirstName", "Height", "LastName", "Phone", "UserId", "Weight" },
                values: new object[,]
                {
                    { new Guid("5f552f5b-df87-43ed-b556-b395f6679d7b"), 2, new DateTime(1990, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "admin@admin.com", "admin", 70, "admin", "9209999999", new Guid("7c6cfd40-647d-4d82-b1d0-3ae46fcc9a89"), 180 },
                    { new Guid("a59bdf14-9ce6-4cf0-afb6-1fff123cbad1"), 2, new DateTime(2000, 7, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "jordan.fredericks@example.com", "Jordan", 69, "Fredericks", "9201234567", new Guid("40e0dc8d-a9c6-4555-83d3-7e5d1005ee48"), 224 },
                    { new Guid("b8ef7f2d-1bbb-424d-866c-0c3617a2e58b"), 2, new DateTime(1995, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "steve.marin@example.com", "Steve", 75, "Marin", "9205879797", new Guid("09b44c55-8aae-432c-b820-4eddc691d4f2"), 213 },
                    { new Guid("e57b9a6a-dfd1-48e6-949c-7d238663c60b"), 2, new DateTime(1990, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "other.other@example.com", "Other", 70, "Other", "9209876543", new Guid("d9535929-9953-4980-9ee0-5041311b78ce"), 180 }
                });

            migrationBuilder.InsertData(
                table: "tblEntry",
                columns: new[] { "Id", "CustomerId", "Date", "FoodId", "Meal", "Quantity" },
                values: new object[,]
                {
                    { new Guid("9347b457-1c34-40cb-ba61-45e0f10d82ce"), new Guid("b8ef7f2d-1bbb-424d-866c-0c3617a2e58b"), new DateTime(2026, 9, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("9f74379c-0042-43ac-b0c9-19c870d5a242"), "Lunch", 1 },
                    { new Guid("bb06b7f1-ef91-4e6d-ab88-60c2899225ea"), new Guid("b8ef7f2d-1bbb-424d-866c-0c3617a2e58b"), new DateTime(2026, 9, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("6ec465f0-dbf3-4739-8898-8a69cfddf28b"), "Breakfast", 3 },
                    { new Guid("dc85a796-234e-43b5-ada7-5ace2a12dfa4"), new Guid("5f552f5b-df87-43ed-b556-b395f6679d7b"), new DateTime(2026, 9, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("549c8657-45a9-442d-a2f3-1bf8f56fc113"), "Breakfast", 2 },
                    { new Guid("df441ce4-c8fc-46c3-9855-2af0ed2c541b"), new Guid("5f552f5b-df87-43ed-b556-b395f6679d7b"), new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("6ec465f0-dbf3-4739-8898-8a69cfddf28b"), "Dinner", 1 },
                    { new Guid("e784fb25-d93e-4da0-9219-4608060665c3"), new Guid("a59bdf14-9ce6-4cf0-afb6-1fff123cbad1"), new DateTime(2026, 9, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("549c8657-45a9-442d-a2f3-1bf8f56fc113"), "Breakfast", 1 },
                    { new Guid("eb400dfc-cebd-4399-a6ac-2b706a4adf09"), new Guid("5f552f5b-df87-43ed-b556-b395f6679d7b"), new DateTime(2026, 9, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("9366bba2-572d-4070-b7e2-75bc16212f9d"), "Snack", 1 },
                    { new Guid("faadc3c5-6d57-4abc-a256-ee44d5367ea4"), new Guid("a59bdf14-9ce6-4cf0-afb6-1fff123cbad1"), new DateTime(2026, 9, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("9366bba2-572d-4070-b7e2-75bc16212f9d"), "Lunch", 2 }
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

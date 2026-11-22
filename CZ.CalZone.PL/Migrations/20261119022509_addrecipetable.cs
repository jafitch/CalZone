using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CZ.CalZone.PL.Migrations
{
    /// <inheritdoc />
    public partial class addrecipetable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "tblCustomer",
                keyColumn: "Id",
                keyValue: new Guid("ed8e662d-978b-4821-9146-b730ac9fcefd"));

            migrationBuilder.DeleteData(
                table: "tblEntry",
                keyColumn: "Id",
                keyValue: new Guid("087b6ef5-60d0-46a2-8e48-519a06903fe3"));

            migrationBuilder.DeleteData(
                table: "tblEntry",
                keyColumn: "Id",
                keyValue: new Guid("1adace5e-7a79-4596-9dfa-1e8b7947d675"));

            migrationBuilder.DeleteData(
                table: "tblEntry",
                keyColumn: "Id",
                keyValue: new Guid("49bf2a8b-50dd-46bd-991f-081aad8e10b5"));

            migrationBuilder.DeleteData(
                table: "tblEntry",
                keyColumn: "Id",
                keyValue: new Guid("709207ec-a0e1-4c42-8e23-9a7586fb8b77"));

            migrationBuilder.DeleteData(
                table: "tblEntry",
                keyColumn: "Id",
                keyValue: new Guid("96169c1b-4af7-47bf-bc90-cedb882e19df"));

            migrationBuilder.DeleteData(
                table: "tblEntry",
                keyColumn: "Id",
                keyValue: new Guid("98513340-0cae-41f5-af01-157ef45a807b"));

            migrationBuilder.DeleteData(
                table: "tblEntry",
                keyColumn: "Id",
                keyValue: new Guid("a6ffeee5-8e29-4a92-83d1-a150b59556b0"));

            migrationBuilder.DeleteData(
                table: "tblEntry",
                keyColumn: "Id",
                keyValue: new Guid("d2006088-2806-4357-9032-51e36609e2d3"));

            migrationBuilder.DeleteData(
                table: "tblFood",
                keyColumn: "Id",
                keyValue: new Guid("a9921b4e-def6-4aef-8b20-b4fe49b3ebdc"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("155cd130-7c1e-4f79-b511-28c96203547b"));

            migrationBuilder.DeleteData(
                table: "tblCustomer",
                keyColumn: "Id",
                keyValue: new Guid("2667237c-3052-4086-85ef-e7d415ad89b7"));

            migrationBuilder.DeleteData(
                table: "tblCustomer",
                keyColumn: "Id",
                keyValue: new Guid("462c054b-04f1-4f59-8ab2-0ad1aaa68f9e"));

            migrationBuilder.DeleteData(
                table: "tblCustomer",
                keyColumn: "Id",
                keyValue: new Guid("7f1f425c-a3d9-4e8a-839a-6e66b56108bf"));

            migrationBuilder.DeleteData(
                table: "tblFood",
                keyColumn: "Id",
                keyValue: new Guid("121822db-c564-4ad2-b4ed-1321d275f42f"));

            migrationBuilder.DeleteData(
                table: "tblFood",
                keyColumn: "Id",
                keyValue: new Guid("414497af-3a26-4bae-9755-7237c4d070ff"));

            migrationBuilder.DeleteData(
                table: "tblFood",
                keyColumn: "Id",
                keyValue: new Guid("4dc0e585-007d-4ef5-b9e9-b934b5a2ac70"));

            migrationBuilder.DeleteData(
                table: "tblFood",
                keyColumn: "Id",
                keyValue: new Guid("7299782e-7867-4e10-8d60-c9c49187fca2"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("0cc74943-d76e-4411-bf01-c97b2a543159"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("d727600a-76e1-4cbd-8090-b25504452476"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("d935828e-a455-4e19-8187-0213169aa071"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("ee2ab640-a218-4225-9eb6-184c151c3ade"));

            migrationBuilder.CreateTable(
                name: "tblRecipes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Url = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblRecipe_Id", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblRecipe_tblUser_UserId",
                        column: x => x.UserId,
                        principalTable: "tblUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "tblFood",
                columns: new[] { "Id", "Calories", "Carbs", "Description", "Fats", "ProductBrand", "Protein" },
                values: new object[,]
                {
                    { new Guid("198667f4-d27f-4aa7-977d-9ea5f91bf73a"), 100.0, 15.0, "Other Food", 5.0, "Other", 5.0 },
                    { new Guid("98d75675-3d33-4928-9a7e-c51532860b6b"), 280.0, 2.0, "Beef Hot Dogs", 25.0, "Oscar Mayer", 12.0 },
                    { new Guid("b705c595-892d-45a7-9a41-9eb5635a3784"), 140.0, 8.0, "Greek Yogurt", 3.0, "Chobani", 20.0 },
                    { new Guid("bf15f9ae-936b-4c32-a746-27996ced6a54"), 280.0, 41.0, "Frozen Waffles", 9.0, "Eggo", 8.0 },
                    { new Guid("dd15a678-a684-48a1-a2d8-aa5eed0faaee"), 110.0, 23.0, "Honey Nut Cheerios", 2.0, "General Mills", 2.0 }
                });

            migrationBuilder.InsertData(
                table: "tblUser",
                columns: new[] { "Id", "Password", "Username" },
                values: new object[,]
                {
                    { new Guid("438e2e6f-ec1b-4aab-a033-a4179ce2f562"), "EeN+N2JchX7TzmGBOj3ZXEKLIM6Ocnc0nN8YT/JTpjs=", "JordanJF" },
                    { new Guid("45c8821b-f5e4-424e-8e2b-948d0789a302"), "jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=", "admin" },
                    { new Guid("642af0e3-4f5c-44c8-b499-aa4b01ce1103"), "+X6doOO4efCp35ea4mCl9+E3HtsSfBhi1PhhmBFmzcE=", "Other" },
                    { new Guid("892c796c-5ef9-4c5c-975b-674fb338375b"), "SerSsQZr2h4Sf2rgvRY3eNCFh+PpfZ7VjozJmXJGChw=", "bfoote" },
                    { new Guid("bfcd5613-0fea-4aae-bf83-32cdff2c3ff8"), "SerSsQZr2h4Sf2rgvRY3eNCFh+PpfZ7VjozJmXJGChw=", "smarin" }
                });

            migrationBuilder.InsertData(
                table: "tblCustomer",
                columns: new[] { "Id", "ActivityLevel", "Birthdate", "Email", "FirstName", "Gender", "Height", "LastName", "Phone", "UserId", "Weight", "WeightGoal" },
                values: new object[,]
                {
                    { new Guid("0854e25a-b98c-4234-9952-a721e143fc13"), 2, new DateTime(1995, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "steve.marin@example.com", "Steve", "Male", 75, "Marin", "9205879797", new Guid("bfcd5613-0fea-4aae-bf83-32cdff2c3ff8"), 213, 1 },
                    { new Guid("088027a7-fbf5-4782-a11a-fa2aa968716c"), 2, new DateTime(2000, 7, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "jordan.fredericks@example.com", "Jordan", "Male", 69, "Fredericks", "9201234567", new Guid("438e2e6f-ec1b-4aab-a033-a4179ce2f562"), 224, 1 },
                    { new Guid("8d0b54f2-6493-4c2a-a928-4dcc83e78db6"), 2, new DateTime(1990, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "other.other@example.com", "Other", "Female", 70, "Other", "9209876543", new Guid("892c796c-5ef9-4c5c-975b-674fb338375b"), 180, 0 },
                    { new Guid("f0c6b95b-b3eb-4247-85ea-39d154b1de12"), 2, new DateTime(1990, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "admin@admin.com", "admin", "Female", 70, "admin", "9209999999", new Guid("45c8821b-f5e4-424e-8e2b-948d0789a302"), 180, 0 }
                });

            migrationBuilder.InsertData(
                table: "tblRecipes",
                columns: new[] { "Id", "Description", "Title", "Url", "UserId" },
                values: new object[,]
                {
                    { new Guid("179a6e2c-1bd1-45f9-bc2b-af03d6c0163f"), "All the flavor of a classic sesame chicken without the guilt.", "Skinny Sesame Chicken", "https://cookingmadehealthy.com/skinny-sesame-chicken/", new Guid("438e2e6f-ec1b-4aab-a033-a4179ce2f562") },
                    { new Guid("a3e81c96-3a8b-46c4-a206-d5e530852cde"), "Other Recipe Description", "Other", "https://www.example.com/other-recipe", new Guid("642af0e3-4f5c-44c8-b499-aa4b01ce1103") },
                    { new Guid("ba3394b4-2d94-4099-8c65-bc1845370756"), "21 dinner ideas for 500 calories or less.", "Low Calorie Dinners", "https://www.eatingwell.com/gallery/7826527/500-calorie-beef-dinner-recipes/", new Guid("bfcd5613-0fea-4aae-bf83-32cdff2c3ff8") },
                    { new Guid("dec5127c-6be9-4206-90bc-e65b2a5ef41d"), "A classic Italian pasta dish with rich meat sauce.", "Spaghetti", "https://www.inspiredtaste.net/38940/spaghetti-with-meat-sauce-recipe/", new Guid("45c8821b-f5e4-424e-8e2b-948d0789a302") },
                    { new Guid("e9a8618c-dc10-4f33-a754-4d12e8fb8c46"), "A rich cheesecake for that late night craving", "Low Cal Cheesecake", "https://thebigmansworld.com/healthy-cheesecake/", new Guid("892c796c-5ef9-4c5c-975b-674fb338375b") }
                });

            migrationBuilder.InsertData(
                table: "tblEntry",
                columns: new[] { "Id", "CustomerId", "Date", "FoodId", "Meal", "Quantity" },
                values: new object[,]
                {
                    { new Guid("045b20fc-4a3f-462c-9a47-6b81418ccf53"), new Guid("0854e25a-b98c-4234-9952-a721e143fc13"), new DateTime(2026, 9, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("dd15a678-a684-48a1-a2d8-aa5eed0faaee"), "Breakfast", 3 },
                    { new Guid("455300e5-70fc-41bd-8ecd-4aef6dacc286"), new Guid("088027a7-fbf5-4782-a11a-fa2aa968716c"), new DateTime(2026, 9, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("bf15f9ae-936b-4c32-a746-27996ced6a54"), "Breakfast", 1 },
                    { new Guid("4ccc3ae7-f8d1-4a13-8140-a9406f110365"), new Guid("f0c6b95b-b3eb-4247-85ea-39d154b1de12"), new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("dd15a678-a684-48a1-a2d8-aa5eed0faaee"), "Dinner", 1 },
                    { new Guid("68fa3ebc-ba61-4834-98ea-2c060a37ba23"), new Guid("0854e25a-b98c-4234-9952-a721e143fc13"), new DateTime(2026, 9, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("98d75675-3d33-4928-9a7e-c51532860b6b"), "Lunch", 1 },
                    { new Guid("84df0459-b410-40da-b531-a9ad4e58ba90"), new Guid("088027a7-fbf5-4782-a11a-fa2aa968716c"), new DateTime(2026, 9, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("b705c595-892d-45a7-9a41-9eb5635a3784"), "Lunch", 2 },
                    { new Guid("91efc791-9a9b-4a5e-bbd9-e1d2352ffe09"), new Guid("f0c6b95b-b3eb-4247-85ea-39d154b1de12"), new DateTime(2026, 9, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("bf15f9ae-936b-4c32-a746-27996ced6a54"), "Breakfast", 2 },
                    { new Guid("9f70a5d2-9251-41bc-8c0b-bb45172650f9"), new Guid("f0c6b95b-b3eb-4247-85ea-39d154b1de12"), new DateTime(2026, 9, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("b705c595-892d-45a7-9a41-9eb5635a3784"), "Snack", 1 },
                    { new Guid("a1686b7a-3dc7-428d-8168-1f1fd0613797"), new Guid("0854e25a-b98c-4234-9952-a721e143fc13"), new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("98d75675-3d33-4928-9a7e-c51532860b6b"), "Other", 2 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblRecipes_UserId",
                table: "tblRecipes",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblRecipes");

            migrationBuilder.DeleteData(
                table: "tblCustomer",
                keyColumn: "Id",
                keyValue: new Guid("8d0b54f2-6493-4c2a-a928-4dcc83e78db6"));

            migrationBuilder.DeleteData(
                table: "tblEntry",
                keyColumn: "Id",
                keyValue: new Guid("045b20fc-4a3f-462c-9a47-6b81418ccf53"));

            migrationBuilder.DeleteData(
                table: "tblEntry",
                keyColumn: "Id",
                keyValue: new Guid("455300e5-70fc-41bd-8ecd-4aef6dacc286"));

            migrationBuilder.DeleteData(
                table: "tblEntry",
                keyColumn: "Id",
                keyValue: new Guid("4ccc3ae7-f8d1-4a13-8140-a9406f110365"));

            migrationBuilder.DeleteData(
                table: "tblEntry",
                keyColumn: "Id",
                keyValue: new Guid("68fa3ebc-ba61-4834-98ea-2c060a37ba23"));

            migrationBuilder.DeleteData(
                table: "tblEntry",
                keyColumn: "Id",
                keyValue: new Guid("84df0459-b410-40da-b531-a9ad4e58ba90"));

            migrationBuilder.DeleteData(
                table: "tblEntry",
                keyColumn: "Id",
                keyValue: new Guid("91efc791-9a9b-4a5e-bbd9-e1d2352ffe09"));

            migrationBuilder.DeleteData(
                table: "tblEntry",
                keyColumn: "Id",
                keyValue: new Guid("9f70a5d2-9251-41bc-8c0b-bb45172650f9"));

            migrationBuilder.DeleteData(
                table: "tblEntry",
                keyColumn: "Id",
                keyValue: new Guid("a1686b7a-3dc7-428d-8168-1f1fd0613797"));

            migrationBuilder.DeleteData(
                table: "tblFood",
                keyColumn: "Id",
                keyValue: new Guid("198667f4-d27f-4aa7-977d-9ea5f91bf73a"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("642af0e3-4f5c-44c8-b499-aa4b01ce1103"));

            migrationBuilder.DeleteData(
                table: "tblCustomer",
                keyColumn: "Id",
                keyValue: new Guid("0854e25a-b98c-4234-9952-a721e143fc13"));

            migrationBuilder.DeleteData(
                table: "tblCustomer",
                keyColumn: "Id",
                keyValue: new Guid("088027a7-fbf5-4782-a11a-fa2aa968716c"));

            migrationBuilder.DeleteData(
                table: "tblCustomer",
                keyColumn: "Id",
                keyValue: new Guid("f0c6b95b-b3eb-4247-85ea-39d154b1de12"));

            migrationBuilder.DeleteData(
                table: "tblFood",
                keyColumn: "Id",
                keyValue: new Guid("98d75675-3d33-4928-9a7e-c51532860b6b"));

            migrationBuilder.DeleteData(
                table: "tblFood",
                keyColumn: "Id",
                keyValue: new Guid("b705c595-892d-45a7-9a41-9eb5635a3784"));

            migrationBuilder.DeleteData(
                table: "tblFood",
                keyColumn: "Id",
                keyValue: new Guid("bf15f9ae-936b-4c32-a746-27996ced6a54"));

            migrationBuilder.DeleteData(
                table: "tblFood",
                keyColumn: "Id",
                keyValue: new Guid("dd15a678-a684-48a1-a2d8-aa5eed0faaee"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("892c796c-5ef9-4c5c-975b-674fb338375b"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("438e2e6f-ec1b-4aab-a033-a4179ce2f562"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("45c8821b-f5e4-424e-8e2b-948d0789a302"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("bfcd5613-0fea-4aae-bf83-32cdff2c3ff8"));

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
        }
    }
}

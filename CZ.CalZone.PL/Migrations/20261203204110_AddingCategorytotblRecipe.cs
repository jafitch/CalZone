using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CZ.CalZone.PL.Migrations
{
    /// <inheritdoc />
    public partial class AddingCategorytotblRecipe : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
                table: "tblRecipes",
                keyColumn: "Id",
                keyValue: new Guid("179a6e2c-1bd1-45f9-bc2b-af03d6c0163f"));

            migrationBuilder.DeleteData(
                table: "tblRecipes",
                keyColumn: "Id",
                keyValue: new Guid("a3e81c96-3a8b-46c4-a206-d5e530852cde"));

            migrationBuilder.DeleteData(
                table: "tblRecipes",
                keyColumn: "Id",
                keyValue: new Guid("ba3394b4-2d94-4099-8c65-bc1845370756"));

            migrationBuilder.DeleteData(
                table: "tblRecipes",
                keyColumn: "Id",
                keyValue: new Guid("dec5127c-6be9-4206-90bc-e65b2a5ef41d"));

            migrationBuilder.DeleteData(
                table: "tblRecipes",
                keyColumn: "Id",
                keyValue: new Guid("e9a8618c-dc10-4f33-a754-4d12e8fb8c46"));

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
                keyValue: new Guid("642af0e3-4f5c-44c8-b499-aa4b01ce1103"));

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

            migrationBuilder.AddColumn<int>(
                name: "Category",
                table: "tblRecipes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.InsertData(
                table: "tblFood",
                columns: new[] { "Id", "Calories", "Carbs", "Description", "Fats", "ProductBrand", "Protein" },
                values: new object[,]
                {
                    { new Guid("3fb9ffff-0691-4459-bf20-3a3c7254de33"), 100.0, 15.0, "Other Food", 5.0, "Other", 5.0 },
                    { new Guid("975135ec-ce80-467d-98a8-a21bbac09def"), 110.0, 23.0, "Honey Nut Cheerios", 2.0, "General Mills", 2.0 },
                    { new Guid("c8a2792a-1f0e-4388-ba78-082e8f95d07b"), 280.0, 2.0, "Beef Hot Dogs", 25.0, "Oscar Mayer", 12.0 },
                    { new Guid("cc1d34e4-d1fb-42db-9ac9-9d11134cbbf6"), 140.0, 8.0, "Greek Yogurt", 3.0, "Chobani", 20.0 },
                    { new Guid("e55aa4e9-7fba-4e5a-841b-9d8ce9b619f2"), 280.0, 41.0, "Frozen Waffles", 9.0, "Eggo", 8.0 }
                });

            migrationBuilder.InsertData(
                table: "tblUser",
                columns: new[] { "Id", "Password", "Username" },
                values: new object[,]
                {
                    { new Guid("19d16af5-5627-4368-ae1c-f74cef38a5e1"), "EeN+N2JchX7TzmGBOj3ZXEKLIM6Ocnc0nN8YT/JTpjs=", "JordanJF" },
                    { new Guid("1baf09f1-38a3-4be0-9869-1d4a3609a860"), "+X6doOO4efCp35ea4mCl9+E3HtsSfBhi1PhhmBFmzcE=", "Other" },
                    { new Guid("73b437f7-b46c-4847-bc0c-4f7764829a44"), "jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=", "admin" },
                    { new Guid("fab2fa13-8ca3-45c6-8936-a597d6a03004"), "SerSsQZr2h4Sf2rgvRY3eNCFh+PpfZ7VjozJmXJGChw=", "bfoote" },
                    { new Guid("ff9f6c56-21e1-44d4-b74b-5c32311a1fd5"), "SerSsQZr2h4Sf2rgvRY3eNCFh+PpfZ7VjozJmXJGChw=", "smarin" }
                });

            migrationBuilder.InsertData(
                table: "tblCustomer",
                columns: new[] { "Id", "ActivityLevel", "Birthdate", "Email", "FirstName", "Gender", "Height", "LastName", "Phone", "UserId", "Weight", "WeightGoal" },
                values: new object[,]
                {
                    { new Guid("4c19bace-6586-4282-9863-80823adf7b1d"), 2, new DateTime(2000, 7, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "jordan.fredericks@example.com", "Jordan", "Male", 69, "Fredericks", "9201234567", new Guid("19d16af5-5627-4368-ae1c-f74cef38a5e1"), 224, 1 },
                    { new Guid("9116b86b-e503-4306-8d4d-6f9c510e0a42"), 2, new DateTime(1990, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "other.other@example.com", "Other", "Female", 70, "Other", "9209876543", new Guid("fab2fa13-8ca3-45c6-8936-a597d6a03004"), 180, 0 },
                    { new Guid("aacc04a7-33c8-4909-a568-a22d74425a3b"), 2, new DateTime(1995, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "steve.marin@example.com", "Steve", "Male", 75, "Marin", "9205879797", new Guid("ff9f6c56-21e1-44d4-b74b-5c32311a1fd5"), 213, 1 },
                    { new Guid("c4f215e6-0f01-4ac4-ae43-8499733aeae1"), 2, new DateTime(1990, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "admin@admin.com", "admin", "Female", 70, "admin", "9209999999", new Guid("73b437f7-b46c-4847-bc0c-4f7764829a44"), 180, 0 }
                });

            migrationBuilder.InsertData(
                table: "tblRecipes",
                columns: new[] { "Id", "Category", "Description", "Title", "Url", "UserId" },
                values: new object[,]
                {
                    { new Guid("6ea1fe25-8141-4eec-9b52-c398f019a01c"), 3, "A classic Italian pasta dish with rich meat sauce.", "Spaghetti", "https://www.inspiredtaste.net/38940/spaghetti-with-meat-sauce-recipe/", new Guid("73b437f7-b46c-4847-bc0c-4f7764829a44") },
                    { new Guid("9926cb71-2782-43f3-9ee1-509fc0d8d3d3"), 3, "21 dinner ideas for 500 calories or less.", "Low Calorie Dinners", "https://www.eatingwell.com/gallery/7826527/500-calorie-beef-dinner-recipes/", new Guid("ff9f6c56-21e1-44d4-b74b-5c32311a1fd5") },
                    { new Guid("a41252c3-f451-4fde-98d7-863814b1b3d3"), 6, "A rich cheesecake for that late night craving", "Low Cal Cheesecake", "https://thebigmansworld.com/healthy-cheesecake/", new Guid("fab2fa13-8ca3-45c6-8936-a597d6a03004") },
                    { new Guid("f04120b1-b85b-4189-b6ef-f0975a63b434"), 9, "Other Recipe Description", "Other", "https://www.example.com/other-recipe", new Guid("1baf09f1-38a3-4be0-9869-1d4a3609a860") },
                    { new Guid("fb240cf9-5fb8-4e6b-92dd-89c10a8b21c4"), 3, "All the flavor of a classic sesame chicken without the guilt.", "Skinny Sesame Chicken", "https://cookingmadehealthy.com/skinny-sesame-chicken/", new Guid("19d16af5-5627-4368-ae1c-f74cef38a5e1") }
                });

            migrationBuilder.InsertData(
                table: "tblEntry",
                columns: new[] { "Id", "CustomerId", "Date", "FoodId", "Meal", "Quantity" },
                values: new object[,]
                {
                    { new Guid("0d74b333-61e9-4269-861b-b8568990b52b"), new Guid("c4f215e6-0f01-4ac4-ae43-8499733aeae1"), new DateTime(2026, 9, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("e55aa4e9-7fba-4e5a-841b-9d8ce9b619f2"), "Breakfast", 2 },
                    { new Guid("132203c5-4d9e-43e4-a3f7-6c20b4c26d43"), new Guid("c4f215e6-0f01-4ac4-ae43-8499733aeae1"), new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("975135ec-ce80-467d-98a8-a21bbac09def"), "Dinner", 1 },
                    { new Guid("1c82f388-c991-400f-854a-104a8b1c96f1"), new Guid("c4f215e6-0f01-4ac4-ae43-8499733aeae1"), new DateTime(2026, 9, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("cc1d34e4-d1fb-42db-9ac9-9d11134cbbf6"), "Snack", 1 },
                    { new Guid("23178bea-353d-49ce-8c23-80edcf70f9c6"), new Guid("4c19bace-6586-4282-9863-80823adf7b1d"), new DateTime(2026, 9, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("e55aa4e9-7fba-4e5a-841b-9d8ce9b619f2"), "Breakfast", 1 },
                    { new Guid("7fec9cdd-90d8-481b-95d5-2964f4d7c1e4"), new Guid("aacc04a7-33c8-4909-a568-a22d74425a3b"), new DateTime(2026, 9, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("975135ec-ce80-467d-98a8-a21bbac09def"), "Breakfast", 3 },
                    { new Guid("88cb1069-366e-464e-9aef-16a92f28ad72"), new Guid("4c19bace-6586-4282-9863-80823adf7b1d"), new DateTime(2026, 9, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("cc1d34e4-d1fb-42db-9ac9-9d11134cbbf6"), "Lunch", 2 },
                    { new Guid("c5dbca59-5cf8-4fc5-bdd6-5275824607a0"), new Guid("aacc04a7-33c8-4909-a568-a22d74425a3b"), new DateTime(2026, 9, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("c8a2792a-1f0e-4388-ba78-082e8f95d07b"), "Lunch", 1 },
                    { new Guid("d7eba67c-c27e-4fd2-b66d-c66ab4656206"), new Guid("aacc04a7-33c8-4909-a568-a22d74425a3b"), new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("c8a2792a-1f0e-4388-ba78-082e8f95d07b"), "Other", 2 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "tblCustomer",
                keyColumn: "Id",
                keyValue: new Guid("9116b86b-e503-4306-8d4d-6f9c510e0a42"));

            migrationBuilder.DeleteData(
                table: "tblEntry",
                keyColumn: "Id",
                keyValue: new Guid("0d74b333-61e9-4269-861b-b8568990b52b"));

            migrationBuilder.DeleteData(
                table: "tblEntry",
                keyColumn: "Id",
                keyValue: new Guid("132203c5-4d9e-43e4-a3f7-6c20b4c26d43"));

            migrationBuilder.DeleteData(
                table: "tblEntry",
                keyColumn: "Id",
                keyValue: new Guid("1c82f388-c991-400f-854a-104a8b1c96f1"));

            migrationBuilder.DeleteData(
                table: "tblEntry",
                keyColumn: "Id",
                keyValue: new Guid("23178bea-353d-49ce-8c23-80edcf70f9c6"));

            migrationBuilder.DeleteData(
                table: "tblEntry",
                keyColumn: "Id",
                keyValue: new Guid("7fec9cdd-90d8-481b-95d5-2964f4d7c1e4"));

            migrationBuilder.DeleteData(
                table: "tblEntry",
                keyColumn: "Id",
                keyValue: new Guid("88cb1069-366e-464e-9aef-16a92f28ad72"));

            migrationBuilder.DeleteData(
                table: "tblEntry",
                keyColumn: "Id",
                keyValue: new Guid("c5dbca59-5cf8-4fc5-bdd6-5275824607a0"));

            migrationBuilder.DeleteData(
                table: "tblEntry",
                keyColumn: "Id",
                keyValue: new Guid("d7eba67c-c27e-4fd2-b66d-c66ab4656206"));

            migrationBuilder.DeleteData(
                table: "tblFood",
                keyColumn: "Id",
                keyValue: new Guid("3fb9ffff-0691-4459-bf20-3a3c7254de33"));

            migrationBuilder.DeleteData(
                table: "tblRecipes",
                keyColumn: "Id",
                keyValue: new Guid("6ea1fe25-8141-4eec-9b52-c398f019a01c"));

            migrationBuilder.DeleteData(
                table: "tblRecipes",
                keyColumn: "Id",
                keyValue: new Guid("9926cb71-2782-43f3-9ee1-509fc0d8d3d3"));

            migrationBuilder.DeleteData(
                table: "tblRecipes",
                keyColumn: "Id",
                keyValue: new Guid("a41252c3-f451-4fde-98d7-863814b1b3d3"));

            migrationBuilder.DeleteData(
                table: "tblRecipes",
                keyColumn: "Id",
                keyValue: new Guid("f04120b1-b85b-4189-b6ef-f0975a63b434"));

            migrationBuilder.DeleteData(
                table: "tblRecipes",
                keyColumn: "Id",
                keyValue: new Guid("fb240cf9-5fb8-4e6b-92dd-89c10a8b21c4"));

            migrationBuilder.DeleteData(
                table: "tblCustomer",
                keyColumn: "Id",
                keyValue: new Guid("4c19bace-6586-4282-9863-80823adf7b1d"));

            migrationBuilder.DeleteData(
                table: "tblCustomer",
                keyColumn: "Id",
                keyValue: new Guid("aacc04a7-33c8-4909-a568-a22d74425a3b"));

            migrationBuilder.DeleteData(
                table: "tblCustomer",
                keyColumn: "Id",
                keyValue: new Guid("c4f215e6-0f01-4ac4-ae43-8499733aeae1"));

            migrationBuilder.DeleteData(
                table: "tblFood",
                keyColumn: "Id",
                keyValue: new Guid("975135ec-ce80-467d-98a8-a21bbac09def"));

            migrationBuilder.DeleteData(
                table: "tblFood",
                keyColumn: "Id",
                keyValue: new Guid("c8a2792a-1f0e-4388-ba78-082e8f95d07b"));

            migrationBuilder.DeleteData(
                table: "tblFood",
                keyColumn: "Id",
                keyValue: new Guid("cc1d34e4-d1fb-42db-9ac9-9d11134cbbf6"));

            migrationBuilder.DeleteData(
                table: "tblFood",
                keyColumn: "Id",
                keyValue: new Guid("e55aa4e9-7fba-4e5a-841b-9d8ce9b619f2"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("1baf09f1-38a3-4be0-9869-1d4a3609a860"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("fab2fa13-8ca3-45c6-8936-a597d6a03004"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("19d16af5-5627-4368-ae1c-f74cef38a5e1"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("73b437f7-b46c-4847-bc0c-4f7764829a44"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("ff9f6c56-21e1-44d4-b74b-5c32311a1fd5"));

            migrationBuilder.DropColumn(
                name: "Category",
                table: "tblRecipes");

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
        }
    }
}

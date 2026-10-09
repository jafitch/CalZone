using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CZ.CalZone.PL.Migrations
{
    /// <inheritdoc />
    public partial class AddGenderColumnAndData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "tblCustomer",
                keyColumn: "Id",
                keyValue: new Guid("e41c9bfa-a356-4160-9bc8-4847813d4e17"));

            migrationBuilder.DeleteData(
                table: "tblEntry",
                keyColumn: "Id",
                keyValue: new Guid("1e41efff-b726-41a5-9e59-c6606a219101"));

            migrationBuilder.DeleteData(
                table: "tblEntry",
                keyColumn: "Id",
                keyValue: new Guid("5032ac9c-e9ef-4fa3-b342-5def1e9cb9e0"));

            migrationBuilder.DeleteData(
                table: "tblEntry",
                keyColumn: "Id",
                keyValue: new Guid("803bde8a-d9c6-41f0-aa3a-318f4518a5bb"));

            migrationBuilder.DeleteData(
                table: "tblEntry",
                keyColumn: "Id",
                keyValue: new Guid("85a733ac-62e8-410c-aee7-f0c1937cc078"));

            migrationBuilder.DeleteData(
                table: "tblEntry",
                keyColumn: "Id",
                keyValue: new Guid("87ccded9-275d-4264-9d20-598a55600d30"));

            migrationBuilder.DeleteData(
                table: "tblEntry",
                keyColumn: "Id",
                keyValue: new Guid("8a72783f-a8c9-46d5-8ea5-8ca4f57b15b3"));

            migrationBuilder.DeleteData(
                table: "tblEntry",
                keyColumn: "Id",
                keyValue: new Guid("a60fecd3-5dd6-4cb1-999c-c80803b9302a"));

            migrationBuilder.DeleteData(
                table: "tblEntry",
                keyColumn: "Id",
                keyValue: new Guid("b9b91c94-4b4d-43ae-87c7-6b775029cc31"));

            migrationBuilder.DeleteData(
                table: "tblFood",
                keyColumn: "Id",
                keyValue: new Guid("7fefcaf2-4dd4-4eea-aef5-daf03816a85a"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("d3c088cc-f2d6-45ca-a444-c7b83652a01e"));

            migrationBuilder.DeleteData(
                table: "tblCustomer",
                keyColumn: "Id",
                keyValue: new Guid("38cc7482-13c2-4220-9d5c-d16b458cf2be"));

            migrationBuilder.DeleteData(
                table: "tblCustomer",
                keyColumn: "Id",
                keyValue: new Guid("47efdb7b-8fc1-46c8-87b1-264a2abb2e63"));

            migrationBuilder.DeleteData(
                table: "tblCustomer",
                keyColumn: "Id",
                keyValue: new Guid("564e7e13-5166-4501-872b-9a2c7f3ec3c7"));

            migrationBuilder.DeleteData(
                table: "tblFood",
                keyColumn: "Id",
                keyValue: new Guid("badf967a-f382-4635-8ca1-462edb6818e8"));

            migrationBuilder.DeleteData(
                table: "tblFood",
                keyColumn: "Id",
                keyValue: new Guid("c1967e05-9824-4edf-ba12-baa66925052f"));

            migrationBuilder.DeleteData(
                table: "tblFood",
                keyColumn: "Id",
                keyValue: new Guid("c4b4382e-425b-4e8f-9a66-1bc42dba4664"));

            migrationBuilder.DeleteData(
                table: "tblFood",
                keyColumn: "Id",
                keyValue: new Guid("ff5548a0-e112-4597-8891-4cd30f2ed45d"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("4fcff4b7-e867-4846-94b8-619d598f237e"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("6390d7fc-cf61-43d2-b04e-3db594b28018"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("65a5de73-8eb7-4529-9ab9-8ee1badda816"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("6716e409-59a0-4aa7-b7e5-896ba7af672e"));

            migrationBuilder.AddColumn<string>(
                name: "Gender",
                table: "tblCustomer",
                type: "varchar(50)",
                unicode: false,
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.InsertData(
                table: "tblFood",
                columns: new[] { "Id", "Calories", "Carbs", "Description", "Fats", "ProductBrand", "Protein" },
                values: new object[,]
                {
                    { new Guid("22a1fcfd-2a9e-4f26-8e68-c4ef9d544fe5"), 140, 8, "Greek Yogurt", 3, "Chobani", 20 },
                    { new Guid("60ea345e-9222-4df9-aff9-4dc6393e58b8"), 280, 41, "Frozen Waffles", 9, "Eggo", 8 },
                    { new Guid("a1c50a2d-613a-4bbd-9951-ed9f59ddc7c4"), 280, 2, "Beef Hot Dogs", 25, "Oscar Mayer", 12 },
                    { new Guid("a488329b-0fe9-40d3-b02b-5c2b39ff0a6c"), 110, 23, "Honey Nut Cheerios", 2, "General Mills", 2 },
                    { new Guid("c639120f-2088-4a65-9a50-d7e31c428ea6"), 100, 15, "Other Food", 5, "Other", 5 }
                });

            migrationBuilder.InsertData(
                table: "tblUser",
                columns: new[] { "Id", "Password", "Username" },
                values: new object[,]
                {
                    { new Guid("18344cff-6223-4120-8884-b25d77f8be14"), "SerSsQZr2h4Sf2rgvRY3eNCFh+PpfZ7VjozJmXJGChw=", "smarin" },
                    { new Guid("4ba02102-28d8-42d0-b2c8-c4de537b7f71"), "+X6doOO4efCp35ea4mCl9+E3HtsSfBhi1PhhmBFmzcE=", "Other" },
                    { new Guid("628d57e0-ff9a-4ce1-80af-c7e1c289b438"), "jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=", "admin" },
                    { new Guid("692e20a1-bf1c-4e13-968f-317ed89acf6f"), "EeN+N2JchX7TzmGBOj3ZXEKLIM6Ocnc0nN8YT/JTpjs=", "JordanJF" },
                    { new Guid("74e299e0-6507-4c49-96b6-7573fee9d1c1"), "SerSsQZr2h4Sf2rgvRY3eNCFh+PpfZ7VjozJmXJGChw=", "bfoote" }
                });

            migrationBuilder.InsertData(
                table: "tblCustomer",
                columns: new[] { "Id", "ActivityLevel", "Birthdate", "Email", "FirstName", "Gender", "Height", "LastName", "Phone", "UserId", "Weight" },
                values: new object[,]
                {
                    { new Guid("5e416b7f-2213-45b9-9073-95262b3c32c8"), 2, new DateTime(1995, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "steve.marin@example.com", "Steve", "Male", 75, "Marin", "9205879797", new Guid("18344cff-6223-4120-8884-b25d77f8be14"), 213 },
                    { new Guid("9743d631-5e92-4ed3-825f-b31978227331"), 2, new DateTime(1990, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "admin@admin.com", "admin", "Female", 70, "admin", "9209999999", new Guid("628d57e0-ff9a-4ce1-80af-c7e1c289b438"), 180 },
                    { new Guid("b9ecd448-d93e-43d5-9242-00f282976815"), 2, new DateTime(1990, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "other.other@example.com", "Other", "Female", 70, "Other", "9209876543", new Guid("74e299e0-6507-4c49-96b6-7573fee9d1c1"), 180 },
                    { new Guid("f191c083-1aee-4727-917c-783e4da09522"), 2, new DateTime(2000, 7, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "jordan.fredericks@example.com", "Jordan", "Male", 69, "Fredericks", "9201234567", new Guid("692e20a1-bf1c-4e13-968f-317ed89acf6f"), 224 }
                });

            migrationBuilder.InsertData(
                table: "tblEntry",
                columns: new[] { "Id", "CustomerId", "Date", "FoodId", "Meal", "Quantity" },
                values: new object[,]
                {
                    { new Guid("0c8376d4-c729-403f-87d5-230337ae86ca"), new Guid("5e416b7f-2213-45b9-9073-95262b3c32c8"), new DateTime(2026, 9, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("a1c50a2d-613a-4bbd-9951-ed9f59ddc7c4"), "Lunch", 1 },
                    { new Guid("55e64a7a-8ef3-400f-ae7f-48a218dd88fe"), new Guid("5e416b7f-2213-45b9-9073-95262b3c32c8"), new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("a1c50a2d-613a-4bbd-9951-ed9f59ddc7c4"), "Other", 2 },
                    { new Guid("6209b5bf-a0b9-428e-ac64-bb38cb576de4"), new Guid("9743d631-5e92-4ed3-825f-b31978227331"), new DateTime(2026, 9, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("60ea345e-9222-4df9-aff9-4dc6393e58b8"), "Breakfast", 2 },
                    { new Guid("6348a61d-2c68-41d9-8a3b-d23e54852b1b"), new Guid("9743d631-5e92-4ed3-825f-b31978227331"), new DateTime(2026, 9, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("22a1fcfd-2a9e-4f26-8e68-c4ef9d544fe5"), "Snack", 1 },
                    { new Guid("64b0c720-bdfb-4de6-a201-78e597b05658"), new Guid("5e416b7f-2213-45b9-9073-95262b3c32c8"), new DateTime(2026, 9, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("a488329b-0fe9-40d3-b02b-5c2b39ff0a6c"), "Breakfast", 3 },
                    { new Guid("a51f7e50-d9df-4a28-9ddb-e47027bc4e0e"), new Guid("f191c083-1aee-4727-917c-783e4da09522"), new DateTime(2026, 9, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("22a1fcfd-2a9e-4f26-8e68-c4ef9d544fe5"), "Lunch", 2 },
                    { new Guid("e82750d3-2720-49cd-a7cb-cd2b371ef7f3"), new Guid("9743d631-5e92-4ed3-825f-b31978227331"), new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("a488329b-0fe9-40d3-b02b-5c2b39ff0a6c"), "Dinner", 1 },
                    { new Guid("e8883c2c-d764-47a4-b345-c96405acd0a2"), new Guid("f191c083-1aee-4727-917c-783e4da09522"), new DateTime(2026, 9, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("60ea345e-9222-4df9-aff9-4dc6393e58b8"), "Breakfast", 1 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "tblCustomer",
                keyColumn: "Id",
                keyValue: new Guid("b9ecd448-d93e-43d5-9242-00f282976815"));

            migrationBuilder.DeleteData(
                table: "tblEntry",
                keyColumn: "Id",
                keyValue: new Guid("0c8376d4-c729-403f-87d5-230337ae86ca"));

            migrationBuilder.DeleteData(
                table: "tblEntry",
                keyColumn: "Id",
                keyValue: new Guid("55e64a7a-8ef3-400f-ae7f-48a218dd88fe"));

            migrationBuilder.DeleteData(
                table: "tblEntry",
                keyColumn: "Id",
                keyValue: new Guid("6209b5bf-a0b9-428e-ac64-bb38cb576de4"));

            migrationBuilder.DeleteData(
                table: "tblEntry",
                keyColumn: "Id",
                keyValue: new Guid("6348a61d-2c68-41d9-8a3b-d23e54852b1b"));

            migrationBuilder.DeleteData(
                table: "tblEntry",
                keyColumn: "Id",
                keyValue: new Guid("64b0c720-bdfb-4de6-a201-78e597b05658"));

            migrationBuilder.DeleteData(
                table: "tblEntry",
                keyColumn: "Id",
                keyValue: new Guid("a51f7e50-d9df-4a28-9ddb-e47027bc4e0e"));

            migrationBuilder.DeleteData(
                table: "tblEntry",
                keyColumn: "Id",
                keyValue: new Guid("e82750d3-2720-49cd-a7cb-cd2b371ef7f3"));

            migrationBuilder.DeleteData(
                table: "tblEntry",
                keyColumn: "Id",
                keyValue: new Guid("e8883c2c-d764-47a4-b345-c96405acd0a2"));

            migrationBuilder.DeleteData(
                table: "tblFood",
                keyColumn: "Id",
                keyValue: new Guid("c639120f-2088-4a65-9a50-d7e31c428ea6"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("4ba02102-28d8-42d0-b2c8-c4de537b7f71"));

            migrationBuilder.DeleteData(
                table: "tblCustomer",
                keyColumn: "Id",
                keyValue: new Guid("5e416b7f-2213-45b9-9073-95262b3c32c8"));

            migrationBuilder.DeleteData(
                table: "tblCustomer",
                keyColumn: "Id",
                keyValue: new Guid("9743d631-5e92-4ed3-825f-b31978227331"));

            migrationBuilder.DeleteData(
                table: "tblCustomer",
                keyColumn: "Id",
                keyValue: new Guid("f191c083-1aee-4727-917c-783e4da09522"));

            migrationBuilder.DeleteData(
                table: "tblFood",
                keyColumn: "Id",
                keyValue: new Guid("22a1fcfd-2a9e-4f26-8e68-c4ef9d544fe5"));

            migrationBuilder.DeleteData(
                table: "tblFood",
                keyColumn: "Id",
                keyValue: new Guid("60ea345e-9222-4df9-aff9-4dc6393e58b8"));

            migrationBuilder.DeleteData(
                table: "tblFood",
                keyColumn: "Id",
                keyValue: new Guid("a1c50a2d-613a-4bbd-9951-ed9f59ddc7c4"));

            migrationBuilder.DeleteData(
                table: "tblFood",
                keyColumn: "Id",
                keyValue: new Guid("a488329b-0fe9-40d3-b02b-5c2b39ff0a6c"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("74e299e0-6507-4c49-96b6-7573fee9d1c1"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("18344cff-6223-4120-8884-b25d77f8be14"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("628d57e0-ff9a-4ce1-80af-c7e1c289b438"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("692e20a1-bf1c-4e13-968f-317ed89acf6f"));

            migrationBuilder.DropColumn(
                name: "Gender",
                table: "tblCustomer");

            migrationBuilder.InsertData(
                table: "tblFood",
                columns: new[] { "Id", "Calories", "Carbs", "Description", "Fats", "ProductBrand", "Protein" },
                values: new object[,]
                {
                    { new Guid("7fefcaf2-4dd4-4eea-aef5-daf03816a85a"), 100, 15, "Other Food", 5, "Other", 5 },
                    { new Guid("badf967a-f382-4635-8ca1-462edb6818e8"), 280, 2, "Beef Hot Dogs", 25, "Oscar Mayer", 12 },
                    { new Guid("c1967e05-9824-4edf-ba12-baa66925052f"), 280, 41, "Frozen Waffles", 9, "Eggo", 8 },
                    { new Guid("c4b4382e-425b-4e8f-9a66-1bc42dba4664"), 140, 8, "Greek Yogurt", 3, "Chobani", 20 },
                    { new Guid("ff5548a0-e112-4597-8891-4cd30f2ed45d"), 110, 23, "Honey Nut Cheerios", 2, "General Mills", 2 }
                });

            migrationBuilder.InsertData(
                table: "tblUser",
                columns: new[] { "Id", "Password", "Username" },
                values: new object[,]
                {
                    { new Guid("4fcff4b7-e867-4846-94b8-619d598f237e"), "SerSsQZr2h4Sf2rgvRY3eNCFh+PpfZ7VjozJmXJGChw=", "bfoote" },
                    { new Guid("6390d7fc-cf61-43d2-b04e-3db594b28018"), "EeN+N2JchX7TzmGBOj3ZXEKLIM6Ocnc0nN8YT/JTpjs=", "JordanJF" },
                    { new Guid("65a5de73-8eb7-4529-9ab9-8ee1badda816"), "jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=", "admin" },
                    { new Guid("6716e409-59a0-4aa7-b7e5-896ba7af672e"), "SerSsQZr2h4Sf2rgvRY3eNCFh+PpfZ7VjozJmXJGChw=", "smarin" },
                    { new Guid("d3c088cc-f2d6-45ca-a444-c7b83652a01e"), "+X6doOO4efCp35ea4mCl9+E3HtsSfBhi1PhhmBFmzcE=", "Other" }
                });

            migrationBuilder.InsertData(
                table: "tblCustomer",
                columns: new[] { "Id", "ActivityLevel", "Birthdate", "Email", "FirstName", "Height", "LastName", "Phone", "UserId", "Weight" },
                values: new object[,]
                {
                    { new Guid("38cc7482-13c2-4220-9d5c-d16b458cf2be"), 2, new DateTime(1990, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "admin@admin.com", "admin", 70, "admin", "9209999999", new Guid("65a5de73-8eb7-4529-9ab9-8ee1badda816"), 180 },
                    { new Guid("47efdb7b-8fc1-46c8-87b1-264a2abb2e63"), 2, new DateTime(1995, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "steve.marin@example.com", "Steve", 75, "Marin", "9205879797", new Guid("6716e409-59a0-4aa7-b7e5-896ba7af672e"), 213 },
                    { new Guid("564e7e13-5166-4501-872b-9a2c7f3ec3c7"), 2, new DateTime(2000, 7, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "jordan.fredericks@example.com", "Jordan", 69, "Fredericks", "9201234567", new Guid("6390d7fc-cf61-43d2-b04e-3db594b28018"), 224 },
                    { new Guid("e41c9bfa-a356-4160-9bc8-4847813d4e17"), 2, new DateTime(1990, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "other.other@example.com", "Other", 70, "Other", "9209876543", new Guid("4fcff4b7-e867-4846-94b8-619d598f237e"), 180 }
                });

            migrationBuilder.InsertData(
                table: "tblEntry",
                columns: new[] { "Id", "CustomerId", "Date", "FoodId", "Meal", "Quantity" },
                values: new object[,]
                {
                    { new Guid("1e41efff-b726-41a5-9e59-c6606a219101"), new Guid("564e7e13-5166-4501-872b-9a2c7f3ec3c7"), new DateTime(2026, 9, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("c1967e05-9824-4edf-ba12-baa66925052f"), "Breakfast", 1 },
                    { new Guid("5032ac9c-e9ef-4fa3-b342-5def1e9cb9e0"), new Guid("47efdb7b-8fc1-46c8-87b1-264a2abb2e63"), new DateTime(2026, 9, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("ff5548a0-e112-4597-8891-4cd30f2ed45d"), "Breakfast", 3 },
                    { new Guid("803bde8a-d9c6-41f0-aa3a-318f4518a5bb"), new Guid("38cc7482-13c2-4220-9d5c-d16b458cf2be"), new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("ff5548a0-e112-4597-8891-4cd30f2ed45d"), "Dinner", 1 },
                    { new Guid("85a733ac-62e8-410c-aee7-f0c1937cc078"), new Guid("47efdb7b-8fc1-46c8-87b1-264a2abb2e63"), new DateTime(2026, 9, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("badf967a-f382-4635-8ca1-462edb6818e8"), "Lunch", 1 },
                    { new Guid("87ccded9-275d-4264-9d20-598a55600d30"), new Guid("564e7e13-5166-4501-872b-9a2c7f3ec3c7"), new DateTime(2026, 9, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("c4b4382e-425b-4e8f-9a66-1bc42dba4664"), "Lunch", 2 },
                    { new Guid("8a72783f-a8c9-46d5-8ea5-8ca4f57b15b3"), new Guid("38cc7482-13c2-4220-9d5c-d16b458cf2be"), new DateTime(2026, 9, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("c1967e05-9824-4edf-ba12-baa66925052f"), "Breakfast", 2 },
                    { new Guid("a60fecd3-5dd6-4cb1-999c-c80803b9302a"), new Guid("47efdb7b-8fc1-46c8-87b1-264a2abb2e63"), new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("badf967a-f382-4635-8ca1-462edb6818e8"), "Other", 2 },
                    { new Guid("b9b91c94-4b4d-43ae-87c7-6b775029cc31"), new Guid("38cc7482-13c2-4220-9d5c-d16b458cf2be"), new DateTime(2026, 9, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), new Guid("c4b4382e-425b-4e8f-9a66-1bc42dba4664"), "Snack", 1 }
                });
        }
    }
}

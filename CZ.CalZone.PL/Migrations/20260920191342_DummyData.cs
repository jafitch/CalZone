using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CZ.CalZone.PL.Migrations
{
    /// <inheritdoc />
    public partial class DummyData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "tblCustomer",
                keyColumn: "Id",
                keyValue: new Guid("e57b9a6a-dfd1-48e6-949c-7d238663c60b"));

            migrationBuilder.DeleteData(
                table: "tblEntry",
                keyColumn: "Id",
                keyValue: new Guid("9347b457-1c34-40cb-ba61-45e0f10d82ce"));

            migrationBuilder.DeleteData(
                table: "tblEntry",
                keyColumn: "Id",
                keyValue: new Guid("bb06b7f1-ef91-4e6d-ab88-60c2899225ea"));

            migrationBuilder.DeleteData(
                table: "tblEntry",
                keyColumn: "Id",
                keyValue: new Guid("dc85a796-234e-43b5-ada7-5ace2a12dfa4"));

            migrationBuilder.DeleteData(
                table: "tblEntry",
                keyColumn: "Id",
                keyValue: new Guid("df441ce4-c8fc-46c3-9855-2af0ed2c541b"));

            migrationBuilder.DeleteData(
                table: "tblEntry",
                keyColumn: "Id",
                keyValue: new Guid("e784fb25-d93e-4da0-9219-4608060665c3"));

            migrationBuilder.DeleteData(
                table: "tblEntry",
                keyColumn: "Id",
                keyValue: new Guid("eb400dfc-cebd-4399-a6ac-2b706a4adf09"));

            migrationBuilder.DeleteData(
                table: "tblEntry",
                keyColumn: "Id",
                keyValue: new Guid("faadc3c5-6d57-4abc-a256-ee44d5367ea4"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("1827b8df-f113-4eef-ab53-32ef792f00c2"));

            migrationBuilder.DeleteData(
                table: "tblCustomer",
                keyColumn: "Id",
                keyValue: new Guid("5f552f5b-df87-43ed-b556-b395f6679d7b"));

            migrationBuilder.DeleteData(
                table: "tblCustomer",
                keyColumn: "Id",
                keyValue: new Guid("a59bdf14-9ce6-4cf0-afb6-1fff123cbad1"));

            migrationBuilder.DeleteData(
                table: "tblCustomer",
                keyColumn: "Id",
                keyValue: new Guid("b8ef7f2d-1bbb-424d-866c-0c3617a2e58b"));

            migrationBuilder.DeleteData(
                table: "tblFood",
                keyColumn: "Id",
                keyValue: new Guid("549c8657-45a9-442d-a2f3-1bf8f56fc113"));

            migrationBuilder.DeleteData(
                table: "tblFood",
                keyColumn: "Id",
                keyValue: new Guid("6ec465f0-dbf3-4739-8898-8a69cfddf28b"));

            migrationBuilder.DeleteData(
                table: "tblFood",
                keyColumn: "Id",
                keyValue: new Guid("9366bba2-572d-4070-b7e2-75bc16212f9d"));

            migrationBuilder.DeleteData(
                table: "tblFood",
                keyColumn: "Id",
                keyValue: new Guid("9f74379c-0042-43ac-b0c9-19c870d5a242"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("d9535929-9953-4980-9ee0-5041311b78ce"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("09b44c55-8aae-432c-b820-4eddc691d4f2"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("40e0dc8d-a9c6-4555-83d3-7e5d1005ee48"));

            migrationBuilder.DeleteData(
                table: "tblUser",
                keyColumn: "Id",
                keyValue: new Guid("7c6cfd40-647d-4d82-b1d0-3ae46fcc9a89"));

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CZ.CalZone.PL.Migrations
{
    /// <inheritdoc />
    public partial class PopulateGenderData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Update Gender column with simple SQL instead of delete/insert
            migrationBuilder.Sql(@"
        UPDATE tblCustomer SET Gender = 'Male' WHERE Id = CAST('47efdb7b-8fc1-46c8-87b1-264a2abb2e63' AS UNIQUEIDENTIFIER);
        UPDATE tblCustomer SET Gender = 'Female' WHERE Id = CAST('e41c9bfa-a356-4160-9bc8-4847813d4e17' AS UNIQUEIDENTIFIER);
        UPDATE tblCustomer SET Gender = 'Male' WHERE Id = CAST('564e7e13-5166-4501-872b-9a2c7f3ec3c7' AS UNIQUEIDENTIFIER);
        UPDATE tblCustomer SET Gender = 'Male' WHERE Id = CAST('38cc7482-13c2-4220-9d5c-d16b458cf2be' AS UNIQUEIDENTIFIER);
    ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
        UPDATE tblCustomer SET Gender = '' WHERE Gender IS NOT NULL;
    ");
        }
    }
}

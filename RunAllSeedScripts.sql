-- Run this file in SQLCMD mode from the repository root.
-- In SQL Server Management Studio, enable it with Query > SQLCMD Mode.
-- Select the target database in the connection before executing.
:on error exit

:r Seed50UsersAndCustomers.sql
GO
:r Seed50Foods.sql
GO
:r SeedJordanJFEntries.sql
GO
:r Seed100Recipes.sql
GO
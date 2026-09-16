CREATE TABLE [dbo].[tblFood]
(
	[Id] INT NOT NULL PRIMARY KEY,
	[ProductBrand] NVARCHAR(50) NOT NULL,
	[Description] NVARCHAR(100) NOT NULL,
	[Calories] INT NOT NULL,
	[Protein] INT NOT NULL,
	[Carbs] INT NOT NULL,
	[Fats] INT NOT NULL
)

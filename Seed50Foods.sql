SET XACT_ABORT ON;

DECLARE @InsertedFoods TABLE
(
	Id uniqueidentifier NOT NULL,
	ProductBrand varchar(50) NOT NULL,
	Description varchar(50) NOT NULL,
	Calories float NOT NULL,
	Protein float NOT NULL,
	Carbs float NOT NULL,
	Fats float NOT NULL
);

;WITH Brands AS
(
	SELECT Brand
	FROM (VALUES
		('Northstar'), ('Meadowbrook'), ('Golden Field'), ('Riverbend'), ('Harvest Table'),
		('Summit Farms'), ('Cedar Valley'), ('Bluebird'), ('Oak & Stone'), ('Bright Day'),
		('Green Basket'), ('Red Barn'), ('Silver Lake'), ('Morning Mill'), ('Wildwood'),
		('Sunny Grove'), ('Maple Creek'), ('Evergreen'), ('Clover Hill'), ('Pioneer Kitchen')
	) AS BrandNames(Brand)
),
Descriptions AS
(
	SELECT Description
	FROM (VALUES
		('Greek Yogurt'), ('Oat Cereal'), ('Whole Grain Bread'), ('Roasted Almonds'), ('Apple Juice'),
		('Chicken Breast'), ('Brown Rice'), ('Cheddar Cheese'), ('Mixed Berries'), ('Protein Bar'),
		('Tomato Soup'), ('Granola'), ('Tuna Salad'), ('Pasta'), ('Peanut Butter'),
		('Cottage Cheese'), ('Vegetable Stir Fry'), ('Baked Potato'), ('Trail Mix'), ('Pancake Mix')
	) AS FoodDescriptions(Description)
),
RandomFoods AS
(
	SELECT
		ROW_NUMBER() OVER (ORDER BY NEWID()) AS Number,
		Brand,
		Description
	FROM Brands
	CROSS JOIN Descriptions
)
INSERT INTO dbo.tblFood (Id, ProductBrand, Description, Calories, Protein, Carbs, Fats)
OUTPUT
	INSERTED.Id,
	INSERTED.ProductBrand,
	INSERTED.Description,
	INSERTED.Calories,
	INSERTED.Protein,
	INSERTED.Carbs,
	INSERTED.Fats
INTO @InsertedFoods
SELECT
	NEWID(),
	RandomFoods.Brand,
	RandomFoods.Description,
	MacroValues.Protein * 4 + MacroValues.Carbs * 4 + MacroValues.Fats * 9,
	MacroValues.Protein,
	MacroValues.Carbs,
	MacroValues.Fats
FROM RandomFoods
CROSS APPLY
(
	SELECT
		1 + ABS(CONVERT(bigint, CHECKSUM(NEWID()))) % 40 AS Protein,
		ABS(CONVERT(bigint, CHECKSUM(NEWID()))) % 701 / 10.0 AS Carbs,
		ABS(CONVERT(bigint, CHECKSUM(NEWID()))) % 301 / 10.0 AS Fats
) AS MacroValues
WHERE RandomFoods.Number <= 50;

SELECT Id, ProductBrand, Description, Calories, Protein, Carbs, Fats
FROM @InsertedFoods
ORDER BY ProductBrand, Description;

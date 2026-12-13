SET XACT_ABORT ON;

IF NOT EXISTS (SELECT 1 FROM dbo.tblUser)
	THROW 50001, 'Cannot seed recipes because dbo.tblUser has no users.', 1;

DECLARE @InsertedRecipes TABLE
(
	Id uniqueidentifier NOT NULL,
	Title nvarchar(255) NOT NULL,
	Category int NOT NULL,
	UserId uniqueidentifier NOT NULL
);

BEGIN TRY
	BEGIN TRANSACTION;

	;WITH Styles AS
	(
		SELECT Style
		FROM (VALUES
			('Roasted'), ('Skillet'), ('Baked'), ('Grilled'), ('Creamy'),
			('Zesty'), ('Herb-Crusted'), ('One-Pot'), ('Savory'), ('Citrus')
		) AS RecipeStyles(Style)
	),
	Ingredients AS
	(
		SELECT Ingredient
		FROM (VALUES
			('Lemon Chicken'), ('Maple Salmon'), ('Garden Chickpeas'), ('Wild Mushroom'), ('Red Lentil'),
			('Sweet Potato'), ('Garlic Quinoa'), ('Ginger Shrimp'), ('Spinach and Feta'), ('Apple Cinnamon')
		) AS RecipeIngredients(Ingredient)
	),
	RecipeCandidates AS
	(
		SELECT
			ROW_NUMBER() OVER (ORDER BY Styles.Style, Ingredients.Ingredient) AS Number,
			CONCAT(Styles.Style, ' ', Ingredients.Ingredient) AS Title
		FROM Styles
		CROSS JOIN Ingredients
	),
	Recipes AS
	(
		SELECT Number, Title, ((Number - 1) % 9) + 1 AS Category
		FROM RecipeCandidates
		WHERE Number <= 100
	),
	AvailableUsers AS
	(
		SELECT
			Id,
			ROW_NUMBER() OVER (ORDER BY NEWID()) AS UserNumber
		FROM dbo.tblUser
	),
	UserCount AS
	(
		SELECT COUNT(*) AS TotalUsers
		FROM AvailableUsers
	)
	INSERT INTO dbo.tblRecipes (Id, UserId, Title, Description, Category, Url)
	OUTPUT INSERTED.Id, INSERTED.Title, INSERTED.Category, INSERTED.UserId
	INTO @InsertedRecipes (Id, Title, Category, UserId)
	SELECT
		NEWID(),
		AvailableUsers.Id,
		Recipes.Title,
		CONCAT('Seeded sample recipe featuring ', LOWER(Recipes.Title), '.'),
		Recipes.Category,
		CONCAT(
			'https://example.com/recipes/',
			LOWER(REPLACE(Recipes.Title, ' ', '-'))
		)
	FROM Recipes
	CROSS JOIN UserCount
	INNER JOIN AvailableUsers
		ON AvailableUsers.UserNumber = ((Recipes.Number - 1) % UserCount.TotalUsers) + 1
	WHERE NOT EXISTS
	(
		SELECT 1
		FROM dbo.tblRecipes AS ExistingRecipe
		WHERE ExistingRecipe.Title = Recipes.Title
	);

	COMMIT TRANSACTION;
END TRY
BEGIN CATCH
	IF @@TRANCOUNT > 0
		ROLLBACK TRANSACTION;

	THROW;
END CATCH;

SELECT Id, Title, Category, UserId
FROM @InsertedRecipes
ORDER BY Title;

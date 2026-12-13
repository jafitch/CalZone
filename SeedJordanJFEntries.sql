SET XACT_ABORT ON;

DECLARE @UserCount int;
DECLARE @CustomerId uniqueidentifier;
DECLARE @FoodCount int;

SELECT @UserCount = COUNT(*)
FROM dbo.tblUser
WHERE Username = 'JordanJF';

IF @UserCount <> 1
	THROW 50001, 'Expected exactly one user with username JordanJF.', 1;

SELECT
	@CustomerId = MIN(Customer.Id),
	@UserCount = COUNT(*)
FROM dbo.tblCustomer AS Customer
INNER JOIN dbo.tblUser AS [User]
	ON [User].Id = Customer.UserId
WHERE [User].Username = 'JordanJF';

IF @UserCount <> 1
	THROW 50002, 'Expected JordanJF to have exactly one customer profile.', 1;

SELECT @FoodCount = COUNT(*)
FROM dbo.tblFood;

IF @FoodCount = 0
	THROW 50003, 'Cannot create entries because dbo.tblFood has no food items.', 1;

DECLARE @InsertedEntries TABLE
(
	Id uniqueidentifier NOT NULL,
	CustomerId uniqueidentifier NOT NULL,
	FoodId uniqueidentifier NOT NULL,
	Quantity int NOT NULL,
	Meal varchar(20) NOT NULL,
	Date datetime2 NOT NULL
);

BEGIN TRY
	BEGIN TRANSACTION;

	;WITH Days AS
	(
		SELECT Number
		FROM (VALUES (0), (1), (2), (3), (4), (5), (6), (7), (8), (9), (10), (11), (12), (13)) AS DayNumbers(Number)
	),
	Meals AS
	(
		SELECT Meal
		FROM (VALUES ('Breakfast'), ('Lunch'), ('Dinner'), ('Snack')) AS MealNames(Meal)
	),
	ScheduledEntries AS
	(
		SELECT
			DATEADD(DAY, Days.Number, CONVERT(date, '20261130', 112)) AS EntryDate,
			Meals.Meal,
			Days.Number AS DayNumber
		FROM Days
		CROSS JOIN Meals
	)
	INSERT INTO dbo.tblEntry (Id, CustomerId, FoodId, Quantity, Meal, Date)
	OUTPUT
		INSERTED.Id,
		INSERTED.CustomerId,
		INSERTED.FoodId,
		INSERTED.Quantity,
		INSERTED.Meal,
		INSERTED.Date
	INTO @InsertedEntries
	SELECT
		NEWID(),
		@CustomerId,
		RandomFood.Id,
		1 + ABS(CONVERT(bigint, CHECKSUM(NEWID()))) % 3,
		ScheduledEntries.Meal,
		ScheduledEntries.EntryDate
	FROM ScheduledEntries
	CROSS APPLY
	(
		SELECT TOP (1) Food.Id
		FROM dbo.tblFood AS Food
		ORDER BY CHECKSUM(NEWID(), ScheduledEntries.DayNumber, ScheduledEntries.Meal)
	) AS RandomFood
	WHERE NOT EXISTS
	(
		SELECT 1
		FROM dbo.tblEntry AS ExistingEntry
		WHERE ExistingEntry.CustomerId = @CustomerId
			AND ExistingEntry.Date >= ScheduledEntries.EntryDate
			AND ExistingEntry.Date < DATEADD(DAY, 1, ScheduledEntries.EntryDate)
			AND ExistingEntry.Meal = ScheduledEntries.Meal
	);

	COMMIT TRANSACTION;
END TRY
BEGIN CATCH
	IF @@TRANCOUNT > 0
		ROLLBACK TRANSACTION;

	THROW;
END CATCH;

SELECT Id, CustomerId, FoodId, Quantity, Meal, Date
FROM @InsertedEntries
ORDER BY Date, Meal;

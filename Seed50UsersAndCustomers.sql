SET XACT_ABORT ON;

DECLARE @NewUsers TABLE
(
	Number int NOT NULL PRIMARY KEY,
	Id uniqueidentifier NOT NULL,
	FirstName varchar(25) NOT NULL,
	LastName varchar(25) NOT NULL,
	Username varchar(25) NOT NULL,
	InitialPassword varchar(48) NOT NULL,
	PasswordHash varchar(50) NULL
);

;WITH FirstNames AS
(
	SELECT FirstName
	FROM (VALUES
		('Alex'), ('Avery'), ('Blake'), ('Cameron'), ('Casey'),
		('Drew'), ('Emma'), ('Harper'), ('Jamie'), ('Jordan'),
		('Morgan'), ('Parker'), ('Quinn'), ('Riley'), ('Rowan'),
		('Sam'), ('Taylor'), ('Devon'), ('Reese'), ('Skyler')
	) AS Names(FirstName)
),
LastNames AS
(
	SELECT LastName
	FROM (VALUES
		('Anderson'), ('Bennett'), ('Brooks'), ('Carter'), ('Collins'),
		('Cooper'), ('Davis'), ('Edwards'), ('Foster'), ('Gray'),
		('Hayes'), ('Howard'), ('Jackson'), ('Parker'), ('Reed'),
		('Turner'), ('Walker'), ('Washington'), ('Young'), ('Morgan')
	) AS Names(LastName)
),
CandidateNames AS
(
	SELECT FirstName, LastName
	FROM FirstNames
	CROSS JOIN LastNames
),
RandomNames AS
(
	SELECT
		ROW_NUMBER() OVER (ORDER BY NEWID()) AS Number,
		FirstName,
		LastName
	FROM CandidateNames
)
INSERT INTO @NewUsers (Number, Id, FirstName, LastName, Username, InitialPassword)
SELECT
	Number,
	NEWID(),
	FirstName,
	LastName,
	CONCAT(LOWER(FirstName), '.', LOWER(LastName)),
	CONVERT(varchar(48), CRYPT_GEN_RANDOM(24), 2)
FROM RandomNames
WHERE Number <= 50;

UPDATE NewUsers
SET PasswordHash = CAST(N'' AS xml).value(
	'xs:base64Binary(sql:column("HashValue"))',
	'varchar(50)'
)
FROM @NewUsers AS NewUsers
CROSS APPLY
(
	SELECT HASHBYTES(
		'SHA2_256',
		CONVERT(varbinary(max), NewUsers.InitialPassword)
	) AS HashValue
) AS HashSource;

IF EXISTS
(
	SELECT 1
	FROM @NewUsers AS NewUsers
	INNER JOIN dbo.tblUser AS ExistingUser
		ON ExistingUser.Username = NewUsers.Username
)
BEGIN
	THROW 50001, 'One or more generated usernames already exist. No rows were inserted.', 1;
END;

BEGIN TRY
	BEGIN TRANSACTION;

	INSERT INTO dbo.tblUser (Id, Username, Password)
	SELECT Id, Username, PasswordHash
	FROM @NewUsers;

	INSERT INTO dbo.tblCustomer
	(
		Id,
		FirstName,
		LastName,
		Weight,
		Height,
		Gender,
		Birthdate,
		Email,
		Phone,
		ActivityLevel,
		WeightGoal,
		UserId
	)
	SELECT
		NEWID(),
		FirstName,
		LastName,
		150 + (Number % 51),
		60 + (Number % 21),
		CASE WHEN ABS(CHECKSUM(NEWID())) % 2 = 0 THEN 'Male' ELSE 'Female' END,
		DATEADD(DAY, -Number * 365, CONVERT(date, '20000101', 112)),
		CONCAT(Username, '@example.com'),
		CONCAT('555', RIGHT('0000000' + CONVERT(varchar(7), Number), 7)),
		1 + ABS(CHECKSUM(NEWID())) % 5,
		ABS(CHECKSUM(NEWID())) % 3,
		Id
	FROM @NewUsers;

	COMMIT TRANSACTION;
END TRY
BEGIN CATCH
	IF @@TRANCOUNT > 0
		ROLLBACK TRANSACTION;

	THROW;
END CATCH;

SELECT Username, InitialPassword
FROM @NewUsers
ORDER BY Number;

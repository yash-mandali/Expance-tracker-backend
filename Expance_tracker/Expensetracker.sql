create database ExpanceDB

use ExpanceDB

--      drop table users
--      drop table Categories
--      drop table Transactions


CREATE TABLE Users
(
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    FullName VARCHAR(100) NOT NULL,
    Email VARCHAR(150) NOT NULL UNIQUE,
    PasswordHash VARCHAR(100) NOT NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    UpdatedAt DATETIME NULL,
    IsActive BIT NOT NULL DEFAULT 0
);

CREATE TABLE Categories
(
    CategoryId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NULL,
    CategoryName VARCHAR(100) NOT NULL,
    Type VARCHAR(20) NOT NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT CK_Categories_Type
        CHECK (Type IN ('Income', 'Expense')),

    CONSTRAINT FK_Categories_Users
        FOREIGN KEY (UserId)
        REFERENCES Users(UserId)
);


CREATE TABLE Transactions
(
    TransactionId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    CategoryId INT NOT NULL,
    Amount DECIMAL(18,2) NOT NULL,
    Description VARCHAR(500) NULL,
    TransactionType VARCHAR(20) NOT NULL,
    TransactionDate DATE NOT NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT CK_Transactions_Amount
        CHECK (Amount > 0),

    CONSTRAINT CK_Transactions_Type
        CHECK (TransactionType IN ('Income', 'Expense')),

    CONSTRAINT FK_Transactions_Users
        FOREIGN KEY (UserId)
        REFERENCES Users(UserId),

    CONSTRAINT FK_Transactions_Categories
        FOREIGN KEY (CategoryId)
        REFERENCES Categories(CategoryId)
);

----------------insert default categories------------------

INSERT INTO Categories (UserId, CategoryName, Type)
VALUES
(NULL, 'Salary', 'Income'),
(NULL, 'Freelance', 'Income'),
(NULL, 'Business', 'Income'),
(NULL, 'Investment', 'Income'),
(NULL, 'Interest', 'Income'),
(NULL, 'Rental Income', 'Income'),
(NULL, 'Bonus', 'Income'),
(NULL, 'Gift Received', 'Income'),
(NULL, 'Refund', 'Income'),
(NULL, 'Other Income', 'Income');

INSERT INTO Categories (UserId, CategoryName, Type)
VALUES
(NULL, 'Food & Dining', 'Expense'),
(NULL, 'Groceries', 'Expense'),
(NULL, 'Transportation', 'Expense'),
(NULL, 'Fuel', 'Expense'),
(NULL, 'Shopping', 'Expense'),
(NULL, 'Entertainment', 'Expense'),
(NULL, 'Bills & Utilities', 'Expense'),
(NULL, 'Rent', 'Expense'),
(NULL, 'EMI / Loans', 'Expense'),
(NULL, 'Healthcare', 'Expense'),
(NULL, 'Education', 'Expense'),
(NULL, 'Travel', 'Expense'),
(NULL, 'Insurance', 'Expense'),
(NULL, 'Subscriptions', 'Expense'),
(NULL, 'Mobile Recharge', 'Expense'),
(NULL, 'Internet', 'Expense'),
(NULL, 'Personal Care', 'Expense'),
(NULL, 'Gifts & Donations', 'Expense'),
(NULL, 'Taxes', 'Expense'),
(NULL, 'Other Expense', 'Expense');

--stroedprocedures 


drop procedure if exists sp_registeruser
go
create procedure sp_registeruser
	@FullName VARCHAR(100),
	@Email VARCHAR(150),
	@PasswordHash VARCHAR(100),
	@newId int OUTPUT
as
begin
set nocount on;
	insert into Users(FullName,Email,PasswordHash)
	values(@FullName,@Email,@PasswordHash)
	SET @newId = SCOPE_IDENTITY();
end
go

------------------

drop procedure if exists sp_LoginUser
go
create procedure sp_LoginUser
@Email varchar(100)
as
begin
  update Users set isActive = 1 where Email = @Email

  select userid, fullname,email,passwordHash from users where Email = @Email
end
go 

----------------------

drop procedure if exists sp_getAllCategory
go

create procedure sp_getAllCategory
@UserId INT = NULL   --  @UserId INT = NULL  -- set null when get category without userid
as 
begin
	set nocount on	

	select CategoryId,UserId,CategoryName,Type from Categories
	where userId = @UserId or userId is null
	ORDER BY Type, CategoryName
end
go


EXEC sp_getAllCategory 1;

---------------
drop procedure if exists sp_getExpenseCategory
go

create procedure sp_getExpenseCategory
@UserId int    --  @UserId INT = NULL  -- set null when get category without userid
as 
begin
	set nocount on	

	select CategoryId,UserId,CategoryName,Type from Categories
	where (userId = @UserId or userId is null)
		  AND Type = 'Expense'
	ORDER BY Type, CategoryName
end

EXEC sp_getExpenseCategory 1;
--------------

drop procedure if exists sp_getIncomeCategory
go
create procedure sp_getIncomeCategory
@UserId int    --  @UserId INT = NULL  -- set null when get category without userid
as 
begin
	set nocount on	

	select CategoryId,UserId,CategoryName,Type from Categories
	where (userId = @UserId or userId is null)
    AND Type = 'Income'
	ORDER BY Type, CategoryName
end

EXEC sp_getIncomeCategory 1;


--------optimized stored procedure for category---------
--DROP PROCEDURE IF EXISTS sp_getCategories;
--GO

--CREATE PROCEDURE sp_getCategories
--(
--    @UserId INT,
--    @Type VARCHAR(20) = NULL
--)
--AS
--BEGIN
--    SET NOCOUNT ON;

--    SELECT
--        CategoryId,
--        UserId,
--        CategoryName,
--        Type
--    FROM Categories
--    WHERE
--        (UserId IS NULL OR UserId = @UserId)
--        AND
--        (@Type IS NULL OR Type = @Type)
--    ORDER BY
--        Type,
--        CategoryName;
--END
--GO



------ Add category

drop procedure if exists sp_AddCategory
go
create procedure sp_AddCategory
@UserId int,
@CategoryName varchar(100),
@Type varchar(20)
as
begin
set nocount on;

    IF EXISTS(SELECT 1 FROM Categories WHERE CategoryName = @CategoryName AND Type = @Type AND (UserId IS NULL OR UserId = @UserId))
    BEGIN
        RAISERROR('Category already exists.', 16, 1);
        RETURN;
    END

	insert into Categories(UserId,CategoryName,Type)
	values(@UserId,@CategoryName,@Type)

	SELECT SCOPE_IDENTITY() AS CategoryId;
end

EXEC sp_AddCategory
    @UserId = 1,
    @CategoryName = 'Investment',
    @Type = 'Income';


	-----------------

drop procedure if exists sp_AddTransaction
go
CREATE PROCEDURE sp_AddTransaction
    @UserId INT,
    @CategoryId INT,
    @Amount DECIMAL(18,2),
    @Description VARCHAR(500) = NULL,
    @TransactionType VARCHAR(20),
    @TransactionDate DATE
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM Users WHERE UserId = @UserId)
    BEGIN
        RAISERROR('User does not exist.', 16, 1);
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM Categories WHERE CategoryId = @CategoryId)
    BEGIN
        RAISERROR('Category does not exist.', 16, 1);
        RETURN;
    END

    IF @TransactionType NOT IN ('Income', 'Expense')
    BEGIN
        RAISERROR('Invalid Transaction Type.', 16, 1);
        RETURN;
    END

    IF @Amount <= 0
    BEGIN
        RAISERROR('Amount must be greater than 0.', 16, 1);
        RETURN;
    END

    INSERT INTO Transactions(UserId,CategoryId,Amount,Description,TransactionType,TransactionDate)
    VALUES(@UserId,@CategoryId,@Amount,@Description,@TransactionType,@TransactionDate);

    SELECT
        SCOPE_IDENTITY() AS TransactionId
END;
GO

EXEC sp_AddTransaction
    @UserId = 1,
    @CategoryId = 2,
    @Amount = 500.00,
    @Description = 'Dinner with friends',
    @TransactionType = 'Expense',
    @TransactionDate = '2026-06-03';


------------------------------

drop procedure if exists sp_getAllTransactions
go
CREATE PROCEDURE sp_getAllTransactions
(
    @UserId INT
)
AS 
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM Users WHERE UserId = @UserId)
    BEGIN
        RAISERROR('User does not exist.', 16, 1);
        RETURN;
    END

    SELECT
        t.TransactionId,
        t.UserId,
        t.CategoryId,
        c.CategoryName,
        t.Amount,
        t.Description,
        t.TransactionType,
        t.TransactionDate,
        t.CreatedAt
    FROM Transactions t
    INNER JOIN Categories c
        ON t.CategoryId = c.CategoryId
    WHERE t.UserId = @UserId
    ORDER BY t.TransactionId DESC;
END;
GO

exec sp_getAllTransactions 1

------------------------------

select * from users

select * from Categories

select * from Transactions

------------------------------
--     delete from Users where UserId=6
------------------------------


drop procedure if exists sp_getUserData
go
create procedure sp_getUserData
@UserId INT
as
begin
 select userid, fullname,email,createdAt,updatedAt, isActive from Users where UserId = @UserId
end

exec sp_getUserData 1


drop procedure if exists sp_UpdateTransaction
go
CREATE PROCEDURE sp_UpdateTransaction
(
    @TransactionId INT,
    @UserId INT,
    @CategoryId INT,
    @Amount DECIMAL(18,2),
    @Description VARCHAR(500) = NULL,
    @TransactionType VARCHAR(20),
    @TransactionDate DATE
)
AS
BEGIN
    UPDATE Transactions
    SET
        CategoryId = @CategoryId,
        Amount = @Amount,
        Description = @Description,
        TransactionType = @TransactionType,
        TransactionDate = @TransactionDate
    WHERE TransactionId = @TransactionId
      AND UserId = @UserId;
END
GO

EXEC sp_UpdateTransaction
    @TransactionId = 1,
    @UserId = 1,
    @CategoryId = 2,
    @Amount = 1500.00,
    @Description = 'Updated grocery purchase',
    @TransactionType = 'Expense',
    @TransactionDate = '2026-06-04';


drop procedure if exists sp_deleteTransaction
go
create procedure sp_deleteTransaction
 @TransactionId INT
 as
 begin
  delete from Transactions where TransactionId = @TransactionId
end

-------

drop procedure if exists sp_getTransactionByTId
go
create procedure sp_getTransactionByTId
 @TransactionId INT
 as 
 begin
    SELECT
        t.TransactionId,
        t.UserId,
        t.CategoryId,
        c.CategoryName,
        t.Amount,
        t.Description,
        t.TransactionType,
        t.TransactionDate,
        t.CreatedAt
    FROM Transactions t
    INNER JOIN Categories c
        ON t.CategoryId = c.CategoryId
    WHERE t.TransactionId = @TransactionId
end
go

exec sp_getTransactionByTId 1

------------------

drop procedure if exists sp_GetTransactionSummary
go
CREATE PROCEDURE sp_GetTransactionSummary
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        COUNT(*) AS Total_Transactions,
        SUM(CASE WHEN TransactionType = 'Income'  THEN Amount ELSE 0 END) AS Total_Income,
        SUM(CASE WHEN TransactionType = 'Expense' THEN Amount ELSE 0 END) AS Total_Expense,
        SUM(CASE WHEN TransactionType = 'Income'  THEN Amount ELSE 0 END) -
        SUM(CASE WHEN TransactionType = 'Expense' THEN Amount ELSE 0 END) AS Balance
    FROM Transactions;
END;
GO

exec sp_GetTransactionSummary

-- ==================================

--drop procedure if exists sp_deletecategory
--go
--create procedure sp_deletecategory
--@CategoryId int
--as
--begin
--delete from Categories where categoryid = @CategoryId and userid is not null
--end
--go

-- ==================================

drop procedure if exists sp_DeleteCategory
go
CREATE PROCEDURE sp_DeleteCategory
    @CategoryId INT,
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS
    (
        SELECT 1
        FROM Categories
        WHERE CategoryId = @CategoryId
          AND UserId = @UserId
    )
    BEGIN
        RAISERROR('You can''t delete default categories', 16, 1);
        RETURN;
    END

    DELETE FROM Categories
    WHERE CategoryId = @CategoryId
      AND UserId = @UserId;
END
GO
-- ==================================

select * from Categories

select * from users

select * from Transactions

-- ==================================

DROP PROCEDURE IF EXISTS sp_ExportTransactions;
GO
CREATE PROCEDURE sp_ExportTransactions
(
    @UserId    INT,
    @FromDate  DATE = NULL,
    @ToDate    DATE = NULL,
    @Month     INT = NULL,
    @Year      INT = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    -- Validate User
    IF NOT EXISTS (SELECT 1 FROM Users WHERE UserId = @UserId)
    BEGIN
        RAISERROR('User does not exist.', 16, 1);
        RETURN;
    END

    -- Validate Month
    IF @Month IS NOT NULL AND (@Month < 1 OR @Month > 12)
    BEGIN
        RAISERROR('Month must be between 1 and 12.', 16, 1);
        RETURN;
    END

    -- Validate Date Range
    IF @FromDate IS NOT NULL
       AND @ToDate IS NOT NULL
       AND @FromDate > @ToDate
    BEGIN
        RAISERROR('FromDate cannot be greater than ToDate.', 16, 1);
        RETURN;
    END

    SELECT
        t.TransactionId,
        t.UserId,
        t.CategoryId,
        c.CategoryName,
        t.Amount,
        t.Description,
        t.TransactionType,
        t.TransactionDate,
        t.CreatedAt
    FROM Transactions t
    INNER JOIN Categories c
        ON t.CategoryId = c.CategoryId
    WHERE
        t.UserId = @UserId
        AND
        (
            -- No filter -> Return all transactions
            (
                @FromDate IS NULL
                AND @ToDate IS NULL
                AND @Month IS NULL
                AND @Year IS NULL
            )

            -- Filter by Date Range (Highest Priority)
            OR
            (
                @FromDate IS NOT NULL
                AND @ToDate IS NOT NULL
                AND t.TransactionDate BETWEEN @FromDate AND @ToDate
            )

            -- Filter by Month + Year
            OR
            (
                @Month IS NOT NULL
                AND @Year IS NOT NULL
                AND MONTH(t.TransactionDate) = @Month
                AND YEAR(t.TransactionDate) = @Year
            )
        )
    ORDER BY
        t.TransactionDate DESC,
        t.TransactionId DESC;
END
GO

---------------------------------- 

EXEC sp_ExportTransactions
    @UserId = 1,
    @FromDate = '2026-06-01',
    @ToDate = '2026-06-16';

EXEC sp_ExportTransactions
    @UserId = 1,
    @Month = 8,
    @Year = 2026;

-- ==================================

DROP PROCEDURE IF EXISTS sp_GetCategoryWiseData;
GO
CREATE PROCEDURE sp_GetCategoryWiseData
(
    @UserId INT,
    @TransactionType VARCHAR(20)
)
AS
BEGIN
    SET NOCOUNT ON;

    -- Validate User
    IF NOT EXISTS (SELECT 1 FROM Users WHERE UserId = @UserId)
    BEGIN
        RAISERROR('User does not exist.', 16, 1);
        RETURN;
    END

    SELECT
        c.CategoryName AS Category,
        SUM(t.Amount) AS Total
    FROM Transactions t
    INNER JOIN Categories c
        ON t.CategoryId = c.CategoryId
    WHERE
        t.UserId = @UserId
        AND t.TransactionType = @TransactionType
    GROUP BY
        c.CategoryName
    ORDER BY
        Total DESC;
END
GO

----------------------------------

EXEC sp_GetCategoryWiseData
    @UserId = 1,
    @TransactionType = 'Income'

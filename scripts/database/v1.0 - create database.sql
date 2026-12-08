IF OBJECT_ID(N'dbo.Transactions', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Transactions (
        id INT PRIMARY KEY IDENTITY(1,1),
        debit DECIMAL(10, 2),
        credit DECIMAL(10, 2),
        createdDateTime DATETIME
    );
END;

IF OBJECT_ID(N'dbo.BalanceSummary', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.BalanceSummary (
        id INT PRIMARY KEY IDENTITY(1,1),
        balance DECIMAL(10, 2),
        transactionDate DATETIME,
        modifiedDateTime DATETIME
    );
END;

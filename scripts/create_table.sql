IF DB_ID('SentimentDb') IS NULL
BEGIN
    CREATE DATABASE SentimentDb;
END
GO

USE SentimentDb;
GO

IF OBJECT_ID('dbo.Comments', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Comments (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        ProductId NVARCHAR(100) NOT NULL,
        UserId NVARCHAR(100) NOT NULL,
        CommentText NVARCHAR(MAX) NOT NULL,
        Sentiment NVARCHAR(50) NOT NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT (SYSUTCDATETIME())
    );
END
GO
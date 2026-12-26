-- Tạo cơ sở dữ liệu riêng cho MediaNews. Chạy trong SSMS.
USE [master];
GO

IF DB_ID(N'MediaNews') IS NULL
    EXEC(N'CREATE DATABASE [MediaNews]');
GO

USE [MediaNews];
GO

IF OBJECT_ID(N'dbo.Categories', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Categories (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Categories PRIMARY KEY,
        Name nvarchar(80) NOT NULL,
        CategoryKey varchar(60) NOT NULL CONSTRAINT UQ_Categories_CategoryKey UNIQUE
    );
END;
GO

IF OBJECT_ID(N'dbo.Articles', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Articles (
        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Articles PRIMARY KEY,
        Slug varchar(180) NOT NULL CONSTRAINT UQ_Articles_Slug UNIQUE,
        CategoryId int NOT NULL,
        Title nvarchar(250) NOT NULL,
        Summary nvarchar(1000) NOT NULL,
        Body nvarchar(max) NOT NULL,
        ImagePath nvarchar(300) NOT NULL,
        Published datetime2(0) NOT NULL,
        CONSTRAINT FK_Articles_Categories FOREIGN KEY (CategoryId) REFERENCES dbo.Categories(Id)
    );
    CREATE INDEX IX_Articles_CategoryId_Published ON dbo.Articles(CategoryId, Published);
END;
GO

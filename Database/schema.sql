-- Library Management System Database Schema (SQL Server / LocalDB)
IF DB_ID('Library_Management_System') IS NULL
BEGIN
    CREATE DATABASE Library_Management_System;
END
GO

USE Library_Management_System;
GO

IF OBJECT_ID('dbo.Persons', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Persons (
        PersonId INT IDENTITY(1,1) PRIMARY KEY,
        FullName NVARCHAR(120) NOT NULL,
        Email NVARCHAR(150) NOT NULL UNIQUE,
        PasswordHash NVARCHAR(128) NOT NULL,
        Role NVARCHAR(20) NOT NULL CHECK (Role IN ('Admin', 'Librarian', 'Student')),
        Phone NVARCHAR(30) NULL,
        Status BIT NOT NULL DEFAULT 1,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
    );
END
GO

IF OBJECT_ID('dbo.Books', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Books (
        BookId INT IDENTITY(1,1) PRIMARY KEY,
        Title NVARCHAR(200) NOT NULL,
        Author NVARCHAR(150) NOT NULL,
        ISBN NVARCHAR(40) NOT NULL UNIQUE,
        Category NVARCHAR(80) NOT NULL DEFAULT 'General',
        TotalCopies INT NOT NULL CHECK (TotalCopies >= 0),
        AvailableCopies INT NOT NULL CHECK (AvailableCopies >= 0),
        ShelfLocation NVARCHAR(40) NULL,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        CONSTRAINT CK_Books_Copies CHECK (AvailableCopies <= TotalCopies)
    );
END
GO

IF OBJECT_ID('dbo.BookIssues', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.BookIssues (
        IssueId INT IDENTITY(1,1) PRIMARY KEY,
        BookId INT NOT NULL FOREIGN KEY REFERENCES dbo.Books(BookId),
        PersonId INT NOT NULL FOREIGN KEY REFERENCES dbo.Persons(PersonId),
        IssuedBy INT NULL FOREIGN KEY REFERENCES dbo.Persons(PersonId),
        IssueDate DATE NOT NULL,
        DueDate DATE NOT NULL,
        ReturnDate DATE NULL,
        Status NVARCHAR(20) NOT NULL CHECK (Status IN ('Issued', 'Returned')) DEFAULT 'Issued',
        FineAmount DECIMAL(10,2) NOT NULL DEFAULT 0
    );
END
GO

IF OBJECT_ID('dbo.IssueRequests', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.IssueRequests (
        RequestId INT IDENTITY(1,1) PRIMARY KEY,
        BookId INT NOT NULL FOREIGN KEY REFERENCES dbo.Books(BookId),
        PersonId INT NOT NULL FOREIGN KEY REFERENCES dbo.Persons(PersonId),
        RequestDate DATETIME NOT NULL DEFAULT GETDATE(),
        Status NVARCHAR(20) NOT NULL CHECK (Status IN ('Pending', 'Approved', 'Rejected')) DEFAULT 'Pending',
        Notes NVARCHAR(250) NULL
    );
END
GO

IF OBJECT_ID('dbo.Reservations', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Reservations (
        ReservationId INT IDENTITY(1,1) PRIMARY KEY,
        BookId INT NOT NULL FOREIGN KEY REFERENCES dbo.Books(BookId),
        PersonId INT NOT NULL FOREIGN KEY REFERENCES dbo.Persons(PersonId),
        ReserveDate DATETIME NOT NULL DEFAULT GETDATE(),
        Status NVARCHAR(20) NOT NULL CHECK (Status IN ('Active', 'Fulfilled', 'Cancelled')) DEFAULT 'Active'
    );
END
GO

-- Helpful indexes
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_BookIssues_PersonId')
    CREATE INDEX IX_BookIssues_PersonId ON dbo.BookIssues(PersonId);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_BookIssues_BookId')
    CREATE INDEX IX_BookIssues_BookId ON dbo.BookIssues(BookId);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_BookIssues_Status_DueDate')
    CREATE INDEX IX_BookIssues_Status_DueDate ON dbo.BookIssues(Status, DueDate);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_IssueRequests_Status')
    CREATE INDEX IX_IssueRequests_Status ON dbo.IssueRequests(Status);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Reservations_Status')
    CREATE INDEX IX_Reservations_Status ON dbo.Reservations(Status);
GO

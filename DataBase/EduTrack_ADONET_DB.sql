
-- =============================================
-- Project: EduTrack - ADO.NET Edition
-- Database: EduTrack_ADONET_DB
-- Purpose: Database Schema Creation
-- =============================================

-- 1. CREATE DATABASE

IF DB_ID(N'EduTrack_ADONET_DB') IS NULL
    CREATE DATABASE EduTrack_ADONET_DB;
GO

USE EduTrack_ADONET_DB;
GO

-- =============================================
-- 2. USERS TABLE
-- =============================================

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users
    (
        UserId INT IDENTITY(1,1) PRIMARY KEY,

        Name NVARCHAR(100) NOT NULL,

        DateOfBirth DATE NOT NULL,

        Designation NVARCHAR(20) NOT NULL,

        Email NVARCHAR(255) NOT NULL,

        PasswordHash NVARCHAR(500) NOT NULL,

        CreatedAt DATETIME2 NOT NULL
            DEFAULT SYSUTCDATETIME(),

        CONSTRAINT UQ_Users_Email
            UNIQUE (Email),

        CONSTRAINT CK_Users_Designation
            CHECK (Designation IN ('Student', 'Teacher'))
    );
END;
GO

-- =============================================
-- 3. CATEGORIES TABLE
-- =============================================

IF OBJECT_ID(N'dbo.Categories', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Categories
    (
        CategoryId INT IDENTITY(1,1) PRIMARY KEY,

        CategoryName NVARCHAR(100) NOT NULL,

        Description NVARCHAR(500) NULL,

        CONSTRAINT UQ_Categories_CategoryName
            UNIQUE (CategoryName)
    );
END;
GO

-- =============================================
-- 4. COURSES TABLE
-- =============================================

IF OBJECT_ID(N'dbo.Courses', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Courses
    (
        CourseId INT IDENTITY(1,1) PRIMARY KEY,

        CourseName NVARCHAR(150) NOT NULL,

        Description NVARCHAR(1000) NOT NULL,

        CategoryId INT NOT NULL,

        CreatedBy INT NOT NULL,

        CreatedAt DATETIME2 NOT NULL
            DEFAULT SYSUTCDATETIME(),

        UpdatedAt DATETIME2 NULL,

        CONSTRAINT FK_Courses_Categories
            FOREIGN KEY (CategoryId)
            REFERENCES dbo.Categories(CategoryId),

        CONSTRAINT FK_Courses_Users
            FOREIGN KEY (CreatedBy)
            REFERENCES dbo.Users(UserId)
    );
END;
GO

-- =============================================
-- 5. RESOURCES TABLE
-- =============================================

IF OBJECT_ID(N'dbo.Resources', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Resources
    (
        ResourceId INT IDENTITY(1,1) PRIMARY KEY,

        CourseId INT NOT NULL,

        Title NVARCHAR(200) NOT NULL,

        ResourceUrl NVARCHAR(2048) NOT NULL,

        CreatedAt DATETIME2 NOT NULL
            DEFAULT SYSUTCDATETIME(),

        CONSTRAINT FK_Resources_Courses
            FOREIGN KEY (CourseId)
            REFERENCES dbo.Courses(CourseId)
            ON DELETE CASCADE
    );
END;
GO

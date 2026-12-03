
-- =============================================
-- Project: EduTrack - ADO.NET Edition
-- Purpose: Initial Category Seed Data
-- =============================================

USE EduTrack_ADONET_DB;
GO

-- 1. Programming

IF NOT EXISTS
(
    SELECT 1 FROM dbo.Categories
    WHERE CategoryName = 'Programming'
)
BEGIN
    INSERT INTO dbo.Categories
        (CategoryName, Description)
    VALUES
        (
            'Programming',
            'Programming languages and concepts'
        );
END;

-- 2. Database

IF NOT EXISTS
(
    SELECT 1 FROM dbo.Categories
    WHERE CategoryName = 'Database'
)
BEGIN
    INSERT INTO dbo.Categories
        (CategoryName, Description)
    VALUES
        (
            'Database',
            'Database design and SQL concepts'
        );
END;

-- 3. Web Development

IF NOT EXISTS
(
    SELECT 1 FROM dbo.Categories
    WHERE CategoryName = 'Web Development'
)
BEGIN
    INSERT INTO dbo.Categories
        (CategoryName, Description)
    VALUES
        (
            'Web Development',
            'Frontend and backend development'
        );
END;

-- 4. Data Structures

IF NOT EXISTS
(
    SELECT 1 FROM dbo.Categories
    WHERE CategoryName = 'Data Structures'
)
BEGIN
    INSERT INTO dbo.Categories
        (CategoryName, Description)
    VALUES
        (
            'Data Structures',
            'Data structures and algorithms'
        );
END;

-- 5. Software Testing

IF NOT EXISTS
(
    SELECT 1 FROM dbo.Categories
    WHERE CategoryName = 'Software Testing'
)
BEGIN
    INSERT INTO dbo.Categories
        (CategoryName, Description)
    VALUES
        (
            'Software Testing',
            'Unit testing and automation testing'
        );
END;
GO

-- Verify seed data

SELECT
    CategoryId,
    CategoryName,
    Description
FROM dbo.Categories
ORDER BY CategoryId;
GO

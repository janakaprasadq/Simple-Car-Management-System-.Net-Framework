-- =============================================
--   Car Management System - Database Script
--   Database: CarDB
-- =============================================

-- Create database
IF DB_ID('CarDB') IS NULL
BEGIN
    CREATE DATABASE CarDB;
    PRINT 'Database CarDB created.';
END
ELSE
BEGIN
    PRINT 'Database CarDB already exists. Using existing database.';
END
GO

USE CarDB;
GO

--   Drop existing tables if needed
--   (Prevents errors on re-import)
IF OBJECT_ID('dbo.Cars', 'U') IS NOT NULL DROP TABLE Cars;
IF OBJECT_ID('dbo.Logins', 'U') IS NOT NULL DROP TABLE Logins;
GO

--   Logins Table
CREATE TABLE Logins (
    userId INT IDENTITY PRIMARY KEY,
    username VARCHAR(50) UNIQUE NOT NULL,
    passwordHash VARCHAR(255) NOT NULL
);
GO

-- Seed default admin 
INSERT INTO Logins (username, passwordHash)
VALUES ('Admin', 'Skills@123');
GO

--   Cars Table
CREATE TABLE Cars (
    carId INT IDENTITY PRIMARY KEY,
    regNo VARCHAR(20) NOT NULL UNIQUE,
    make VARCHAR(50) NOT NULL,
    model VARCHAR(50) NOT NULL,
    manufactureYear INT NOT NULL,
    color VARCHAR(30),
    ownerName VARCHAR(100),
    ownerPhone VARCHAR(20)
);
GO

PRINT 'CarDB database setup completed successfully.';

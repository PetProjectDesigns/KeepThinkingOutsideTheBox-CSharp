-- Run this once before the Chapter 10 examples. Run it again any time to reset the table.
-- With Visual Studio's LocalDB:  sqlcmd -S "(localdb)\MSSQLLocalDB" -i Sql\00-Setup.sql

IF DB_ID('StudentDB') IS NULL CREATE DATABASE StudentDB;
GO
USE StudentDB;
GO
IF OBJECT_ID('Students', 'U') IS NOT NULL DROP TABLE Students;
GO
CREATE TABLE Students (
    StudentID INT PRIMARY KEY,
    Name VARCHAR(50),
    Age INT,
    Grade VARCHAR(5)
);
GO

-- From the book, chapter 10: Understanding SQL
-- Run against the StudentDB database (see 00-Setup.sql).

CREATE TABLE Students (
    StudentID INT PRIMARY KEY,
    Name VARCHAR(50),
    Age INT,
    Grade VARCHAR(5)
);

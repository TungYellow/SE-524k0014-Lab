/* SE Lab 6 – Report View (ASP.NET MVC, .NET Framework) – Nguyễn Tùng Anh – 524K0014 */
IF DB_ID('LabDB') IS NULL CREATE DATABASE LabDB;
GO
USE LabDB;
GO
IF OBJECT_ID('Student') IS NOT NULL DROP TABLE Student;
CREATE TABLE Student (
    Id        INT PRIMARY KEY IDENTITY(1,1),
    Name      NVARCHAR(100) NOT NULL,
    BirthDate DATE NOT NULL
);
INSERT INTO Student (Name, BirthDate) VALUES
('John Doe', '2000-01-15'), ('Jane Smith', '1998-05-23'), ('Alice Johnson', '1999-03-12'), ('Bob Brown', '2001-07-19'),
('Charlie Davis', '1997-11-30'), ('Diana Evans', '2002-02-25'), ('Ethan Foster', '1996-09-10'), ('Fiona Green', '2000-12-05'),
('George Harris', '1998-04-18'), ('Hannah King', '1999-06-22'), (N'Nguyễn Tùng Anh', '2006-01-01');
GO

/* SE Lab 6 (Part 1) – ASP.NET MVC (.NET Framework) – database script (Nguyễn Tùng Anh – 524K0014)
   StudentsDB  : section 1 (StudentsApp)
   SchoolMvcDB : Exercise 2–4 (named SchoolMvcDB so it does not clash with the Lab 2 SchoolDB schema) */

-------------------------------------------------- StudentsDB
IF DB_ID('StudentsDB') IS NULL CREATE DATABASE StudentsDB;
GO
USE StudentsDB;
GO
IF OBJECT_ID('tblStudents') IS NOT NULL DROP TABLE tblStudents;
CREATE TABLE tblStudents (
    StudentID      INT PRIMARY KEY IDENTITY(1,1),
    FirstName      NVARCHAR(50)  NOT NULL,
    LastName       NVARCHAR(50)  NOT NULL,
    Email          NVARCHAR(100) NOT NULL,
    EnrollmentDate DATE NOT NULL
);
INSERT INTO tblStudents (FirstName, LastName, Email, EnrollmentDate) VALUES
('Trung', 'Pham', 'trung.pham@seuni.com', '2024-01-15'),
('Michael', 'Pham', 'michael.pham@seuni.com', '2024-02-20'),
(N'Tùng Anh', N'Nguyễn', '524k0014@student.tdtu.edu.vn', '2024-09-05');
GO

-------------------------------------------------- SchoolMvcDB
IF DB_ID('SchoolMvcDB') IS NULL CREATE DATABASE SchoolMvcDB;
GO
USE SchoolMvcDB;
GO
IF OBJECT_ID('Enrollments') IS NOT NULL DROP TABLE Enrollments;
IF OBJECT_ID('Courses')     IS NOT NULL DROP TABLE Courses;
IF OBJECT_ID('Students')    IS NOT NULL DROP TABLE Students;
IF OBJECT_ID('Instructors') IS NOT NULL DROP TABLE Instructors;
IF OBJECT_ID('Departments') IS NOT NULL DROP TABLE Departments;
IF OBJECT_ID('tblUser')     IS NOT NULL DROP TABLE tblUser;
GO
CREATE TABLE Departments (
    DepartmentID INT PRIMARY KEY IDENTITY(1,1),
    Name         NVARCHAR(50) NOT NULL,
    Budget       DECIMAL(18, 2) NOT NULL,
    StartDate    DATE NOT NULL
);
CREATE TABLE Instructors (
    InstructorID INT PRIMARY KEY IDENTITY(1,1),
    FirstName    NVARCHAR(50) NOT NULL,
    LastName     NVARCHAR(50) NOT NULL,
    HireDate     DATE NOT NULL
);
CREATE TABLE Courses (
    CourseID     INT PRIMARY KEY IDENTITY(1,1),
    Title        NVARCHAR(100) NOT NULL,
    Credits      INT NOT NULL,
    DepartmentID INT FOREIGN KEY REFERENCES Departments(DepartmentID)
);
CREATE TABLE Students (
    StudentID      INT PRIMARY KEY IDENTITY(1,1),
    FirstName      NVARCHAR(50) NOT NULL,
    LastName       NVARCHAR(50) NOT NULL,
    EnrollmentDate DATE NOT NULL
);
CREATE TABLE Enrollments (
    EnrollmentID INT PRIMARY KEY IDENTITY(1,1),
    CourseID     INT FOREIGN KEY REFERENCES Courses(CourseID),
    StudentID    INT FOREIGN KEY REFERENCES Students(StudentID),
    Grade        DECIMAL(3, 2)
);
CREATE TABLE tblUser (
    UserID       INT PRIMARY KEY IDENTITY(1,1),
    Username     NVARCHAR(50)  NOT NULL UNIQUE,
    PasswordHash NVARCHAR(64)  NOT NULL,   -- SHA-256 hex of the password (see Security/PasswordHasher.cs)
    Email        NVARCHAR(100),
    FullName     NVARCHAR(100)
);
GO
INSERT INTO Departments (Name, Budget, StartDate) VALUES
('Computer Science', 120000.00, '2023-01-01'), ('Mathematics', 80000.00, '2022-09-01'), ('Software Engineering', 150000.00, '2024-01-01');
INSERT INTO Instructors (FirstName, LastName, HireDate) VALUES
('John', 'Doe', '2020-08-15'), ('Ky-Trung', 'Pham', '2015-09-01'), ('Anna', 'Lee', '2021-02-01');
INSERT INTO Courses (Title, Credits, DepartmentID) VALUES
('Introduction to Programming', 3, 1), ('Discrete Mathematics', 3, 2), ('Software Engineering', 4, 3), ('Web Programming', 3, 1);
INSERT INTO Students (FirstName, LastName, EnrollmentDate) VALUES
('Jane', 'Smith', '2023-09-01'), (N'Tùng Anh', N'Nguyễn', '2024-09-05'), ('Minh', 'Pham', '2024-09-05'), ('Nam', 'Doan', '2024-09-05'), ('Linh', 'Tran', '2023-09-01');
INSERT INTO Enrollments (CourseID, StudentID, Grade) VALUES
(1, 1, 3.5), (3, 2, 3.8), (3, 3, 3.4), (3, 4, 3.6), (1, 2, 3.9), (2, 5, 3.1), (4, 2, NULL);
-- Passwords: admin / admin123, tunganh / 524K0014 (hashed with SHA-256 over NVARCHAR = UTF-16LE)
INSERT INTO tblUser (Username, PasswordHash, Email, FullName) VALUES
('admin',   CONVERT(NVARCHAR(64), HASHBYTES('SHA2_256', N'admin123'), 2), 'admin@school.local', 'Administrator'),
('tunganh', CONVERT(NVARCHAR(64), HASHBYTES('SHA2_256', N'524K0014'), 2), '524k0014@student.tdtu.edu.vn', N'Nguyễn Tùng Anh');
GO

/* SE Lab 8 is Code First: normally you do NOT run this script.
   In Visual Studio > Package Manager Console run:  Add-Migration InitialCreate  then  Update-Database
   (the apps also seed sample data on first run). This script is the equivalent schema, for reference. */
/* SE Lab 8 – equivalent of the InitialCreate migration – Nguyễn Tùng Anh – 524K0014 */
IF DB_ID('SchoolCodeFirstMvcDB') IS NULL CREATE DATABASE SchoolCodeFirstMvcDB;
GO
USE SchoolCodeFirstMvcDB;
GO
IF OBJECT_ID('Enrollments') IS NOT NULL DROP TABLE Enrollments;
IF OBJECT_ID('Courses')     IS NOT NULL DROP TABLE Courses;
IF OBJECT_ID('Students')    IS NOT NULL DROP TABLE Students;
IF OBJECT_ID('Instructors') IS NOT NULL DROP TABLE Instructors;
IF OBJECT_ID('Departments') IS NOT NULL DROP TABLE Departments;
GO
CREATE TABLE Departments (
    DepartmentID INT PRIMARY KEY IDENTITY(1,1),
    DepartmentName NVARCHAR(50) NOT NULL,
    Budget DECIMAL(18, 2) NOT NULL,
    StartDate DATE NOT NULL
);
CREATE TABLE Instructors (
    InstructorID INT PRIMARY KEY IDENTITY(1,1),
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    HireDate DATE NOT NULL
);
CREATE TABLE Courses (
    CourseID INT PRIMARY KEY IDENTITY(1,1),
    Title NVARCHAR(100) NOT NULL,
    Credits INT NOT NULL,
    DepartmentID INT NOT NULL FOREIGN KEY REFERENCES Departments(DepartmentID)
);
CREATE TABLE Students (
    StudentID INT PRIMARY KEY IDENTITY(1,1),
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    EnrollmentDate DATE NOT NULL
);
CREATE TABLE Enrollments (
    EnrollmentID INT PRIMARY KEY IDENTITY(1,1),
    CourseID INT NOT NULL FOREIGN KEY REFERENCES Courses(CourseID),
    StudentID INT NOT NULL FOREIGN KEY REFERENCES Students(StudentID),
    Grade DECIMAL(3, 2) NOT NULL
);
GO
INSERT INTO Departments (DepartmentName, Budget, StartDate) VALUES ('Computer Science', 120000.00, '2023-01-01'), ('Software Engineering', 150000.00, '2024-01-01');
INSERT INTO Instructors (FirstName, LastName, HireDate) VALUES ('John', 'Doe', '2020-08-15'), ('Ky-Trung', 'Pham', '2015-09-01');
INSERT INTO Courses (Title, Credits, DepartmentID) VALUES ('Introduction to Programming', 3, 1), ('Software Engineering', 4, 2);
INSERT INTO Students (FirstName, LastName, EnrollmentDate) VALUES ('Jane', 'Smith', '2023-09-01'), (N'Tùng Anh', N'Nguyễn', '2024-09-05'), ('Minh', 'Pham', '2024-09-05');
INSERT INTO Enrollments (CourseID, StudentID, Grade) VALUES (1, 1, 3.5), (2, 2, 3.8), (1, 2, 3.9), (2, 3, 3.4);
GO

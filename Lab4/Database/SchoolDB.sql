/* SE Lab 3–4 – SchoolDB script (same schema as Lab 2, users admin/admin123) (Nguyễn Tùng Anh – 524K0014)
   Run in SSMS: creates Lab2DB (Exercise 1) and SchoolDB (Exercise 2 + Homework). */

-------------------------------------------------- Exercise 1: Lab2DB
IF DB_ID('Lab2DB') IS NULL CREATE DATABASE Lab2DB;
GO
USE Lab2DB;
GO
IF OBJECT_ID('tblUsers') IS NOT NULL DROP TABLE tblUsers;
CREATE TABLE tblUsers (
    UserID   INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(50) NOT NULL
);
INSERT INTO tblUsers (Username, Password) VALUES ('user1', 'password1'), ('user2', 'password2'), ('tunganh', '524K0014');
GO

-------------------------------------------------- Exercise 2 + Homework: SchoolDB
IF DB_ID('SchoolDB') IS NULL CREATE DATABASE SchoolDB;
GO
USE SchoolDB;
GO
IF OBJECT_ID('tblStudentCourses') IS NOT NULL DROP TABLE tblStudentCourses;
IF OBJECT_ID('tblCourses')        IS NOT NULL DROP TABLE tblCourses;
IF OBJECT_ID('tblInstructors')    IS NOT NULL DROP TABLE tblInstructors;
IF OBJECT_ID('tblDepartments')    IS NOT NULL DROP TABLE tblDepartments;
IF OBJECT_ID('tblStudents')       IS NOT NULL DROP TABLE tblStudents;
IF OBJECT_ID('tblUsers')          IS NOT NULL DROP TABLE tblUsers;
GO
CREATE TABLE tblUsers (
    UserID   INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(50) NOT NULL
);
INSERT INTO tblUsers (Username, Password) VALUES ('admin', 'admin123'), ('tunganh', '524K0014');

CREATE TABLE tblStudents (
    StudentID    INT PRIMARY KEY IDENTITY(1,1),
    StudentName  NVARCHAR(100) NOT NULL,
    DateOfBirth  DATE NOT NULL,
    City         NVARCHAR(50) NOT NULL,
    Age          INT NOT NULL,
    YearOfEnroll INT NOT NULL,
    Major        NVARCHAR(50),
    GPA          DECIMAL(3, 2)
);
INSERT INTO tblStudents (StudentName, DateOfBirth, City, Age, YearOfEnroll, Major, GPA) VALUES
('Trung Pham',      '2000-01-15', 'HCMC',        24, 2018, 'Computer Science', 3.5),
('Jane Smith',      '1999-05-22', 'Los Angeles', 25, 2017, 'Mathematics',      3.8),
('Alice Johnson',   '2001-03-10', 'Chicago',     23, 2019, 'Physics',          3.6),
('Bob Brown',       '2002-07-30', 'Houston',     22, 2020, 'Chemistry',        3.7),
(N'Nguyễn Tùng Anh','2006-01-01', 'HCMC',        20, 2024, 'Software Engineering', 3.6);

CREATE TABLE tblDepartments (
    DepartmentID   INT PRIMARY KEY IDENTITY(1,1),
    DepartmentName NVARCHAR(100) NOT NULL
);
INSERT INTO tblDepartments (DepartmentName) VALUES ('Computer Science'), ('Mathematics'), ('Physics'), ('Chemistry');

CREATE TABLE tblInstructors (
    InstructorID   INT PRIMARY KEY IDENTITY(1,1),
    InstructorName NVARCHAR(100) NOT NULL,
    DepartmentID   INT NOT NULL
);
INSERT INTO tblInstructors (InstructorName, DepartmentID) VALUES
('Dr. John Smith', 1), ('Dr. Jane Doe', 2), ('Dr. Alice Brown', 3), ('Dr. Bob White', 4);

CREATE TABLE tblCourses (
    CourseID     INT PRIMARY KEY IDENTITY(1,1),
    CourseName   NVARCHAR(100) NOT NULL,
    Credits      INT NOT NULL,
    DepartmentID INT NOT NULL,
    InstructorID INT NOT NULL
);
INSERT INTO tblCourses (CourseName, Credits, DepartmentID, InstructorID) VALUES
('Introduction to Computer Science', 3, 1, 1), ('Calculus I', 4, 2, 2), ('Physics I', 4, 3, 3), ('Organic Chemistry', 4, 4, 4);

CREATE TABLE tblStudentCourses (
    StudentID INT NOT NULL,
    CourseID  INT NOT NULL,
    PRIMARY KEY (StudentID, CourseID),
    FOREIGN KEY (StudentID) REFERENCES tblStudents(StudentID)
);
INSERT INTO tblStudentCourses (StudentID, CourseID) VALUES (1,1), (1,2), (2,3), (3,4), (4,1), (4,3), (5,1);

-- Establish relationships
ALTER TABLE tblCourses ADD CONSTRAINT FK_Courses_Departments FOREIGN KEY (DepartmentID) REFERENCES tblDepartments(DepartmentID);
ALTER TABLE tblCourses ADD CONSTRAINT FK_Courses_Instructors FOREIGN KEY (InstructorID) REFERENCES tblInstructors(InstructorID);
ALTER TABLE tblInstructors ADD CONSTRAINT FK_Instructors_Departments FOREIGN KEY (DepartmentID) REFERENCES tblDepartments(DepartmentID);
ALTER TABLE tblStudentCourses ADD CONSTRAINT FK_StudentCourses_Courses FOREIGN KEY (CourseID) REFERENCES tblCourses(CourseID);
GO
CREATE OR ALTER PROCEDURE GetCourses
AS
BEGIN
    SELECT CourseID, CourseName FROM tblCourses ORDER BY CourseName;
END
GO

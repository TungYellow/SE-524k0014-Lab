/* ============================================================
   SE Lab 2 - Database creation script
   Student: Nguyen Tung Anh - 524K0014
   NOTE: The lab sheet named two different databases for Exercise 1
   ("Lab2DB" in the setup step, "LoginDB" in the connection-string
   example). This is corrected here to a single consistent name,
   Lab2DB, as instructed in the assignment notes ("please correct
   typos/mistakes by yourself").
   ============================================================ */

/* ---------- 1. Lab2DB : used by Exercise 1 (Login Window) ---------- */
IF DB_ID('Lab2DB') IS NULL
    CREATE DATABASE Lab2DB;
GO

USE Lab2DB;
GO

IF OBJECT_ID('dbo.tblUsers', 'U') IS NOT NULL DROP TABLE dbo.tblUsers;
GO

CREATE TABLE tblUsers (
    UserID   INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL,
    Password NVARCHAR(50) NOT NULL
);
GO

INSERT INTO tblUsers (Username, Password) VALUES ('user1', 'password1');
INSERT INTO tblUsers (Username, Password) VALUES ('user2', 'password2');
GO


/* ---------- 2. SchoolDB : used by Exercise 2 and the Homework ---------- */
IF DB_ID('SchoolDB') IS NULL
    CREATE DATABASE SchoolDB;
GO

USE SchoolDB;
GO

IF OBJECT_ID('dbo.tblStudentCourses', 'U') IS NOT NULL DROP TABLE dbo.tblStudentCourses;
IF OBJECT_ID('dbo.tblCourses', 'U') IS NOT NULL DROP TABLE dbo.tblCourses;
IF OBJECT_ID('dbo.tblInstructors', 'U') IS NOT NULL DROP TABLE dbo.tblInstructors;
IF OBJECT_ID('dbo.tblDepartments', 'U') IS NOT NULL DROP TABLE dbo.tblDepartments;
IF OBJECT_ID('dbo.tblStudents', 'U') IS NOT NULL DROP TABLE dbo.tblStudents;
IF OBJECT_ID('dbo.tblUsers', 'U') IS NOT NULL DROP TABLE dbo.tblUsers;
GO

-- Login table (Homework login form also uses tblUsers, inside SchoolDB)
CREATE TABLE tblUsers (
    UserID   INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL,
    Password NVARCHAR(50) NOT NULL
);
GO
INSERT INTO tblUsers (Username, Password) VALUES ('user1', 'password1');
INSERT INTO tblUsers (Username, Password) VALUES ('user2', 'password2');
GO

CREATE TABLE tblStudents (
    StudentID    INT IDENTITY(1,1) PRIMARY KEY,
    StudentName  NVARCHAR(100) NOT NULL,
    DateOfBirth  DATE NOT NULL,
    City         NVARCHAR(50) NOT NULL,
    Age          INT NOT NULL,
    YearOfEnroll INT NOT NULL,
    Major        NVARCHAR(50),
    GPA          DECIMAL(3,2)
);
GO

INSERT INTO tblStudents (StudentName, DateOfBirth, City, Age, YearOfEnroll, Major, GPA) VALUES
('Trung Pham',    '2000-01-15', 'HCMC',        24, 2018, 'Computer Science', 3.5),
('Jane Smith',    '1999-05-22', 'Los Angeles', 25, 2017, 'Mathematics',      3.8),
('Alice Johnson', '2001-03-10', 'Chicago',     23, 2019, 'Physics',          3.6),
('Bob Brown',     '2002-07-30', 'Houston',     22, 2020, 'Chemistry',        3.7);
GO

CREATE TABLE tblDepartments (
    DepartmentID   INT IDENTITY(1,1) PRIMARY KEY,
    DepartmentName NVARCHAR(100) NOT NULL
);
GO
INSERT INTO tblDepartments (DepartmentName) VALUES
('Computer Science'), ('Mathematics'), ('Physics'), ('Chemistry');
GO

CREATE TABLE tblInstructors (
    InstructorID   INT IDENTITY(1,1) PRIMARY KEY,
    InstructorName NVARCHAR(100) NOT NULL,
    Email          NVARCHAR(100)
);
GO
INSERT INTO tblInstructors (InstructorName, Email) VALUES
('Dr. Nguyen Van A', 'nva@tdtu.edu.vn'),
('Dr. Tran Thi B',   'ttb@tdtu.edu.vn');
GO

CREATE TABLE tblCourses (
    CourseID     INT IDENTITY(1,1) PRIMARY KEY,
    CourseName   NVARCHAR(100) NOT NULL,
    DepartmentID INT NOT NULL,
    InstructorID INT NOT NULL,
    CONSTRAINT FK_Courses_Departments FOREIGN KEY (DepartmentID) REFERENCES tblDepartments(DepartmentID),
    CONSTRAINT FK_Courses_Instructors FOREIGN KEY (InstructorID) REFERENCES tblInstructors(InstructorID)
);
GO
INSERT INTO tblCourses (CourseName, DepartmentID, InstructorID) VALUES
('Software Engineering', 1, 1),
('Calculus I',            2, 2),
('General Physics',       3, 2);
GO

-- Many-to-many: students <-> courses
CREATE TABLE tblStudentCourses (
    StudentID INT NOT NULL,
    CourseID  INT NOT NULL,
    CONSTRAINT PK_StudentCourses PRIMARY KEY (StudentID, CourseID),
    CONSTRAINT FK_SC_Students FOREIGN KEY (StudentID) REFERENCES tblStudents(StudentID),
    CONSTRAINT FK_SC_Courses  FOREIGN KEY (CourseID)  REFERENCES tblCourses(CourseID)
);
GO
INSERT INTO tblStudentCourses (StudentID, CourseID) VALUES (1, 1), (2, 2), (3, 3);
GO

IF OBJECT_ID('dbo.GetCourses', 'P') IS NOT NULL DROP PROCEDURE dbo.GetCourses;
GO
CREATE PROCEDURE GetCourses
AS
BEGIN
    SET NOCOUNT ON;
    SELECT CourseID, CourseName FROM tblCourses ORDER BY CourseName;
END
GO

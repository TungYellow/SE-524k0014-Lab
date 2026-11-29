/* SE Lab 3 / Lab 4 – database script (Nguyễn Tùng Anh – 524K0014)
   LabDB  : Exercise 1–3 (Customers, Products, Suppliers, tblUsers)
   SchoolDB: Homework – run Lab2/Database/Lab2.sql (same School Management schema as Lab 2). */
IF DB_ID('LabDB') IS NULL CREATE DATABASE LabDB;
GO
USE LabDB;
GO
IF OBJECT_ID('Products')  IS NOT NULL DROP TABLE Products;
IF OBJECT_ID('Suppliers') IS NOT NULL DROP TABLE Suppliers;
IF OBJECT_ID('Customers') IS NOT NULL DROP TABLE Customers;
IF OBJECT_ID('tblUsers')  IS NOT NULL DROP TABLE tblUsers;
GO
CREATE TABLE Customers (
    Id    INT PRIMARY KEY IDENTITY(1,1),
    Name  NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL
);
INSERT INTO Customers (Name, Email) VALUES
('John Doe', 'john.doe@tdtu.com'), ('Jane Smith', 'jane.smith@tdtu.com'), ('Trung Pham', 'trung.pham@tdtu.com'),
('Emily Davis', 'emily.davis@tdtu.com'), ('Thai Pham', 'thai.pham@etdtu.com'), (N'Nguyễn Tùng Anh', '524k0014@student.tdtu.edu.vn');

CREATE TABLE Suppliers (
    Id      INT PRIMARY KEY IDENTITY(1,1),
    Name    NVARCHAR(100) NOT NULL,
    Phone   NVARCHAR(20),
    Address NVARCHAR(200)
);
INSERT INTO Suppliers (Name, Phone, Address) VALUES
(N'Vinamilk', '028 5415 5555', N'District 7, HCMC'), (N'FPT Trading', '028 7300 2222', N'District 3, HCMC'), (N'Thien Long', '028 3750 5555', N'Binh Tan, HCMC');

CREATE TABLE Products (
    Id         INT PRIMARY KEY IDENTITY(1,1),
    Name       NVARCHAR(100) NOT NULL,
    Price      DECIMAL(18,2) NOT NULL CHECK (Price >= 0),
    Stock      INT NOT NULL DEFAULT 0,
    SupplierId INT NOT NULL REFERENCES Suppliers(Id)
);
INSERT INTO Products (Name, Price, Stock, SupplierId) VALUES
(N'Fresh milk 1L', 32000, 120, 1), (N'Laptop Dell Inspiron 15', 15990000, 8, 2), (N'Gel pen TL-079', 5000, 500, 3);

CREATE TABLE tblUsers (
    UserID   INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(50) NOT NULL
);
INSERT INTO tblUsers (Username, Password) VALUES ('admin', 'admin123'), ('tunganh', '524K0014');
GO

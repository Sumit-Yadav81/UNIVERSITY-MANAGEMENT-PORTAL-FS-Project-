-- University Management Portal: database script (SQL Server / SQL Server Express)
-- Run once in SQL Server Management Studio on a fresh server.

CREATE DATABASE UniversityDB;
GO
USE UniversityDB;
GO

CREATE TABLE Users (
  UserId INT IDENTITY(1,1) PRIMARY KEY,
  Username NVARCHAR(50) NOT NULL UNIQUE,
  PasswordHash NVARCHAR(100) NOT NULL,
  Role NVARCHAR(20) NOT NULL CHECK (Role IN ('Admin','Faculty','Student'))
);
CREATE TABLE Departments (
  DeptId INT IDENTITY(1,1) PRIMARY KEY,
  DeptName NVARCHAR(80) NOT NULL,
  HOD NVARCHAR(80)
);
CREATE TABLE Faculty (
  FacultyId INT IDENTITY(1,1) PRIMARY KEY,
  UserId INT REFERENCES Users(UserId),
  Name NVARCHAR(80) NOT NULL,
  DeptId INT REFERENCES Departments(DeptId)
);
CREATE TABLE Students (
  StudentId INT IDENTITY(1,1) PRIMARY KEY,
  UserId INT REFERENCES Users(UserId),
  Name NVARCHAR(80) NOT NULL,
  RollNo NVARCHAR(20) NOT NULL UNIQUE,
  Email NVARCHAR(100),
  DeptId INT REFERENCES Departments(DeptId)
);
CREATE TABLE Courses (
  CourseId INT IDENTITY(1,1) PRIMARY KEY,
  CourseName NVARCHAR(100) NOT NULL,
  Credits INT NOT NULL,
  DeptId INT REFERENCES Departments(DeptId),
  FacultyId INT REFERENCES Faculty(FacultyId)
);
CREATE TABLE Attendance (
  AttId INT IDENTITY(1,1) PRIMARY KEY,
  StudentId INT NOT NULL REFERENCES Students(StudentId),
  CourseId INT NOT NULL REFERENCES Courses(CourseId),
  AttDate DATE NOT NULL,
  Status CHAR(1) NOT NULL CHECK (Status IN ('P','A')),
  CONSTRAINT UQ_Attendance UNIQUE (StudentId, CourseId, AttDate)
);
CREATE TABLE Results (
  ResultId INT IDENTITY(1,1) PRIMARY KEY,
  StudentId INT NOT NULL REFERENCES Students(StudentId),
  CourseId INT NOT NULL REFERENCES Courses(CourseId),
  Marks INT NOT NULL CHECK (Marks BETWEEN 0 AND 100),
  Grade NVARCHAR(2),
  CONSTRAINT UQ_Results UNIQUE (StudentId, CourseId)
);
CREATE TABLE Notices (
  NoticeId INT IDENTITY(1,1) PRIMARY KEY,
  Title NVARCHAR(150) NOT NULL,
  Message NVARCHAR(MAX),
  PostedOn DATETIME DEFAULT GETDATE()
);
GO

-- Seed data. Password hashes are SHA-256 hex, the same format HashHelper.Sha256 produces.
INSERT INTO Departments (DeptName, HOD) VALUES ('Computer Science and Engineering', 'Head of Department');

INSERT INTO Users (Username, PasswordHash, Role) VALUES
 ('admin',    CONVERT(NVARCHAR(100), HASHBYTES('SHA2_256', CAST('admin123'   AS VARBINARY(MAX))), 2), 'Admin'),
 ('faculty1', CONVERT(NVARCHAR(100), HASHBYTES('SHA2_256', CAST('faculty123' AS VARBINARY(MAX))), 2), 'Faculty');

INSERT INTO Faculty (UserId, Name, DeptId)
SELECT UserId, 'Faculty Member', 1 FROM Users WHERE Username = 'faculty1';

INSERT INTO Courses (CourseName, Credits, DeptId, FacultyId)
SELECT 'Data Structures', 4, 1, FacultyId FROM Faculty;
INSERT INTO Courses (CourseName, Credits, DeptId, FacultyId)
SELECT 'DBMS', 4, 1, FacultyId FROM Faculty;
INSERT INTO Courses (CourseName, Credits, DeptId, FacultyId)
SELECT '.NET Programming', 4, 1, FacultyId FROM Faculty;

-- Students with roll numbers 76 to 84 (rename them in the portal). Login: student76 / student123, etc.
DECLARE @i INT = 76;
WHILE @i <= 84
BEGIN
  INSERT INTO Users (Username, PasswordHash, Role)
  VALUES ('student' + CAST(@i AS VARCHAR(5)),
          CONVERT(NVARCHAR(100), HASHBYTES('SHA2_256', CAST('student123' AS VARBINARY(MAX))), 2),
          'Student');
  INSERT INTO Students (UserId, Name, RollNo, Email, DeptId)
  SELECT UserId, 'Student ' + CAST(@i AS VARCHAR(5)), CAST(@i AS VARCHAR(5)),
         'student' + CAST(@i AS VARCHAR(5)) + '@uu.edu', 1
  FROM Users WHERE Username = 'student' + CAST(@i AS VARCHAR(5));
  SET @i = @i + 1;
END

-- Sample attendance and marks for the first course so the dashboards show data.
INSERT INTO Attendance (StudentId, CourseId, AttDate, Status)
SELECT StudentId, 1, '2026-11-30', CASE WHEN CAST(RollNo AS INT) % 3 = 0 THEN 'A' ELSE 'P' END FROM Students;

INSERT INTO Results (StudentId, CourseId, Marks, Grade)
SELECT StudentId, 1, Marks, CASE WHEN Marks >= 80 THEN 'A' WHEN Marks >= 60 THEN 'B' ELSE 'C' END
FROM (SELECT StudentId, 50 + CAST(RollNo AS INT) % 40 AS Marks FROM Students) x;

INSERT INTO Notices (Title, Message) VALUES
 ('Welcome to the University Portal', 'Attendance and results are now available online.');
GO

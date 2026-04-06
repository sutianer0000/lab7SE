CREATE DATABASE ex2lab6;
GO

USE ex2lab6;
GO

-- Departments
CREATE TABLE Departments (
    DepartmentID INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(50) NOT NULL,
    Budget DECIMAL(18,2) NOT NULL,
    StartDate DATE NOT NULL
);

-- Instructors
CREATE TABLE Instructors (
    InstructorID INT PRIMARY KEY IDENTITY(1,1),
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    HireDate DATE NOT NULL
);

-- Courses
CREATE TABLE Courses (
    CourseID INT PRIMARY KEY IDENTITY(1,1),
    Title NVARCHAR(100) NOT NULL,
    Credits INT NOT NULL,
    DepartmentID INT NOT NULL,
    FOREIGN KEY (DepartmentID) REFERENCES Departments(DepartmentID)
);

-- Students
CREATE TABLE Students (
    StudentID INT PRIMARY KEY IDENTITY(1,1),
    FirstName NVARCHAR(50) NOT NULL,
    LastName NVARCHAR(50) NOT NULL,
    EnrollmentDate DATE NOT NULL
);

-- Enrollments
CREATE TABLE Enrollments (
    EnrollmentID INT PRIMARY KEY IDENTITY(1,1),
    CourseID INT NOT NULL,
    StudentID INT NOT NULL,
    Grade DECIMAL(3,2) CHECK (Grade BETWEEN 0 AND 4),
    FOREIGN KEY (CourseID) REFERENCES Courses(CourseID),
    FOREIGN KEY (StudentID) REFERENCES Students(StudentID)
);
select * from Enrollments
-- Insert sample data
INSERT INTO Departments (Name, Budget, StartDate)
VALUES ('Computer Science', 120000.00, '2023-01-01');


INSERT INTO Instructors (FirstName, LastName, HireDate)
VALUES ('John', 'Doe', '2020-08-15');

INSERT INTO Courses (Title, Credits, DepartmentID)
VALUES ('Introduction to Programming', 3, 1);

INSERT INTO Courses (Title, Credits, DepartmentID)
VALUES ('Software Engineer', 4, 1);


INSERT INTO Students (FirstName, LastName, EnrollmentDate)
VALUES ('Jane', 'Smith', '2023-09-01');

INSERT INTO Students (FirstName, LastName, EnrollmentDate)
VALUES ('Thinh', 'Nguyen', '2023-09-01');



INSERT INTO Enrollments (CourseID, StudentID, Grade)
VALUES (1, 1, 3.5);

INSERT INTO Enrollments (CourseID, StudentID, Grade)
VALUES (3, 2, 3.8);

select * from Courses
select * from Students
select * from Instructors
select * from Enrollments

CREATE TABLE tblUser (
    UserID INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    CreatedDate DATETIME DEFAULT GETDATE()
);

INSERT INTO tblUser (Username, Password, Email)
VALUES 
('admin', '123456', 'admin@gmail.com'),
('john', 'password123', 'john@gmail.com'),
('alice', 'alice123', 'alice@gmail.com');
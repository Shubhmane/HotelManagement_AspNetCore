-- SQL Server script to create database and tables (simplified)
CREATE DATABASE HotelManagementDb;
GO
USE HotelManagementDb;
GO

CREATE TABLE Users (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(100) NOT NULL,
    Password NVARCHAR(200) NOT NULL,
    Role NVARCHAR(50) NOT NULL,
    FullName NVARCHAR(200) NULL
);

CREATE TABLE Rooms (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Number NVARCHAR(50) NOT NULL,
    Type NVARCHAR(50) NOT NULL,
    PricePerNight DECIMAL(18,2) NOT NULL,
    IsAvailable BIT NOT NULL DEFAULT 1
);

CREATE TABLE Bookings (
    Id INT PRIMARY KEY IDENTITY(1,1),
    RoomId INT FOREIGN KEY REFERENCES Rooms(Id),
    UserId INT FOREIGN KEY REFERENCES Users(Id),
    CheckIn DATETIME2 NOT NULL,
    CheckOut DATETIME2 NOT NULL,
    TotalPrice DECIMAL(18,2) NOT NULL
);

-- Seed admin user (password in plain text: admin123)
INSERT INTO Users (Username, Password, Role, FullName) VALUES ('admin','admin123','Admin','Admin User');

-- Optional: seed sample rooms
INSERT INTO Rooms (Number, Type, PricePerNight, IsAvailable) VALUES ('101','Deluxe',1500,1);
INSERT INTO Rooms (Number, Type, PricePerNight, IsAvailable) VALUES ('102','Standard',800,1);

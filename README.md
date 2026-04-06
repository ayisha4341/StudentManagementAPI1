# Student Management System API

This is a technical assignment for Zest India IT Pvt Ltd. It is a robust, secure, and layered Web API built using **ASP.NET Core 8.0**.

##  Features
* **CRUD Operations:** Full management of Student records.
* **JWT Authentication:** Secure endpoints using JSON Web Tokens.
* **Layered Architecture:** Clear separation of Controller, Service, and Repository layers.
* **Global Exception Handling:** Custom middleware to handle errors gracefully.
* **Swagger Integration:** Fully documented API endpoints with "Authorize" support.

##  Tech Stack
* **Framework:** .NET 8.0
* **Database:** SQL Server
* **ORM:** Entity Framework Core
* **Security:** System.IdentityModel.Tokens.Jwt

## Setup Instructions

### 1. Database Setup
Execute the following SQL script in your **SQL Server Management Studio (SSMS)**:

```sql
CREATE DATABASE StudentManagementDB;
GO
USE StudentManagementDB;
GO
CREATE TABLE Students (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    Age INT NOT NULL,
    Course NVARCHAR(100) NOT NULL,
    CreatedDate DATETIME2 DEFAULT GETDATE()
);

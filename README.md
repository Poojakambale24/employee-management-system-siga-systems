# Employee Management System

A web-based Employee Management System developed using ASP.NET Core MVC, Entity Framework Core, and SQL Server. The system provides a centralized platform for managing employee information, departments, attendance records, and dashboard analytics.

## Project Overview

The Employee Management System is designed to simplify employee data management and reduce manual record handling. It allows administrators to add, view, update, delete, and search employee records while managing departments and employee attendance through a responsive web interface.

## Features

- Secure Admin Login
- Employee Management
- Add New Employees
- View Employee Details
- Update Employee Information
- Delete Employee Records
- Search Employees by Name or Email
- Filter Employees by Department
- Employee Profile Image Upload
- Active / Inactive Employee Status
- Pagination for Employee Records
- Department Management
- Attendance Management
- Dashboard Analytics
- Reports and Data Visualization
- Responsive User Interface

## Technologies Used

### Frontend
- HTML5
- CSS3
- JavaScript
- Bootstrap
- Razor Views

### Backend
- C#
- ASP.NET Core MVC
- Entity Framework Core

### Database
- Microsoft SQL Server

### Tools
- Visual Studio
- SQL Server Management Studio (SSMS)
- Git
- GitHub

## Project Architecture

The project follows the Model-View-Controller (MVC) architecture.

User
↓
View (Razor Views)
↓
Controller
↓
Entity Framework Core
↓
AppDbContext
↓
SQL Server Database

### Model

Models represent application data and database entities.

Main models include:

- Employee
- User
- Department
- Attendance

### View

Razor Views provide the frontend user interface for displaying and managing application data.

### Controller

Controllers handle incoming user requests, application logic, and communication between Views and the database.

### Entity Framework Core

Entity Framework Core acts as an Object-Relational Mapper (ORM) between the ASP.NET Core application and SQL Server.

It automatically translates C# and LINQ operations into SQL queries.

## Database Structure

The system contains the following main tables:

### Users
Stores administrator login and user information.

### Employees
Stores employee details including:

- Employee ID
- Name
- Email
- Department
- Gender
- Date of Joining
- Active Status
- Profile Image

### Departments
Stores department information including:

- Department ID
- Department Name
- Employee Count
- Project Count

### Attendance
Stores employee attendance information including:

- Attendance ID
- Employee Name
- Date
- Status
- Check-In Time
- Check-Out Time

## Employee CRUD Operations

### Create

Administrators can add new employee records along with profile images.

### Read

Employee records can be viewed, searched, filtered, and displayed using pagination.

### Update

Existing employee information can be modified through the Edit functionality.

### Delete

Employee records can be permanently removed from the system.

## Employee Management Flow

User
↓
Employee Management Page
↓
EmployeesController
↓
Entity Framework Core
↓
AppDbContext
↓
SQL Server
↓
Employees Table
↓
Updated Data
↓
Razor View

## Entity Framework Core

Database operations are performed using Entity Framework Core.

Example:

```csharp
_context.Employees.Add(employee);
await _context.SaveChangesAsync();

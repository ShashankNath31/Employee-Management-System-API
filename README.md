# Employee Management System API

Enterprise-style ASP.NET Core Web API covering Identity authentication, JWT authorization, employee CRUD, departments, leave workflow, EF Core, MySQL, Serilog, Swagger, middleware, repositories, services, DTOs, validation, and async database calls.

## Tech Stack

- ASP.NET Core 8 Web API
- ASP.NET Core Identity
- JWT Bearer authentication
- Entity Framework Core with Pomelo MySQL provider
- MySQL database: `EmployeeManagementDB`
- Serilog console/file logging
- Swagger/OpenAPI

## Important Configuration

The default connection string is in `appsettings.json`:

```json
"DefaultConnection": "Server=localhost;Port=3306;Database=EmployeeManagementDB;User=root;Password=Axelblaze10;"
```

For production, move secrets to user secrets, environment variables, or a secret manager. Also replace the `Jwt:Key` value with a long random secret.

## Run Locally

Install the .NET 8 SDK first. This workspace terminal currently does not have `dotnet` available on PATH.

```powershell
mysql -u root -p -e "CREATE DATABASE IF NOT EXISTS EmployeeManagementDB;"
dotnet tool install --global dotnet-ef
dotnet restore
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```

Open Swagger:

```text
https://localhost:7080/swagger
http://localhost:5080/swagger
```

The first registered user is automatically assigned `Admin`, `Manager`, and `User`. Later registered users get `User`. Admins can assign additional roles with `POST /api/auth/assign-role`.

## API Summary

Auth:

- `POST /api/auth/register`
- `POST /api/auth/login`
- `POST /api/auth/assign-role` Admin

Departments:

- `GET /api/departments`
- `GET /api/departments/{id}`
- `POST /api/departments` Admin
- `PUT /api/departments/{id}` Admin
- `DELETE /api/departments/{id}` Admin

Employees:

- `GET /api/employees`
- `GET /api/employees/{id}`
- `POST /api/employees` Admin
- `PUT /api/employees/{id}` Admin
- `DELETE /api/employees/{id}` Admin

Leaves:

- `GET /api/leaves` Admin or Manager
- `GET /api/leaves/employee/{employeeId}`
- `POST /api/leaves/apply`
- `PUT /api/leaves/{id}/cancel`
- `PUT /api/leaves/{id}/approve` Admin or Manager
- `PUT /api/leaves/{id}/reject` Admin or Manager

## MySQL Reporting Objects

After EF migrations create tables, run:

```powershell
mysql -u root -p EmployeeManagementDB < Database/Scripts/mysql-reporting.sql
```

This creates:

- `vw_employee_department_leave_summary`
- `sp_GetEmployeeLeaveHistory`
- `sp_GetDepartmentHeadcount`

## Learning Points Covered

- `DbContext`, `DbSet`, migrations, LINQ, `Include()`, `AsNoTracking()`
- Repository pattern and service layer
- One-to-many relationship: Department -> Employees
- Foreign keys and navigation properties
- Identity tables mapped as `Users`, `Roles`, `UserRoles`, and related tables
- JWT authentication and role authorization with Admin, Manager, and User roles
- Global exception middleware and custom exceptions
- Serilog logging and request logging
- Async methods and `await _context.SaveChangesAsync()`
- MySQL views, joins, indexes, and stored procedures

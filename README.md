# Employee Management System API

Enterprise-style ASP.NET Core Web API and Blazor operations console covering Identity authentication, JWT authorization, employee CRUD, departments, leave workflow, customer KYC, EF Core, SQL Server, Serilog, Swagger, middleware, repositories, services, DTOs, validation, and async database calls.

## Tech Stack

- ASP.NET Core 8 Web API
- Blazor Server interactive UI
- ASP.NET Core Identity
- JWT Bearer authentication
- Entity Framework Core with SQL Server provider
- SQL Server LocalDB database: `EmployeeManagementDB`
- Serilog console/file logging
- Swagger/OpenAPI

## Important Configuration

The default connection string is in `appsettings.json`:

```json
"DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=EmployeeManagementDB;Trusted_Connection=True;TrustServerCertificate=True;"
```

For production, move secrets to user secrets, environment variables, or a secret manager. Also replace the `Jwt:Key` value with a long random secret.

For release and hosting steps, see:

- [DEPLOYMENT_CHECKLIST.md](DEPLOYMENT_CHECKLIST.md)
- [RELEASE_PROCESS.md](RELEASE_PROCESS.md)
- [SECURITY.md](SECURITY.md)

## Run Locally

Install the .NET 8 SDK, SQL Server LocalDB or SQL Server Express/Developer, and SSMS.

```powershell
dotnet tool install --global dotnet-ef
dotnet restore
dotnet ef database update
dotnet run
```

Open Swagger:

```text
https://localhost:7080/swagger
http://localhost:5080/swagger
```

Open the Blazor banking operations console:

```text
https://localhost:7080
http://localhost:5080
```

If those ports are busy, run another local port:

```powershell
dotnet run --urls http://localhost:5090
```

The first registered user is automatically assigned `Admin`, `Manager`, and `User`. Later registered users get `User`. Admins can assign additional roles with `POST /api/auth/assign-role`.

## Run Tests

Run all tests:

```powershell
dotnet test
```

Run the current CustomerService coverage gate:

```powershell
dotnet test EmployeeManagement.Api.Tests\EmployeeManagement.Api.Tests.csproj /p:CollectCoverage=true /p:CoverletOutputFormat=json /p:CoverletOutput=..\artifacts\coverage\coverage.json /p:Include="[EmployeeManagement.Api]EmployeeManagement.Api.Services.CustomerService" /p:Threshold=90 /p:ThresholdType=line /p:ThresholdStat=total
```

## API Summary

The project now has both API endpoints and a Blazor UI. The Blazor UI is the main practice surface for recreating banking application support work, while Swagger remains useful for testing APIs directly.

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

Customers:

- `GET /api/customers`
- `GET /api/customers?kycStatus=Pending`
- `GET /api/customers/{id}`
- `POST /api/customers` Admin or Manager
- `PUT /api/customers/{id}` Admin or Manager
- `PUT /api/customers/{id}/kyc` Admin or Manager
- `DELETE /api/customers/{id}` Admin

Blazor screens:

- `/` operations dashboard
- `/customers` customer and KYC workbench
- `/incidents` production incident practice board
- `/roadmap` banking lab implementation roadmap

Operations endpoints:

- `GET /health`
- `GET /ready`

## SQL Server Reporting Objects

After EF migrations create tables, run:

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -d EmployeeManagementDB -E -i Database\Scripts\sqlserver-reporting.sql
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
- SQL Server views, joins, indexes, and stored procedures

# Support Runbook

This runbook is for practicing how to support this API like a real banking system.

## First Checks

When someone reports an issue, collect:

- Environment: local, test, UAT, production-like.
- Endpoint or report name.
- Request payload or query parameters.
- User email and role.
- Exact time of failure.
- HTTP status code.
- Error message from Swagger, Postman, or UI.

## Local API Checks

Check whether the API is running:

```powershell
Get-NetTCPConnection -LocalPort 5080
Get-NetTCPConnection -LocalPort 7080
```

Check logs:

```powershell
Get-ChildItem Logs
Get-Content Logs\*.txt -Tail 100
```

Run the API:

```powershell
dotnet restore
dotnet build
dotnet run
```

Open Swagger:

```text
http://localhost:5080/swagger
https://localhost:7080/swagger
```

## Database Checks

Check database exists:

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -Q "SELECT name FROM sys.databases WHERE name = 'EmployeeManagementDB';"
```

Check tables:

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -d EmployeeManagementDB -E -Q "SELECT name FROM sys.tables ORDER BY name;"
```

Check recent employees:

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -d EmployeeManagementDB -E -Q "SELECT TOP 10 Id, FirstName, LastName, Email FROM Employees ORDER BY Id DESC;"
```

Check recent leaves:

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -d EmployeeManagementDB -E -Q "SELECT TOP 10 Id, EmployeeId, LeaveType, Status, StartDate, EndDate FROM Leaves ORDER BY Id DESC;"
```

## Debugging Path

For API errors:

1. Reproduce the request.
2. Read the HTTP status code.
3. Check logs for the same timestamp.
4. Find the controller action.
5. Step into the service method.
6. Check validation and business rules.
7. Check database query and data.
8. Check middleware response mapping.
9. Make the smallest fix.
10. Verify the failing request and one nearby working request.

## Status Code Meaning

```text
400 Bad Request: request data is invalid.
401 Unauthorized: missing or invalid JWT token.
403 Forbidden: token is valid but role is not allowed.
404 Not Found: requested record does not exist.
409 Conflict: data already exists or action conflicts with current state.
500 Internal Server Error: unexpected code, database, or configuration failure.
```

## Deployment-Like Verification

Before saying an issue is fixed:

- Build succeeds.
- Migrations are applied.
- Swagger request works.
- Logs do not show new errors.
- Existing related endpoint still works.
- Database data is correct after the operation.


# Deployment Checklist

Use this before pushing to GitHub or hosting the app.

## Required Environment Settings

Set these outside source control for production:

```text
ConnectionStrings__DefaultConnection
Jwt__Key
Jwt__Issuer
Jwt__Audience
```

The `Jwt__Key` value must be a long random secret. The app refuses to start in Production if the placeholder key is still used.

## Local SQL Server Setup

For local development with SSMS:

```text
Server: (localdb)\MSSQLLocalDB
Database: EmployeeManagementDB
Authentication: Windows Authentication
```

Apply migrations:

```powershell
dotnet ef database update
```

Create reporting objects:

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -d EmployeeManagementDB -E -i Database\Scripts\sqlserver-reporting.sql
```

## Release Checks

Run:

```powershell
dotnet build
dotnet test
dotnet test EmployeeManagement.Api.Tests\EmployeeManagement.Api.Tests.csproj /p:CollectCoverage=true /p:Threshold=90
dotnet publish EmployeeManagement.Api.csproj -c Release -o .\artifacts\publish
```

Expected result:

```text
Build succeeds
All tests pass
Coverage gate passes
Publish succeeds
```

## Operational Endpoints

After starting the app, verify:

```text
/health
/ready
```

Expected result:

```text
/health = app process is running
/ready = app can connect to the database
```

## GitHub Readiness

Before commit:

- Do not commit `bin/`, `obj/`, `.vs/`, `Logs/`, `artifacts/`, `TestResults/`, or `coverage.json`.
- Do not commit real passwords, production connection strings, or production JWT keys.
- Confirm `.github/workflows/ci.yml` passes after pushing.

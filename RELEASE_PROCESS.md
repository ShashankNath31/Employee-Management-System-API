# Release Process

This is the professional release flow for this project.

## 1. Code Freeze

Stop adding new features for the release branch.

Allowed changes after this point:

- Bug fixes
- Security fixes
- Documentation fixes
- Deployment configuration fixes

## 2. Local Verification

Run:

```powershell
dotnet restore
dotnet build --configuration Release --no-restore
dotnet test --configuration Release --no-build
dotnet test EmployeeManagement.Api.Tests\EmployeeManagement.Api.Tests.csproj --configuration Release /p:CollectCoverage=true /p:Threshold=90
dotnet publish EmployeeManagement.Api.csproj -c Release -o .\artifacts\publish
```

Expected result:

```text
Build: passed
Tests: passed
Coverage: passed
Publish: passed
```

## 3. Database Migration Review

Check pending migrations:

```powershell
dotnet ef migrations list
dotnet ef database update
```

For production, apply migrations only after backup approval.

Recommended production order:

```text
Backup database
Apply migration
Run smoke tests
Keep rollback plan ready
```

## 4. Production Configuration

Never commit real production secrets.

Set these through environment variables, GitHub secrets, Azure App Service configuration, IIS environment variables, or another secret manager:

```text
ConnectionStrings__DefaultConnection
Jwt__Key
Jwt__Issuer
Jwt__Audience
ASPNETCORE_ENVIRONMENT=Production
```

Use [appsettings.Production.example.json](appsettings.Production.example.json) only as a template.

## 5. Smoke Tests After Deploy

Open:

```text
/health
/ready
/
/customers
/swagger
```

Expected:

- `/health` returns `Healthy`.
- `/ready` returns `Ready` and database `Connected`.
- Blazor dashboard loads.
- Customer screen loads.
- Swagger loads only when enabled for the selected environment.

## 6. Rollback Plan

Before deploy:

- Know the previous working commit.
- Keep previous publish artifact if possible.
- Keep database backup.
- Know how to restore the previous app version.

Rollback order:

```text
Stop app
Restore previous app artifact
Restore database backup only if schema/data changes require it
Start app
Check /health and /ready
Verify login and one core workflow
```

## 7. Release Approval

A release is ready when:

- CI is green.
- Local release checks are green.
- Production secrets are configured outside Git.
- Database backup exists.
- Migration plan is reviewed.
- Smoke test checklist is ready.
- Rollback plan is ready.


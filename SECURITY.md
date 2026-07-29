# Security Notes

This project is a learning environment, but it should still follow production habits.

## Secrets

Do not commit:

- Real database passwords
- Production connection strings
- Production JWT keys
- API keys
- Certificates

Use environment variables or a secret manager.

Required production values:

```text
ConnectionStrings__DefaultConnection
Jwt__Key
Jwt__Issuer
Jwt__Audience
```

## JWT

The production JWT key must be a long random secret. The app refuses to start in Production if the placeholder key is still configured.

## Database

Use a dedicated SQL Server login with only the permissions the app needs.

For production:

- Do not use `sa`.
- Do not use a personal Windows account.
- Back up before migrations.
- Review migration scripts before applying them.

## Headers

The app sets basic security headers:

- `X-Content-Type-Options: nosniff`
- `X-Frame-Options: DENY`
- `Referrer-Policy: strict-origin-when-cross-origin`

## Reporting Issues

For this personal learning project, track security issues privately first, fix them, then commit the fix.


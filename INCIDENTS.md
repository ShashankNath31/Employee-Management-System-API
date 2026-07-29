# Practice Incidents

Use these as fake production issues. Reproduce the issue, debug it, fix it, and write a short incident note.

## Incident Template

```text
Incident ID:
Reported by:
Endpoint or job:
Timestamp:
Symptom:
Expected:
Actual:
Log clue:
Root cause:
Fix:
Verification:
Prevention:
```

## INC-001: Report Audit Check Returns 500

Symptom:

```text
An API or report endpoint returns 500 Internal Server Error after a debug-only audit check is added.
```

Clue:

```text
Missing audit table or invalid SQL object name.
```

Practice:

- Put breakpoints in controller, service, and middleware.
- Check the SQL Server object name in SSMS.
- Remove the debug-only SQL or create the required table through a migration.
- Verify the endpoint returns data again.

## INC-002: Login Works But User Cannot Create Employee

Symptom:

```text
POST /api/employees returns 403 Forbidden.
```

Possible root cause:

```text
User has a valid JWT but does not have Admin role.
```

Practice:

- Inspect JWT authorization.
- Check controller attributes.
- Use Admin user to call `POST /api/auth/assign-role`.

## INC-003: Report Shows Duplicate Employees

Symptom:

```text
Department headcount report shows higher numbers than expected.
```

Possible root cause:

```text
SQL join multiplies rows when employees have multiple leave records.
```

Practice:

- Compare API report with direct SQL query.
- Use `COUNT(DISTINCT employee_id)` where needed.
- Add a test data case with multiple leave records.

## INC-004: Transfer Debits But Does Not Credit

Symptom:

```text
Source account balance is reduced but destination account is not increased.
```

Possible root cause:

```text
Debit and credit were saved separately without a database transaction.
```

Practice:

- Use EF Core database transactions.
- Make both updates succeed or both fail.
- Add verification queries before and after transfer.

## INC-005: Daily Report Misses Late-Night Transactions

Symptom:

```text
Transactions near midnight are missing from daily report.
```

Possible root cause:

```text
Date filter mixes local time and UTC.
```

Practice:

- Store timestamps in UTC.
- Convert date ranges carefully.
- Use start inclusive and end exclusive filtering.

## INC-006: Large Report Is Slow

Symptom:

```text
Failed transaction report takes too long.
```

Possible root cause:

```text
No index on transaction date or status.
```

Practice:

- Inspect query filters.
- Add database indexes.
- Compare query time before and after.


# Banking Operations Lab

This project can become a small version of the environment you described: many banking applications, reports, data stores, client change requests, and production errors that need debugging.

The goal is not to build 80 full applications. The goal is to recreate the same kinds of problems in a smaller system so you can practice like you are at work.

## What Your Real Job Usually Includes

In a banking application support role, your work usually includes:

- Debugging API failures, database errors, slow queries, wrong reports, failed jobs, and login or permission issues.
- Reading logs to find where a request failed.
- Understanding old code written by other people.
- Adding client-requested fields, filters, reports, validations, exports, and business rules.
- Checking whether a bug is caused by code, data, database schema, configuration, network, or user input.
- Writing SQL queries to inspect production-like data.
- Testing fixes without breaking existing banking flows.
- Explaining the issue and fix clearly to leads, QA, or clients.

This lab should train those exact muscles.

## Target Mini-Banking Environment

Build this project into one API that contains multiple banking modules:

- Identity and access: users, roles, permissions, JWT login.
- Customer management: customer profiles, KYC status, risk category.
- Account management: savings accounts, current accounts, balances, status.
- Transactions: deposits, withdrawals, transfers, failed transaction tracking.
- Reports: daily transaction report, customer summary, account balance report.
- Audit: who changed what and when.
- Support incidents: fake production issues you can reproduce and debug.
- Background jobs: scheduled report generation and failed-job handling.

## Suggested Project Modules

Keep the existing clean structure:

```text
Controllers/
DTOs/
Models/
Services/
Repositories/
Data/
Database/Scripts/
Middleware/
Logs/
```

Add banking features using the same pattern already used by Employees, Departments, and Leaves.

Recommended first modules:

```text
Models/Customer.cs
Models/BankAccount.cs
Models/BankTransaction.cs
Models/ReportRun.cs
Models/AuditLog.cs

DTOs/Customers/
DTOs/Accounts/
DTOs/Transactions/
DTOs/Reports/

Controllers/CustomersController.cs
Controllers/AccountsController.cs
Controllers/TransactionsController.cs
Controllers/ReportsController.cs

Services/CustomerService.cs
Services/AccountService.cs
Services/TransactionService.cs
Services/ReportService.cs
```

## Learning Roadmap

### Phase 1: Understand The Existing API

Before adding banking modules, become comfortable with the current project.

Practice:

- Register and login.
- Use Swagger with JWT authorization.
- Create departments and employees.
- Apply, approve, reject, and cancel leaves.
- Read logs after each request.
- Put breakpoints in controllers, services, repositories, and middleware.
- Debug the intentional error described in `DEBUGGING_GUIDE.md`.

You should be able to answer:

- Which controller receives the request?
- Which service contains business logic?
- Which repository talks to the database?
- Where are exceptions converted into HTTP responses?
- Where are roles enforced?

### Phase 2: Add Core Banking Tables

Start with simple banking data.

Entities:

- Customer
- BankAccount
- BankTransaction

Rules:

- One customer can have many accounts.
- One account can have many transactions.
- Account balance must not become negative for withdrawals.
- Transfers must debit one account and credit another account.
- Every transaction must have a status: Pending, Completed, Failed, Reversed.

Example endpoints:

```text
POST /api/customers
GET /api/customers/{id}
GET /api/customers?kycStatus=Pending

POST /api/accounts
GET /api/accounts/{id}
PUT /api/accounts/{id}/freeze
PUT /api/accounts/{id}/close

POST /api/transactions/deposit
POST /api/transactions/withdraw
POST /api/transactions/transfer
GET /api/transactions/account/{accountId}
```

### Phase 3: Add Reports

Reports are common in banking support work.

Build:

- Daily transaction report
- Failed transaction report
- Account balance report
- Customer KYC pending report

Practice creating both:

- API reports that return JSON.
- SQL views or stored procedures in `Database/Scripts/`.

Example endpoints:

```text
GET /api/reports/daily-transactions?date=2026-07-22
GET /api/reports/failed-transactions?from=2026-07-01&to=2026-07-22
GET /api/reports/account-balances
GET /api/reports/pending-kyc
```

### Phase 4: Add Realistic Production Bugs

Create intentional bugs one by one, then debug them.

Good practice bugs:

- Missing database table causes `500 Internal Server Error`.
- Wrong connection string points to an empty database.
- Report query returns duplicate rows because of an incorrect join.
- Transaction transfer debits money but fails before crediting the receiver.
- JWT token expires and protected endpoints return `401`.
- User has login access but no role, causing `403`.
- Date filter uses local time in one place and UTC in another.
- Large report is slow because there is no index.
- API returns customer data that should be hidden from normal users.

For each bug, write:

```text
Bug title:
How to reproduce:
Expected result:
Actual result:
Where to put breakpoints:
Root cause:
Fix:
How to verify:
```

### Phase 5: Add Support Documentation

Create documents that look like real support work:

- `RUNBOOK.md`: how to restart, debug, inspect logs, and verify reports.
- `INCIDENTS.md`: fake production incidents and solutions.
- `CLIENT_CHANGE_REQUESTS.md`: feature requests to implement.
- `SQL_CHEATSHEET.md`: useful select, join, group by, index, and stored procedure examples.

## Practice Incident Examples

### Incident 1: Daily Transaction Report Fails

Symptom:

```text
GET /api/reports/daily-transactions returns 500.
```

Possible causes:

- Missing SQL view.
- Wrong date format.
- Null transaction status.
- Database connection failure.

Debug path:

- Check Swagger response.
- Check `Logs/`.
- Put breakpoint in `ReportsController`.
- Step into `ReportService`.
- Inspect generated SQL or LINQ query.
- Verify the table or view exists in SQL Server.

### Incident 2: Customer Cannot Transfer Money

Symptom:

```text
POST /api/transactions/transfer returns 400 or 500.
```

Possible causes:

- Source account frozen.
- Insufficient balance.
- Destination account closed.
- Transaction amount is zero or negative.
- Database transaction was not used correctly.

Debug path:

- Validate request DTO.
- Check account statuses.
- Check business rule in `TransactionService`.
- Check whether both debit and credit are saved together.

### Incident 3: Client Says Report Numbers Are Wrong

Symptom:

```text
Report total does not match database total.
```

Possible causes:

- Duplicate rows from joins.
- Pending transactions included by mistake.
- Failed transactions included by mistake.
- Date range excludes the last day.
- Time zone conversion issue.

Debug path:

- Run direct SQL count and sum queries.
- Compare SQL output with API output.
- Check date filters.
- Check transaction status filters.

## Weekly Study Plan

Week 1:

- Run the existing project.
- Learn controller, service, repository, DTO, model flow.
- Debug the intentional department error.

Week 2:

- Add Customer CRUD.
- Add role restrictions.
- Add validation and error handling.

Week 3:

- Add Account CRUD.
- Add account status rules.
- Add database relationships and migrations.

Week 4:

- Add Transactions.
- Use database transactions for transfers.
- Add insufficient balance and account status checks.

Week 5:

- Add Reports.
- Add SQL views and stored procedures.
- Practice wrong-report debugging.

Week 6:

- Add fake incidents.
- Fix them one by one.
- Write incident notes like a support engineer.

## How To Work Like A Banking Support Developer

When an error comes:

1. Reproduce it.
2. Capture request, response, user, endpoint, timestamp, and environment.
3. Read the logs.
4. Find the controller.
5. Step into the service.
6. Check DTO validation and business rules.
7. Check database data and schema.
8. Identify exact root cause.
9. Make the smallest safe fix.
10. Verify the original issue and nearby flows.
11. Write a short incident note.

## Next Best Code Task

The best first implementation task is:

```text
Add Customer CRUD with KYC status and role-based access.
```

After that, build:

```text
Add BankAccount CRUD linked to Customer.
Add deposit, withdrawal, and transfer.
Add daily transaction report.
Add intentional report bug and debug guide.
```

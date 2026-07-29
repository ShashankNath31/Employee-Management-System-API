# Client Change Requests

Use these as practice tickets. Pick one ticket, implement it, test it, and write what changed.

## CR-001: Add Customer KYC Status

Client request:

```text
Operations team wants to track customer KYC status.
```

Acceptance criteria:

- Add KYC status values: Pending, Verified, Rejected.
- Customer list can be filtered by KYC status.
- Only Admin or Manager can change KYC status.
- Normal users can view customer details but cannot change KYC status.

Skills practiced:

- Entity changes
- DTO changes
- Role-based authorization
- Filtering
- Migration

## CR-002: Add Account Freeze

Client request:

```text
Fraud team wants to freeze suspicious accounts.
```

Acceptance criteria:

- Account status values: Active, Frozen, Closed.
- Frozen accounts cannot withdraw or transfer.
- Closed accounts cannot receive deposits.
- Freeze and unfreeze actions must be logged.

Skills practiced:

- Business rules
- Validation
- Audit logging
- Error handling

## CR-003: Add Daily Transaction Report

Client request:

```text
Branch managers need a daily transaction summary.
```

Acceptance criteria:

- Report accepts a date.
- Report returns total deposits, withdrawals, transfers, failed transactions, and net movement.
- Failed transactions are counted separately.
- Report ignores reversed transactions.

Skills practiced:

- LINQ grouping
- SQL verification
- Report testing
- Date filtering

## CR-004: Add Failed Transaction Reason

Client request:

```text
Support team needs to know why transactions failed.
```

Acceptance criteria:

- Failed transactions store a failure reason.
- Failure reason is returned in transaction history.
- Failed transaction report can be filtered by reason.

Skills practiced:

- Nullable fields
- Error mapping
- Report filters

## CR-005: Add Customer Risk Category

Client request:

```text
Compliance team wants customer risk category visible in customer details.
```

Acceptance criteria:

- Risk values: Low, Medium, High.
- High-risk customers cannot open new accounts unless KYC is Verified.
- Risk category is visible only to Admin and Manager.

Skills practiced:

- Conditional business rules
- Data hiding
- Authorization

## CR-006: Export Report Data

Client request:

```text
Managers want to download reports as CSV.
```

Acceptance criteria:

- Add CSV response for daily transaction report.
- Keep existing JSON report.
- CSV includes header row.
- Dates and amounts are formatted consistently.

Skills practiced:

- Content types
- File responses
- Formatting
- Regression testing


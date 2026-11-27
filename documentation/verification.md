# Verification

| Check | Result |
| --- | --- |
| .NET 10 Release build | API, application, domain, infrastructure and test projects compiled with zero warnings and errors. |
| xUnit | 11 passed: nine adapted form-validation cases and two showcase-specific relational tests. |
| Vitest | 15 passed: 13 map-link cases and two membership component tests. |
| TypeScript and Vite | Type checking and the production bundle completed successfully. |
| Local HTTP smoke check | Started the isolated API, requested all three routes in sequence, received three HTTP 200 responses, and checked that the child DTOs carried their parent's ID. |

The relational tests execute EF Core queries against SQLite with foreign keys enabled. One checks parent scoping, ordering, active and soft-deleted rows, exact DTO contents, and an empty change tracker. Another verifies that an orphan area fails specifically with a foreign-key violation. These checks exercise the portable mapping and query path. They do not establish equivalent SQL Server execution plans or automatic row-version behavior.

The commands in the root README reproduce the builds and automated tests. The API walkthrough reproduces the smoke check. All checks use local fixtures.

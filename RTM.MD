# Campus Events requirement traceability

Evidence captured on 2026-12-10 on Windows with the .NET 10.0.405 SDK. See the [verification record](docs/Project1-Traceability.md) for the scope of the local checks and outstanding release evidence.

| Reference | Implemented behavior | Verification evidence or procedure | Status |
| --- | --- | --- | --- |
| UC-001 / AC-001 | Public upcoming Published catalog, title/location search, Category, stable 10/25/50 paging, and Details | Run EventsControllerTests and EventsHttpTests against isolated SQL Server. Show filter and page state and direct Details in the live demo. | Implemented, unverified |
| UC-002 / AC-002 | Registration, hashed passwords, login, logout, return path and restricted account access via ASP.NET Core Identity | Run AuthenticationHttpTests. The local framework hash check passed in the offline verification copy. | Partial |
| UC-003 / AC-003 | Authenticated event registration, duplicate guard, current capacity, and shared SQL Server event lock | Run RegistrationServiceTests and the registration cases in OrganizerEventHttpTests. Demonstrate persisted availability and repeat request rejection. | Implemented, unverified |
| UC-004 / AC-004 | Current user's registration list and guarded cancellation with released space | Run the HTTP registration cancellation and ownership cases. Record availability after cancellation. | Implemented, unverified |
| UC-005 / AC-005 | Organizer-owned validated draft create, edit, publish, eligible cancellation and draft deletion | Run organizer HTTP persistence and lifecycle scenarios, including capacity floors and exact start boundaries. | Implemented, unverified |
| UC-006 / AC-006 | Authorized Organizer roster, derived registration count and remaining capacity | Check the owner, foreign Organizer and dual-role cases in OrganizerEventHttpTests. Inspect evidence for contact-data scope. | Implemented, unverified |
| UC-007 / AC-007 | Administrator Organizer-role changes and Category creation, editing, and guarded deletion | Run the Administrator HTTP, duplicate Category and referenced Category cases. Verify role state in a fresh session. | Implemented, unverified |
| UC-008 | Cross-owner Administrator event oversight, bounded paging and eligible cancellation | Exercise 0/1/10/11 rows, navigation state and cancellation in a real SQL Server-backed host. | Implemented, unverified |
| AC-008 | Persistence after refresh/restart, atomic rejected writes, and final-seat coordination | Apply migrations to a clean and existing database. Run concurrency tests and verify persisted state across restart. | Implemented, unverified |
| AC-009 | Antiforgery, server authorization, bounded account attempts, production-safe error response and restricted logging | Run authenticated HTTP boundary cases and inspect hosted HTTPS cookies, safe fault responses and diagnostic logs. | Partial |
| AC-010 | Regression suite in the solution and CI using real SQL Server | The offline build discovered 92 tests and ran the six that are independent of the SQL Server and HTTP host. The SQL Server-backed suite and GitHub Actions still need an execution record. | Partial |
| AC-011 | Accessible, compatible and usable workflows with bounded retrieval | Inspect keyboard and mobile behavior in two browsers, check performance against the accepted environment and run production readiness checks. | Partial |
| AC-012 | Instructor-approved Azure deployment and live UC-001 through UC-008 evidence | Workflows are present. Review cloud configuration, apply the migration, deploy and record the verified URL and run links. | Blocked pending target |
| AC-013 | Reproducible setup and deployment handoff | [README](README.md) and [operating procedure](docs/Operations-SOP.md). Recheck the steps from a clean clone with NuGet and SQL Server access. | Implemented, unverified |

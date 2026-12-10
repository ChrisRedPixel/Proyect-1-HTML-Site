# Campus Events requirement traceability

Evidence captured on 2026-12-10 on Windows with the .NET 10.0.405 SDK. See the [verification record](docs/Project1-Traceability.md) for the scope of the local checks and outstanding release evidence.

| Reference | Implemented behavior | Verification evidence or procedure | Status |
| --- | --- | --- | --- |
| UC-001 / FR-SRH-001–009 / AC-001 | Public upcoming Published catalog, title/location search, Category, stable 10/25/50 paging, and Details | EventsControllerTests and EventsHttpTests passed locally. Demonstrate filter state and Details on the deployed site. | Local tests passed |
| UC-002 / FR-ACC-001-007 / AC-002 | Registration, hashed passwords, login, logout, return path and restricted account access via ASP.NET Core Identity | Framework hashing, anonymous redirects, and persisted AuthenticationHttpTests passed locally. | Local tests passed |
| UC-003 / FR-REG-001–008 / AC-004 | Authenticated event registration, duplicate guard, current capacity, and shared SQL Server event lock | RegistrationServiceTests and OrganizerEventHttpTests passed locally for registration, duplicate prevention, and capacity. | Local tests passed |
| UC-004 / AC-004 | Current user's registration list and guarded cancellation with released space | HTTP checks passed locally for registration cancellation, ownership, and released space. | Local tests passed |
| UC-005 / FR-EVT-001–011 / BR-EVT-001–010 / AC-003 | Organizer-owned validated draft create, edit, publish, eligible cancellation and draft deletion | Organizer form, ownership, persistence, and event lifecycle tests passed locally, including the draft deletion regression. | Local tests passed |
| UC-006 / FR-REG-009–010 / AC-006 | Authorized Organizer roster, derived registration count and remaining capacity | OrganizerEventHttpTests passed locally for owner, foreign Organizer, and dual-role roster access. | Local tests passed |
| UC-007 / FR-ADM-001–007 / AC-007 | Administrator Organizer-role changes and Category creation, editing, and guarded deletion | Administrator HTTP tests passed locally for role changes, duplicate categories, and referenced-category protection. | Local tests passed |
| UC-008 / FR-ADM-001–007 / AC-007 | Cross-owner Administrator event oversight, bounded paging and eligible cancellation | Administrator HTTP tests passed locally for cross-owner oversight, paging, and cancellation. | Local tests passed |
| AC-005 | SQL Server foreign keys, unique Registration and Category indexes, capacity and date constraints, and atomic business writes | The full LocalDB suite passed with real migrations, integrity constraints, and business-rule rejection checks. | Local tests passed |
| AC-008 | Persistence after refresh/restart, atomic rejected writes, and final-seat coordination | LocalDB persistence and coordination tests passed. Existing-database upgrades and restart checks still need separate evidence. | Partial |
| AC-009 | Antiforgery, server authorization, bounded account attempts, production-safe error response and restricted logging | Local HTTP tests passed for authorization, antiforgery, rate limits, and safe errors. Hosted cookie and log checks remain pending. | Partial |
| AC-010 | Regression suite in the solution and CI using real SQL Server | On 2026-12-10, the full LocalDB Release run reported 94 passed, 0 failed, and 0 skipped. GitHub Actions evidence remains pending. | Partial |
| AC-011 | Accessible, compatible and usable workflows with bounded retrieval | Inspect keyboard and mobile behavior in two browsers, check performance against the accepted environment and run production readiness checks. | Partial |
| AC-012 | Instructor-approved Azure deployment and live UC-001 through UC-008 evidence | Workflows are present. Review cloud configuration, apply the migration, deploy and record the verified URL and run links. | Blocked pending target |
| AC-013 | Reproducible setup and deployment handoff | [README](README.md) and [operating procedure](docs/Operations-SOP.md). Recheck the steps from a clean clone with NuGet and SQL Server access. | Implemented, unverified |

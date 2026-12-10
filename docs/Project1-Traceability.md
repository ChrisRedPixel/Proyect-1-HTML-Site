# Project 1 verification and acceptance evidence

The [root matrix](../RTM.MD) records the capstone acceptance status. The table below records the cumulative lesson checkpoints.

| Lesson | Repository checkpoint | Observed verification |
| --- | --- | --- |
| 1 | The inherited MVC vertical slice, shared navigation, and public Events route are present. | The inherited application compiled during baseline inspection. |
| 2 | The persisted catalog, Details view, Development data, original migration and restored isolated SQL Server fixture are present. | Source and migration reviewed. Executing LocalDB in this environment failed when it tried to read its instance configuration. |
| 3 | Search, Category filter, bounded page sizes, paging state and the HTML bad-request response. | Real HTTP checks passed for malformed page size values `0` and `abc`. Catalog queries and page navigation still need SQL Server verification. |
| 4 | ASP.NET Core Identity, role-based access, development provisioning and in-place authentication migration. | The real Identity EF dependency restored. Framework password hashing and the anonymous Participant redirect passed. Persisted authentication and role checks remain pending. |
| 5 | Organizer management, validated Create and Edit, and server-assigned ownership. | Organizer forms compiled. Invalid dates and capacity failed model validation as expected. SQL-backed form verification remains pending. |
| 6 | Publish, cancel, draft deletion, ownership and time-sensitive rules. | Application compiled with its real dependencies. Persisted transitions and refusal paths remain pending. |
| 7 | Relational Registration, unique user-event constraint, participant actions and event-row locking. | The registration migration was included in the generated SQL script. A representative integration test failed in database setup because LocalDB could not start. |
| 8 | Authorized rosters, privileged administration, bounded oversight and Category constraints. | Category migration generated with a legacy-data preflight. Real HTTP and SQL-backed checks remain pending. |
| 9 | Generic error view, request limits, allowlisted logging, shared write locks, time zone and CI. | The actual Release build and local publish completed. HTTP checks passed for antiforgery, throttling and the generic uncached fault page. Campus time tests passed. The SQL-backed suite and GitHub Actions run remain pending. |
| 10 | Hybrid release path with reviewed migration SQL, CI artifact, checksum verification, OIDC deploy and HTTPS smoke check. | No configured remote or authorized Azure target was available. The live URL and deployment-run evidence remain pending. |

On 2026-12-10, the actual repository restored from the local NuGet package cache and built with zero warnings and errors using .NET SDK 10.0.405. EF Core confirmed there were no pending model changes and generated the idempotent SQL Server migration script. The test runner discovered 94 cases. All 12 database-independent cases passed, including six requests or request scenarios against the real ASP.NET Core test host. `SqlLocalDB start MSSQLLocalDB` returned “Cannot create an automatic instance.” A representative SQL-backed test failed while opening its fixture database, before it reached the application assertions.

A subsequent run in the student's VS Code terminal reached LocalDB and passed 92 of 93 reported tests. The draft-deletion test expected HTTP 405 for a GET to the confirmation command, but received 404. The route now returns HTTP 405 with `Allow: POST` for unsupported methods. The regression check confirmed that an anonymous POST still goes through organizer authorization. All 13 database-independent cases then passed. The SQL-backed draft deletion test still needs a rerun from the terminal that can connect to LocalDB. NuGet also reported advisory `GHSA-47j5-f64q-w7xc` for the restored Identity dependencies.

# Project 1 verification and acceptance evidence

The [root matrix](../RTM.MD) records the capstone acceptance status. The table below records the cumulative lesson checkpoints.

| Lesson | Repository checkpoint | Observed verification |
| --- | --- | --- |
| 1 | The inherited MVC vertical slice, shared navigation, and public Events route are present. | The inherited application compiled during baseline inspection. |
| 2 | The persisted catalog, Details view, Development data, original migration and restored isolated SQL Server fixture are present. | Source and migration reviewed. Executing LocalDB in this environment failed when it tried to read its instance configuration. |
| 3 | Search, Category filter, bounded page sizes, paging state and the HTML bad-request response. | The web project built after the Lesson 3 implementation with existing cached packages. No disposable database was available for the HTTP catalog cases. |
| 4 | ASP.NET Core Identity, role-based access, development provisioning and in-place authentication migration. | Identity EF package restore requires NuGet access. The migration adds Identity columns/tables and preserves the existing organizer and event keys. |
| 5 | Organizer management, validated Create and Edit, and server-assigned ownership. | Source/Razor type check in the offline copy. SQL-backed form verification remains pending. |
| 6 | Publish, cancel, draft deletion, ownership and time-sensitive rules. | Source/Razor type check in the offline copy. Persisted transitions and refusal paths remain pending. |
| 7 | Relational Registration, unique user-event constraint, participant actions and event-row locking. | Registration migration generated. SQL Server concurrency and persistence checks remain pending. |
| 8 | Authorized rosters, privileged administration, bounded oversight and Category constraints. | Category migration generated with a legacy-data preflight. Real HTTP and SQL-backed checks remain pending. |
| 9 | Generic error view, request limits, allowlisted logging, shared write locks, time zone and CI. | The offline Release type check and publish completed. Six pure tests passed and 92 cases were discovered. The pure checks cover form validation, framework password hashing and campus time. The production configuration, actual CI run and quality checks remain pending. |
| 10 | Hybrid release path with reviewed migration SQL, CI artifact, checksum verification, OIDC deploy and HTTPS smoke check. | No configured remote or authorized Azure target was available. The live URL and deployment-run evidence remain pending. |

NuGet could not be reached and LocalDB could not read its local instance configuration in this environment. The offline copy used temporary compile-only substitutes for the unavailable Identity EF and MVC TestHost packages. Those substitutes are outside this repository. Restore the real packages on an authorized machine or runner, check EF model consistency and then run the SQL-backed suite before release approval.

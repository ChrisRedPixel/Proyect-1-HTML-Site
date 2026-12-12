# Campus Events Management System

CEMS is an ASP.NET Core MVC site backed by SQL Server. Visitors can browse, search, filter, and page through upcoming events. Participants can create accounts, register for events, and cancel their registrations. Organizers manage their own events and rosters. Administrators manage categories and Organizer membership and can oversee events across owners.

## Run locally on Windows

Install the .NET 10 SDK and SQL Server Express LocalDB. Run these commands in the folder that contains `CampusEvents.slnx`.

```powershell
dotnet restore
dotnet tool restore
SqlLocalDB start MSSQLLocalDB

dotnet user-secrets set "ConnectionStrings:DefaultConnection" 'Server=(localdb)\MSSQLLocalDB;Database=CampusEvents;Trusted_Connection=True;TrustServerCertificate=True' --project src/CampusEvents
dotnet user-secrets set "SeedAccounts:Administrator:Email" "admin@example.test" --project src/CampusEvents
dotnet user-secrets set "SeedAccounts:Administrator:Password" (Read-Host "Development administrator password" -MaskInput) --project src/CampusEvents
dotnet user-secrets set "SeedAccounts:Organizer:Email" "organizer@example.test" --project src/CampusEvents
dotnet user-secrets set "SeedAccounts:Organizer:Password" (Read-Host "Development organizer password" -MaskInput) --project src/CampusEvents

$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet ef database update --project src/CampusEvents
dotnet dev-certs https --trust
dotnet run --project src/CampusEvents --launch-profile https
```

Use separate passwords with at least eight characters, an uppercase letter, a lowercase letter, and a digit. Open the HTTPS URL printed in the terminal. Sign in with the configured Organizer email to create, edit, and publish an event. Create a separate Participant account to try registration and cancellation. Use the Administrator account for the Administration screens.

The Development initializer adds a five-event baseline to a fresh database. For a database from Lesson 2, use its existing database name in the connection string to upgrade it in place. The migrations preserve event ownership, add Identity and Registration tables, and enforce unique Category names. If the Category migration flags existing rows, review those categories in the Development database and resolve the conflicts before rerunning the migration. Earlier Lesson 3 practice rows can still be present in databases that ran the temporary script.

Event forms and eligibility checks use Puerto Rico campus time by default. The deployment can set `Campus__TimeZone` after approving the campus time policy. Existing scheduled values represent campus wall time.

## Build and test

```powershell
dotnet build
dotnet test
```

The full suite uses separate, randomly named databases on `(localdb)\MSSQLLocalDB`. To use another authorized SQL Server for tests, set `CEMS_TEST_SQLSERVER` to its `master` connection and use a principal that can create and remove the temporary test databases. The production database and application database are separate from the test fixture.

To check the MVC and security routes while LocalDB is unavailable, run the database-independent tests:

```powershell
dotnet test CampusEvents.slnx --filter 'FullyQualifiedName~ApplicationBoundaryTests|FullyQualifiedName~LocalApplicationHttpTests'
```

## Release and course delivery

GitHub Actions restores, builds, checks migration coverage, and runs the suite against disposable SQL Server. It publishes the tested Release ZIP, SHA-256 digest, and reviewed-migration input. The Azure workflow deploys the ZIP after CI passes and checks the live Events route over HTTPS. It requires an Azure App Service target and configured GitHub OIDC federation.

- [Deployment and operating procedure](docs/Operations-SOP.md)
- [Acceptance and traceability matrix](RTM.MD)
- [Production readiness](docs/Production-Readiness.md)
- [Recovery and incident response](docs/Recovery-and-Incident-Response.md)
- [Capstone recording and submission checklist](docs/Capstone-Demo.md)

**Live deployment URL:** [CampusEvents on Azure](https://cems-chris-1210-epeyctd0dthkaxhq.belgiumcentral-01.azurewebsites.net/Events)

**CI/CD evidence:** [Successful Azure deployment run (including the passed CI job)](https://github.com/ChrisRedPixel/Proyect-1-HTML-Site/actions/runs/48850920095/attempts/2).

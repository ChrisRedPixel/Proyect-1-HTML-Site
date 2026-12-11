# Deployment and operations

CEMS uses the Lesson 10 hybrid path. An operator provisions Azure and prepares the database. CI produces the Release ZIP. GitHub Actions promotes that ZIP through a protected production environment.

## Configure the approved Azure target

1. In the approved student subscription, create one resource group, an Azure SQL logical server and database, and a Windows Azure App Service with the .NET 10 runtime. Confirm regional eligibility and limits for the planned service tiers before creating resources.
2. Restrict SQL network access to the application and approved migration operator. Enable HTTPS Only on App Service. Select the approved SQL runtime identity and a separate operator identity for schema changes. Grant the runtime identity only the reads and writes it needs for Events, Categories, Registrations and Identity tables. Keep database ownership, schema changes and role creation under the release operator.
3. In App Service configuration, set `ConnectionStrings__DefaultConnection` to the runtime connection and `ASPNETCORE_ENVIRONMENT` to `Production`. Set `Campus__TimeZone` if the approved application zone differs from Puerto Rico. Confirm hosting provides persistent, protected ASP.NET Core Data Protection keys before promoting the release.
4. Configure GitHub OIDC with the App Service deployment identity scoped to the application and the GitHub `production` environment. Set the environment secrets `AZURE_CLIENT_ID`, `AZURE_TENANT_ID` and `AZURE_SUBSCRIPTION_ID`. Set `AZURE_WEBAPP_NAME` to the App Service resource name and `AZURE_WEBAPP_URL` to the full HTTPS default domain shown on the App Service Overview page. Protect the environment and restrict it to `main`.

## Apply the deployment schema and provision the first administrator

1. Run CEMS CI for the candidate commit. Review the TRX test results and download the migration script from the `cems-migrations-<commit>` artifact. Confirm the target, approve a recovery point, and apply the reviewed script using the migration identity. Confirm all four migration entries in `__EFMigrationsHistory`.
2. In an authorized one-time terminal session with access to the deployed database, set `ConnectionStrings__DefaultConnection` for the provisioning identity, along with `ASPNETCORE_ENVIRONMENT=Production`, `BootstrapAdministrator__Email` and `BootstrapAdministrator__Password` using protected configuration. From the extracted Release artifact run `dotnet CampusEvents.dll --bootstrap-admin`. This operation initializes the roles and creates a new Administrator account. It refuses to elevate an existing ordinary account. Remove the temporary bootstrap configuration afterward.
3. Verify the runtime identity can exercise required application data operations and that schema changes require the operator identity. Confirm target and commit, then dispatch the deploy workflow from `main` or promote through the approved merge. CI, checksum verification and the live HTTPS catalog check must pass.
4. Retain the workflow links, source commit, artifact digest, live URL, applied schema history and deployment approvals in the evidence record. Exercise all eight use cases with synthetic accounts and events.

## Observe and operate

Use controller-safe response status, duration and request reference IDs to investigate reports. Account passwords, authentication cookies, connection values, and roster content stay out of deployment evidence and logs. Use the [recovery procedure](Recovery-and-Incident-Response.md) if the deployed application or database needs recovery.

[Microsoft App Service GitHub Actions deployment](https://learn.microsoft.com/azure/app-service/deploy-github-actions)

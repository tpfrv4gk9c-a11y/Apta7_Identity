# Database and deployment runbook

## Database backup and migration order

Run these steps before a production release:

1. Put the application into maintenance mode or stop the IIS site.
2. Create and verify a database backup using the hosting provider or SQL Server tooling. Example:

   ```sql
   BACKUP DATABASE [<database-name>]
   TO DISK = N'<backup-location>\Apta5Identity_<timestamp>.bak'
   WITH COPY_ONLY, INIT, CHECKSUM;
   ```

3. Verify that the backup file exists and can be restored in a non-production environment.
4. Review the migrations included in the release.
5. Apply migrations explicitly from a controlled deployment machine:

   ```powershell
   dotnet ef database update --project .\Apta5_Identity\Apta5_Identity.csproj --startup-project .\Apta5_Identity\Apta5_Identity.csproj
   ```

   In a server-only deployment, generate an idempotent SQL script and have the database owner review/apply it:

   ```powershell
   dotnet ef migrations script --idempotent --project .\Apta5_Identity\Apta5_Identity.csproj --startup-project .\Apta5_Identity\Apta5_Identity.csproj -o .\artifacts\migrate.sql
   ```

6. Deploy the application only after the migration succeeds.
7. Run the smoke tests and monitor logs.

The application intentionally does **not** call `Database.Migrate()` on every request or automatically at startup. This avoids unreviewed schema changes, startup races, and production permission requirements.

## Release package

From the repository root:

```powershell
dotnet restore .\Apta5_Identity\Apta5_Identity.csproj
dotnet publish .\Apta5_Identity\Apta5_Identity.csproj -c Release -o .\publish
```

The `publish` directory is ignored by Git. Configure the production environment values separately, then run the published application in an isolated staging environment and repeat the main login, authorization, CRUD, search, pagination, and upload checks.

## IIS deployment

1. Install the matching .NET 10 Hosting Bundle on the IIS server.
2. Copy the contents of `publish` to a dedicated site directory.
3. Create an IIS Application Pool for the site and set **.NET CLR Version** to **No Managed Code**.
4. Set the pool identity and grant it read/execute access to the application directory.
5. Grant the identity write/modify access only to `wwwroot/uploads`.
6. Create an IIS website with the correct host binding and HTTPS certificate.
7. Configure `ASPNETCORE_ENVIRONMENT=Production`, the connection string, and admin settings in protected server configuration.
8. Confirm the application pool can access the database and that HTTPS is reachable.
9. Start the site and inspect the IIS/application logs.
10. Do not copy `.git`, source secrets, local User Secrets, `bin`, `obj`, or development databases to the server.

Actual hosting cannot be completed from this repository without the instructor's server, binding, certificate, and credentials; the steps above are the reproducible deployment procedure.

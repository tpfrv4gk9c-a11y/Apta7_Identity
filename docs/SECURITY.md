# Configuration and repository security

## Local development

The project has a User Secrets identifier. From the repository root, configure values without adding them to Git:

```powershell
dotnet user-secrets --project .\Apta5_Identity\Apta5_Identity.csproj set "ConnectionStrings:DefaultConnection" "<local-or-development-connection-string>"
dotnet user-secrets --project .\Apta5_Identity\Apta5_Identity.csproj set "AdminSettings:Email" "<development-admin-email>"
dotnet user-secrets --project .\Apta5_Identity\Apta5_Identity.csproj set "AdminSettings:Password" "<development-admin-password>"
```

For IIS or another host, use protected environment configuration instead:

```powershell
$env:ConnectionStrings__DefaultConnection = "<production-connection-string>"
$env:AdminSettings__Email = "<production-admin-email>"
$env:AdminSettings__Password = "<production-admin-password>"
```

Use the host's secret store or IIS process environment configuration in production. Do not put these values in `appsettings.json`, `appsettings.Production.json`, source code, screenshots, or the publish directory.

## History check

The current files no longer contain the old seeded password. The reachable Git history did contain a password in an earlier commit, so that credential must be treated as compromised and rotated. If the repository was shared while it was valid, use an approved history-rewrite procedure (for example `git filter-repo`) and force-push only after coordinating with all contributors. History rewriting is not performed automatically by this project change.

## Upload security

Uploaded images are stored outside source control under `wwwroot/uploads`. The application accepts only `.jpg`, `.jpeg`, and `.png` extensions and limits files to 2 MB. The generated filename is a GUID; user-provided filenames are never used as storage paths.

# Week 7 bug report

## BUG-01: Uploaded user files were tracked by Git

- **Evidence:** `git ls-files` listed a file under `Apta5_Identity/wwwroot/uploads/`.
- **Cause:** User uploads are runtime data and the repository-specific ignore rules did not exclude that directory. A project-level file named `gitignore` was also ineffective as a Git ignore file.
- **Impact:** Personal or untrusted files could be committed and distributed in source history and release packages.
- **Fix:** Added `**/wwwroot/uploads/*` and an exception for `.gitkeep` to the root `.gitignore`, removed the tracked image, and removed the incorrectly named nested `gitignore` file.
- **Verification:** The current upload is no longer tracked; future files in the directory are ignored.

## BUG-02: Credentials were hard-coded or committed

- **Evidence:** `DbSeeder` contained an administrator password literal, and `appsettings.json` contained a database connection string and administrator email. The reachable Git history contains the old password.
- **Cause:** Development configuration was mixed with application source code and committed configuration.
- **Impact:** Anyone with repository access could use the credentials or connection details. Rotating the current file alone cannot remove values from old commits.
- **Fix:** Added `UserSecretsId`, removed connection and administrator values from committed JSON, read them from configuration, and documented User Secrets/environment-variable setup. Rotate any credentials that were ever used and rewrite history only through an approved repository-maintenance process.
- **Verification:** Current source contains no administrator password literal; the application fails fast if required configuration is missing.

## BUG-03: Razor pagination variable conflicted with the `@page` directive

- **Evidence:** The earlier Student Index view failed with RZ3906/RZ2005 because a loop variable named `page` was rendered as `@page`.
- **Cause:** `page` is a reserved Razor directive name in this context.
- **Fix:** Renamed the loop variable to `pageNumber`.
- **Verification:** The project builds successfully and the pagination view compiles.

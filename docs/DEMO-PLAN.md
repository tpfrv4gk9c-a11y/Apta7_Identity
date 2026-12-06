# 5–7 minute defense and presentation plan

## 0:00–0:45 — Problem and architecture

Explain that the application is an ASP.NET Core MVC application using Identity, roles, EF Core, SQL Server, controllers, Razor views, and a separate upload directory. Show the project folders and explain that migrations are versioned in source control.

## 0:45–2:00 — Authentication and authorization

Register or log in with a test account. Show that anonymous users are redirected from Students/Users. Explain the `Authorize` attribute and the Admin-only delete operation. Do not display a real password.

## 2:00–3:30 — Student functionality

Open Students, create a student, upload a small synthetic JPG, edit the record, open Details, and show the image. Demonstrate the fallback icon for a student without an image. Show validation for a missing required field and an invalid upload.

## 3:30–4:20 — Search and pagination

Create enough synthetic records to exceed five rows. Demonstrate search by specialty or name, move to the next page, and point out that `searchString` is preserved in pagination links. Explain stable ordering before `Skip`/`Take`.

## 4:20–5:20 — Security and production configuration

Show the root `.gitignore`, `docs/SECURITY.md`, and the absence of secrets from `appsettings.json`. Explain User Secrets/environment variables, the 2 MB and extension restrictions, generated filenames, antiforgery tokens, and the production exception handler/HSTS/HTTPS pipeline.

## 5:20–6:10 — Database and release

Show the migration list and explain backup → review migration → apply migration → deploy. Show the Release publish command and explain why migrations are not run automatically during every request.

## 6:10–7:00 — Testing and conclusion

Show the test matrix and bug report. Mention the two corrected issues: tracked uploads/ineffective ignore file and hard-coded credentials. Finish with build/publish output and the IIS settings: No Managed Code and write permission only for uploads.

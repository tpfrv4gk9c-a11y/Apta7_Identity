# Week 7 test plan and report

## Scope

The tests cover ASP.NET Core Identity, roles, Student CRUD, validation, search, pagination, and profile-image upload. The application is tested in Development and in the published Release artifact. Test data must be synthetic; do not use real passwords or personal images.

## Preconditions

1. Configure `ConnectionStrings__DefaultConnection`, `AdminSettings__Email`, and `AdminSettings__Password` through User Secrets or environment variables.
2. Apply migrations manually with `dotnet ef database update`.
3. Start the application with `ASPNETCORE_ENVIRONMENT=Development` for functional debugging, or `Production` for the release smoke test.

## Scenarios

| ID | Scenario | Steps | Expected result | Result |
|---|---|---|---|---|
| T01 | Register a valid user | Open Register; enter a unique email and a password satisfying the policy; submit | Account is created and the user can log in | Ready for manual run |
| T02 | Reject invalid registration | Submit an invalid email or a password shorter than 8 characters / missing required character classes | Validation message is shown; no user is created | Ready for manual run |
| T03 | Login with valid credentials | Open Login and submit a registered user's credentials | User is authenticated and redirected successfully | Ready for manual run |
| T04 | Reject invalid login | Submit an incorrect password | Login fails without revealing whether the email exists | Ready for manual run |
| T05 | Anonymous access control | Open `/Students` and `/Users` while signed out | User is redirected to Login | Ready for manual run |
| T06 | Role authorization | Sign in as a non-admin user and post to `/Users/Delete` | Admin-only action is denied | Ready for manual run |
| T07 | Create a student without an image | Submit valid first name, last name, and specialty | Student is stored and the default profile icon is shown | Ready for manual run |
| T08 | Edit a student | Change the specialty and save without replacing the image | Changed data is displayed and the old image remains | Ready for manual run |
| T09 | Delete a student | Open Delete and confirm | Student is removed and the associated stored image is deleted | Ready for manual run |
| T10 | Required-field validation | Submit Create with an empty required field | Model validation message is displayed; no record is added | Ready for manual run |
| T11 | Search | Search using a trimmed first name, last name, or specialty | Matching records are shown; surrounding spaces do not change the result | Ready for manual run |
| T12 | Pagination | Create more than five students and move between pages | Five records appear per page and ordering is stable | Ready for manual run |
| T13 | Valid image upload | Upload a synthetic `.jpg`, `.jpeg`, or `.png` under 2 MB | File is saved under `wwwroot/uploads` with a generated name and the relative path is stored | Ready for manual run |
| T14 | Invalid image upload | Upload an unsupported extension or a file larger than 2 MB | ModelState error is shown and the file is not stored | Ready for manual run |
| T15 | Production error handling | Run the published app with `ASPNETCORE_ENVIRONMENT=Production` and request a failing route/action | Generic error page is returned; developer details are not exposed; HSTS is sent over HTTPS | Ready for deployment smoke test |

## Automated checks completed

- `dotnet build Apta5_Identity/Apta5_Identity.csproj`: passed after the week 7 changes.
- `dotnet publish -c Release -o ./publish`: must pass before deployment; `publish/` is ignored by Git.
- Git scan for tracked generated files and current credential-like values: completed; old credential history is documented in `docs/SECURITY.md`.

## Evidence to capture for the defense

For T01/T03/T05/T06/T11/T12/T13/T14, capture a browser screenshot or a short screen recording. For production, capture the publish command output and the application URL. Never include a real password in screenshots or the repository.

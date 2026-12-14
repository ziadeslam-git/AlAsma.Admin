# Testing

There is no test project in this repo (the solution `AlAsma.Admin.slnx` holds one web project). Tests are absent:
a change is verified by the build, the CI package check and a manual check of the affected Razor pages. Never
claim a test that does not exist. Adding a test project is a decision for the owner, planned as its own task.

## Commands

```powershell
dotnet restore AlAsma.Admin/AlAsma.Admin.csproj
dotnet build AlAsma.Admin/AlAsma.Admin.csproj                         # 0 errors; compare the warning count with the start
dotnet build AlAsma.Admin/AlAsma.Admin.csproj -c Release --no-restore  # what CI builds
dotnet list AlAsma.Admin/AlAsma.Admin.csproj package --vulnerable --include-transitive
dotnet run --project AlAsma.Admin/AlAsma.Admin.csproj                 # http://localhost:5133, https://localhost:7165
```

Schema work (from the `AlAsma.Admin/` folder, after `dotnet tool restore`):

```powershell
dotnet ef migrations add <Name> --output-dir Data/Migrations     # only when the task and the owner allow it
dotnet ef migrations has-pending-model-changes                   # must report no changes after the task
```

## CI

`.github/workflows/build.yml` runs on every push to `master`/`main` and on pull requests, on `windows-latest` with
.NET 10: restore, Release build, then fails when `dotnet list package --vulnerable --include-transitive` reports a
vulnerable package. There is no test step.

## Local run

- The app needs `ConnectionStrings:DefaultConnection`: `appsettings.Development.json` points to LocalDB, or set it
  in User Secrets. Without it startup stops with `InvalidOperationException`.
- Startup applies pending migrations to that database, then seeds a SuperAdmin when the `SuperAdmin` settings are
  set (User Secrets). Run only against a local database, never with the production connection string
  ([repo safety](claude-skills/rules/repo-safety.md)).
- For each role, use a local account: the seeded SuperAdmin, then an Admin and an author created in the app.

## Manual check

For every page the change touches, write the result in the task file:

| Check | How |
| --- | --- |
| Roles | Open the page as each role that should see it, and once as a role that should not (expect AccessDenied) |
| Data | Create, edit, delete (soft or hard as the BRD says), search, paginate; compare every total with the formula in [BRD § Financial logic](BRD.md#financial-logic) by hand |
| Forms | Empty and invalid input show the Arabic validation messages; the submit button does not double-post |
| Width | Phone (< 640 px: bottom bar, cards instead of tables), laptop (≥ 1024 px: sidebar) |
| Theme | Light and dark (`data-theme-toggle`), after a reload |
| Exports | Open the Word and PDF files; Arabic text joins and reads right to left |
| Errors | An unknown URL shows the 404 page; a forbidden action shows 403 or AccessDenied |

## Failure handling

- A build error or a new warning caused by the task: fix it in the task.
- A failure from the environment (no LocalDB, missing connection string, missing PDF font, pending migration on
  another database): report it; do not change settings, the database or the code to hide it.
- A page that cannot be checked by hand (no data, no role account): say "not run" and why.

## When V2-A01 lands

The store link plans the first test project in
[V2-A01](tasks/v2/phase-01-test-foundation/V2-A01-first-test-project.md) (V2 Phase 1, Blocked: V2-A01 Q1 asks the
owner whether to add one). Until it is Done, everything above holds: no test project, no test step in CI. When it
lands, V2-A01 updates this page (Commands, CI) in the same change.

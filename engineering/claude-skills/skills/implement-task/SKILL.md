---
name: implement-task
description: Use when the owner says "/implement-task <ID>", "نفّذ" or "implement" for an AlAsma.Admin task. Builds a Ready task bottom-up, verifies with the build and a manual check of the affected Razor pages, then converts the task file and updates the indexes and docs.
---

# Implement a task

## Rules

- Reading route first: steps 1 to 3 of `engineering/claude-skills/rules/reading-route.md` before this skill's own reads, and nothing outside the route's step 4 table.
- Start only when Open Questions = 0 unanswered, every task in `Depends on` is Done, and the BRD/TRD decisions it relies on are decided. Otherwise stop: ask the missing questions or run `/groom-task`.
- Mark `Status: In Progress` (task file and README row) before the first code change.
- Build bottom-up, one layer at a time: Model → DbContext/migration → Repository/UoW → Service → DTO → Controller → Razor view.
- Money and business rules live in services, never in controllers, views or `app.js` (`engineering/TRD.md` § Layering).
- A migration only when the task names it and the owner approved it; create it, never apply it to production (`engineering/claude-skills/rules/repo-safety.md`).
- Only what the task says; anything else goes under "Observed but not changed". Reuse the code the task names; never write a second function that does the same work.
- Mid-flight: on anything unexpected (a type not where the task says, a conflicting rule, a change needed outside the named files) stop and ask: "found X; continue this way or not?"
- Verify with real output (`engineering/testing.md`): build 0 errors and no new warnings, CI's vulnerable-package check, and a manual check of every affected page with every role that sees it. There is no test project: say "tests absent", never claim one. Anything not run is "not run".
- Done only when every acceptance criterion has evidence (`path:line`, build output or the manual check written down).
- Closing is not optional: the task is Done only after the file is converted to the implemented format, the folder README and `engineering/tasks/README.md` are updated, and every doc the work changed is updated.
- Never push to `master`, never merge.

## Steps

1. Load: the task file, its BRD/TRD sections, `engineering/ERD.md` for the tables it touches, `engineering/architecture.md`, `engineering/conventions.md`, `engineering/testing.md`.
2. Gate check (first rule above). Not Ready → stop and say what is missing.
3. Audit: re-check every claim in How against the code. Drift since grooming → stop and ask.
4. Start state: `git status -s`; record the `dotnet build AlAsma.Admin/AlAsma.Admin.csproj` warning count.
5. Set `Status: In Progress`; update the folder README row.
6. Build bottom-up:
   1. Model: `AlAsma.Admin/Models/` (`BaseEntity`; computed fields `[NotMapped]`).
   2. DbContext / migration: `AlAsma.Admin/Data/AppDbContext.cs`; approved migration into `Data/Migrations/`; same change in `Data/schema.sql`.
   3. Repository / UoW: `AlAsma.Admin/Repositories/`, `Interfaces/IUnitOfWork.cs`.
   4. Service: `AlAsma.Admin/Interfaces/I<Name>Service.cs` + `Services/<Name>Service.cs`; register it in `Program.cs`.
   5. DTO: `AlAsma.Admin/DTOs/<Module>/` with validation attributes and Arabic messages.
   6. Controller: `AlAsma.Admin/Areas/<Area>/Controllers/` with `[Authorize(Roles = ...)]`, `[ValidateAntiForgeryToken]` on POST.
   7. Razor view: `AlAsma.Admin/Areas/<Area>/Views/`, shared partials in `Views/Shared/`, tokens and components from `engineering/design-system/README.md`.
7. Verify with the gates in `engineering/testing.md`.
8. Tick each acceptance criterion with evidence. One unmet → the task stays In Progress; report why.
9. Convert the task file with `templates/implemented-task.template.md`: Required keeps the planned What, Why, How and Acceptance Criteria text; Implemented and Where come from the code you wrote; Notes keep the answered questions; Bugs stay.
10. Set `Status: Done`; update the folder README row and header count, and `engineering/tasks/README.md`.
11. Update every doc the work changed: `engineering/BRD.md`, `TRD.md`, `ERD.md`, `architecture.md`, `conventions.md`, `testing.md`, `design-system/README.md`, `engineering/README.md`. If none changed, say "no doc change" and why.
12. Report: summary, files changed, build result and warning count, manual checks (page, role, width, theme), acceptance evidence, docs updated, migration to apply (owner's step), and a one-line commit message.

# AlAsma.Admin

دار الأسمى's authors, contracts, sales and operations system, in real use in production. ASP.NET Core 10 MVC (one
project `AlAsma.Admin/`), EF Core 10 Code First on SQL Server, Razor views in three Areas (Admin, Author, SuperAdmin),
custom cookie auth with role claims (no Identity), Generic Repository + Unit of Work + services. No test project.

## Start of every session

1. Read [`engineering/README.md`](engineering/README.md) first, then only the task file and the docs the work needs.
2. Follow the rules in `engineering/claude-skills/rules/`: no-assumptions, task-workflow, docs-stay-current, bugs-trace-to-tasks,
   repo-safety. Repo safety wins over everything else.
3. Use the skills in `engineering/claude-skills/skills/` for task work (Claude Code finds them through the stubs in
   `.claude/skills/`).

## Commands

```powershell
dotnet build AlAsma.Admin/AlAsma.Admin.csproj
dotnet list AlAsma.Admin/AlAsma.Admin.csproj package --vulnerable --include-transitive
dotnet run --project AlAsma.Admin/AlAsma.Admin.csproj   # local database only: the app migrates on start
```

Verify = build + manual check of the affected Razor page with each role that sees it ([testing](engineering/testing.md)).

## Engineering system

- `/plan-task`: turn one request into one task file `TXXX`; asks instead of assuming; no code.
- `/groom-task TXXX`: check a stale task against the code, BRD, TRD and earlier tasks; ask; rewrite it.
- `/implement-task TXXX`: build a Ready task bottom-up, verify, convert the task file, update indexes and docs.
- `/debug-task`: reproduce, find the root cause, fix, record it in the task's `## Bugs`.
- `/create-skill`: create or change a skill in this repo.

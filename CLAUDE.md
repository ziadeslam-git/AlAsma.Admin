# AlAsma.Admin

دار الأسمى's authors, contracts, sales and operations system, in real use in production. ASP.NET Core 10 MVC (one
project `AlAsma.Admin/`), EF Core 10 Code First on SQL Server, Razor views in three Areas (Admin, Author, SuperAdmin),
custom cookie auth with role claims (no Identity), Generic Repository + Unit of Work + services. No test project.

## Session start: the reading route

Before any work, follow [`engineering/claude-skills/rules/reading-route.md`](engineering/claude-skills/rules/reading-route.md) step by step: rules → `engineering/README.md` → the task whose turn it is (`engineering/tasks/README.md` → Now) → the task file → only the sources the task touches → the skill. Never read outside the route; ask instead.

## Start of every session

1. Read [`engineering/README.md`](engineering/README.md) first, then only the task file and the docs the work needs.
2. Follow the rules in `engineering/claude-skills/rules/`: reading-route, no-assumptions, task-workflow, docs-stay-current,
   bugs-trace-to-tasks, repo-safety, integration-contract. Repo safety wins over everything else.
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

- `/plan-task`: turn one request into one task file `V2-ANN` (in a phase folder under `engineering/tasks/v2/`); asks instead of assuming; no code.
- `/groom-task <ID>`: check a stale task against the code, BRD, TRD and earlier tasks; ask; rewrite it.
- `/implement-task <ID>`: build a Ready task bottom-up, verify, convert the task file, update indexes and docs.
- `/debug-task`: reproduce, find the root cause, fix, record it in the task's `## Bugs`.
- `/integration-task <V2-ANN>`: the store link with AlAsmaPro (`engineering/integration.md`, `engineering/tasks/v2/`): check the task's open questions and the twin task, then plan or build this repo's half; keep the Contract the same in both repos.
- `/create-skill`: create or change a skill in this repo.

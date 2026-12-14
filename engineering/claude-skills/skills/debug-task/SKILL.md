---
name: debug-task
description: Use when the owner reports an error or wrong behaviour in AlAsma.Admin ("/debug-task", "فيه bug", "طالع error", a stack trace, the error page, a wrong total). Reproduces it, finds the root cause with full context, fixes it, and records it in the task it belongs to.
---

# Debug a task

## Rules

- Reading route first: steps 1 to 3 of `engineering/claude-skills/rules/reading-route.md` before this skill's own reads, and nothing outside the route's step 4 table.
- Reproduce first, with the owner's exact error, page (URL), role, input and environment. No fix for a bug you have not reproduced or traced in the code.
- Full context: read the owning task, its BRD/TRD sections and the code path end to end (Razor view → controller → service → repository/DbContext → model) before naming a cause.
- Root cause from the code, with `path:line`. Never "probably"; if the cause is unclear, say what is missing and ask.
- Spec first: if the task, BRD or TRD says the current behaviour is intended (money formulas above all), it is not a bug; tell the owner. A wanted behaviour change is planned with `/plan-task`.
- Fix the cause, not the symptom; smallest change; no refactor beyond the bug; no schema change without approval.
- Production data or environment problems (connection string, pending migration, missing font for PDF, wrong `ASPNETCORE_ENVIRONMENT`) are reported to the owner; never touch the production database, settings or deploy (`engineering/claude-skills/rules/repo-safety.md`).
- There is no test project: prove the fix with `dotnet build` and the same manual check that showed the bug.
- Record the bug in the owning task's `## Bugs` (`engineering/claude-skills/rules/bugs-trace-to-tasks.md`); never a bugs folder.

## Steps

1. Collect: exact error text or the wrong number, URL, role, input, expected vs actual, local or production.
2. Reproduce locally: `dotnet run --project AlAsma.Admin/AlAsma.Admin.csproj` against the local database, sign in with that role, repeat the steps; keep the real output (log line, page, value).
3. Find the task: grep `engineering/tasks/` for the failing path, type, action or message (`## Where`), then the feature words. One match → that task; several → ask; none → ask whether to plan a new task (`/plan-task`).
4. Read that task (Required, Acceptance, Notes, earlier Bugs) and its BRD/TRD sections; decide bug or intended behaviour.
5. Trace the root cause in the code; write it as `path:line` and why it fails.
6. Propose to the owner: cause, fix, files, the manual check. Wait for the go-ahead.
7. Fix; build; repeat the manual check and see the right result.
8. Record the line from `templates/bug-entry.template.md` in the task's `## Bugs` (replace `None recorded.`). If the fix changed what the task's Implemented or Where say, or a BRD/TRD decision, update them.
9. Report: cause, fix, files, the bug line, build result, the manual check, and any owner's step (migration, deploy).

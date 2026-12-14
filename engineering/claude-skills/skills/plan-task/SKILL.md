---
name: plan-task
description: Use when the owner asks to plan new work on AlAsma.Admin (a feature, change or fix) as a task, says "/plan-task", "plan", "خطط" or "اعمل تاسك", or when a Future direction item in the BRD must become a TXXX task. Writes one task file in engineering/tasks; no code.
---

# Plan a task

## Rules

- Reading route first: steps 1 to 3 of `engineering/claude-skills/rules/reading-route.md` before this skill's own reads, and nothing outside the route's step 4 table.
- Architecture & DB first: read `engineering/architecture.md` and `engineering/ERD.md` before planning, and state whether the database must change.
- Take the task input and requirements from the owner; docs and code only confirm them.
- Zero assumptions: never put an assumed business rule, money formula, role permission, schema or message in a task. Ask, with options and a recommendation (`engineering/claude-skills/rules/no-assumptions.md`).
- Write What, then Why, then How, in that order. How starts only after What and Why are agreed.
- One problem per task. If it grows, split it into tasks linked by `Depends on`.
- Duplicate guard: if a similar task exists (phase, post-launch or TXXX), show it and ask what is different.
- Index: next repo-wide `TXXX`, file `TXXX-short-english-slug.md`, one line in the folder README table, counts in `engineering/tasks/README.md`.
- Record decisions: every answer goes under `## Open Questions` as `→ answer (owner, YYYY-MM-DD)`. The task stays Blocked until every question is answered.
- No stale docs: an answer that adds or changes a decision updates `engineering/BRD.md` / `TRD.md` (and `ERD.md`, `architecture.md`) in the same change.
- A schema change is never implied: How names it (model, `AppDbContext`, migration, `Data/schema.sql`) and an Open Question asks the owner to approve it. Applying it to production stays the owner's step (`engineering/claude-skills/rules/repo-safety.md`).
- Planning writes no code; it writes only under `engineering/`.
- Use `templates/task.template.md` exactly; `## Bugs` is always present.

## Steps

1. Restate the request in one line: the feature, the roles it touches (SuperAdmin, Admin, Author), what is out of scope. Ask if anything is unclear.
2. Duplicate guard: grep `engineering/tasks/` (titles, What, Required, Where) for the feature words, routes, entities. On a match, show the IDs and ask; wait.
3. Read `engineering/README.md`, the BRD and TRD sections for the feature, `engineering/architecture.md`, `engineering/ERD.md`.
4. Read the code the feature touches with targeted grep (`AlAsma.Admin/Models/`, `Data/AppDbContext.cs`, `Interfaces/`, `Services/`, `DTOs/`, `Areas/<Area>/Controllers/`, `Areas/<Area>/Views/`, `Views/Shared/`); note the code to mirror.
5. Database check: tables and columns touched; "no schema change" or "schema change: <what>" (needs approval).
6. Ask every open question in one numbered list: roles and permissions, money formula, edge cases, messages, exports, mobile layout. Options and a recommendation for each. Wait.
7. If the answers show two problems, propose the split and the order; plan each task separately.
8. Number: highest `T` number under `engineering/tasks/` + 1. Folder: ask the owner.
9. Write the file from `templates/task.template.md`: How bottom-up (Model → DbContext/migration → Repository/UoW → Service → DTO → Controller → Razor view) with the files to mirror; checkable Acceptance Criteria with the manual check per role.
10. Status: Blocked if any question is unanswered; To Do if a dependency is not Done; Ready if the gate in `engineering/claude-skills/rules/task-workflow.md` passes.
11. Add the row to the folder README table and update `engineering/tasks/README.md`.
12. Apply the BRD/TRD/ERD/architecture updates for every answer that changed or added a decision.
13. Report: task ID, status, unanswered questions, docs updated, files changed.

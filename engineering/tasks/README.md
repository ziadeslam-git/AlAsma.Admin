# Tasks

One task = one problem = one file. V1 tasks are grouped by the six Notion phases plus the work done after launch.
This page is the global index and the algorithm every session follows; the rule files in
[`engineering/claude-skills/rules/`](../claude-skills/rules/) are the binding version.

## Status flow

```text
To Do ──▶ Ready ──▶ In Progress ──▶ Done
  │         │            │
  └────────▶ Blocked ◀───┘          Cancelled (reason in ## Notes)
```

- Values: To Do, Ready, In Progress, Done, Blocked, Cancelled.
- **Readiness gate** (To Do → Ready): zero unanswered Open Questions, every task in `Depends on` is Done, every
  [BRD](../BRD.md)/[TRD](../TRD.md) decision the task relies on is decided there.
- A task with an unanswered question stays Blocked until the owner answers.
- One task In Progress at a time in this repo.
- Done only when every acceptance criterion has evidence (`path:line`, build output or the manual check written in
  the file) and the task file was converted to the implemented format. There is no test project
  ([testing](../testing.md)).
- Every status change updates the row in the folder README and the counts on this page in the same change.

## The loop: plan → groom → implement

| Step | Skill | What it does |
| --- | --- | --- |
| 1. Plan | [`/plan-task`](../claude-skills/skills/plan-task/SKILL.md) | Turns one request into one `TXXX` file (What, Why, How, Acceptance Criteria, Blockers, Open Questions, Bugs). Asks instead of assuming. No code. |
| 2. Groom | [`/groom-task TXXX`](../claude-skills/skills/groom-task/SKILL.md) | Re-checks a stale task against the code, BRD, TRD, ERD and earlier tasks; asks; rewrites it; applies the readiness gate. |
| 3. Implement | [`/implement-task TXXX`](../claude-skills/skills/implement-task/SKILL.md) | Builds a Ready task bottom-up (Model → DbContext/migration → Repository/UoW → Service → DTO → Controller → Razor view), builds, checks the pages by hand, converts the file to Required / Implemented / Where / Acceptance, updates indexes and docs. |
| Debug | [`/debug-task`](../claude-skills/skills/debug-task/SKILL.md) | Reproduces, finds the root cause, fixes, records the bug in the task's `## Bugs`. |
| Skills | [`/create-skill`](../claude-skills/skills/create-skill/SKILL.md) | Creates or changes a skill. |

Groom before implementing when the task was planned days ago or other tasks landed since. Human in the loop: the
owner answers every open question, merges, applies production migrations and deploys
([repo safety](../claude-skills/rules/repo-safety.md)).

## Task file formats

Planned (open) task, course format ([template](../claude-skills/skills/plan-task/templates/task.template.md)):

```text
# T001 · title
Status: Ready   Depends on: —

## What
## Why
## How
## Acceptance Criteria
## Blockers
## Open Questions
## Bugs
```

Implemented (historical) task ([template](../claude-skills/skills/implement-task/templates/implemented-task.template.md)):

```text
# P4-02 · title
Status: Done   Depends on: P4-01

## Required      what the task asked for (Notion text, commit message or Code Review/Prompts page), not a summary
## Implemented   what exists in the code now
## Where         files and what each holds
## Acceptance    [x] item — evidence
## Notes         only if there is something (deviation, later change, not found in code)
## Bugs          None recorded. | one line per bug
```

## Bugs

There is no bugs folder. Every bug is recorded in the `## Bugs` section of the task it belongs to (the section is
always present, `None recorded.` when empty):

```text
- 2026-12-14 · <symptom> → cause: <cause> (`path:line`) → fix: <fix> · check: <page, role> · status: Fixed
```

Problems from the Notion Code Review page sit in the task that built that code, Fixed (with the commit) or Open
(still in code). A bug with no owning task gets a new task through `/plan-task` first.

## File names

- Phase tasks keep the step IDs of their Notion phase page, or `P<phase>-NN` in Notion's order when the page has no
  IDs (each phase README says which): `P1-01-project-setup-packages.md`. Never renumbered.
- Post-launch tasks: `PL-01`, `PL-02`, … in date order, one per real change set.
- New tasks: next repo-wide number = highest `TXXX` under `engineering/tasks/` + 1 (the first is `T001`) →
  `TXXX-short-english-slug.md` (slug 2–5 lowercase English words). The folder is chosen with the owner.

## Index

| Version | Phase | Folder | Title | Status |
| --- | --- | --- | --- | --- |
| V1 | 1 | [phase-01-foundation](v1/phase-01-foundation/README.md) | أساس المشروع (Models + DbContext + Seeder) | Done · 9/9 |
| V1 | 2 | [phase-02-authentication](v1/phase-02-authentication/README.md) | نظام الدخول (Cookie Auth + Login + Role-Based Access) | Done · 7/7 |
| V1 | 3 | [phase-03-author-crud](v1/phase-03-author-crud/README.md) | إدارة المؤلفين (Repository + Service + Views + Countdown) | Done · 7/7 |
| V1 | 4 | [phase-04-sales-management](v1/phase-04-sales-management/README.md) | إدارة المبيعات (Service + Controller + Views) | Done · 5/5 |
| V1 | 5 | [phase-05-dashboards](v1/phase-05-dashboards/README.md) | لوحات التحكم (Admin + Author + Statistics) | Done · 4/4 |
| V1 | 6 | [phase-06-polish-superadmin](v1/phase-06-polish-superadmin/README.md) | Polish, Error Handling & SuperAdmin Admin Management | Done · 6/6 |
| V1 | after launch | [post-launch](v1/post-launch/README.md) | Work after Phase 6 (git history + Code Review / Prompts) | Done · 17/17, open bugs listed in the folder |

Counts come from each folder README's `Status:` line; a phase README notes where the code differs from Notion.

## Where tasks get their facts

| Fact | Source |
| --- | --- |
| Business rule, role, money formula | [BRD](../BRD.md) |
| Technical rule, layering, auth, config | [TRD](../TRD.md) |
| Table, column, index, migration | [ERD](../ERD.md) |
| Folder, file, dependency | [architecture](../architecture.md) |
| Code style, Definition of done | [conventions](../conventions.md) |
| Build, CI, manual check | [testing](../testing.md) |
| Tokens, components, `app.js` hooks | [design-system](../design-system/README.md) |
| What a phase or change asked for | the task file's `## Required` |

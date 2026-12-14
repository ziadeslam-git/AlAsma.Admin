# Tasks

One task = one problem = one file. V1 tasks are grouped by the six Notion phases plus the work done after launch.
This page is the global index and the algorithm every session follows; the rule files in
[`engineering/claude-skills/rules/`](../claude-skills/rules/) are the binding version.

## Now

The task whose turn it is ([reading route](../claude-skills/rules/reading-route.md), step 2). Take the first row,
In Progress or Ready, whose Waits on is empty. Blocked and To Do rows are not started; each says what it waits on.
Update this table whenever a task changes status (2026-12-14). Rows follow the store-link
[order of work](../integration.md#order-of-work).

| Order | Task | Status | Waits on |
| --- | --- | --- | --- |
| 1 | [T010 أول مشروع اختبارات](v2/T010-first-test-project.md) | Blocked | Ziad: add a test project, framework, test database (Q1–Q3); D4, D5, D6, D11 |
| 2 | [T001 مصدر البيع ومرجع المتجر](v2/T001-sale-source-external-ref.md) | Blocked | Ziad approves the schema change (Q1) |
| 3 | [T002 مبيعات المتجر للقراءة فقط](v2/T002-store-sales-read-only.md) | Blocked | D10; T001 |
| 4 | [T003 المصدر في الشاشات والتقارير](v2/T003-source-in-views-reports.md) | Blocked | Ziad: source labels, dashboard split (Q1–Q2); T001 |
| 5 | [T004 ربط المؤلف بالمتجر](v2/T004-author-store-link-column.md) | Blocked | D7, D8; schema approval and soft-delete rule (Q3–Q4) |
| 6 | [T005 عميل المتجر والإعدادات](v2/T005-store-client-settings.md) | Blocked | D1, D12; health check place (Q3); AlAsmaPro V2-32 |
| 7 | [T007 ربط مؤلفي المتجر](v2/T007-store-authors-link-page.md) | Blocked | D7, D8; unlink rule (Q3); T004, T005, AlAsmaPro V2-34 |
| 8 | [T006 عامل مزامنة المبيعات](v2/T006-store-sales-sync-worker.md) | Blocked | D1–D6, D11, D12; Q1–Q4; T001, T004, T005, T010, AlAsmaPro V2-33 |
| 9 | [T008 صفحة حالة المزامنة](v2/T008-store-sync-status-page.md) | Blocked | D1, D12; T006 |
| 10 | [T009 عرض التواريخ بتوقيت مصر](v2/T009-egypt-time-display.md) | To Do | Its turn after T008; `/groom-task` first |

No task is Ready until Ziad answers D1–D12 in [integration.md § Owner decisions](../integration.md#owner-decisions).
Every V1 task is Done ([Index](#index)).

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
- New integration tasks (the store link) live in [`tasks/v2/`](v2/README.md), one flat list with no weeks (Ziad,
  2026-12-14).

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
| V2 | store integration (no weeks) | [v2](v2/README.md) | الربط مع المتجر (Store integration) | Proposed · 0/10 Done (9 Blocked, 1 To Do) |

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

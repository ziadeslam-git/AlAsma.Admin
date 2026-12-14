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
| 1 | [V2-A01 أول مشروع اختبارات](v2/phase-01-test-foundation/V2-A01-first-test-project.md) | Blocked | V2-A01 Q1–Q3 (test project, framework, test database); AlAsmaPro V2-33 (several authors, price per copy); V2-A08 Q5; V2-A04 Q1 |
| 2 | [V2-A02 مصدر البيع ومرجع المتجر](v2/phase-02-sale-source/V2-A02-sale-source-external-ref.md) | Blocked | V2-A02 Q1 (schema approval) |
| 3 | [V2-A03 مبيعات المتجر للقراءة فقط](v2/phase-02-sale-source/V2-A03-store-sales-read-only.md) | Blocked | V2-A03 Q1 (read-only store rows); V2-A02 |
| 4 | [V2-A04 المصدر في الشاشات والتقارير](v2/phase-02-sale-source/V2-A04-source-in-views-reports.md) | Blocked | V2-A04 Q1–Q2 (text for store rows, dashboard split); V2-A02 |
| 5 | [V2-A05 ربط المؤلف بالمتجر](v2/phase-03-author-link/V2-A05-author-store-link-column.md) | Blocked | V2-A05 Q1–Q3 (store email, soft-delete rule, schema approval); V2-A07 Q1 |
| 6 | [V2-A06 عميل المتجر والإعدادات](v2/phase-04-store-client/V2-A06-store-client-settings.md) | Blocked | V2-A06 Q1–Q2 (transport, health check place); V2-A08 Q6; AlAsmaPro V2-32 |
| 7 | [V2-A07 ربط مؤلفي المتجر](v2/phase-05-store-sync/V2-A07-store-authors-link-page.md) | Blocked | V2-A07 Q1–Q2 (how a store author comes in, unlink rule); V2-A05 Q1; V2-A05, V2-A06, AlAsmaPro V2-34 |
| 8 | [V2-A08 عامل مزامنة المبيعات](v2/phase-05-store-sync/V2-A08-store-sales-sync-worker.md) | Blocked | V2-A08 Q1–Q6; V2-A06 Q1; V2-A04 Q1; AlAsmaPro V2-33 (delivered or confirmed, which books, several authors, price per copy); V2-A02, V2-A05, V2-A06, V2-A01 |
| 9 | [V2-A09 صفحة حالة المزامنة](v2/phase-05-store-sync/V2-A09-store-sync-status-page.md) | Blocked | V2-A06 Q1; V2-A08 Q6; V2-A08 |
| 10 | [V2-A10 عرض التواريخ بتوقيت مصر](v2/phase-06-egypt-time/V2-A10-egypt-time-display.md) | To Do | Its turn after V2-A09; `/groom-task` first |

Each open question lives in the `## Open Questions` of its own task ("V2-A06 Q1" = question 1 of V2-A06); store-side
questions live in the AlAsmaPro twin tasks ([integration.md § Open questions](../integration.md#open-questions)).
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
| 1. Plan | [`/plan-task`](../claude-skills/skills/plan-task/SKILL.md) | Turns one request into one task file (`V2-ANN` for new work) (What, Why, How, Acceptance Criteria, Blockers, Open Questions, Bugs). Asks instead of assuming. No code. |
| 2. Groom | [`/groom-task <ID>`](../claude-skills/skills/groom-task/SKILL.md) | Re-checks a stale task against the code, BRD, TRD, ERD and earlier tasks; asks; rewrites it; applies the readiness gate. |
| 3. Implement | [`/implement-task <ID>`](../claude-skills/skills/implement-task/SKILL.md) | Builds a Ready task bottom-up (Model → DbContext/migration → Repository/UoW → Service → DTO → Controller → Razor view), builds, checks the pages by hand, converts the file to Required / Implemented / Where / Acceptance, updates indexes and docs. |
| Debug | [`/debug-task`](../claude-skills/skills/debug-task/SKILL.md) | Reproduces, finds the root cause, fixes, records the bug in the task's `## Bugs`. |
| Skills | [`/create-skill`](../claude-skills/skills/create-skill/SKILL.md) | Creates or changes a skill. |

Groom before implementing when the task was planned days ago or other tasks landed since. Human in the loop: the
owner answers every open question, merges, applies production migrations and deploys
([repo safety](../claude-skills/rules/repo-safety.md)).

## Task file formats

Planned (open) task, course format ([template](../claude-skills/skills/plan-task/templates/task.template.md)):

```text
# V2-A02 · title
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
- New tasks (V2): next repo-wide number `V2-ANN` = highest `V2-A` number under `engineering/tasks/` + 1 (the first
  is `V2-A01`) → `V2-ANN-short-english-slug.md` (slug 2–5 lowercase English words), inside a phase folder
  `tasks/v2/phase-NN-slug/` with its row in that phase README. A new phase folder is chosen with the owner. No week
  folders (Ziad, 2026-12-14: «ما فيهوش اسابيع»); see [`tasks/v2/`](v2/README.md).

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
| V2 | 1–6 (no weeks) | [v2](v2/README.md) | الربط مع المتجر (Store integration) | Proposed · 0/10 Done (9 Blocked, 1 To Do) |
| V2 | 1 | [phase-01-test-foundation](v2/phase-01-test-foundation/README.md) | أساس الاختبارات (Test foundation) | Blocked · 0/1 |
| V2 | 2 | [phase-02-sale-source](v2/phase-02-sale-source/README.md) | مصدر البيع (Sale source) | Blocked · 0/3 |
| V2 | 3 | [phase-03-author-link](v2/phase-03-author-link/README.md) | ربط المؤلف (Author link) | Blocked · 0/1 |
| V2 | 4 | [phase-04-store-client](v2/phase-04-store-client/README.md) | عميل المتجر (Store client) | Blocked · 0/1 |
| V2 | 5 | [phase-05-store-sync](v2/phase-05-store-sync/README.md) | مزامنة المتجر (Store sync) | Blocked · 0/3 |
| V2 | 6 | [phase-06-egypt-time](v2/phase-06-egypt-time/README.md) | توقيت مصر (Egypt time) | To Do · 0/1 |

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

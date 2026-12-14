# Reading route

The one path every session takes, from opening the repo to the first line of code. Read in this order, stop when the
task has what it needs, and never read outside the route. If a fact the task needs is not on the route, ask the owner
([`no-assumptions.md`](no-assumptions.md)); do not go looking through the whole repo.

## Step 1 · Always, every session

1. [`CLAUDE.md`](../../../CLAUDE.md): the system, the commands, the session start, the engineering system. This repo
   has no `AGENTS.md`; `CLAUDE.md` and this folder are the binding rules.
2. This file, then the other rules in this folder: [`repo-safety.md`](repo-safety.md) (wins over everything),
   [`no-assumptions.md`](no-assumptions.md), [`task-workflow.md`](task-workflow.md),
   [`bugs-trace-to-tasks.md`](bugs-trace-to-tasks.md), [`docs-stay-current.md`](docs-stay-current.md),
   [`integration-contract.md`](integration-contract.md).
3. [`engineering/README.md`](../../README.md): the map, to know which doc holds what. Read the headings, not every
   doc.

## Step 2 · Find the task whose turn it is

1. The owner named a task (a V2 task `V2-A01`, a phase task `P4-03`, a post-launch task `PL-01`): open that file. Go to step 3.
2. The owner asked for new work with no task: run `/plan-task`. No code before the task file exists.
3. The owner asked "what's next" or named no task: open [`tasks/README.md`](../../tasks/README.md) →
   [Now](../../tasks/README.md#now) and take the first row, In Progress or Ready, whose Waits on is empty. Never start a
   Blocked or To Do task, or a row that still waits on something; report what it waits on.
4. Then read the task's folder README (its phase folder: `tasks/v1/phase-…` or `tasks/v2/phase-…`, with
   [`tasks/v2/README.md`](../../tasks/v2/README.md) for the store link as a whole) for the goal and the order of its
   tasks.

## Step 3 · Read the task file whole

Status, Depends on, What, Why, How, Acceptance Criteria, Blockers, Open Questions, Bugs. The task file names the
sections to read next. If Open Questions has an unanswered item, stop and ask before reading further.

## Step 4 · Read only the sources the task touches

| The task touches | Read, in this order |
| --- | --- |
| A business or money rule | [`BRD.md`](../../BRD.md): the module under Modules, Business rules, Financial logic, Business decisions |
| A technical choice | [`TRD.md`](../../TRD.md): the matching section (Layering, Authentication and authorization, Data access, Deletes, Computed fields, Exports, Configuration and hosting), then Technical decisions |
| Tables, columns, migrations | [`ERD.md`](../../ERD.md): Conventions, the section (Authors, Sales, Operations), Relations and indexes, Migrations; then `AlAsma.Admin/Data/AppDbContext.cs` and `AlAsma.Admin/Data/schema.sql` by search |
| Where code goes, which layer | [`architecture.md`](../../architecture.md): Where to look, File structure, Request flow, Dependency direction |
| Anything visible (a Razor view, an export) | [`design-system/README.md`](../../design-system/README.md): Order of authority, Tokens, Rules, Components, Behaviour |
| Code style, naming, the done checklist | [`conventions.md`](../../conventions.md): the section for the layer, then Definition of done |
| The build and the manual check | [`testing.md`](../../testing.md): Commands, Local run, Manual check, Failure handling |
| The store link (anything in `tasks/v2/` or [`integration.md`](../../integration.md)) | [`integration.md`](../../integration.md): Contract, Mapping a store line to an admin sale, Open questions (and Authors and identity when the task touches authors); then [`integration-contract.md`](integration-contract.md); then the twin task in the AlAsmaPro repo (`engineering/tasks/v2/`), only to check the contract, never to change it |
| A bug | The `## Bugs` of the task that owns the feature, then `/debug-task` |

Then the code the task names, by targeted search (`AlAsma.Admin/Models/`, `Services/`, `Areas/<Area>/Controllers/`,
`Areas/<Area>/Views/`, `Views/Shared/`), never by reading whole folders.

## Step 5 · Pick the skill

| The work | Skill |
| --- | --- |
| New work, no task file | `/plan-task` |
| A task that is old or To Do | `/groom-task` |
| A Ready task | `/implement-task` |
| Something broken | `/debug-task` |
| A task in `tasks/v2/`, or any change to the store link | `/integration-task` |
| A prompt that keeps repeating | `/create-skill` |

Each skill's steps name its own reads; they follow this route and never skip steps 1 to 3.

## Never read

- Whole phase folders, or every task file: only the task and the tasks in its `Depends on`.
- `bin/`, `obj/`, `AlAsma.Admin/wwwroot/lib/`, migrations' `.Designer.cs` and `AppDbContextModelSnapshot.cs` (search
  them; do not read them whole).
- Secrets: never read out or print `appsettings*.json` values, User Secrets, connection strings or the seeded
  SuperAdmin credentials ([`repo-safety.md`](repo-safety.md)); a setting is named by its key only.
- The store's database, ever ([`integration-contract.md`](integration-contract.md)). In the AlAsmaPro repo, read only
  the twin task and the Contract in its `engineering/integration.md`.
- Notion: the task file already holds the content. Ask the owner when a Notion fact seems missing.

## After the work

Close the route backwards: task file → folder README → [`tasks/README.md`](../../tasks/README.md) (Now and Index) →
every doc in step 4 that the work changed ([`docs-stay-current.md`](docs-stay-current.md)), and
[`integration.md`](../../integration.md) when the store link changed.

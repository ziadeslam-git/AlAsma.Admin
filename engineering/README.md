# engineering — AlAsma.Admin

«دار الأسمى»'s authors, contracts, sales and operations system (Arabic, RTL), in real use in production: ASP.NET Core
10 MVC, EF Core 10 Code First on SQL Server, Razor views in three Areas, custom cookie auth with role claims, Generic
Repository + Unit of Work + services. This folder is the map: specs (BRD, TRD), the database (ERD), the structure and
rules, the design system, and every task with its status and bugs. Read only what the task needs.

```powershell
dotnet build AlAsma.Admin/AlAsma.Admin.csproj
dotnet list AlAsma.Admin/AlAsma.Admin.csproj package --vulnerable --include-transitive
dotnet run --project AlAsma.Admin/AlAsma.Admin.csproj   # local database only: migrates on start, see testing.md
```

## Start here

Every session follows one path, written in
[`claude-skills/rules/reading-route.md`](claude-skills/rules/reading-route.md), and never reads outside it:

1. The rules: [`../CLAUDE.md`](../CLAUDE.md) (this repo has no `AGENTS.md`), then
   [`claude-skills/rules/`](claude-skills/rules/) (repo safety first).
2. This file, for the map below (headings only).
3. The task whose turn it is: [tasks/README.md](tasks/README.md#now) → Now, or the task the owner named, and its
   folder README (a phase folder, or [tasks/v2](tasks/v2/README.md) for the store link).
4. The task file, whole.
5. Only the sources the task touches (the route's table): [BRD](BRD.md) for business and money rules, [TRD](TRD.md)
   for technical rules, [ERD](ERD.md) for tables, [architecture](architecture.md) for where code lives,
   [design-system](design-system/README.md) for anything visible, [conventions](conventions.md) and its Definition of
   done, [testing](testing.md) for the build and the manual check, [integration](integration.md) for the store link.
6. The skill for the work: plan, groom, implement, debug, integration-task or create-skill
   ([claude-skills/README.md](claude-skills/README.md)).

Ready prompts that start a session down this path: [claude-skills/prompts.md](claude-skills/prompts.md).

## Documentation

### [`BRD.md`](BRD.md)

- Product
- Users and roles
- Modules
  - Authentication
  - Authors and contracts
  - Sales
  - Operations
  - Dashboards
  - Admin management
  - Reports and exports
- Business rules
- Financial logic
- What changed after launch
- Business decisions
- Future direction
- Notion vs code
- Sources

### [`TRD.md`](TRD.md)

- Stack and versions
- Layering
- Authentication and authorization
- Data access
- Deletes
- Computed fields
- Exports
- Errors and messages
- Security headers
- Configuration and hosting
- Frontend technology
- Technical decisions
- Known technical debt
- Sources

### [`ERD.md`](ERD.md)

- Conventions
- Diagram
- Authors
- Sales
- Operations
- Relations and indexes
- Seed data
- Migrations
- Differences from the Notion ERD page

### [`architecture.md`](architecture.md)

- File structure
- Request flow
- Where to look
- Dependency direction

### [`conventions.md`](conventions.md)

- Layers and build order
- Data
- Security
- Messages and text
- Naming and style
- Process
- Definition of done

### [`testing.md`](testing.md)

- Commands
- CI
- Local run
- Manual check
- Failure handling

### [`design-system/README.md`](design-system/README.md)

- Order of authority
- Tokens (`wwwroot/css/design-tokens.css`)
- Rules
- Shell and navigation
- Components
- Behaviour (`wwwroot/js/app.js`)
- Differences from the handoff

### [`integration.md`](integration.md)

The store link between this admin and AlAsmaPro (the online store): requirements in Ziad's words, the two systems
today, the Contract (authentication, delivered-sales feed, store-authors feed, errors), how a store line becomes an
admin sale, authors and identity, the changes on each side, the order of work, where the open questions live (each
in its own task) and the risks. Status: Proposed. Read it for any task in [`tasks/v2/`](tasks/v2/README.md) or any
change to the link.

- Requirements
- The two systems today
- Target picture
- Contract
- Mapping a store line to an admin sale
- Authors and identity
- Changes in this repo
- Changes on the store side
- Order of work
- Open questions
- Risks

## Tasks

### [`tasks/README.md`](tasks/README.md)

- Now (the task whose turn it is)
- Status flow
- The loop: plan → groom → implement
- Task file formats
- Bugs
- File names
- Index
- Where tasks get their facts

### Folders

| Folder | What |
| --- | --- |
| [v1/phase-01-foundation](tasks/v1/phase-01-foundation/README.md) | Phase 1 — Models, DbContext, Seeder |
| [v1/phase-02-authentication](tasks/v1/phase-02-authentication/README.md) | Phase 2 — Cookie auth, login, role-based access |
| [v1/phase-03-author-crud](tasks/v1/phase-03-author-crud/README.md) | Phase 3 — Author repository, service, views, countdown |
| [v1/phase-04-sales-management](tasks/v1/phase-04-sales-management/README.md) | Phase 4 — Sales service, controller, views |
| [v1/phase-05-dashboards](tasks/v1/phase-05-dashboards/README.md) | Phase 5 — Admin and Author dashboards, statistics |
| [v1/phase-06-polish-superadmin](tasks/v1/phase-06-polish-superadmin/README.md) | Phase 6 — Polish, error handling, SuperAdmin Admin management |
| [v1/post-launch](tasks/v1/post-launch/README.md) | Work after Phase 6, from git history and the Code Review / Prompts pages |
| [v2](tasks/v2/README.md) | The store link with AlAsmaPro (`V2-A01`–`V2-A10`, six phases, no weeks), from [integration.md](integration.md) |
| [v2/phase-01-test-foundation](tasks/v2/phase-01-test-foundation/README.md) | V2 Phase 1 — first test project |
| [v2/phase-02-sale-source](tasks/v2/phase-02-sale-source/README.md) | V2 Phase 2 — `Sale.Source` + `ExternalRef`, read-only store rows, source in views and reports |
| [v2/phase-03-author-link](tasks/v2/phase-03-author-link/README.md) | V2 Phase 3 — `Author.Email`, the same email as the store account |
| [v2/phase-04-store-client](tasks/v2/phase-04-store-client/README.md) | V2 Phase 4 — store client, settings, health check |
| [v2/phase-05-store-sync](tasks/v2/phase-05-store-sync/README.md) | V2 Phase 5 — store authors matched by email, sales sync worker, sync status page |
| [v2/phase-06-egypt-time](tasks/v2/phase-06-egypt-time/README.md) | V2 Phase 6 — dates shown in Egypt time |

## `claude-skills/`

The project's Claude Code rules, skills and templates live in [`claude-skills/`](claude-skills/README.md). Claude Code
finds skills only under `.claude/skills/`, so each skill there is a stub that points to its full text here.

Rules (binding for every session):

- [`no-assumptions.md`](claude-skills/rules/no-assumptions.md) — never guess; ask with options; code beats docs.
- [`task-workflow.md`](claude-skills/rules/task-workflow.md) — status flow, readiness gate, IDs, one task at a time.
- [`docs-stay-current.md`](claude-skills/rules/docs-stay-current.md) — which doc changes with which kind of work.
- [`bugs-trace-to-tasks.md`](claude-skills/rules/bugs-trace-to-tasks.md) — every bug is a line in its task's `## Bugs`.
- [`reading-route.md`](claude-skills/rules/reading-route.md) — the one reading path for every session; the task whose
  turn it is comes from the Now table.
- [`repo-safety.md`](claude-skills/rules/repo-safety.md) — no push to `master`, no merge, no production migration or
  deploy, no secrets.
- [`integration-contract.md`](claude-skills/rules/integration-contract.md) — the store link: one Contract in both
  repos, twin tasks, no shared database, no decision by a session.

Skills:

- [`/plan-task`](claude-skills/skills/plan-task/SKILL.md) + [task template](claude-skills/skills/plan-task/templates/task.template.md)
- [`/groom-task`](claude-skills/skills/groom-task/SKILL.md) + [groom report template](claude-skills/skills/groom-task/templates/groom-report.template.md)
- [`/implement-task`](claude-skills/skills/implement-task/SKILL.md) + [implemented task template](claude-skills/skills/implement-task/templates/implemented-task.template.md)
- [`/debug-task`](claude-skills/skills/debug-task/SKILL.md) + [bug entry template](claude-skills/skills/debug-task/templates/bug-entry.template.md)
- [`/integration-task`](claude-skills/skills/integration-task/SKILL.md) + [twin task note template](claude-skills/skills/integration-task/templates/twin-task-note.template.md) + [contract change checklist](claude-skills/skills/integration-task/templates/contract-change-checklist.template.md)
- [`/create-skill`](claude-skills/skills/create-skill/SKILL.md) + [skill template](claude-skills/skills/create-skill/templates/SKILL.template.md)

Ready prompts in Arabic for every kind of session: [`prompts.md`](claude-skills/prompts.md).

Owner's documents, read as sources and never edited by a task unless it says so: root `README.md`,
`SYSTEM_FEATURES_AND_SCALABILITY.md`, `docs/design/`.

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

For a new Claude Code session:

1. This file, then [`../CLAUDE.md`](../CLAUDE.md) and the rules in [`claude-skills/rules/`](claude-skills/rules/)
   (repo safety first).
2. [tasks/README.md](tasks/README.md): status flow, readiness gate, the plan → groom → implement loop, the index.
3. The task file you work on (and its folder README).
4. Only the sections the task touches: [BRD](BRD.md) for business and money rules, [TRD](TRD.md) for technical
   rules, [ERD](ERD.md) for tables, [architecture](architecture.md) for where code lives,
   [design-system](design-system/README.md) for anything visible.
5. [conventions](conventions.md) and its Definition of done, [testing](testing.md) for the build and the manual check.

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

## Tasks

### [`tasks/README.md`](tasks/README.md)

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

## `claude-skills/`

The project's Claude Code rules, skills and templates live in [`claude-skills/`](claude-skills/README.md). Claude Code
finds skills only under `.claude/skills/`, so each skill there is a stub that points to its full text here.

Rules (binding for every session):

- [`no-assumptions.md`](claude-skills/rules/no-assumptions.md) — never guess; ask with options; code beats docs.
- [`task-workflow.md`](claude-skills/rules/task-workflow.md) — status flow, readiness gate, IDs, one task at a time.
- [`docs-stay-current.md`](claude-skills/rules/docs-stay-current.md) — which doc changes with which kind of work.
- [`bugs-trace-to-tasks.md`](claude-skills/rules/bugs-trace-to-tasks.md) — every bug is a line in its task's `## Bugs`.
- [`repo-safety.md`](claude-skills/rules/repo-safety.md) — no push to `master`, no merge, no production migration or
  deploy, no secrets.

Skills:

- [`/plan-task`](claude-skills/skills/plan-task/SKILL.md) + [task template](claude-skills/skills/plan-task/templates/task.template.md)
- [`/groom-task`](claude-skills/skills/groom-task/SKILL.md) + [groom report template](claude-skills/skills/groom-task/templates/groom-report.template.md)
- [`/implement-task`](claude-skills/skills/implement-task/SKILL.md) + [implemented task template](claude-skills/skills/implement-task/templates/implemented-task.template.md)
- [`/debug-task`](claude-skills/skills/debug-task/SKILL.md) + [bug entry template](claude-skills/skills/debug-task/templates/bug-entry.template.md)
- [`/create-skill`](claude-skills/skills/create-skill/SKILL.md) + [skill template](claude-skills/skills/create-skill/templates/SKILL.template.md)

Owner's documents, read as sources and never edited by a task unless it says so: root `README.md`,
`SYSTEM_FEATURES_AND_SCALABILITY.md`, `docs/design/`.

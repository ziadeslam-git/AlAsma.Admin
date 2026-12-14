# Claude skills, rules and templates

The Claude Code setup for this repo: the rules every session follows, the skills that run the task workflow, and the
templates the skills fill in. Start from [`../README.md`](../README.md) for the rest of the engineering docs.

## How Claude Code loads them

- **Rules.** [`../../CLAUDE.md`](../../CLAUDE.md) is read at the start of every session and names the rules in
  [`rules/`](rules/). Repo safety wins over everything else.
- **Skills.** Claude Code finds project skills only under `.claude/skills/<name>/SKILL.md`. Each of those files is a
  stub with the same frontmatter (`name`, `description`) and one line that points to the full skill here. The stub
  never holds rules or steps.
- **Route.** The first section of [`CLAUDE.md`](../../CLAUDE.md) sends every session down
  [`rules/reading-route.md`](rules/reading-route.md): rules → `engineering/README.md` → the task whose turn it is → the
  task file → only the sources it touches → the skill. Ready prompts for it: [`prompts.md`](prompts.md).

## Rules

| Rule                                                       | What it enforces                                                                                                                                 |
| ---------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------ |
| [`reading-route.md`](rules/reading-route.md)               | The one reading path: what to read first, how to find the task whose turn it is (Now), which doc for which work, what never to read.             |
| [`no-assumptions.md`](rules/no-assumptions.md)             | Never guess; ask with options; code beats docs.                                                                                                  |
| [`task-workflow.md`](rules/task-workflow.md)               | Status flow, readiness gate, IDs, one task at a time.                                                                                            |
| [`docs-stay-current.md`](rules/docs-stay-current.md)       | Which doc changes with which kind of work.                                                                                                       |
| [`bugs-trace-to-tasks.md`](rules/bugs-trace-to-tasks.md)   | Every bug is a line in its task's `## Bugs`.                                                                                                     |
| [`repo-safety.md`](rules/repo-safety.md)                   | No push to `master`, no merge, no production migration or deploy, no secrets.                                                                    |
| [`integration-contract.md`](rules/integration-contract.md) | The store link: one Contract in both repos, twin tasks, no shared database, store rows by the worker only, only Ziad answers its open questions. |

## Skills

| Skill                                                   | Use it when                                            | Template                                                                                                                                                                                                         |
| ------------------------------------------------------- | ------------------------------------------------------ | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| [`/plan-task`](skills/plan-task/SKILL.md)               | New work has to become a task file.                    | [`task.template.md`](skills/plan-task/templates/task.template.md)                                                                                                                                                |
| [`/groom-task`](skills/groom-task/SKILL.md)             | A task must pass the readiness gate.                   | [`groom-report.template.md`](skills/groom-task/templates/groom-report.template.md)                                                                                                                               |
| [`/implement-task`](skills/implement-task/SKILL.md)     | A Ready task is built.                                 | [`implemented-task.template.md`](skills/implement-task/templates/implemented-task.template.md)                                                                                                                   |
| [`/debug-task`](skills/debug-task/SKILL.md)             | A bug is found; it goes on its task's `## Bugs`.       | [`bug-entry.template.md`](skills/debug-task/templates/bug-entry.template.md)                                                                                                                                     |
| [`/integration-task`](skills/integration-task/SKILL.md) | A task in `tasks/v2/` or any change to the store link. | [`twin-task-note.template.md`](skills/integration-task/templates/twin-task-note.template.md), [`contract-change-checklist.template.md`](skills/integration-task/templates/contract-change-checklist.template.md) |
| [`/create-skill`](skills/create-skill/SKILL.md)         | A prompt keeps repeating, or the owner asks for one.   | [`SKILL.template.md`](skills/create-skill/templates/SKILL.template.md)                                                                                                                                           |

## Adding a skill

Run [`/create-skill`](skills/create-skill/SKILL.md). It writes the full skill in `skills/<name>/`, its templates, the
stub in `.claude/skills/<name>/SKILL.md`, and one line here and in [`../README.md`](../README.md).

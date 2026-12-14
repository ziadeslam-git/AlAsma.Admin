---
name: groom-task
description: Use when the owner says "/groom-task TXXX" or "راجع التاسك", or before implementing a task that was planned days ago or after other tasks landed (in or out of order). Checks the task against today's code, BRD, TRD and earlier tasks, asks, and rewrites it.
---

# Groom a task

## Rules

- Reading route first: steps 1 to 3 of `engineering/claude-skills/rules/reading-route.md` before this skill's own reads, and nothing outside the route's step 4 table.
- Grooming answers two questions: what was each decision in the task based on, and is it still true after what changed elsewhere?
- Analyse the current logic first: read the code the task touches and state how the task will change it (models, services, controllers, views, tables).
- Flag every drift between the task and the code, `engineering/BRD.md`, `engineering/TRD.md`, `engineering/ERD.md` and earlier tasks (its `Depends on` and any task that touched the same files since). One row per drift; never pick a side silently.
- The code is the evidence: every claim gets `path:line`. A claim you could not check is a question.
- Zero assumptions: each drift that needs a decision becomes a numbered question with options and a recommendation. Ask, then wait.
- Already done in the code → say so with evidence and propose Done or Cancelled; never rebuild it.
- Rewrite the task with the answers; keep every answered question under `## Open Questions`.
- A changed decision updates BRD/TRD/ERD/architecture in the same change (`engineering/claude-skills/rules/docs-stay-current.md`).
- One problem per task; if grooming shows two, propose the split.
- No code. Grooming edits only the task file, the README indexes and the docs.
- The groom report (`templates/groom-report.template.md`) goes in the reply; it is not saved as a file.

## Steps

1. Load the task file. Done or Cancelled → say so and stop.
2. Read the BRD/TRD/ERD sections the task cites, and `engineering/architecture.md` for the layers it touches.
3. Read each task in `Depends on`; check it is Done. Grep `engineering/tasks/` for other tasks whose `## Where` or `## How` names the same paths or entities; read what they changed. `git log --stat -- <path>` shows changes since the task was planned.
4. Analyse the current code with targeted grep: where each type, action and table lives now, what the task changes, schema change yes/no, which roles and pages are affected.
5. Fill the groom report: current logic, impact, drift table, questions, rewrite decision.
6. Send the report and the numbered questions to the owner. Wait for answers.
7. Rewrite What, Why, How and Acceptance Criteria with the answers; record each answer under `## Open Questions`.
8. Update the BRD/TRD/ERD/architecture sections the answers changed.
9. Set Status by the gate in `engineering/claude-skills/rules/task-workflow.md`; update the folder README row and `engineering/tasks/README.md`.
10. Report: status before and after, drift found, questions and answers, docs updated, files changed.

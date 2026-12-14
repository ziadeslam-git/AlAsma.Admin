---
name: integration-task
description: Use when the owner asks to plan, groom, build or change anything in the store link between AlAsma.Admin and AlAsmaPro ("/integration-task TXXX", "الربط مع المتجر", "مبيعات المتجر", a task in engineering/tasks/v2, or any change to engineering/integration.md). Checks the owner decisions and the twin task in AlAsmaPro, then runs this repo's half through /plan-task or /implement-task and keeps the Contract the same in both repos.
---

# Integration task

## Rules

- Reading route first: steps 1 to 3 of `engineering/claude-skills/rules/reading-route.md` before this skill's own reads, and nothing outside the route's step 4 table.
- `engineering/claude-skills/rules/integration-contract.md` is binding for every step; repo safety still wins over it.
- `engineering/integration.md` is the architecture of the link: Contract, Mapping a store line to an admin sale, Authors and identity, Owner decisions. Facts come from there, the task file or the code (`path:line`), never from a guess.
- No decision is taken here. A D-id the task relies on that is not answered in Owner decisions (with the date) stops the work; a "Recommended" line is not an answer.
- The twin task in AlAsmaPro (`engineering/tasks/v2/`, `V2-NN`) is read only to check the contract; this skill never edits the AlAsmaPro repo.
- This repo's half is planned with `/plan-task` and built with `/implement-task`; this skill adds the store-link checks around them, it does not replace them.
- A Contract change is written in this repo's `engineering/integration.md` and listed, word for word, for the twin task in AlAsmaPro (`templates/contract-change-checklist.template.md`).
- No secret values anywhere: settings by key name only.

## Steps

1. Reading route steps 1 to 3: the rules, `engineering/README.md`, the task (named, from `engineering/tasks/README.md#now`, or new → `/plan-task` with step 3 below), the task file whole.
2. Read `engineering/integration.md`: Contract, Mapping a store line to an admin sale, Owner decisions; Authors and identity when the task touches authors; Changes in this repo for the task's row.
3. List every D-id the task relies on with its answer. Any unanswered → set or keep `Status: Blocked`, name the D-ids in `## Blockers`, write each as `- Qn: <question> (D-id) -> Answer: unanswered (Ziad)` under `## Open Questions`, report, and stop.
4. Open the twin task in AlAsmaPro read-only (the `V2-NN` the task names, `engineering/tasks/v2/`) and compare its contract text with this repo's Contract section. Note its status. Any difference → stop and report it; never pick a side.
5. Fill `templates/twin-task-note.template.md` and keep it in the task file (under `## How` or `## Notes`) so the task names its twin.
6. Plan or groom this repo's half with `/plan-task` or `/groom-task`; build a Ready task with `/implement-task`. Their own rules and gates apply as they are.
7. If the contract changes: fill `templates/contract-change-checklist.template.md`, write the change in this repo's `engineering/integration.md` Contract, and put the exact same text in the report for the twin task in AlAsmaPro, the same day. Never edit the other repo.
8. Update `engineering/ERD.md` and `AlAsma.Admin/Data/schema.sql` for a schema change, `BRD.md`/`TRD.md` for a decision, `architecture.md` for a new service or worker (`engineering/claude-skills/rules/docs-stay-current.md`), and `engineering/integration.md` for any change to the link.
9. A bug found on the way goes in the `## Bugs` of the task that owns it (`engineering/claude-skills/rules/bugs-trace-to-tasks.md`), through `/debug-task`.
10. Close the route backwards (task file, `engineering/tasks/v2/README.md`, the Now table, the docs) and report: task status, D-ids checked and their answers, the twin task and its status, any contract text for AlAsmaPro, docs updated, files changed.

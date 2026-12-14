# Bugs trace to tasks

- There is no bugs folder: every bug is one line in the `## Bugs` section of the task it belongs to.
- Every task file has `## Bugs`; it reads `None recorded.` until the first bug.
- Line format: `` - YYYY-MM-DD · <symptom> → cause: <cause> (`path:line`) → fix: <fix> · check: <page, role> · status: Fixed `` (or `Open`). Historical bugs from the Notion Code Review page have no `check:` part and cite the fixing commit instead.
- Find the owning task by the failing path in the tasks' `## Where`, then by feature; if two fit, ask.
- No owning task (missing behaviour, not a regression) → ask the owner; plan it with `/plan-task`.
- There is no test project: a fixed bug is proven by `dotnet build` plus a manual check of the affected Razor page with the role that hit it, written in the bug line. Never claim a test that does not exist.
- Use `/debug-task` for every bug.

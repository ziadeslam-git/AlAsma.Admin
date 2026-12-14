# Task workflow

- Order: `/plan-task` → `/groom-task` (when the task is stale) → `/implement-task`; errors go through `/debug-task`.
- One task = one problem = one file under `engineering/tasks/`.
- Phase tasks keep their IDs (`P1-01`, `P4-03`, ...) and post-launch tasks theirs (`PL-01`, ...); never renumber them.
- A new task gets the next repo-wide number: highest `TXXX` under `engineering/tasks/` + 1 (the first is `T001`); file `TXXX-short-english-slug.md`.
- New task folder: ask the owner; no folder for new work exists yet.
- Status values: To Do, Ready, In Progress, Done, Blocked, Cancelled.
- Flow: To Do (planned) → Ready → In Progress → Done; Blocked when a question is open or a dependency is not Done.
- Ready only when all hold: zero unanswered Open Questions, every task in `Depends on` is Done, every BRD/TRD decision it relies on is decided there.
- One task In Progress at a time in this repo.
- Done only when every acceptance criterion has evidence (`path:line`, build output or the manual check written down) and `/implement-task` has converted the file and updated indexes and docs.
- Cancelled needs the reason in `## Notes`.
- Every status change updates the task's row in its folder README and the counts in `engineering/tasks/README.md` in the same change.
- Groom before implementing when the task was planned days ago or other tasks landed since.
- New store-link tasks (the integration with AlAsmaPro, `engineering/integration.md`) live in `engineering/tasks/v2/`, numbered `TXXX` like any new task, with no week folders (Ziad, 2026-12-14: «وتعملها لي كتاسكات … ما فيهوش اسابيع»).
- The task whose turn it is: the first row of the Now table in `engineering/tasks/README.md`, In Progress or Ready, whose Waits on is empty. A new task gets its row there when it is planned, and every status change updates that row in the same change.

# Task workflow

- Order: `/plan-task` → `/groom-task` (when the task is stale) → `/implement-task`; errors go through `/debug-task`.
- One task = one problem = one file under `engineering/tasks/`.
- Phase tasks keep their IDs (`P1-01`, `P4-03`, ...) and post-launch tasks theirs (`PL-01`, ...); never renumber them.
- A new V2 task gets the next repo-wide ID `V2-ANN`: highest `V2-A` number under `engineering/tasks/` + 1 (the first is `V2-A01`); file `V2-ANN-short-english-slug.md` (slug 2–5 lowercase English words), inside a phase folder `engineering/tasks/v2/phase-NN-slug/`, with its row in that phase README's Tasks table.
- New task folder: the existing V2 phase the task belongs to; a new phase folder (next `phase-NN`, with its README) only after asking the owner.
- Status values: To Do, Ready, In Progress, Done, Blocked, Cancelled.
- Flow: To Do (planned) → Ready → In Progress → Done; Blocked when a question is open or a dependency is not Done.
- Ready only when all hold: zero unanswered Open Questions, every task in `Depends on` is Done, every BRD/TRD decision it relies on is decided there.
- One task In Progress at a time in this repo.
- Done only when every acceptance criterion has evidence (`path:line`, build output or the manual check written down) and `/implement-task` has converted the file and updated indexes and docs.
- Cancelled needs the reason in `## Notes`.
- Every status change updates the task's row in its folder README and the counts in `engineering/tasks/README.md` in the same change.
- Groom before implementing when the task was planned days ago or other tasks landed since.
- New store-link tasks (the integration with AlAsmaPro, `engineering/integration.md`) live in a phase folder under `engineering/tasks/v2/`, with a `V2-ANN` ID like any new task, and no week folders (Ziad, 2026-12-14: «وتعملها لي كتاسكات … ما فيهوش اسابيع»). Each open question lives in its own task; other tasks point to it under `## Blockers`.
- The task whose turn it is: the first row of the Now table in `engineering/tasks/README.md`, In Progress or Ready, whose Waits on is empty. A new task gets its row there when it is planned, and every status change updates that row in the same change.

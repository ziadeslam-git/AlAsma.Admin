# Docs stay current

- Decisions live inside `engineering/BRD.md` (business, money rules) and `engineering/TRD.md` (technical); never in a separate decisions file.
- When an answer or a change alters a decision, update its BRD/TRD section in the same change. No doc may go stale.
- Schema change (model, `AppDbContext`, migration) → `engineering/ERD.md` and `AlAsma.Admin/Data/schema.sql` in the same change.
- New folder, layer, service, controller, area or dependency → `engineering/architecture.md`.
- New convention or gate → `engineering/conventions.md` or `engineering/testing.md`.
- New token, component, partial or `app.js` behaviour → `engineering/design-system/README.md`.
- Task status change → its row in the folder README (and the header count) and `engineering/tasks/README.md`.
- New doc or new heading in a doc → `engineering/README.md` map.
- Root `README.md`, `SYSTEM_FEATURES_AND_SCALABILITY.md` and `docs/**` are the owner's; change them only when the task says so.
- Never put a Notion link or any secret in a doc; transfer the content.

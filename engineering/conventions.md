# Conventions

How code is written in this repo today, read from the code. A new rule is added here only when the owner decides it.
Gates: [testing](testing.md); look: [design-system](design-system/README.md).

## Layers and build order

- Build and plan bottom-up: Model → DbContext/migration → Repository/UoW → Service → DTO → Controller → Razor view.
- Business rules and money live in services; controllers move data and messages; views only display; `app.js`
  only previews (live totals) and never decides a value that is saved.
- A new service = interface in `Interfaces/`, class in `Services/`, `AddScoped` in `Program.cs`.
- New queries go through `IUnitOfWork` / `IRepository<T>.Query()`; do not add new direct `AppDbContext` use in
  controllers.
- Views take DTOs (`DTOs/<Module>/`) or UI models (`UI/Components.cs`), never entities.

## Data

- Entities inherit `BaseEntity`; timestamps come from `SaveChangesAsync` (always save async).
- Money `decimal` with `HasPrecision(18, 2)`; dates in UTC (`DateTime.UtcNow`); computed-on-read values are
  `[NotMapped]`.
- Accounts are soft-deleted (`IsDeleted` + query filter); sales and operations are hard-deleted. Use
  `IgnoreQueryFilters()` only where a deleted row must count (code uniqueness).
- Pagination, search and sums run in SQL; page size 10 on list pages.
- A schema change needs the owner's approval, one migration in `Data/Migrations/`, the same change in
  `Data/schema.sql`, and an `engineering/ERD.md` update. Applying it to production is the owner's step.

## Security

- Every controller or action has `[Authorize(Roles = "...")]` with the real role strings `SuperAdmin`, `Admin`,
  `Author`; anonymous endpoints say `[AllowAnonymous]`.
- Every POST has `[ValidateAntiForgeryToken]`; destructive actions are POST after a confirmation page or modal.
- Passwords are hashed with BCrypt; never logged, shown or stored in plain text.
- An action that takes an `authorId` from an author checks it against the signed-in user's id.
- No secret in code, `appsettings.json`, docs or logs ([repo safety](claude-skills/rules/repo-safety.md)).

## Messages and text

- UI text, validation messages and `TempData` messages are Arabic. `TempData` keys: `Success`, `Error`,
  `Warning`, shown by `_Notifications`.
- Login errors stay generic («كود أو كلمة مرور غير صحيحة»).
- Unexpected errors are logged with `ILogger` and the user sees a friendly Arabic message, never the raw exception.
- Money shown with `Format.Money` (N2) or `Format.Whole` (N0) and «ج.م»; dates with `Format.Date` (`dd/MM/yyyy`).

## Naming and style

- `.editorconfig`: UTF-8, CRLF, 4 spaces (2 for json/js/css/yml/md/svg/csproj/slnx), final newline.
- Block-scoped namespaces matching the folder (`AlAsma.Admin.Services`, `AlAsma.Admin.Areas.Admin.Controllers`).
- Allman braces; `_camelCase` private fields; `I` prefix on interfaces; `Async` suffix on async methods.
- One type per file, file name = type name (migrations excepted).
- Razor partials start with `_` and live in `Views/Shared/`; area views in `Areas/<Area>/Views/<Controller>/`.
- CSS classes BEM-like (`.kpi`, `.kpi--hero`, `.chart__dot`); behaviour hooks are `data-*` attributes read by `app.js`.

## Process

- One task at a time through the skills: [`/plan-task`](claude-skills/skills/plan-task/SKILL.md) →
  [`/groom-task`](claude-skills/skills/groom-task/SKILL.md) → [`/implement-task`](claude-skills/skills/implement-task/SKILL.md);
  bugs through [`/debug-task`](claude-skills/skills/debug-task/SKILL.md).
- Never assume: a business rule, money formula, permission or schema that is not written down → ask
  ([no-assumptions](claude-skills/rules/no-assumptions.md)).
- Do only the task; anything else noticed goes under "Observed but not changed" in the report.
- Agents never push to `master` and never merge; production migrations and deploys are the owner's.

## Definition of done

- `dotnet build AlAsma.Admin/AlAsma.Admin.csproj`: 0 errors, no new warnings.
- `dotnet list AlAsma.Admin/AlAsma.Admin.csproj package --vulnerable --include-transitive`: no vulnerable package
  (the CI gate).
- Manual check of every affected page with every role that sees it, phone and laptop width, light and dark theme,
  written in the task file. Tests absent (no test project).
- Schema change: migration + `Data/schema.sql` + [ERD](ERD.md); applying it is listed as the owner's step.
- Docs the change touches are updated: [BRD](BRD.md), [TRD](TRD.md), [ERD](ERD.md), [architecture](architecture.md),
  [design-system](design-system/README.md), the task file and its folder README.

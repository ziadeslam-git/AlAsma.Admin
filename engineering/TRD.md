# TRD

Technical design of AlAsma.Admin and the decisions behind it, from the Notion PRD and Folder Structure pages and the
code. Business rules: [BRD](BRD.md); tables: [ERD](ERD.md); folders: [architecture](architecture.md).

## Stack and versions

| Part | Choice | Where |
| --- | --- | --- |
| Runtime | .NET 10 (`net10.0`), C# 14, `Nullable` and `ImplicitUsings` on | `AlAsma.Admin/AlAsma.Admin.csproj` |
| Web | ASP.NET Core MVC with Razor views and Areas (Admin, Author, SuperAdmin) | `Program.cs`, `Areas/` |
| Data | EF Core 10.0.14 Code First, SQL Server (LocalDB locally) | `Data/AppDbContext.cs` |
| EF tool | `dotnet-ef` 10.0.14 (local tool manifest) | `AlAsma.Admin/dotnet-tools.json` |
| Passwords | BCrypt.Net-Next 4.2.0 | `AccountController`, services, seeder |
| PDF | QuestPDF 2026.9.1, Community licence | `Services/PdfExportService.cs` |
| Pinned transitive | System.Security.Cryptography.Pkcs 10.0.14 (vulnerable-package fix) | `AlAsma.Admin.csproj` |
| Frontend | Plain CSS tokens + `app.js` (no framework), jQuery validation from `wwwroot/lib` | `wwwroot/` |
| CI | GitHub Actions on `windows-latest`: restore, Release build, fail on vulnerable packages | `.github/workflows/build.yml` |
| Solution | `AlAsma.Admin.slnx`, one project, no test project | repo root |

## Layering

- Controller → Service (interface in `Interfaces/`) → `IUnitOfWork` / `IRepository<T>` → `AppDbContext`.
- Services own every calculation and business check (`SaleService.CalculateTotal`, operation totals, dashboard
  sums, contract-status counts). Controllers move data, set `TempData` messages and pick views.
- Views get DTOs (`DTOs/<Module>/`), never an entity for lists and forms; `SaleListDto`, `OperationListDto` and
  `AuthorListDto` are projections built in SQL.
- Exceptions to the layering that exist today: `AccountController` uses `AppDbContext` directly;
  `AdminManagementController` uses `IUnitOfWork` directly; `SaleController.BulkEditExpenses` runs its update in
  the controller (`Areas/Admin/Controllers/SaleController.cs:68`).

## Authentication and authorization

- Custom cookie auth, no ASP.NET Identity. Login checks `Code` + `!IsDeleted`, then `BCrypt.Verify`; on success the
  cookie carries claims `NameIdentifier` (Id), `Name`, `Role` and `Code`.
- Cookie `AlAsma.Auth`: HttpOnly, SameSite Lax, secure as request, 8 hours sliding, persistent.
- `OnValidatePrincipal` re-reads the Authors row (Id + Role, soft-deleted excluded by the query filter) on every
  request and signs out when it no longer matches (`Program.cs:55`).
- Fallback policy: every endpoint needs a signed-in user unless `[AllowAnonymous]` (login, error pages, static
  assets).
- Roles on controllers: Admin area `[Authorize(Roles = "Admin,SuperAdmin")]` with SuperAdmin-only actions
  (author CRUD, deletes, bulk edit); Author area `Author`; SuperAdmin area `SuperAdmin`.
- Author exports check that the requested `authorId` equals the signed-in user's id, else `Forbid`.
- Login POST: `[ValidateAntiForgeryToken]` and rate-limit policy `login` (8 per minute per IP, then 429). Every form
  POST carries the antiforgery token.

## Data access

- `IRepository<T>`: `GetAllAsync`, `GetByIdAsync`, `AddAsync`, `Update`, `Delete`, `ExistsAsync`, `Query(asNoTracking
  = true)` (the one `IQueryable` entry), `CountAsync`, `AnyAsync`. `UnitOfWork` creates repositories lazily and
  saves once (`SaveChangesAsync`).
- Lists page, filter and project in SQL (`Skip`/`Take`, `EF.Functions.Like` or `ToLower().Contains`), then map to DTOs.
- Bulk edit uses `ExecuteUpdateAsync` on the current filter (one SQL statement, no tracking).
- `AppDbContext.SaveChangesAsync` sets `CreatedAt`/`UpdatedAt` (UTC) for every `BaseEntity`; the sync `SaveChanges`
  is not overridden, so code must save async.

## Deletes

| Data | Delete | How |
| --- | --- | --- |
| Authors, Admins (same table) | Soft | `IsDeleted = true`; global query filter `!IsDeleted`; code uniqueness checks use `IgnoreQueryFilters` so a deleted code stays taken |
| Sales | Hard | `Remove` after a confirmation page (SuperAdmin) |
| Operations | Hard | `Remove` after a confirmation page (SuperAdmin) |

Foreign keys are `Restrict`, so an author row is never removed while sales or operations point to it.

## Computed fields

- `Author.ContractStatus` and `Author.DaysRemaining` are `[NotMapped]`, computed from `ContractEnd` on read
  (`Models/Author.cs:36`). SQL filters that need the status repeat the 20-day rule in `AuthorService` and
  `DashboardService`.
- `Sale.TotalAmount` and `Operation.TotalAmount` are stored, written only by their services on create/edit and by
  the bulk edit.

## Exports

- Word: `ExportService` builds an RTL HTML document (every value HTML-encoded) served as `application/msword` with a
  `.doc` name. Word opens it as a document; it is not OOXML.
- PDF: `PdfExportService` with QuestPDF (Community licence). Uses the server's installed fonts (Arial, Tahoma, Segoe
  UI) and any font files in a `Fonts` folder beside the app; missing fonts do not throw.
- Data: per-author export reads the full history (`DashboardService.GetAuthorSalesExportAsync`); all-sales and
  all-operations exports ignore the page's search.
- No Excel export.

## Errors and messages

- Non-development: `UseExceptionHandler("/Error")` + HSTS. All environments: `UseStatusCodePagesWithReExecute
  ("/Error/{0}")` → `ErrorController` (anonymous) renders `Views/Shared/Error.cshtml` with Arabic text for 404, 403,
  500.
- Controllers catch expected failures and show Arabic `TempData` messages; `OperationController` logs with `ILogger`
  and explains a missing Operations table.
- Validation messages are Arabic attributes on DTOs; jQuery unobtrusive validation repeats them in the browser.

## Security headers

`X-Content-Type-Options: nosniff`, `X-Frame-Options: DENY`, `Referrer-Policy: strict-origin-when-cross-origin`
on every response (`Program.cs:143`), plus HTTPS redirection.

## Configuration and hosting

| Key | Used for | Source |
| --- | --- | --- |
| `ConnectionStrings:DefaultConnection` | SQL Server | User Secrets or `appsettings.Development.json` (LocalDB) locally; environment variable `ConnectionStrings__DefaultConnection` in hosting |
| `SuperAdmin:Name`, `SuperAdmin:Code`, `SuperAdmin:Password` | One-time SuperAdmin seed | User Secrets / environment variables (`SuperAdmin__Code` …) |
| `ASPNETCORE_ENVIRONMENT` | Error pages, HSTS | Hosting |

- `appsettings.json` holds only logging and `AllowedHosts`; `appsettings.Example.json` shows the shape with
  placeholders. A missing connection string stops startup with `InvalidOperationException`.
- Startup order: build → `Database.Migrate()` (errors logged, app keeps running) → `SuperAdminSeeder.SeedAsync`
  (skips when a SuperAdmin exists, when settings are empty, or when they look like placeholders) → pipeline.
- Deploys and production migrations are the owner's step; the hosting provider is not recorded in the repo.

## Frontend technology

- Server-rendered Razor; no SPA, no bundler. CSS: `wwwroot/css/design-tokens.css` then `app.css`. JS: one
  dependency-free `wwwroot/js/app.js` loaded by `_Layout`; validation scripts per form page.
- Design rules and components: [design-system](design-system/README.md).

## Technical decisions

| Decision | Why | Where |
| --- | --- | --- |
| Cookie auth with role claims, no Identity | Three fixed roles, Code + Password login, small team (PRD) | `Program.cs`, `AccountController` |
| One `Authors` table for all accounts | Same login for staff and authors; role in a column | `Models/Author.cs` |
| Generic Repository + Unit of Work + services | Keep EF out of controllers; one save per request | `Repositories/`, `Services/` |
| Services own calculations | One source for money rules (Notion golden rule: `TotalAmount` only in `SaleService`) | `Services/` |
| Soft delete accounts, hard delete sales/operations | Keep history of authors; PRD decision for sales | `AppDbContext`, services |
| `[NotMapped]` contract status | Always current, nothing to keep in sync | `Models/Author.cs` |
| Store `TotalAmount` | Fast sums and pages in SQL | `SaleService`, `OperationService` |
| `CreatedByName` snapshot without FK | Staff are soft-deleted; the name must stay readable | `Models/Sale.cs`, `Models/Operation.cs` |
| Migrate on start | New tables (Operations) existed in code before the database (Code Review P1.5) | `Program.cs:106` |
| SQL pagination and search | Code Review P1.6 (was in memory) | services |
| Word as HTML, PDF with QuestPDF | Arabic RTL reports without Office on the server | `Services/` |
| Secrets outside `appsettings.json` | Connection string and seed credentials must not be in Git | `4dcb1d6`, `e587e92` |
| Plain CSS tokens instead of Bootstrap/Tailwind | Al-Asma Pro brand applied in Oct 2026 | `010ccf7` |

## Known technical debt

- `AccountController` reads `AppDbContext` directly (Code Review P1.4, still open).
- Bulk edit logic lives in `SaleController`, not `ISaleService`.
- Unused service methods: `DashboardService.GetSuperAdminDashboardAsync` (in-memory), `SaleService.GetNetProfitByAuthorAsync`,
  `SaleService.GetSalesByAuthorAsync`.
- Only `SaveChangesAsync` stamps timestamps.
- Migration namespaces differ (`AlAsma.Admin.Migrations` for the first two and the snapshot,
  `AlAsma.Admin.Data.Migrations` for the third).
- `Data/schema.sql` header names two migrations; the file contains all three.
- No test project.

## Sources

Notion PRD and Folder Structure (2026-03-07), Code Review (2026-04-04), Prompts (2026-04-05); `Program.cs`,
`Data/`, `Services/`, `Repositories/`, `Areas/`, `.github/workflows/build.yml`, git history.

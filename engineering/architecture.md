# Architecture

One ASP.NET Core MVC project, layered Controller → Service → Unit of Work/Repository → `AppDbContext`, with three
Areas for the three roles. Design reasons: [TRD](TRD.md); tables: [ERD](ERD.md).

## File structure

```text
AlAsma.Admin.slnx                 solution, one project
.github/workflows/build.yml       CI: restore, Release build, vulnerable-package check (windows-latest)
.editorconfig  .gitattributes     CRLF, UTF-8, 4 spaces (2 for json/yml/md)
README.md                         product README (Arabic), owner's
SYSTEM_FEATURES_AND_SCALABILITY.md  inventory of today's system + store plan, owner's
docs/design/                      design handoff, tokens JSON, reference HTML, screenshots (owner's)
engineering/                      these docs and the task files
AlAsma.Admin/
├── Program.cs                    DI, cookie auth, fallback policy, rate limit, migrate + seed, pipeline, routes
├── AlAsma.Admin.csproj           net10.0, packages
├── appsettings*.json             logging only; Development = LocalDB; Example = placeholders
├── dotnet-tools.json  libman.json  local dotnet-ef tool; LibMan (no libraries)
├── Properties/                   launchSettings (ports 5133/7165), service dependencies (LocalDB)
├── Models/                       BaseEntity, Author (+[NotMapped] contract status), Sale, Operation
├── Data/
│   ├── AppDbContext.cs           DbSets, Fluent config, query filter, timestamps in SaveChangesAsync
│   ├── Migrations/               3 migrations + snapshot
│   ├── Seeder/SuperAdminSeeder.cs  one-time SuperAdmin from settings
│   └── schema.sql                idempotent T-SQL of the same schema
├── Interfaces/                   IRepository<T>, IUnitOfWork, I{Author,Sale,Operation,Dashboard,Export,PdfExport}Service
├── Repositories/                 GenericRepository<T>, UnitOfWork
├── Services/                     business logic and money: Author, Sale, Operation, Dashboard, Export (Word), PdfExport
├── DTOs/                         Auth, Author, Dashboard, Operation, Sale (view models with validation)
├── UI/                           Razor helpers: AuthorOptions, Components (Kpi, Pager, Empty, DeleteModal, Badges, Format), Icon, Navigation
├── Controllers/                  AccountController (login/logout/denied), ErrorController
├── Areas/
│   ├── Admin/                    Dashboard, Author, Sale, Operation controllers + views (Admin and SuperAdmin)
│   ├── Author/                   Dashboard (own report, exports)
│   └── SuperAdmin/               Dashboard (renders the Admin dashboard), AdminManagement
├── Views/
│   ├── Account/                  Login, AccessDenied
│   └── Shared/                   _Layout, Error, navigation (_Sidebar, _TopBar, _BottomBar, _MoreSheet, _ReportSheet),
│                                 forms (_SaleForm, _OperationForm, _AuthorCreateForm, _AuthorEditForm),
│                                 pieces (_Kpi, _Pagination, _EmptyState, _DeleteModal, _ConfirmDeletePage,
│                                 _Notifications, _AuthorDashboard, _ThemeInit, _ValidationScriptsPartial)
└── wwwroot/
    ├── css/                      design-tokens.css, app.css
    ├── js/app.js                 all page behaviour, no dependencies
    ├── images/brand/             feather, lockup, wordmarks (SVG)
    └── lib/                      jquery, jquery-validation, jquery-validation-unobtrusive
```

## Request flow

```text
Browser ── HTTPS ──▶ ExceptionHandler/HSTS (non-dev) ─▶ StatusCodePages(/Error/{code}) ─▶ static files
   ─▶ security headers ─▶ routing ─▶ rate limiter (login) ─▶ cookie auth (OnValidatePrincipal re-checks the row)
   ─▶ authorization (fallback: signed in; [Authorize(Roles)] per area/action)
   ─▶ Controller (Area) ─▶ I<Name>Service ─▶ IUnitOfWork / IRepository<T>.Query() ─▶ AppDbContext ─▶ SQL Server
   ◀─ DTO ◀─ Razor view + _Layout + shared partials ◀─ app.js in the browser
```

- Routes: `{area:exists}/{controller=Dashboard}/{action=Index}/{id?}`, then `{controller=Account}/{action=Login}/{id?}`;
  `/` is the login page.
- Forms post back to the same controller with an antiforgery token, then redirect with a `TempData` message
  (post/redirect/get). Create and edit on Sales and Operations open in drawers on the list page; `Sale/Create`
  re-shows the form when validation fails.
- Startup: migrate → seed SuperAdmin → serve.

## Where to look

| To change | Look in |
| --- | --- |
| A money formula | `Services/SaleService.cs` (`CalculateTotal`, page sums), `Services/OperationService.cs`, `Services/DashboardService.cs` |
| Contract status / countdown | `Models/Author.cs` (`[NotMapped]`), `Services/AuthorService.cs`, `Services/DashboardService.cs`, `app.js` (`data-deadline`) |
| Who may do what | `[Authorize]` on `Areas/*/Controllers/*`, `UI/Navigation.cs`, `User.IsInRole` checks in views |
| Login, session, rate limit | `Controllers/AccountController.cs`, `Program.cs` |
| A table or column | `Models/`, `Data/AppDbContext.cs`, `Data/Migrations/`, `Data/schema.sql` |
| A list page, search, pagination | `Areas/Admin/Controllers/<Name>Controller.cs` + its service + `Areas/Admin/Views/<Name>/Index.cshtml` |
| A form | `DTOs/<Module>/`, `Views/Shared/_<Name>Form.cshtml` |
| Author report | `Services/DashboardService.cs`, `Views/Shared/_AuthorDashboard.cshtml`, `Areas/Author/`, `Areas/Admin/Views/Sale/ByAuthor.cshtml` |
| Word / PDF export | `Services/ExportService.cs`, `Services/PdfExportService.cs`, export actions in `SaleController`, `OperationController`, Author `DashboardController` |
| Admins | `Areas/SuperAdmin/Controllers/AdminManagementController.cs` |
| Layout, navigation, theme | `Views/Shared/_Layout.cshtml`, `_Sidebar`, `_TopBar`, `_BottomBar`, `UI/Navigation.cs`, `_ThemeInit` |
| Look and components | `wwwroot/css/design-tokens.css`, `app.css`, `UI/Components.cs`, [design-system](design-system/README.md) |
| Error pages | `Controllers/ErrorController.cs`, `Views/Shared/Error.cshtml` |
| Settings and secrets | `appsettings*.json`, `Program.cs`, `Data/Seeder/SuperAdminSeeder.cs` |
| CI | `.github/workflows/build.yml` |

## Dependency direction

```text
Areas/*/Controllers, Controllers ──▶ Interfaces (services) ──▶ Services ──▶ IUnitOfWork / IRepository<T> ──▶ Repositories ──▶ Data/AppDbContext ──▶ Models
            │                                    │
            └──▶ DTOs, UI helpers ◀──────────────┘   Views ──▶ DTOs, UI helpers
```

- Models depend on nothing but `BaseEntity` and data annotations.
- Services depend on `IUnitOfWork` (LINQ through `Query()`), DTOs and Models; no service uses `AppDbContext`.
- Controllers depend on service interfaces; known exceptions: `AccountController` → `AppDbContext`,
  `AdminManagementController` → `IUnitOfWork`, `SaleController.BulkEditExpenses` → `IUnitOfWork` query.
- Views never call services or the database.

## Store integration (Proposed)

Nothing here exists yet (2026-12-14). Where the store-link parts go when the [tasks/v2](tasks/v2/README.md) tasks
land; architecture and contract: [integration.md](integration.md). The dependency direction above does not change:
the worker is one more caller of services, and no controller talks to the store.

```text
AlAsma.Admin/
├── Program.cs                    + StoreIntegration options, AddHttpClient<IStoreClient, StoreClient>, AddHealthChecks,
│                                   AddHostedService<StoreSyncWorker>                      (V2-A06, V2-A08)
├── Models/                       + SaleSource enum; Sale.Source, Sale.ExternalRef (V2-A02); Author.Email (V2-A05);
│                                   StoreSyncState, StoreSyncUnmapped (V2-A08)
├── Data/                         + one additive migration per schema task, same change in schema.sql
├── Interfaces/                   + IStoreClient (V2-A06), sync and author-match service interfaces (V2-A08, V2-A07)
├── Repositories/UnitOfWork.cs    + StoreSyncStates, StoreSyncUnmapped repositories (V2-A08)
├── Services/StoreIntegration/    + StoreClient (typed HttpClient), StoreSalesSyncService, StoreSyncWorker
│                                   (BackgroundService), StoreAuthorMatchService              (V2-A06, V2-A08, V2-A07)
├── DTOs/StoreIntegration/        + Contract feed DTOs, store-author list item, sync status view model
└── Areas/SuperAdmin/             + StoreAuthorsController + Views/StoreAuthors (V2-A07),
                                    StoreSyncController + Views/StoreSync (V2-A09)
```

```text
StoreSyncWorker (hosted, own DI scope) ──▶ IStoreSalesSyncService ──▶ IStoreClient ──HTTPS + X-Integration-Key──▶ AlAsmaPro feeds
                                                   │
                                                   └──▶ ISaleService (TotalAmount) + IUnitOfWork ──▶ AppDbContext
Areas/SuperAdmin/Controllers (StoreAuthors, StoreSync) ──▶ service interfaces ──▶ (same as above)
```

- `IStoreClient` lives in `Interfaces/`, its class in `Services/StoreIntegration/`; only services call it.
- The worker writes only through `IUnitOfWork`, one `SaveChangesAsync` per page; `TotalAmount` still comes only from
  `SaleService`.
- Store rows are shown by the existing Sales pages, author report, dashboards and exports (V2-A04); the Sales controller
  never calls the store.
- No part of the link writes `Authors`: accounts are made only in the existing create and edit forms, where SuperAdmin
  types the person's store email (`Author.Email`, V2-A05); the worker and the store authors page only read it.

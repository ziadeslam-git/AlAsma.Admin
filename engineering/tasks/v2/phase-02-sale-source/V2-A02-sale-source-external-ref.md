# V2-A02 · مصدر البيع ومرجع المتجر (Sale Source + ExternalRef)
Status: Ready   Depends on: —

## What

A `Sale` row cannot say where it came from, and has nothing that would stop the same store line from being inserted
twice. Add `Source` (Manual or Store) and `ExternalRef` (the store's `lineKey`, unique when set) to `Sales`. All
existing rows are staff-typed and become `Manual`.

## Why

- R2 «المبيعات اللي هتبقى من المتجر هيتكتب قصادها من المتجر … المبيعات اللي من المعرض كده كده هي بتتحدد من قلب الادمن».
- R6 «والباك اند ان في خانات هتبقى زيادة».
- [integration.md § Changes in this repo](../../../integration.md#changes-in-this-repo), row V2-A02, and
  [§ Mapping](../../../integration.md#mapping-a-store-line-to-an-admin-sale) (`Source`, `ExternalRef` rows).
- [Integration contract rule](../../../claude-skills/rules/integration-contract.md): every store row has a unique
  `ExternalRef`; inserts are idempotent.

## How

1. Model: new enum `SaleSource` in its own file `AlAsma.Admin/Models/SaleSource.cs` (`Manual = 1`, `Store = 2`).
   `AlAsma.Admin/Models/Sale.cs` (class at `:6-40`) gets `public SaleSource Source { get; set; } = SaleSource.Manual;`
   and `[MaxLength(100)] public string? ExternalRef { get; set; }` after `CreatedByName` (`Sale.cs:38-39`).
2. DbContext / migration: in the Sale block of `AlAsma.Admin/Data/AppDbContext.cs:34-47` store `Source` as tinyint
   (`HasConversion<byte>()`) with default 1 (`HasDefaultValue(SaleSource.Manual)`), and add a unique filtered index on
   `ExternalRef` (`HasIndex(s => s.ExternalRef).IsUnique().HasFilter("[ExternalRef] IS NOT NULL")`).
   - The owner approved this schema change before any code (conventions § Data): Q1, Ziad 2026-12-15.
   - One migration in `AlAsma.Admin/Data/Migrations/`, additive only: two new columns (`Source` tinyint NOT NULL
     DEFAULT 1, `ExternalRef` nvarchar(100) NULL) and one index. Existing rows get `Source = 1` from the default; no
     data is rewritten.
   - `AlAsma.Admin/Data/schema.sql`: the same change in the idempotent style of the last migration block
     (`schema.sql:109-116`: `IF COL_LENGTH(...) IS NULL ALTER TABLE ...`, index through `EXEC` as at `:78-88`), plus
     the new `__EFMigrationsHistory` row; update the header list of migrations (`schema.sql:3-9`).
   - [ERD](../../../ERD.md): move the two columns and the index from "Proposed (V2 store integration)" into
     § Sales and § Relations and indexes, add the migration row to § Migrations.
   - Applying the migration to the production database is the owner's step
     ([repo safety](../../../claude-skills/rules/repo-safety.md)); the app migrates on start (`Program.cs:100-112`), so
     it is never run with the production connection string.
3. Repository / UoW: no change; `IUnitOfWork.Sales` (`Interfaces/IUnitOfWork.cs:9`) as is.
4. Service: `Services/SaleService.cs` `CreateSaleAsync` (`:147-174`) writes `Source = SaleSource.Manual` and no
   `ExternalRef` (staff never type a store row); `UpdateSaleAsync` (`:186-206`) never changes `Source` or
   `ExternalRef`. The shared projections `SaleService.BuildSaleProjectionQuery` (`:35-57`) and
   `DashboardService.BuildSaleProjection` (`Services/DashboardService.cs:27-50`) map `Source`.
5. DTO: `DTOs/Sale/SaleListDto.cs` (`:5-19`) gets `Source` (read by V2-A03 and V2-A04). `DTOs/Sale/SaleCreateDto.cs`
   gets no source field: the form cannot choose it.
6. Controller: no change.
7. Razor view: no change (V2-A03 and V2-A04 show it).

## Acceptance Criteria

- [ ] `Sale.Source` and `Sale.ExternalRef` exist in the model and `AppDbContext`; `dotnet ef migrations
      has-pending-model-changes` reports no changes.
- [ ] The migration only adds `Sales.Source` (tinyint, NOT NULL, default 1), `Sales.ExternalRef` (nvarchar(100),
      NULL) and the unique filtered index on `ExternalRef`; it drops or rewrites nothing.
- [ ] On a local copy with existing sales, every existing row reads `Source = Manual` and `ExternalRef = NULL` after
      the migration.
- [ ] A sale added from `/Admin/Sale` is saved with `Source = Manual` and `ExternalRef = NULL`.
- [ ] Two rows with the same non-null `ExternalRef` cannot both be saved (local database, SQL insert fails on the
      unique index); any number of rows with `ExternalRef = NULL` can.
- [ ] `Data/schema.sql` runs without error on an empty database and on a database that already has the schema.
- [ ] [ERD](../../../ERD.md) shows the columns and the migration; the "Proposed" lines for them are removed.
- [ ] `dotnet build AlAsma.Admin/AlAsma.Admin.csproj`: 0 errors, no new warnings.
- [ ] Manual check: `/Admin/Sale`, `/Admin/Dashboard`, `/Admin/Sale/ByAuthor/{id}` and `/Author/Dashboard` look and
      sum exactly as before (SuperAdmin, Admin, Author; phone and laptop; light and dark).
- [ ] The production migration is listed as the owner's step in this file.

## Blockers

None.

## Open Questions

- Q1: Do you approve adding `Sales.Source` (tinyint, default 1 = Manual) and `Sales.ExternalRef` (nvarchar(100),
  unique when set) in one additive migration? (schema approval, conventions § Data) -> Answer: approved (Ziad, 2026-12-15: «موافق»);
  existing sales take `Source = 1` (Manual). Applying it to production stays Ziad's step.

## Bugs

None recorded.

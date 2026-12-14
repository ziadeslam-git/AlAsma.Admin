# V2-A04 · المصدر في الشاشات والتقارير (source in views, reports and exports)
Status: Blocked   Depends on: V2-A02

## What

After V2-A02 a sale knows its source, but no page, report or export shows it, and staff cannot see store sales apart
from exhibition sales. Show the source as a column and a filter on the Sales list, the author report (`ByAuthor`) and
the author dashboard; add it to the Word and PDF exports; split the admin dashboard by source.

## Why

- R2 «المبيعات اللي هتبقى من المتجر هيتكتب قصادها من المتجر …».
- R7 «من ناحية الفرونت اند او من ناحية الفيو بقى، طالما احنا شغالين على الام في سي».
- [integration.md § Changes in this repo](../../../integration.md#changes-in-this-repo), row V2-A04.
- [BRD § Store integration (V2)](../../../BRD.md#store-integration-v2): store sales go to the same Sales records, marked
  by source (answers the earlier open question on internal and online sales in the same reports).

## How

1. Model: no change (`Sale.Source` from V2-A02).
2. DbContext / migration: no schema change.
3. Repository / UoW: no change.
4. Service:
   - `Services/SaleService.cs` `GetAllSalesPaginatedAsync` (`:71-112`) takes an optional source filter applied in SQL
     next to the search (`:78-88`), before the count and the three sums (`:91-101`), so the summary cards follow it.
   - Bulk edit builds its own copy of the Index filter (`Areas/Admin/Controllers/SaleController.cs:76-91`, "same logic
     as Index"): it takes the same source filter, so it never touches rows the page does not show.
   - `Services/DashboardService.cs` `GetAdminDashboardAsync` (`:52-123`): gross revenue (`:65-66`) and sales count
     (`:60`) also per source, in SQL. `GetAuthorDashboardAsync` (`:125-200`) and `GetAuthorSalesExportAsync`
     (`:202-265`) carry `Source` on each sale through the shared projection (`:27-50`, from V2-A02). Money formulas do
     not change ([BRD § Financial logic](../../../BRD.md#financial-logic)).
5. DTO: `DTOs/Dashboard/AdminDashboardDto.cs` (`:7-16`) gets the per-source values; `SaleListDto.Source` (V2-A02) feeds
   every list and export.
6. Controller: `SaleController.Index` (`:45-63`) takes a `source` query value, keeps it in `ViewBag` and in the pager
   and bulk-edit form; `ByAuthor` (`:207-214`) and the Author area `DashboardController.Index`
   (`Areas/Author/Controllers/DashboardController.cs:29-40`) take the same filter for the sales list. Exports
   (`SaleController.cs:216-259`; Author exports in `Areas/Author/Controllers/DashboardController.cs:42-60`) keep
   exporting every row, with the source column.
7. Razor view and exports:
   - `Areas/Admin/Views/Sale/Index.cshtml`: a source column next to «المنفذ» in the table header (`:82-83`) and the
     phone card pills (`:134`); source filter chips beside the search-field chips (`:20`, `:62-70`).
   - `Views/Shared/_AuthorDashboard.cshtml`: source column in the sales table (`:105`, `:116`) and cards (`:124-136`);
     used by `/Admin/Sale/ByAuthor/{id}` and `/Author/Dashboard`.
   - `Areas/Admin/Views/Dashboard/Index.cshtml`: gross revenue and sales count per source next to the KPIs
     (`:66-70`) (Q2).
   - `Services/ExportService.cs`: `BuildAllSalesHtml` (`:148`, header `:184`, row `:160-161`) and `BuildAuthorSalesHtml`
     (`:16`, row `:26-27`, header `:109`) get a source column. `Services/PdfExportService.cs`: `BuildAllSalesPdf`
     (`:82-92`) and `BuildAuthorSalesPdf` (`:65-67`) the same.
   - Badge or chip styles from `UI/Components.cs` (`Badges`, `:35`) and
     [design-system](../../../design-system/README.md); no new CSS unless the design system has no fitting component.

## Acceptance Criteria

- [ ] `/Admin/Sale` (SuperAdmin, Admin) shows the source of every row in the table and the phone cards: column header
      «المصدر», store rows «المتجر الإلكتروني», manual rows «المعرض» (Q1, Q3). Exports use the same text.
- [ ] The source filter on `/Admin/Sale` shows only manual or only store rows; the count, net total, quantity and
      expenses cards match the filtered rows by hand ([BRD § Financial logic](../../../BRD.md#financial-logic)); paging
      keeps the filter.
- [ ] Bulk edit with a source filter changes only the rows the page shows.
- [ ] `/Admin/Sale/ByAuthor/{id}` and `/Author/Dashboard` show the source column; an author sees only his own rows.
- [ ] All-sales Word and PDF and the per-author Word and PDF have the source column; Arabic joins and reads right to
      left.
- [ ] `/Admin/Dashboard` shows gross revenue and sales count per source (Q2); each pair adds up to today's totals; the
      average sale and the trend chart are unchanged.
- [ ] `dotnet build AlAsma.Admin/AlAsma.Admin.csproj`: 0 errors, no new warnings.
- [ ] Manual check of every page above as each role that sees it, phone and laptop width, light and dark, with at
      least one store row inserted by hand in the local database.

## Blockers

- V2-A02 not Done.

## Open Questions

- Q1: What Arabic text marks a store row: the source label in pages and exports, and the values the sync worker
  ([V2-A08](../phase-05-store-sync/V2-A08-store-sales-sync-worker.md)) writes in `StoreLocation` and "created by"
  (`CreatedByName`)? Options «من المتجر» (R2) / «المتجر» / «المتجر الإلكتروني» · other. Recommended: «من المتجر» for
  the label and «المتجر الإلكتروني» for the two columns. -> Answer: «المتجر الإلكتروني» (Ziad, 2026-12-14), one text
  for all three: the source label, `StoreLocation` and `CreatedByName`.
- Q2: Which dashboard numbers are split by source: gross revenue and sales count only, or also the average sale and
  the trend chart? (integration.md row V2-A04) Recommended: gross revenue and sales count only. -> Answer: gross revenue
  and sales count only (Ziad, 2026-12-15); the average sale and the trend chart stay as they are.
- Q3: What do manual (exhibition) rows show in the source column, and what is the column header? Split from Q1 on
  2026-12-14. Recommended: «المعرض» for manual rows, «المصدر» for the header. -> Answer: manual rows show «المعرض»
  and the column header is «المصدر» (Ziad, 2026-12-14).

## Bugs

None recorded.

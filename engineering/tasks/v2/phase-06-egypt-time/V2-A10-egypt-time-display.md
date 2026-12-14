# V2-A10 · عرض التواريخ بتوقيت مصر (show dates in Egypt time)
Status: To Do   Depends on: —

## What

Dates are stored in UTC (`SaleDate` from `DateTime.UtcNow` and the database default `GETUTCDATE()`) but shown as
stored, so a sale made at 01:00 Cairo time shows the previous day. Store sales arrive with `deliveredAt` in UTC and
would show the same way. Show sale dates in Egypt time on every page and export, keeping UTC in the database.

## Why

- R7 «من ناحية الفرونت اند او من ناحية الفيو بقى، طالما احنا شغالين على الام في سي».
- [integration.md § Changes in this repo](../../../integration.md#changes-in-this-repo), row V2-A10 ("store dates arrive
  in UTC") and [§ Mapping](../../../integration.md#mapping-a-store-line-to-an-admin-sale) (`SaleDate = deliveredAt`).
- Conventions § Data: dates in UTC. BRD [Future direction](../../../BRD.md#future-direction), scale rules: "UTC stored,
  Egypt time only in the UI".
- No open question. In the [order of work](../../../integration.md#order-of-work) it comes last (after V2-A09); it does
  not depend on another task's code.

## How

1. Model: no change; dates stay UTC.
2. DbContext / migration: no schema change.
3. Repository / UoW: no change.
4. Service / helpers: one conversion from UTC to Egypt time (time zone id `Africa/Cairo` through `TimeZoneInfo`;
   confirm the id resolves on the host's operating system, which the repo does not record) used by:
   - `AlAsma.Admin/UI/Components.cs` `Format.Date` (`:67`) and `Format.DateTimeStamp` (`:69`), which every list,
     dashboard and author page uses;
   - `Services/ExportService.cs` rows that format dates directly (`:27`, `:39`, `:161`, `:212`) and the report date
     (`:74`, `:181`, `:232`);
   - `Services/PdfExportService.cs` `Stamp` (`:40`) and the report title dates (`:87`, `:103`);
   - `Areas/Admin/Views/Dashboard/Index.cshtml` chart labels (`:156`, `SaleDate.ToString("dd/MM")`) and today's date
     chip (`:61`, `DateTime.Now`, server time);
   - export file names and report dates built from `DateTime.Now` in `Areas/Admin/Controllers/SaleController.cs`
     (`:221-224`, `:237`, `:249`, `:257-258`), `Areas/Admin/Controllers/OperationController.cs` (`:183-194`) and
     `Areas/Author/Controllers/DashboardController.cs` (`:71`, `:81`).
   Because `Format` is shared, operation dates (`OperationDate`, also UTC) change the same way; that is intended.
   Contract status and days remaining (`Models/Author.cs:36-58`) compare UTC with UTC and do not change.
5. DTO: no change.
6. Controller: only the `DateTime.Now` uses listed above.
7. Razor view: no markup change beyond the dashboard lines above.

## Acceptance Criteria

- [ ] A sale saved at a known UTC time shows Egypt local time (UTC+2, or UTC+3 while Egypt's summer time applies) on
      `/Admin/Sale`, `/Admin/Dashboard`, `/Admin/Sale/ByAuthor/{id}` and `/Author/Dashboard`.
- [ ] The same sale shows the same Egypt time in the all-sales and per-author Word and PDF exports.
- [ ] A sale saved at 23:30 UTC shows the next day's date.
- [ ] Operation dates show Egypt time on `/Admin/Operation` and in its exports.
- [ ] No stored value changes: the database still holds UTC (`SaleDate`, `OperationDate`, `CreatedAt`, `UpdatedAt`).
- [ ] `dotnet build AlAsma.Admin/AlAsma.Admin.csproj`: 0 errors, no new warnings.
- [ ] Manual check of the pages above as SuperAdmin, Admin and Author, phone and laptop width, light and dark.

## Blockers

None. `/groom-task` before it starts; its turn comes after V2-A09 in the order of work.

## Open Questions

None.

## Bugs

None recorded.

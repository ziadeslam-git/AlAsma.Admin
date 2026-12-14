# V2-A03 · مبيعات المتجر للقراءة فقط (store rows read-only)
Status: Blocked   Depends on: V2-A02

## What

Once store rows exist (`Source = Store`), staff could edit or delete them, and the SuperAdmin bulk edit of expenses
would change them too. A hard-deleted store row would come back on the next sync. Recommended (Q1): store rows are
read-only in the admin: no Edit, no Delete, skipped by `BulkEditExpenses`; corrections happen in the store.

## Why

- R1 «المبيعات اللي تحصل على المتجر وكده تتسجل في الاسم ادمن … في السجلات بتاع الادمن» and R2 (the store row is the
  store's record).
- [integration.md § Changes in this repo](../../../integration.md#changes-in-this-repo), row V2-A03;
  [§ Risks](../../../integration.md#risks) (a hard delete would let the row come back).
- [Integration contract rule](../../../claude-skills/rules/integration-contract.md): store rows are written only by the
  sync worker.
- Waits on Q1 below (read-only or editable), unanswered.

## How

1. Model: no change (`Sale.Source` from V2-A02).
2. DbContext / migration: no schema change.
3. Repository / UoW: no change.
4. Service: the rule lives in `Services/SaleService.cs`, not in the view.
   - `UpdateSaleAsync` (`:186-206`) and `DeleteSaleAsync` (`:176-184`) refuse a row with `Source == SaleSource.Store`
     and return a result the controller can tell apart from "not found" (today both return `false`).
   - Bulk edit: today it runs in the controller (`Areas/Admin/Controllers/SaleController.cs:68-106`, TRD § Known
     technical debt). Add `.Where(s => s.Source == SaleSource.Manual)` to the query built at `:77-91` before
     `ExecuteUpdateAsync` (`:93-96`), so the count in the success message (`:104`) counts only manual rows. Moving
     bulk edit into `ISaleService` is not part of this task.
5. DTO: none beyond `SaleListDto.Source` (V2-A02).
6. Controller: `SaleController.Edit` (`:155-176`), `Delete` GET (`:178-189`) and `DeleteConfirmed` (`:191-205`) show an
   Arabic `TempData["Error"]` and redirect to `Index` when the service refuses a store row; the roles stay as they
   are (`[Authorize(Roles = "SuperAdmin")]` on delete and bulk edit).
7. Razor view: `Areas/Admin/Views/Sale/Index.cshtml` hides the edit and delete buttons for store rows in the table
   (`:109`, `:112`) and in the phone cards (`:142`, `:145`); the bulk-edit modal (`:185-204`) says that store rows
   are skipped. Look per [design-system](../../../design-system/README.md).

## Acceptance Criteria

- [ ] SuperAdmin on `/Admin/Sale`: a store row shows no edit and no delete button, in the table and in the phone card.
- [ ] Admin on `/Admin/Sale`: a store row shows no edit button.
- [ ] A POST to `/Admin/Sale/Edit` with a store row's id is refused with an Arabic message; the row is unchanged.
- [ ] `/Admin/Sale/Delete/{id}` (GET and POST) for a store row is refused with an Arabic message; the row still exists.
- [ ] SuperAdmin bulk edit with a filter that matches manual and store rows changes only the manual rows; the message
      counts only them; every store row keeps its `BasicExpenses` and `TotalAmount`.
- [ ] Manual rows can still be edited, deleted and bulk-edited exactly as before.
- [ ] `dotnet build AlAsma.Admin/AlAsma.Admin.csproj`: 0 errors, no new warnings.
- [ ] Manual check of `/Admin/Sale` as SuperAdmin and Admin, phone and laptop width, light and dark (a store row
      inserted by hand in the local database).

## Blockers

- Q1 unanswered.
- V2-A02 not Done.

## Open Questions

- Q1: May staff edit or delete a store sale in the admin? Options: read-only (no Edit, no Delete, skipped by bulk
  edit) · editable like a manual sale. Recommended: read-only; corrections happen in the store (a hard-deleted store
  row would come back on the next sync). -> Answer: read-only, as recommended (Ziad, 2026-12-14: «مبيعات المتجر تسجل زي
  ما انت مقترح»)

## Bugs

None recorded.

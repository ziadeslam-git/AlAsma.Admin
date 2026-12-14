# T008 · صفحة حالة المزامنة (store sync status page)
Status: Blocked   Depends on: T006

## What

Once the worker runs (T006) nobody can see whether it works: when it last ran, whether it failed, and which store
lines wait for an author link. Add a SuperAdmin page with the last run, last success and last error per feed, the
unmapped lines, the health check, and a "run now" button.

## Why

- R1 «المبيعات اللي تحصل على المتجر وكده تتسجل في الاسم ادمن …» (staff must be able to trust that every store sale
  arrived) and R7 «… طالما احنا شغالين على الام في سي».
- [integration.md § Changes in this repo](../../integration.md#changes-in-this-repo), row T008;
  [§ Risks](../../integration.md#risks) (unmapped authors visible on the status page).
- Depends on D1 (the page exists only for the pull worker) and D12 (timing shown), unanswered.

## How

1. Model: none (`StoreSyncState`, `StoreSyncUnmapped` from T006).
2. DbContext / migration: no schema change.
3. Repository / UoW: the two repositories from T006, read with `Query()` (paged and counted in SQL, page size 10,
   conventions § Data).
4. Service: a read method on the T006 sync service (or its own `IStoreSyncStatusService`) returning the state rows,
   the unmapped count and one page of unmapped lines; "run now" calls the same single-run entry the worker uses, under
   the same lock, so a manual run and a timer run never overlap. Health result from T005.
5. DTO: `DTOs/StoreIntegration/` status view model (state per feed, unmapped page, health, `Enabled`).
6. Controller: new `Areas/SuperAdmin/Controllers/StoreSyncController.cs`, `[Authorize(Roles = "SuperAdmin")]`:
   `Index` (GET) and `RunNow` (POST, `[ValidateAntiForgeryToken]`, post/redirect/get with an Arabic `TempData`
   message). When `StoreIntegration:Enabled` is off the page says so and "run now" is refused.
7. Razor view: `Areas/SuperAdmin/Views/StoreSync/Index.cshtml` with KPI cards (`Views/Shared/_Kpi.cshtml`), the
   unmapped table with pager (`_Pagination`), empty state (`_EmptyState`), dates through `Format`
   (`UI/Components.cs:59-70`). `LastError` shows the status code and time only, never a key or a response body. Nav
   item in the SuperAdmin list of `UI/Navigation.cs:21-29`; each unmapped line points to the T007 page to link its
   author.

## Acceptance Criteria

- [ ] SuperAdmin sees, per feed, last run, last success and last error; after a failed run the error and its time
      show, with no key in the page or the HTML source.
- [ ] The unmapped list shows each waiting line (book, author name from the store, quantity, unit price, date), 10 per
      page, with the total count.
- [ ] "Run now" runs one sync and returns with a message; pressing it during a timer run does not start a second run.
- [ ] With `Enabled` off the page says the sync is off and "run now" does nothing.
- [ ] Admin and Author opening the page or posting "run now" get AccessDenied.
- [ ] `dotnet build AlAsma.Admin/AlAsma.Admin.csproj`: 0 errors, no new warnings.
- [ ] Manual check as SuperAdmin, phone and laptop width, light and dark.

## Blockers

- D1 and D12 unanswered ([owner decisions](../../integration.md#owner-decisions)).
- T006 not Done.

## Open Questions

- Q1: How does data cross: admin pulls (recommended), store pushes, or shared database? (D1) -> Answer: unanswered (Ziad)
- Q2: Sync timing and history: every 15 minutes from the store's first delivered order (recommended), or other? (D12)
  -> Answer: unanswered (Ziad)

## Bugs

None recorded.

# V2-A08 · عامل مزامنة المبيعات (store sales sync worker)
Status: Blocked   Depends on: V2-A02, V2-A05, V2-A06, V2-A01, AlAsmaPro V2-33

## What

Nothing moves store sales into the admin. Add a hosted worker that reads Feed 1 from a kept cursor, maps each new line
to an admin `Sale` (`Source = Store`, `ExternalRef = lineKey`), inserts one page in one transaction, keeps lines whose
author is not linked yet in an unmapped list, and advances the cursor.

## Why

- R1 «المبيعات اللي تحصل على المتجر وكده تتسجل في الاسم ادمن … في السجلات بتاع الادمن».
- R2 «المبيعات اللي هتبقى من المتجر هيتكتب قصادها من المتجر …».
- R3 «وبرضه تتسجل للمؤلف في الجزئية ديت».
- [integration.md § Contract, Feed 1](../../../integration.md#feed-1--delivered-sales),
  [§ Mapping](../../../integration.md#mapping-a-store-line-to-an-admin-sale) and
  [§ Changes in this repo](../../../integration.md#changes-in-this-repo), row V2-A08 and the new tables.
- Waits on Q5 and Q6 below, [V2-A06 Q1](../phase-04-store-client/V2-A06-store-client-settings.md) (transport),
  [V2-A04 Q1](../phase-02-sale-source/V2-A04-source-in-views-reports.md) (text for store rows) and AlAsmaPro V2-33 (open
  questions: delivered or confirmed, which books, several authors, price per copy), all unanswered.

## How

1. Model: `AlAsma.Admin/Models/StoreSyncState.cs` (one row per feed: `Feed`, `Cursor`, `LastRunAt`, `LastSuccessAt`,
   `LastError`) and `AlAsma.Admin/Models/StoreSyncUnmapped.cs` (`LineKey`, `StoreAuthorId`, `AuthorName`, `BookTitle`,
   `Quantity`, `UnitPrice`, `SaleDate`, `FirstSeenAt`), both on `BaseEntity` (conventions § Data). Field types follow
   the Contract (`LineKey` ≤ 100, money `decimal(18,2)`, dates UTC `datetime2`); `Feed` and `Cursor` lengths: Q2.
2. DbContext / migration: two `DbSet`s and their config in `AlAsma.Admin/Data/AppDbContext.cs` (`:16-18`, `:20-62`);
   unique index on `StoreSyncUnmapped.LineKey`, `UnitPrice` `HasPrecision(18, 2)`.
   - The owner approves this schema change before any code (conventions § Data). Q1.
   - One migration in `AlAsma.Admin/Data/Migrations/`, additive only: two new tables, nothing else changes.
   - `AlAsma.Admin/Data/schema.sql`: the two tables in the `IF OBJECT_ID(...) IS NULL` style (`:37-56`), the index
     through `EXEC` (`:78-88`), the new `__EFMigrationsHistory` row, header (`:3-9`).
   - [ERD](../../../ERD.md): move `StoreSyncStates` and `StoreSyncUnmapped` from "Proposed (V2 store integration)" into
     their own sections, add the migration.
   - The production migration is the owner's step ([repo safety](../../../claude-skills/rules/repo-safety.md)).
3. Repository / UoW: `Interfaces/IUnitOfWork.cs` (`:6-12`) and `Repositories/UnitOfWork.cs` (`:21-25`) get the two
   repositories. One `SaveChangesAsync` per page is one transaction (EF wraps it); the cursor update goes into the
   same save, so a failed page leaves no rows and the cursor where it was.
4. Service:
   - `Services/StoreIntegration/StoreSalesSyncService.cs` (+ interface in `Interfaces/`): one run = read the Feed 1
     cursor from `StoreSyncStates`; call `IStoreClient` (V2-A06) page by page until `nextCursor` is null; for each line:
     skip when `Sales.ExternalRef` or `StoreSyncUnmapped.LineKey` already holds its `lineKey`; find the admin author
     with `StoreAuthorId = storeAuthorId` (V2-A05); none → add to `StoreSyncUnmapped`; found → add a `Sale` mapped as in
     [§ Mapping](../../../integration.md#mapping-a-store-line-to-an-admin-sale): `BookTitle`, `SalePrice = unitPrice`,
     `Quantity`, `BasicExpenses` per Q5, `StoreLocation` and `CreatedByName` per
     [V2-A04 Q1](../phase-02-sale-source/V2-A04-source-in-views-reports.md), `CreatedById = null`,
     `SaleDate = deliveredAt`.
   - `TotalAmount` comes from the one formula in `SaleService.CalculateTotal` (`Services/SaleService.cs:21-30`; TRD
     § Technical decisions: services own calculations). Add an `ISaleService` method that builds a store `Sale`
     without saving, so the sync service saves the whole page once; never copy the formula.
   - Each run first moves unmapped lines whose author is now linked into `Sales` and removes them from
     `StoreSyncUnmapped`, in the same save.
   - On a feed error ([Contract § Errors](../../../integration.md#errors)) write `LastError` (status code and time, no
     key, no response body), keep the cursor, stop the run; the next run retries. `LastRunAt` on every run,
     `LastSuccessAt` on a full run.
   - Hosted worker `Services/StoreIntegration/StoreSyncWorker.cs` (`BackgroundService`): does nothing when
     `StoreIntegration:Enabled` is off; otherwise runs every `IntervalMinutes` (Q6) in its own DI scope (the UoW is
     scoped, `Program.cs:29`); one run at a time (the V2-A09 "run now" shares the same lock). Registered with
     `AddHostedService` in `Program.cs` after the services (`:28-35`); it starts after the startup migration and seed
     (`Program.cs:100-123`) and never stops the app on an error (logs it, like the startup blocks there).
5. DTO: the Contract DTOs from V2-A06; no new view model (V2-A09 shows the tables).
6. Controller: none.
7. Razor view: none (V2-A04 shows the rows, V2-A09 the state).

Twin task: AlAsmaPro V2-33 (Feed 1 with its which-books, several-authors and price-per-copy rules applied). The money
rules (several authors, price per copy, `BasicExpenses`) are covered by V2-A01's fixed examples before the first real
run ([integration contract rule](../../../claude-skills/rules/integration-contract.md)).

## Acceptance Criteria

- [ ] V2-A01 tests for the mapping and the idempotent insert pass.
- [ ] Against a fake or local store with a fixed set of lines, one run inserts one `Sale` per line of a linked author
      with `Source = Store`, `ExternalRef = lineKey` and every column as in § Mapping; `TotalAmount` equals
      `max(0, (SalePrice − BasicExpenses) × Quantity)`.
- [ ] A second run with the same feed inserts nothing (same row count, no error).
- [ ] A line of an author with no `StoreAuthorId` goes to `StoreSyncUnmapped`, not to `Sales`; after V2-A07 links the
      author, the next run moves it into `Sales` and removes it from the unmapped list.
- [ ] A failure in the middle of a page (feed error or stopped database) leaves no row of that page and the cursor
      unchanged; `LastError` is set with the status code and holds no key.
- [ ] With `StoreIntegration:Enabled` off, no run calls the store.
- [ ] The migration only adds the two tables and their index; `Data/schema.sql` and [ERD](../../../ERD.md) updated;
      `dotnet ef migrations has-pending-model-changes` reports no changes; the production migration is listed as the
      owner's step.
- [ ] `dotnet build AlAsma.Admin/AlAsma.Admin.csproj`: 0 errors, no new warnings.
- [ ] One run against a copy of production data before the first real run (owner,
      [order of work](../../../integration.md#order-of-work) step 6), totals compared by hand with the store's report.

## Blockers

- Q1–Q6 unanswered.
- Waits on [V2-A06 Q1](../phase-04-store-client/V2-A06-store-client-settings.md) (transport) and
  [V2-A04 Q1](../phase-02-sale-source/V2-A04-source-in-views-reports.md) (text for store rows).
- Waits on AlAsmaPro V2-33 (open questions: delivered or confirmed, which books, several authors on one book, price
  per copy).
- V2-A02, V2-A05, V2-A06, V2-A01 and AlAsmaPro V2-33 not Done.

## Open Questions

- Q1: Do you approve adding the tables `StoreSyncStates` and `StoreSyncUnmapped` in one additive migration? (schema
  approval, conventions § Data) -> Answer: unanswered (Ziad)
- Q2: Column lengths for `StoreSyncStates.Feed` and `StoreSyncStates.Cursor`, which integration.md does not give? (set
  with the twin task AlAsmaPro V2-33, since the store encodes the cursor) -> Answer: unanswered (Ziad)
- Q3: A line whose admin author is soft-deleted: unmapped, or a sale on the deleted author (as staff sales keep their
  author today)? (follows [V2-A07 Q1](V2-A07-store-authors-link-page.md)) -> Answer: unanswered (Ziad)
- Q4: Does production run one instance of the app? Two instances would run the worker twice; the unique `ExternalRef`
  stops duplicate rows but not double calls. -> Answer: unanswered (Ziad)
- Q5: What is the `BasicExpenses` of a store sale? Options: 0 · a per-author default kept in the admin · typed later
  by staff. No recommendation: it changes the author's net. -> Answer: unanswered (Ziad)
- Q6: Sync timing and history: how often does the worker run, and from which date does it take store sales? Options:
  every 15 minutes, from launch day · another interval or start date. Recommended: every 15 minutes, from the store's
  first delivered order. -> Answer: unanswered (Ziad)

## Bugs

None recorded.

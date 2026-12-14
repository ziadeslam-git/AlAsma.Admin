# V2-A01 · أول مشروع اختبارات (first test project)
Status: Blocked   Depends on: —

## What

The repo has no test project ([testing](../../../testing.md): the solution holds one web project; tests are absent). The
store link adds money rules (several authors on one book and price per copy, open in AlAsmaPro V2-33; `BasicExpenses` of
a store sale, [V2-A08 Q5](../phase-05-store-sync/V2-A08-store-sales-sync-worker.md)) and an idempotent insert that a
manual page check cannot prove. Add the first test project, with tests for the mapping of a store line to an admin
`Sale` and for the idempotent insert, written with fixed examples before the first real run.

## Why

- R1 «المبيعات اللي تحصل على المتجر وكده تتسجل في الاسم ادمن …» and R3 «وبرضه تتسجل للمؤلف في الجزئية ديت»: the
  numbers credited to authors must be right.
- [integration.md § Risks](../../../integration.md#risks): "Tests in V2-A01 cover every rule with fixed examples before
  the first run"; [§ Changes in this repo](../../../integration.md#changes-in-this-repo), row V2-A01;
  [integration contract rule](../../../claude-skills/rules/integration-contract.md).
- [testing.md](../../../testing.md): "Adding a test project is a decision for the owner, planned as its own task." Q1.
- First in the admin's part of the [order of work](../../../integration.md#order-of-work) (step 3).

## How

1. Model / DbContext / Repository: no change to the app.
2. Project: a new test project in its own folder at the repo root, added to `AlAsma.Admin.slnx` and referencing
   `AlAsma.Admin/AlAsma.Admin.csproj`. Framework (Q2) and database for the idempotency test (Q3) as the owner decides.
   No new package in the web project.
3. Tests that can run today:
   - The money formula: a manual sale through `ISaleService.CreateSaleAsync` (`Services/SaleService.cs:147-174`) gets
     `TotalAmount = max(0, (SalePrice − BasicExpenses) × Quantity)` (`:25-30`), including the clamp at 0
     ([BRD § Financial logic](../../../BRD.md#financial-logic)).
4. Tests written now as fixed examples, turned green by V2-A02/V2-A08:
   - Mapping, one test per row of [§ Mapping](../../../integration.md#mapping-a-store-line-to-an-admin-sale): `Source =
     Store`, `ExternalRef = lineKey`, `SalePrice = unitPrice`, `Quantity`, `SaleDate = deliveredAt`, `BasicExpenses`
     ([V2-A08 Q5](../phase-05-store-sync/V2-A08-store-sales-sync-worker.md)), `StoreLocation` and `CreatedByName`
     ([V2-A04 Q1](../phase-02-sale-source/V2-A04-source-in-views-reports.md)), `CreatedById = null`, `TotalAmount` from
     the same formula.
   - Several authors on one book and allocated prices (both open in AlAsmaPro V2-33): the admin side receives what the
     feed sends; examples with the numbers from the twin task AlAsmaPro V2-33 so both repos test the same lines.
   - Matching by email: a line goes to the admin account whose `Email` equals its store author's email from Feed 2,
     without letter case; no such account → `StoreSyncUnmapped`.
   - Idempotency: the same `lineKey` in two runs gives one row; an unmapped line moves to `Sales` once an admin account
     with that email exists; a failing page leaves no rows and the cursor unchanged.
   - The store is a fake `IStoreClient` (V2-A06 interface); no test calls the network.
5. CI: a test step in `.github/workflows/build.yml` only if the owner says so (Q4); this repo's docs never change
   `.github/` on their own.
6. Docs in the same change: [testing.md](../../../testing.md) (Commands, CI, the "no test project" lines),
   [conventions.md](../../../conventions.md) Definition of done ("Tests absent"), [TRD](../../../TRD.md) § Stack and
   versions and § Known technical debt, [tasks/README.md](../../README.md) status flow ("There is no test project").

## Acceptance Criteria

- [ ] `dotnet test` on the solution builds and runs the new project; the money-formula tests pass on today's code.
- [ ] Every row of § Mapping has a test with a fixed example; the several-authors, price-per-copy, `BasicExpenses` and
      store-row-text examples use Ziad's answers (AlAsmaPro V2-33, V2-A08 Q5, V2-A04 Q1).
- [ ] The idempotency tests prove: same `lineKey` twice → one row; unmapped → moved once the email matches; failed
      page → no rows, cursor unchanged (green once V2-A08 is Done).
- [ ] No test needs the network, the production database or a secret.
- [ ] `dotnet build AlAsma.Admin/AlAsma.Admin.csproj`: 0 errors, no new warnings; the vulnerable-package check is clean
      for both projects.
- [ ] testing.md, conventions.md, TRD and tasks/README.md describe the test project and the command.

## Blockers

- Q1 (the owner adds a test project), Q2, Q3 unanswered; Q4 only for the CI step.
- Waits on AlAsmaPro V2-33 (open questions: several authors on one book, price per copy) for the mapping examples.
- Waits on [V2-A08 Q5](../phase-05-store-sync/V2-A08-store-sales-sync-worker.md) (`BasicExpenses` of a store sale) and
  [V2-A04 Q1](../phase-02-sale-source/V2-A04-source-in-views-reports.md) (text for store rows) for the mapping examples.

## Open Questions

- Q1: Do you want a test project added to the solution (testing.md: adding one is your decision)? (testing.md)
  -> Answer: unanswered (Ziad)
- Q2: Which test framework: xUnit, NUnit or MSTest? -> Answer: unanswered (Ziad)
- Q3: Which database for the idempotency tests: SQLite in memory, LocalDB, or another (EF's in-memory provider does
  not enforce unique indexes)? -> Answer: unanswered (Ziad)
- Q4: Should CI (`.github/workflows/build.yml`) run the tests? -> Answer: unanswered (Ziad)

## Bugs

None recorded.

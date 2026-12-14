# T010 · أول مشروع اختبارات (first test project)
Status: Blocked   Depends on: —

## What

The repo has no test project ([testing](../../testing.md): the solution holds one web project; tests are absent). The
store link adds money rules (D4 several authors, D5 price per copy, D6 `BasicExpenses`) and an idempotent insert that
a manual page check cannot prove. Add the first test project, with tests for the mapping of a store line to an admin
`Sale` and for the idempotent insert, written with fixed examples before the first real run.

## Why

- R1 «المبيعات اللي تحصل على المتجر وكده تتسجل في الاسم ادمن …» and R3 «وبرضه تتسجل للمؤلف في الجزئية ديت»: the
  numbers credited to authors must be right.
- [integration.md § Risks](../../integration.md#risks): "Tests in T010 cover every rule with fixed examples before the
  first run"; [§ Changes in this repo](../../integration.md#changes-in-this-repo), row T010;
  [integration contract rule](../../claude-skills/rules/integration-contract.md).
- [testing.md](../../testing.md): "Adding a test project is a decision for the owner, planned as its own task." Q1.
- First in the admin's part of the [order of work](../../integration.md#order-of-work) (step 3).

## How

1. Model / DbContext / Repository: no change to the app.
2. Project: a new test project in its own folder at the repo root, added to `AlAsma.Admin.slnx` and referencing
   `AlAsma.Admin/AlAsma.Admin.csproj`. Framework (Q2) and database for the idempotency test (Q3) as the owner decides.
   No new package in the web project.
3. Tests that can run today:
   - The money formula: a manual sale through `ISaleService.CreateSaleAsync` (`Services/SaleService.cs:147-174`) gets
     `TotalAmount = max(0, (SalePrice − BasicExpenses) × Quantity)` (`:25-30`), including the clamp at 0
     ([BRD § Financial logic](../../BRD.md#financial-logic)).
4. Tests written now as fixed examples, turned green by T001/T006:
   - Mapping, one test per row of [§ Mapping](../../integration.md#mapping-a-store-line-to-an-admin-sale): `Source =
     Store`, `ExternalRef = lineKey`, `SalePrice = unitPrice`, `Quantity`, `SaleDate = deliveredAt`, `BasicExpenses`
     (D6), `StoreLocation` and `CreatedByName` (D11), `CreatedById = null`, `TotalAmount` from the same formula.
   - Several authors on one book (D4) and allocated prices (D5): the admin side receives what the feed sends; examples
     with the numbers from the twin task AlAsmaPro V2-33 so both repos test the same lines.
   - Idempotency: the same `lineKey` in two runs gives one row; a line of an unlinked author goes to
     `StoreSyncUnmapped` and moves to `Sales` once linked; a failing page leaves no rows and the cursor unchanged.
   - The store is a fake `IStoreClient` (T005 interface); no test calls the network.
5. CI: a test step in `.github/workflows/build.yml` only if the owner says so (Q4); this repo's docs never change
   `.github/` on their own.
6. Docs in the same change: [testing.md](../../testing.md) (Commands, CI, the "no test project" lines),
   [conventions.md](../../conventions.md) Definition of done ("Tests absent"), [TRD](../../TRD.md) § Stack and
   versions and § Known technical debt, [tasks/README.md](../README.md) status flow ("There is no test project").

## Acceptance Criteria

- [ ] `dotnet test` on the solution builds and runs the new project; the money-formula tests pass on today's code.
- [ ] Every row of § Mapping has a test with a fixed example; the D4/D5/D6/D11 examples use the answered decisions.
- [ ] The idempotency tests prove: same `lineKey` twice → one row; unmapped → moved after link; failed page → no rows,
      cursor unchanged (green once T006 is Done).
- [ ] No test needs the network, the production database or a secret.
- [ ] `dotnet build AlAsma.Admin/AlAsma.Admin.csproj`: 0 errors, no new warnings; the vulnerable-package check is clean
      for both projects.
- [ ] testing.md, conventions.md, TRD and tasks/README.md describe the test project and the command.

## Blockers

- Q1 (the owner adds a test project), Q2, Q3 unanswered; Q4 only for the CI step.
- D4, D5, D6, D11 unanswered for the mapping examples ([owner decisions](../../integration.md#owner-decisions)).

## Open Questions

- Q1: Do you want a test project added to the solution (testing.md: adding one is your decision)? (no D-id; testing.md)
  -> Answer: unanswered (Ziad)
- Q2: Which test framework: xUnit, NUnit or MSTest? (no D-id) -> Answer: unanswered (Ziad)
- Q3: Which database for the idempotency tests: SQLite in memory, LocalDB, or another (EF's in-memory provider does
  not enforce unique indexes)? (no D-id) -> Answer: unanswered (Ziad)
- Q4: Should CI (`.github/workflows/build.yml`) run the tests? (no D-id) -> Answer: unanswered (Ziad)
- Q5: A book with several authors: who is credited? (D4) -> Answer: unanswered (Ziad)
- Q6: Price per copy sent to the admin? (D5) -> Answer: unanswered (Ziad)
- Q7: `BasicExpenses` of a store sale? (D6) -> Answer: unanswered (Ziad)
- Q8: Text for store rows: `StoreLocation` and "created by"? (D11) -> Answer: unanswered (Ziad)

## Bugs

None recorded.

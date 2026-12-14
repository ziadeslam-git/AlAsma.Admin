# Integration contract

Binding rules for the store link between AlAsma.Admin and AlAsmaPro. Every rule here is taken from
[`engineering/integration.md`](../../integration.md); the architecture, the feeds and the mapping are written there,
not here. Status of the link: Proposed (2026-12-14); nothing is built.

- The [Contract](../../integration.md#contract) section is word for word the same in AlAsma.Admin
  `engineering/integration.md` and AlAsmaPro `engineering/integration.md`. It is the only data that crosses between
  the two systems.
- A contract change is made through twin tasks, one in each repo, written the same day, each naming the other. Field
  names may change in grooming, never silently: the same text goes into both files in the same day.
- Neither system reads or writes the other's database: no connection to the other database, no cross-database query.
  Data crosses only through the Contract's feeds.
- Store rows (`Sale.Source = Store`) are written only by the sync worker; staff type only `Manual` rows. Once D10 is
  answered as recommended, store rows are read-only in the admin: no Edit, no Delete, skipped by `BulkEditExpenses`;
  corrections happen in the store.
- Every store row has a unique `ExternalRef` (the feed's `lineKey`, unique filtered index when not null), and every
  insert is idempotent: the same `lineKey` can never be inserted into `Sales` twice (`StoreSyncUnmapped.LineKey` is
  unique too), and a page is inserted in one transaction.
- No controller talks to the store: the worker calls `IStoreClient` (Services) and writes through `IUnitOfWork`
  ([architecture](../../architecture.md)).
- No secret values in files, task files, docs or logs: name settings by key only (`StoreIntegration:ApiKey`,
  `StoreIntegration:BaseUrl`, `StoreIntegration:Enabled`, `StoreIntegration:IntervalMinutes` here;
  `Integration:AdminClient:KeyHash` on the store). The key is never logged and never in Git; values live in User
  Secrets and hosting settings ([`repo-safety.md`](repo-safety.md)).
- No decision is taken by a session. D1 to D12 are answered only by Ziad, and an answer counts only when it is written
  in [Owner decisions](../../integration.md#owner-decisions) with the date. A "Recommended" line is a proposal, not a
  decision. A task that relies on an unanswered D-id stays Blocked and names it in `## Blockers`.
- Money rules (D4 several authors, D5 price per copy, D6 `BasicExpenses`) need tests in T010, with fixed examples,
  before the first real run.
- Every migration for the link is additive (nullable or defaulted columns). Applying it to production and switching
  `StoreIntegration:Enabled` on are the owner's steps, after one run against a copy of production data.
- A change to the store link updates `engineering/integration.md` in the same change
  ([`docs-stay-current.md`](docs-stay-current.md)).

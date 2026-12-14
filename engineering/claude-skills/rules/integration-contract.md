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
- Store rows (`Sale.Source = Store`) are written only by the sync worker; staff type only `Manual` rows. Once
  [V2-A03 Q1](../../tasks/v2/phase-02-sale-source/V2-A03-store-sales-read-only.md) is answered as recommended, store
  rows are read-only in the admin: no Edit, no Delete, skipped by `BulkEditExpenses`;
  corrections happen in the store.
- Every store row has a unique `ExternalRef` (the feed's `lineKey`, unique filtered index when not null), and every
  insert is idempotent: the same `lineKey` can never be inserted into `Sales` twice (`StoreSyncUnmapped.LineKey` is
  unique too), and a page is inserted in one transaction.
- People are matched by email only: a store line goes to the admin account whose `Author.Email` equals the email of
  the store author's account (Feed 2). SuperAdmin creates every admin and author account by hand with the same email
  the person uses on the store; nothing in the link creates, changes or deletes an `Authors` row, and there is no
  Google or single sign-on ([V2-A05](../../tasks/v2/phase-03-author-link/V2-A05-author-email-column.md) Q1, Ziad
  2026-12-14: «أعمله باليد بنفس الإيميل»). A line with no match waits in `StoreSyncUnmapped`.
- No controller talks to the store: the worker calls `IStoreClient` (Services) and writes through `IUnitOfWork`
  ([architecture](../../architecture.md)).
- No secret values in files, task files, docs or logs: name settings by key only (`StoreIntegration:ApiKey`,
  `StoreIntegration:BaseUrl`, `StoreIntegration:Enabled`, `StoreIntegration:IntervalMinutes` here;
  `Integration:AdminClient:KeyHash` on the store). The key is never logged and never in Git; values live in User
  Secrets and hosting settings ([`repo-safety.md`](repo-safety.md)).
- No decision is taken by a session. Every open question of the link lives in the `## Open Questions` of the one task
  it belongs to ([integration.md § Open questions](../../integration.md#open-questions)); only Ziad answers it, and an
  answer counts only when it is written there with the date. A "Recommended" line is a proposal, not a decision. A
  task that relies on another task's unanswered question stays Blocked and names it in `## Blockers` ("waits on
  V2-A07 Q2", or "waits on AlAsmaPro V2-33" for a store-side question); it never asks it again as its own question.
- Money rules (several authors on one book and price per copy, open in AlAsmaPro V2-33; `BasicExpenses`, V2-A08 Q5)
  need tests in V2-A01, with fixed examples, before the first real run.
- Every migration for the link is additive (nullable or defaulted columns). Applying it to production and switching
  `StoreIntegration:Enabled` on are the owner's steps, after one run against a copy of production data.
- A change to the store link updates `engineering/integration.md` in the same change
  ([`docs-stay-current.md`](docs-stay-current.md)).

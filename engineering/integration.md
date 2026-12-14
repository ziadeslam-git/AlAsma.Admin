# Store integration — AlAsma.Admin ↔ AlAsmaPro

How the publishing-house admin (this repo, AlAsma.Admin) and the online store (AlAsmaPro backend + alasma-web
frontend) become one system. This file is the architecture of the change; the work is in
[`tasks/v2/`](tasks/v2/README.md). The twin file on the store side is `engineering/integration.md` in AlAsmaPro, and
the [Contract](#contract) section must stay word for word the same in both
([integration-contract rule](claude-skills/rules/integration-contract.md)).

Status of everything below: **Proposed** (2026-12-14). Nothing is built. A line marked "Recommended" is a proposal
waiting for the owner, not a decision; it becomes a decision only when Ziad answers the question in
[Owner decisions](#owner-decisions) and the answer is written there with the date.

## Requirements

From Ziad's request (2026-12-14), in his words:

| ID | Requirement | Ziad's words |
| --- | --- | --- |
| R1 | Every sale on the store is recorded in the admin's sales records. | «المبيعات اللي تحصل على المتجر وكده تتسجل في الاسم ادمن … في السجلات بتاع الادمن» |
| R2 | A store sale is marked as coming from the store; exhibition sales stay entered by hand in the admin. | «المبيعات اللي هتبقى من المتجر هيتكتب قصادها من المتجر … المبيعات اللي من المعرض كده كده هي بتتحدد من قلب الادمن» |
| R3 | The sale is credited to its author. | «وبرضه تتسجل للمؤلف في الجزئية ديت» |
| R4 | Authors who have an account on the store exist in the admin. | «المؤلف اللي هيتعمل له حساب على الاسم ادمن اللي معمولين على المتجر يبقوا موجودين في الاسم ادمن» |
| R5 | Identity changes: the store and the admin create author accounts differently. | «في شوية تعديلات كده في فكرة الايدنتيتي … هناك في تسجيل بالجيميل … في الاسماء ادمن مفيش الكلام ده، احنا اللي بنعمل الحسابات بايدينا» |
| R6 | The backend gets new columns (the source of a sale). | «والباك اند ان في خانات هتبقى زيادة» |
| R7 | The admin's views (MVC) change to show the new data. | «من ناحية الفرونت اند او من ناحية الفيو بقى، طالما احنا شغالين على الام في سي» |
| R8 | Tasks live in the admin; the store side goes to V2 of AlAsmaPro and alasma-web. | «هتبقى موجودة في الاسماء ادمن … وهنضيف برضو التاسكات ديت لفيرجن 2 في الاسماء برو … والاسماء ويب» |

## The two systems today (read from the code, 2026-12-14)

| | AlAsma.Admin (this repo) | AlAsmaPro (store backend) |
| --- | --- | --- |
| Kind | ASP.NET Core 10 MVC, Razor Areas | ASP.NET Core 10 Minimal API, `/api/v1` |
| Database | Its own SQL Server DB, `AppDbContext`, 3 migrations | Its own SQL Server DB, `AppDbContext : IdentityDbContext`, 14 migrations |
| Accounts | One `Authors` table holds SuperAdmin, Admin and Author; login = Code + BCrypt password; cookie | ASP.NET Identity `ApplicationUser` (int id); login = email + password; JWT + refresh cookie; roles Developer, SuperAdmin, Admin, Customer, PublisherStaff |
| Author | `Author` = the login account (`Code` unique, `BasicFees`, contract dates) | `Catalog.Author` = a profile (`Slug`, bio, `IsHouseAuthor`); optional `Author.UserId` link to a Customer account; no Author role |
| Book | No table; `Sale.BookTitle` is free text | `Book` (int id, `InternalCode` unique, `Isbn` unique when set), `BookAuthor (BookId, AuthorId, Role)` with several authors per book |
| Sale | `Sale`: title, one `AuthorId`, price, expenses, quantity, `StoreLocation` free text, `SaleDate`; hard delete | `Order` (Guid) + `OrderItem` (int); a sale is real when the order is `Delivered` (every store report uses `DeliveredAt`) |
| Machine API | None: no API controller, no HttpClient, no background service, no API key | None for other systems: JWT only, no API key, no outbox, no webhooks; plain hosted services for jobs |
| Google (Gmail) sign-in | None | **None in the code.** No external login, no Google package, no `Google:*` setting; alasma-web has no Google sign-in either. See D9. |

What this means:
- The two databases stay separate. Neither system reads or writes the other's database; data crosses only through
  the [Contract](#contract).
- Nothing exists on either side to move data, so both sides get new work.
- The store has richer data (books, several authors per book, bundles, coupons) than an admin `Sale` row can hold,
  so the store decides how one order line becomes admin sale rows ([Mapping](#mapping-a-store-line-to-an-admin-sale)).

## Target picture

```text
 alasma-web (Next.js)                 AlAsmaPro API                         AlAsma.Admin (MVC)
 customer buys ─────────────▶ Order ─▶ Delivered ─┐
                                                  │ integration endpoints (read-only, API key)
                                                  │   GET sales feed   ◀──────── Store sync worker (hosted service)
                                                  │   GET authors feed ◀────────   every N minutes, cursor kept here
                                                  ▼                                   │
                                     Catalog.Author ⇄ link ⇄ Author.StoreAuthorId     ▼
                                                                         Sales (Source = Store, ExternalRef unique)
                                                                         + exhibition sales typed by staff (Source = Manual)
```

Recommended flow (D1): **the admin pulls**. The store exposes two read-only endpoints for this one client; a hosted
worker in the admin calls them on a timer, keeps its own cursor, and inserts rows idempotently.

Why pull is recommended over the other options:

| Option | What has to be built | Failure behaviour | Verdict |
| --- | --- | --- | --- |
| A. Admin pulls from the store (Recommended) | Store: API-key scheme + 2 read endpoints. Admin: typed HttpClient + hosted worker + cursor table. | Admin down or store down → the next run catches up from the cursor; nothing is lost. | Fewest moving parts; no outbox needed on the store. |
| B. Store pushes to the admin | Store: outbox table written in the Deliver transaction + sender worker + retries. Admin: first API controller with HMAC/API key, antiforgery off for it. | Admin down → store must retry and keep a dead-letter list. | More code on both sides; the admin becomes a public API. |
| C. Shared database / cross-database queries | Connection to the other DB from each app. | Schema change on one side silently breaks the other. | Rejected: couples two migration histories and two hosts. |

## Contract

The only data that crosses between the two systems. Same text in AlAsmaPro `engineering/integration.md`. A change
here is a change in both repos in the same day, through twin tasks (one per repo, each naming the other).

Status: Proposed. Field lists are the minimum the admin needs today; names may change in grooming, never silently.

### Authentication

- Scheme `IntegrationKey` on the store: header `X-Integration-Key`. The store keeps only a hash of the key
  (setting key `Integration:AdminClient:KeyHash`); the admin keeps the key (setting key `StoreIntegration:ApiKey`).
  Values live in user secrets / hosting settings, never in Git.
- The key gives read access to the two feeds below and nothing else. It is not a user and has no role.
- HTTPS only. Rotating the key = new hash on the store + new key on the admin, then the old one is removed.

### Feed 1 — delivered sales

`GET /api/v1/integration/admin/sales?after={cursor}&limit={1..500}`

- Returns sale lines of orders whose status is `Delivered` (D2), ordered by `(DeliveredAt, OrderId, LineKey)`.
- Each element:

| Field | Type | Meaning |
| --- | --- | --- |
| `lineKey` | string, ≤ 100 | Stable unique id of the line: `{orderId}:{orderItemId}:{storeAuthorId}`. Becomes `Sale.ExternalRef` in the admin. |
| `orderNumber` | string | Store order number, shown to staff. |
| `deliveredAt` | UTC date-time | Becomes `Sale.SaleDate`. |
| `bookId` | int | Store book id. |
| `bookTitle` | string, ≤ 200 | Title snapshot from the order line. |
| `bookCode` | string | `Book.InternalCode`. |
| `storeAuthorId` | int | `Catalog.Author.Id` credited for this line (D4). |
| `authorName` | string | Author name snapshot, for the unmapped list. |
| `quantity` | int ≥ 1 | Copies credited to this author on this line. |
| `unitPrice` | decimal(18,2) | Money actually received per copy after book discount, coupon share and bundle share (D5). |

- Response: `{ items: [...], nextCursor: string | null }`. `nextCursor = null` means "nothing newer yet".
- The cursor is opaque to the admin; the store encodes the last `(DeliveredAt, OrderId, LineKey)` it returned.
- Only lines that pass D3 (which books count) are returned.

### Feed 2 — store authors

`GET /api/v1/integration/admin/authors?updatedAfter={utc}`

| Field | Type | Meaning |
| --- | --- | --- |
| `storeAuthorId` | int | `Catalog.Author.Id`. |
| `name` | string | Author name. |
| `slug` | string | Store slug, for a link to the public page when it has one. |
| `isHouseAuthor` | bool | House author flag. |
| `hasAccount` | bool | `Author.UserId` is set (the author has a store account). |
| `email` | string or null | Email of the linked store account, only when D8 says the admin may hold it. |
| `isDeleted` | bool | Soft-deleted on the store. |
| `updatedAt` | UTC date-time | For the next `updatedAfter`. |

### Errors

- `401` missing/wrong key, `400` bad cursor or limit, `429` rate limit, `5xx` store problem. The admin worker logs
  the status, keeps its cursor, and tries again on the next run. Problem-details body as in the store's API.

## Mapping a store line to an admin sale

What the admin writes for each `lineKey` it has not seen before:

| Admin `Sale` column | Value | Note |
| --- | --- | --- |
| `Source` (new) | `Store` | `Manual` for every row staff type (all existing rows). R2. |
| `ExternalRef` (new) | `lineKey` | Unique when not null → the same line can never be inserted twice. |
| `BookTitle` | `bookTitle` | |
| `AuthorId` | the admin author whose `StoreAuthorId = storeAuthorId` | No such author → the line goes to the unmapped list, not to Sales (T006/T008). |
| `SalePrice` | `unitPrice` | |
| `Quantity` | `quantity` | |
| `BasicExpenses` | D6 | |
| `TotalAmount` | the existing formula in `SaleService` | `max(0, (SalePrice − BasicExpenses) × Quantity)`. |
| `StoreLocation` | the fixed text from D11 (Recommended «المتجر الإلكتروني») | Exhibitions keep typing their place. |
| `SaleDate` | `deliveredAt` | |
| `CreatedById` / `CreatedByName` | `null` / «المتجر» (D11) | No staff member typed it. |

Rules the store applies before a line reaches the feed (store side, AlAsmaPro V2-33):
- D3 — which books: Recommended only books of the house publisher (`Publisher.IsOwn`) with at least one
  `ContributorRole.Author`.
- D4 — several authors on one book: one feed line per credited author.
- D5 — money per copy: `FinalUnitPrice` of the line; an order coupon is shared over the lines in proportion to their
  totals; a bundle's price is shared over its books in proportion to their list prices; rounding remainder on the
  last line so the lines add up to what the order received (excluding shipping).
- Cancelled orders never reach `Delivered`, and a delivered order cannot be cancelled in the store today, so a sent
  line is never taken back. Returns do not exist yet; if they come (V2), they need their own feed and a new rule.

## Authors and identity

Today an admin `Author` is a login account (Code + password), and a store `Catalog.Author` is a profile that may point
to a store Customer account. R4 asks that store authors exist in the admin.

Recommended (D7, D8):
- New nullable `Author.StoreAuthorId` in the admin, unique when set. It is the only link between the two; the store
  keeps no admin id.
- The admin pulls Feed 2 and shows SuperAdmin a "store authors" list with each one's state: linked, not linked.
- SuperAdmin either links a store author to an existing admin author, or creates a new admin author from it. The
  create form is the existing one (Name prefilled, Code and password typed by SuperAdmin), because admin accounts are
  made by hand («احنا اللي بنعمل الحسابات بايدينا»). Nothing creates an admin login automatically.
- Two logins stay separate: the author signs in to the store with the store account and to the admin with Code +
  password. No single sign-on in this phase.
- Optional `Author.Email` in the admin only if D8 allows it (it is personal data copied between two systems).

Gmail sign-in (D9): neither the store backend nor alasma-web has it today. If Ziad wants it, it is store work
(AlAsmaPro V2-35, alasma-web V2-F35) and does not change the admin: the admin links by `StoreAuthorId`, not by how
the author signs in to the store.

## Changes in this repo

| Area | Change | Task |
| --- | --- | --- |
| `Sale` | `Source` (tinyint enum `SaleSource`: Manual = 1, Store = 2, default 1), `ExternalRef` (nvarchar(100), unique filtered index when not null) + migration + `Data/schema.sql` + ERD | T001 |
| Sales screens | Store rows read-only: no Edit, no Delete, skipped by `BulkEditExpenses` (D10) | T002 |
| Views and reports | Source column and filter on Sales, author report and author dashboard; source in Word/PDF exports; dashboard split by source | T003 |
| `Author` | `StoreAuthorId` (int, unique filtered), optional `Email` (D8) + migration + ERD | T004 |
| Store client | Settings section `StoreIntegration` (`BaseUrl`, `ApiKey`, `Enabled`, `IntervalMinutes`), typed `HttpClient`, health check | T005 |
| Sync worker | Hosted service: read Feed 1 from the cursor, map, insert in one transaction per page, keep unmapped lines, advance the cursor | T006 |
| Authors link | Pull Feed 2, list store authors, link or create (SuperAdmin) | T007 |
| Sync status | SuperAdmin page: last run, last success, last error, unmapped lines, "run now" | T008 |
| Time | Show sale dates in Egypt time (store dates arrive in UTC) | T009 |
| Tests | First test project, for the mapping and the idempotent insert | T010 |

New tables (T006): `StoreSyncStates` (one row per feed: `Feed`, `Cursor`, `LastRunAt`, `LastSuccessAt`,
`LastError`) and `StoreSyncUnmapped` (`LineKey` unique, `StoreAuthorId`, `AuthorName`, `BookTitle`, `Quantity`,
`UnitPrice`, `SaleDate`, `FirstSeenAt`). When SuperAdmin links the author, the worker moves its unmapped lines into
`Sales` on the next run.

Layering stays as it is ([architecture](architecture.md)): the worker calls `IStoreClient` (Services) and writes
through `IUnitOfWork`; no controller talks to the store.

## Changes on the store side

Tracked in AlAsmaPro `engineering/tasks/v2/` and alasma-web `engineering/tasks/v2/`:

| Repo | Task | Change |
| --- | --- | --- |
| AlAsmaPro | V2-32 | `IntegrationKey` authentication scheme and policy for the admin client |
| AlAsmaPro | V2-33 | Feed 1: delivered sales lines with D3/D4/D5 applied |
| AlAsmaPro | V2-34 | Feed 2: store authors |
| AlAsmaPro | V2-35 | Google (Gmail) sign-in, only if D9 says yes |
| alasma-web | V2-F35 | Google sign-in button and callback, only if D9 says yes |

## Order of work

1. Owner answers D1–D12.
2. Store: V2-32 → V2-33, V2-34 (the contract exists and can be called).
3. Admin: T010 (tests) and T001 → T002 → T003 (the admin can hold and show store rows; still empty).
4. Admin: T004 → T005 → T007 (authors linked).
5. Admin: T006 → T008 (sales flow), then T009.
6. One run against a copy of production data before the first real run; the owner runs production migrations and
   switches `StoreIntegration:Enabled` on.

## Owner decisions

Each line: the question, the options, the recommendation, and the answer once given. A task that relies on an
unanswered line stays Blocked ([readiness gate](tasks/README.md#status-flow)).

| ID | Question | Options | Recommended | Answer |
| --- | --- | --- | --- | --- |
| D1 | How does data cross? | A admin pulls · B store pushes · C shared DB | A | unanswered (Ziad) |
| D2 | When does a store order count as a sale for the admin? | Delivered · Confirmed | Delivered (same as every store report) | unanswered (Ziad) |
| D3 | Which store sales go to the admin? | House-publisher books only · all books | House-publisher books with an author | unanswered (Ziad) |
| D4 | A book with several authors: who is credited? | One row per author with the full quantity · first author only · split by a share per book | One row per author, full quantity | unanswered (Ziad) |
| D5 | Price per copy sent to the admin | After book discount, coupon and bundle share · list price | After all discounts (money actually received) | unanswered (Ziad) |
| D6 | `BasicExpenses` of a store sale | 0 · a per-author default kept in the admin · typed later by staff | unanswered, no recommendation: it changes the author's net | unanswered (Ziad) |
| D7 | How does a store author come into the admin? | SuperAdmin links/creates from the store list · created automatically | SuperAdmin links/creates | unanswered (Ziad) |
| D8 | May the admin keep the author's store email? | Yes · No | No (link by `StoreAuthorId` only) | unanswered (Ziad) |
| D9 | Gmail sign-in on the store: wanted? (not in the code today) | Add to store · not now | unanswered, no recommendation | unanswered (Ziad) |
| D10 | May staff edit or delete a store sale in the admin? | Read-only · editable | Read-only; corrections happen in the store | unanswered (Ziad) |
| D11 | Text for store rows: `StoreLocation` and "created by" | «المتجر الإلكتروني» / «المتجر» · other | «المتجر الإلكتروني» / «المتجر» | unanswered (Ziad) |
| D12 | Sync timing and history | Every 15 min, from launch day · other interval or start date | Every 15 min, from the store's first delivered order | unanswered (Ziad) |

## Risks

- Money: an allocation rule (D5) that differs from what the house pays authors on would put wrong numbers in author
  reports. Tests in T010 cover every rule with fixed examples before the first run.
- Duplicates: prevented by the unique `ExternalRef`; a hard delete of a store row by mistake would let it come back,
  which is one reason D10 recommends read-only.
- Unmapped authors: their lines wait in `StoreSyncUnmapped`, visible on the status page, until SuperAdmin links them.
- Secrets: one key on each side; never logged, never in Git.
- The admin is in production with real data: every migration is additive (nullable or defaulted columns), applied by
  the owner.

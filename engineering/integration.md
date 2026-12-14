# Store integration — AlAsma.Admin ↔ AlAsmaPro

How the publishing-house admin (this repo, AlAsma.Admin) and the online store (AlAsmaPro backend + alasma-web
frontend) become one system. This file is the architecture of the change; the work is in
[`tasks/v2/`](tasks/v2/README.md). The twin file on the store side is `engineering/integration.md` in AlAsmaPro, and
the [Contract](#contract) section must stay word for word the same in both
([integration-contract rule](claude-skills/rules/integration-contract.md)).

Status of everything below: **Proposed** (2026-12-14). Nothing is built. A line marked "Recommended" is a proposal
waiting for the owner, not a decision; it becomes a decision only when Ziad answers the open question in the task
that holds it and the answer is written there with the date ([Open questions](#open-questions)).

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
| R9 | Store admins and authors appear in the admin because SuperAdmin creates their admin accounts by hand, with the same email they use on the store. | 16:57 «احنا عندنا في أدمن احنا معينين أدمن في الاسم أدمن والاسم برو … فأنا عايز اللي يكون عنده إيميل هنا الإيميل يتكريت هنا برضو … يعني الناس اللي متعينين ادمن في المتجر يظهروا في الاسم ادمن. الناس المؤلفين هكذا الامر»؛ 17:50 «ان الادمن اللي هو بيشتغل على السيستم بتاع الاسم ادمن، هو احنا اللي بنكريته واحنا اللي بنكريت المؤلفين … اما على المتجر انت فيك اصلا تكريت بالجيميل، وانا اديك رول ان انت تبقى ادمن … او اسيبك ككاستمر عادي» |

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
| Google (Gmail) sign-in | None | **None in the code, and none to build.** A person registers on the store with their own email (a Gmail address or any other) and a password, confirms the email, then signs in (`src/AlAsmaPro.Api/Endpoints/Auth/`: register, confirm-email, login). AlAsmaPro V2-35 and alasma-web V2-F35 are Dropped. |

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
                       Catalog.Author ─ account email = Author.Email (typed by hand)  ▼
                                                                         Sales (Source = Store, ExternalRef unique)
                                                                         + exhibition sales typed by staff (Source = Manual)
```

Flow ([V2-A06 Q1](tasks/v2/phase-04-store-client/V2-A06-store-client-settings.md), answered 2026-12-14): **the admin
pulls**. The store exposes two read-only endpoints for this one client; a hosted worker in the admin calls them on a timer, keeps its
own cursor, and inserts rows idempotently.

Why pull was chosen over the other options:

| Option | What has to be built | Failure behaviour | Verdict |
| --- | --- | --- | --- |
| A. Admin pulls from the store (chosen) | Store: API-key scheme + 2 read endpoints. Admin: typed HttpClient + hosted worker + cursor table. | Admin down or store down → the next run catches up from the cursor; nothing is lost. | Fewest moving parts; no outbox needed on the store. |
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

- Returns sale lines of orders whose status is `Delivered` and whose payment is `Approved` (answered in AlAsmaPro V2-33 Q1), ordered by `(DeliveredAt, OrderId, LineKey)`.
- Each element:

| Field | Type | Meaning |
| --- | --- | --- |
| `lineKey` | string, ≤ 100 | Stable unique id of the line: `{orderId}:{orderItemId}:{storeAuthorId}`. Becomes `Sale.ExternalRef` in the admin. |
| `orderNumber` | string | Store order number, shown to staff. |
| `deliveredAt` | UTC date-time | Becomes `Sale.SaleDate`. |
| `bookId` | int | Store book id. |
| `bookTitle` | string, ≤ 200 | Title snapshot from the order line. |
| `bookCode` | string | `Book.InternalCode`. |
| `storeAuthorId` | int | `Catalog.Author.Id` credited for this line (open question in AlAsmaPro V2-33). |
| `authorName` | string | Author name snapshot, for the unmapped list. |
| `quantity` | int ≥ 1 | Copies credited to this author on this line. |
| `unitPrice` | decimal(18,2) | Money actually received per copy after book discount, coupon share and bundle share (open question in AlAsmaPro V2-33). |

- Response: `{ items: [...], nextCursor: string | null }`. `nextCursor = null` means "nothing newer yet".
- The cursor is opaque to the admin; the store encodes the last `(DeliveredAt, OrderId, LineKey)` it returned.
- Only lines that pass the which-books rule (open question in AlAsmaPro V2-33) are returned.

### Feed 2 — store authors

`GET /api/v1/integration/admin/authors?updatedAfter={utc}`

| Field | Type | Meaning |
| --- | --- | --- |
| `storeAuthorId` | int | `Catalog.Author.Id`. |
| `name` | string | Author name. |
| `slug` | string | Store slug, for a link to the public page when it has one. |
| `isHouseAuthor` | bool | House author flag. |
| `hasAccount` | bool | `Author.UserId` is set (the author has a store account). |
| `email` | string or null | Email of the store account the author points to (`Author.UserId`). Always sent: it is the matching key, the admin finds the admin account with the same `Author.Email` (AlAsma.Admin V2-A05). Null when the author has no store account. |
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
| `AuthorId` | the admin account whose `Email` equals the Feed 2 `email` of the line's `storeAuthorId`, without letter case, not soft-deleted ([V2-A08 Q3, Q7](tasks/v2/phase-05-store-sync/V2-A08-store-sales-sync-worker.md)) | No email or no such account → the line goes to the unmapped list, not to Sales (V2-A08/V2-A09). |
| `SalePrice` | `unitPrice` | |
| `Quantity` | `quantity` | |
| `BasicExpenses` | the answer to [V2-A08 Q5](tasks/v2/phase-05-store-sync/V2-A08-store-sales-sync-worker.md) | |
| `TotalAmount` | the existing formula in `SaleService` | `max(0, (SalePrice − BasicExpenses) × Quantity)`. |
| `StoreLocation` | the fixed text from [V2-A04 Q1](tasks/v2/phase-02-sale-source/V2-A04-source-in-views-reports.md) (Recommended «المتجر الإلكتروني») | Exhibitions keep typing their place. |
| `SaleDate` | `deliveredAt` | |
| `CreatedById` / `CreatedByName` | `null` / «المتجر» ([V2-A04 Q1](tasks/v2/phase-02-sale-source/V2-A04-source-in-views-reports.md)) | No staff member typed it. |

Rules the store applies before a line reaches the feed (store side; each is an open question in AlAsmaPro V2-33):
- When an order counts: `Delivered` with payment `Approved`, the money has arrived (Ziad, AlAsmaPro V2-33 Q1).
- Which books: Recommended only books of the house publisher (`Publisher.IsOwn`) with at least one
  `ContributorRole.Author`.
- Several authors on one book: Recommended one feed line per credited author, with the full quantity.
- Money per copy: Recommended `FinalUnitPrice` of the line; an order coupon is shared over the lines in proportion to
  their totals; a bundle's price is shared over its books in proportion to their list prices; rounding remainder on
  the last line so the lines add up to what the order received (excluding shipping).
- Cancelled orders never reach `Delivered`, and a delivered order cannot be cancelled in the store today, so a sent
  line is never taken back. Returns do not exist yet; if they come (V2), they need their own feed and a new rule.

## Authors and identity

Today an admin `Author` row is a login account (Code + password) of role SuperAdmin, Admin or Author, and a store
`Catalog.Author` is a profile that may point to a store account (`UserId`). A store account is made by the person: they
register with their own email (a Gmail address or any other) and a password, confirm the email, then sign in; the
store's SuperAdmin gives an account the Admin role or leaves it a Customer. R4 and R9 ask that the store's admins and
authors exist in the admin.

Ziad's answers (2026-12-14), in his words:
- 17:50: «ان الادمن اللي هو بيشتغل على السيستم بتاع الاسم ادمن، هو احنا اللي بنكريته واحنا اللي بنكريت المؤلفين … اما
  على المتجر انت فيك اصلا تكريت بالجيميل، وانا اديك رول ان انت تبقى ادمن … او اسيبك ككاستمر عادي»
  ([V2-A07 Q1](tasks/v2/phase-05-store-sync/V2-A07-store-authors-email-match.md)).
- 18:23, asked whether the admin account of a store admin is made automatically from the store or by hand with the same
  email and linked by that email: «أعمله باليد بنفس الإيميل»
  ([V2-A06 Q1](tasks/v2/phase-04-store-client/V2-A06-store-client-settings.md), V2-A07 Q1).

So:
- Every admin account (Admin or Author role) stays created by hand by SuperAdmin in the existing create form, as today
  («احنا اللي بنعمل الحسابات بايدينا»). Nothing creates an admin account automatically, from a feed or from a job.
- SuperAdmin types in that form the same email the person uses on the store: new nullable `Author.Email`, unique when
  set, compared without letter case ([V2-A05](tasks/v2/phase-03-author-link/V2-A05-author-email-column.md); the admin
  keeps the email, V2-A05 Q1). The email is the only link between the two systems; the store keeps no admin id and the
  admin keeps no store id.
- Feed 2 always sends each store author's account `email`. The sync worker maps a Feed 1 line through Feed 2
  (`storeAuthorId` → `email`) to the admin account with that email
  ([V2-A08](tasks/v2/phase-05-store-sync/V2-A08-store-sales-sync-worker.md)); a line with no matching account waits in
  `StoreSyncUnmapped` and moves once the account exists.
- SuperAdmin sees on one page which store authors already have an admin account with their email
  ([V2-A07](tasks/v2/phase-05-store-sync/V2-A07-store-authors-email-match.md)); the page creates and links nothing.
- Store admins need no feed: SuperAdmin creates their Admin accounts by hand with the same email, in
  `/SuperAdmin/AdminManagement` (R9).
- Two logins stay separate: the person signs in to the store with the store email and password and to the admin with
  Code + password. No single sign-on.
- No Google sign-in: "Gmail" means registering on the store with a Gmail address, which already works, so there is
  nothing to build (AlAsmaPro V2-35 and alasma-web V2-F35 are Dropped).

## Changes in this repo

| Area | Change | Task |
| --- | --- | --- |
| `Sale` | `Source` (tinyint enum `SaleSource`: Manual = 1, Store = 2, default 1), `ExternalRef` (nvarchar(100), unique filtered index when not null) + migration + `Data/schema.sql` + ERD | V2-A02 |
| Sales screens | Store rows read-only: no Edit, no Delete, skipped by `BulkEditExpenses` ([V2-A03 Q1](tasks/v2/phase-02-sale-source/V2-A03-store-sales-read-only.md)) | V2-A03 |
| Views and reports | Source column and filter on Sales, author report and author dashboard; source in Word/PDF exports; dashboard split by source | V2-A04 |
| `Author` | `Email` (nvarchar(256), unique filtered, stored in lower case), typed by SuperAdmin in the existing create and edit forms of Admin and Author accounts ([V2-A05](tasks/v2/phase-03-author-link/V2-A05-author-email-column.md)) + migration + ERD | V2-A05 |
| Store client | Settings section `StoreIntegration` (`BaseUrl`, `ApiKey`, `Enabled`, `IntervalMinutes`), typed `HttpClient`, health check | V2-A06 |
| Sync worker | Hosted service: read Feed 2 for the emails and Feed 1 from the cursor, match each line to an admin account by email, map, insert in one transaction per page, keep unmapped lines, advance the cursor | V2-A08 |
| Store authors | Pull Feed 2, list store authors with their email and whether an admin account has the same email; creates and links nothing (SuperAdmin) | V2-A07 |
| Sync status | SuperAdmin page: last run, last success, last error, unmapped lines, "run now" | V2-A09 |
| Time | Show sale dates in Egypt time (store dates arrive in UTC) | V2-A10 |
| Tests | First test project, for the mapping and the idempotent insert | V2-A01 |

New tables (V2-A08): `StoreSyncStates` (one row per feed: `Feed`, `Cursor`, `LastRunAt`, `LastSuccessAt`,
`LastError`) and `StoreSyncUnmapped` (`LineKey` unique, `CatalogAuthorId` = the line's `storeAuthorId`, `AuthorName`,
`BookTitle`, `Quantity`, `UnitPrice`, `SaleDate`, `FirstSeenAt`). Once an admin account with the store author's email
exists (SuperAdmin made it by hand), the worker moves that author's unmapped lines into `Sales` on the next run.

Layering stays as it is ([architecture](architecture.md)): the worker calls `IStoreClient` (Services) and writes
through `IUnitOfWork`; no controller talks to the store.

## Changes on the store side

Tracked in AlAsmaPro `engineering/tasks/v2/` and alasma-web `engineering/tasks/v2/`:

| Repo | Task | Change |
| --- | --- | --- |
| AlAsmaPro | V2-32 | `IntegrationKey` authentication scheme and policy for the admin client |
| AlAsmaPro | V2-33 | Feed 1: delivered sales lines with the which-books, several-authors and price-per-copy rules applied (open questions there) |
| AlAsmaPro | V2-34 | Feed 2: store authors with their account email, the matching key |
| AlAsmaPro | V2-35 | Dropped: Google sign-in is not needed, the store already registers people by email ([Authors and identity](#authors-and-identity)) |
| alasma-web | V2-F35 | Dropped with AlAsmaPro V2-35 |

## Order of work

1. Ziad answers the open questions in each task's `## Open Questions` (the [Now](tasks/README.md#now) table names
   what each admin task waits on) and in the AlAsmaPro twin tasks.
2. Store: V2-32 → V2-33, V2-34 (the contract exists and can be called).
3. Admin: V2-A01 (tests) and V2-A02 → V2-A03 → V2-A04 (the admin can hold and show store rows; still empty).
4. Admin: V2-A05 → V2-A06 → V2-A07 (accounts carry the store email; SuperAdmin sees which store authors have one).
5. Admin: V2-A08 → V2-A09 (sales flow), then V2-A10.
6. One run against a copy of production data before the first real run; the owner runs production migrations and
   switches `StoreIntegration:Enabled` on.

## Open questions

Every open question of the store link lives in the `## Open Questions` of the one task it belongs to, with its options,
the recommendation (or why there is none) and the answer once Ziad gives it with the date. Other tasks that need the
answer name it under `## Blockers` ("waits on V2-A07 Q2") and stay Blocked
([readiness gate](tasks/README.md#status-flow)). The [Now](tasks/README.md#now) table in `engineering/tasks/README.md`
shows what each admin task waits on; store-side questions live in the AlAsmaPro twin tasks (V2-33, V2-34), whose
tasks/v2 README shows the same for that repo.

## Risks

- Money: an allocation rule (price per copy, open question in AlAsmaPro V2-33) that differs from what the house pays
  authors on would put wrong numbers in author reports. Tests in V2-A01 cover every rule with fixed examples before the
  first run.
- Duplicates: prevented by the unique `ExternalRef`; a hard delete of a store row by mistake would let it come back,
  which is one reason [V2-A03 Q1](tasks/v2/phase-02-sale-source/V2-A03-store-sales-read-only.md) recommends read-only.
- Unmapped authors: their lines wait in `StoreSyncUnmapped`, visible on the status page, until SuperAdmin creates their
  admin account by hand with the same email.
- Email mismatch: an email typed with a mistake, or changed on the store
  (AlAsmaPro V2-34 Q1), leaves lines unmapped until SuperAdmin corrects the email on the
  admin account; the V2-A07 page shows which store authors have no matching account.
- Personal data: the same email is kept in both systems (V2-A05 Q1, answered yes); it is typed by SuperAdmin, never
  copied by a job.
- Secrets: one key on each side; never logged, never in Git.
- The admin is in production with real data: every migration is additive (nullable or defaulted columns), applied by
  the owner.

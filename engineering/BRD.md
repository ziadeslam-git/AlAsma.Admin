# BRD

Business requirements of AlAsma.Admin: what the system is for, who uses it, the rules and the money logic. Where the
Notion pages and the code disagree, the code is today's truth and the difference is listed under
[Notion vs code](#notion-vs-code). Technical design: [TRD](TRD.md); tables: [ERD](ERD.md).

## Product

- «دار الأسمى» publishing house's internal system for its authors: contracts, book sales, operation expenses and
  per-author reports. Arabic only, RTL, used on laptops and phones; finished and in real use in production.
- Goal (PRD, 2026-03-07): one place where staff record every sale of an author's book and every author sees only
  his own sales, contract countdown and net profit.
- Not a store: no customers, orders, stock or payments (those are the [Future direction](#future-direction)). The
  admin will receive the store's sales (V2, see [integration.md](integration.md) and
  [Store integration (V2)](#store-integration-v2)).

## Users and roles

| Role | Arabic label | Who | Created by |
| --- | --- | --- | --- |
| SuperAdmin | مدير النظام | Owner of the system; one account | Seeder at startup only (seeded SuperAdmin, credentials kept outside the repo) |
| Admin | مدير | Staff who record sales and operations | SuperAdmin (إدارة Admins) |
| Author | مؤلف | Contracted author | SuperAdmin (المؤلفون) |

All three are rows of the same `Authors` table, told apart by `Role`; login is Code + Password for everyone.

Store admins and store authors (people with an account on the online store) get their admin account the same way:
SuperAdmin creates it by hand and types in it the same email the person uses on the store (`Author.Email`, Proposed,
[V2-A05](tasks/v2/phase-03-author-link/V2-A05-author-email-column.md); R9). The email is the only link to the store:
store sales reach the account with that email
([V2-A07](tasks/v2/phase-05-store-sync/V2-A07-store-authors-email-match.md),
[V2-A08](tasks/v2/phase-05-store-sync/V2-A08-store-sales-sync-worker.md)). Nothing creates an admin account
automatically, and the admin login stays Code + Password.

| Action | SuperAdmin | Admin | Author |
| --- | --- | --- | --- |
| Admin dashboard (KPIs, charts, expiring contracts) | yes | yes | — |
| Authors list + contract-status filter | yes | yes (view only) | — |
| Create / edit / soft-delete author | yes | — | — |
| Sales list, search, add, edit | yes | yes | — |
| Sales delete, bulk edit of expenses | yes | — | — |
| Operations list, search, add, edit | yes | yes | — |
| Operations delete | yes | — | — |
| One author's report page (`ByAuthor`) + its Word/PDF | yes | yes | own only (Author dashboard) |
| All-sales / all-operations Word and PDF | yes | yes | — |
| Manage Admins (create, edit, soft-delete) | yes | — | — |
| Change any password | SuperAdmin for Admins and Authors | — | — (cannot change own) |

## Modules

### Authentication

- Login page is the start page (`/`); Code + Password; one generic error «كود أو كلمة مرور غير صحيحة».
- After login each role lands on its own area: SuperAdmin → `/SuperAdmin/Dashboard`, Admin → `/Admin/Dashboard`,
  Author → `/Author/Dashboard`. A role opening another area's page gets the AccessDenied page.
- Session lasts 8 hours, sliding. A deleted account or a changed role is signed out on its next request.
- Too many login tries: 8 per minute per IP, then HTTP 429.

### Authors and contracts

- Author fields: name, unique code, password, contract start, contract end, basic fees (`BasicFees`, ج.م).
- Contract status from `ContractEnd`: none → «غير محدد»; ≤ 0 days left → «منتهي»; ≤ 20 days → «ينتهي قريباً»; else
  «نشط». Days remaining never below 0. Computed, never stored.
- Authors list hides SuperAdmin and Admin accounts, shows sales and operations counts, filters by status (نشط،
  ينتهي قريباً، منتهي، غير محدد). Code cannot be changed after creation.
- Delete is soft: the author disappears everywhere but his sales and operations stay; his code stays taken.

### Sales

- A sale: book title, author (searchable picker «الاسم · الكود»), sale price per copy, basic expenses per copy,
  quantity, store location (free text), sale date (set at creation), who registered it.
- List: 10 per page, newest first; server search by book (default), author name, author code or store.
- Summary cards for the current filter: count, net total, quantity, total expenses (formulas below).
- Bulk edit (SuperAdmin): set one new `BasicExpenses` (0 … 1,000,000) for every sale in the current search result;
  each `TotalAmount` is recalculated.
- Hard delete after a confirmation page; the sale is gone.

### Operations

- An operation is an expense: operation name, optional book title, optional author, expense per unit, quantity, date
  (time of creation), who registered it. No book → shown as «نفقة عامة» in the list.
- List: 10 per page, newest first; search by operation (default), book, author name or code.
- Summary cards: total expenses, gross sales, net profit (formulas below). Hard delete, SuperAdmin only.

### Dashboards

- Admin dashboard (SuperAdmin sees the same page): gross revenue, sales count, average sale, authors count; trend
  chart of the latest sales' net totals; contracts donut (active, ending soon, expired); last 5 sales; contracts
  ending soon.
- Author dashboard: contract card with live countdown, total sales, basic fees, operations expenses, net profit;
  own sales and own operations, 10 per page each; Word and PDF of own report.
- WhatsApp contact link to the house: login page and the account sheet («المزيد» for staff, «حسابي» for authors).
- `ByAuthor` page: the same author dashboard opened by staff for any author.

### Admin management

- SuperAdmin-only page: list, create (name, code stored upper-case, password), edit (name, optional new password),
  soft delete. Admins have no contract or fees.

### Reports and exports

| Export | Format | Who | Content |
| --- | --- | --- | --- |
| All sales | Word (`.doc`, HTML) and PDF | SuperAdmin, Admin | Every sale, not only the current search |
| All operations | Word and PDF | SuperAdmin, Admin | Every operation |
| One author | Word and PDF | Staff for any author; the author for himself | Contract, totals, full sales and operations history |

Exports sit in one «تصدير» menu. There is no Excel export.

## Business rules

- Money is Egyptian pounds (ج.م), two decimals; dates shown `dd/MM/yyyy`.
- Every calculation runs in the server (services); the page's live total while typing is a preview only.
- A sale or an operation cannot be saved for a missing or deleted author; an operation may have no author.
- Editing a sale keeps its original sale date; operations have no date input.
- Every sale and operation records who registered it (id + name snapshot); older rows show «—».
- SuperAdmin is never listed with authors and is created only by the seeder.
- Soft delete for accounts (Authors, Admins); hard delete for sales and operations.
- An author cannot change his own password; SuperAdmin changes passwords.

## Financial logic

Per record (stored):

| Value | Formula | Where |
| --- | --- | --- |
| Sale `TotalAmount` (net) | `max(0, SalePrice × Quantity − BasicExpenses × Quantity)` | `Services/SaleService.cs:25` |
| Operation `TotalAmount` | `ExpenseAmount × Quantity` | `Services/OperationService.cs` |

Per page (computed on read):

| Page | Value | Formula |
| --- | --- | --- |
| Sales | صافي الإيراد | Σ sale `TotalAmount` (current filter) |
| Sales | المصروفات | Σ `BasicExpenses × Quantity` (current filter) |
| Sales | الكمية / العدد | Σ `Quantity` / count |
| Operations | إجمالي المصروفات | Σ operation `TotalAmount` (current filter) + Σ sale `BasicExpenses × Quantity` (all sales) |
| Operations | إجمالي المبيعات | Σ `SalePrice × Quantity` (all sales, gross) |
| Operations | صافي الربح | gross sales − total expenses |
| Admin dashboard | الإيراد الخام | Σ `SalePrice × Quantity` (gross, before expenses; `DashboardService.cs:63` says do not change back) |
| Author dashboard, ByAuthor, author export | إجمالي المبيعات | Σ his sale `TotalAmount` (net) |
| Same | مصروفات العمليات | Σ his operation `TotalAmount` |
| Same | صافي الربح | total sales − `BasicFees` (once) − operations expenses |

- Gross = before expenses (`SalePrice × Quantity`); net = after per-copy expenses (`TotalAmount`).
- The `max(0, …)` clamp hides a loss on one sale; there is no negative-total warning.
- Tables show the stored `TotalAmount` in the «المجموع» column.

## What changed after launch

| Date | Change | Commit |
| --- | --- | --- |
| 2026-03-26 – 04-03 | Bug fix, WhatsApp contact for authors, README | `dbdc91f`, `8625d79`, `0fd42ed` |
| 2026-04-06 | Operations table and pages; Word export service; error pages; SQL pagination; migrate on start | `e273719` |
| 2026-04-08 | Dashboard and operation delete page; SuperAdmin settings moved out of `appsettings.json` | `f847489`, `e587e92` |
| 2026-04-10 – 04-16 | Sales service and `TotalAmount` display; LocalDB service dependency | `411e0da`, `0dafd8c`, `00f7103` |
| 2026-10-26 | Role permissions (delete and author CRUD SuperAdmin-only), security hardening, PDF export (QuestPDF), package updates | `ea91a05` |
| 2026-10-26 | Al-Asma Pro design system on every page; `Data/schema.sql`; CI; README | `010ccf7` |
| 2026-10-26 | UI polish, mobile fixes, calmer dark mode, dashboard charts, contract-status filter, login and WhatsApp button | `547a81b`, `fbe2fed`, `7c23507` |
| 2026-11-05 | Who registered each sale/operation; searchable author picker; phone cards; Admin forms without contract/fees | `79df6fe` |
| 2026-12-10 | Connection string removed from `appsettings.json` (User Secrets locally, environment variable in hosting) | `4dcb1d6`, `e6f7771` |

Task-level detail: [tasks/v1/post-launch](tasks/v1/post-launch/README.md).

## Business decisions

Finalized in the PRD and still true in the code:

- StoreLocation is free text, not a list.
- `BasicExpenses` is entered by hand per sale (and in bulk by SuperAdmin).
- Only Admin/SuperAdmin change passwords; an author cannot.
- SuperAdmin is hidden from the authors list.
- Soft delete for authors only (now also Admins, who are rows of the same table); hard delete for sales.
- Admin dashboard revenue is gross (Code Review fix, 2026-04).

## Future direction

From the Notion inventory + plan page (2026-09/10, same text as root `SYSTEM_FEATURES_AND_SCALABILITY.md`) and the
README roadmap. Nothing here is built.

- Summary: today it is a publisher's admin panel for a limited number of manual records. «الكتاب» is not an entity
  (the title is text on each sale/operation), so there is no stock, ISBN/barcode, covers, categories, cart, orders or
  payments. The move is a book catalog + inventory + orders + order items, with QR/barcode scanning as a fast way to
  pick a book from that catalog.
- Gaps: title as text (typos, no per-book sales), no identifiers (no scanning), no stock, a `Sale` is not an order,
  the author is the login account, hard delete loses the money trail, mixed money terms, no indexes for the new domain.
- Proposed entities: Book, BookAuthor, Category/BookCategory, BookIdentifier, Warehouse/Store, InventoryBalance,
  InventoryTransaction, Customer, Order, OrderItem, Payment, Shipment, AuditLog.
- Scanning: accept QR, barcode and typed ISBN; search our catalog first; unknown ISBN → metadata provider (after the
  provider and licence are chosen) or a manual form; staff review; save book + identifier + opening stock in one
  transaction; `AuditLog` records the source (`Manual`, `BarcodeScan`, `QRScan`, `Import`).
- Phase 1 domain and data: Book, BookAuthor, Category, BookIdentifier; move `Sale.BookTitle` to `BookId` gradually;
  catalog page; ISBN/barcode/QR search; scanning screen with fallback; one money vocabulary; audit log, no hard
  delete of money records.
- Phase 2 inventory and internal sales: stores and stock per book; receive, adjust, damage, transfer, count;
  multi-line invoices; safe stock decrease without negative balance; returns; profit reports by book, author,
  category, store, period.
- Phase 3 e-store: public book pages, customer account, cart, checkout, orders, payment gateway with webhooks,
  shipping, coupons, discounts, tax, returns policy, order e-mails.
- Phase 4 identity at scale: ASP.NET Core Identity separate from Author; Gmail/Microsoft sign-up with SuperAdmin
  approval; policies; user admin, disable, password reset, MFA for managers; rate limiting, central logs, health
  monitoring, backups.
- Scale and security rules: `decimal` for money; UTC stored, Egypt time only in the UI; unique ISBN/SKU/codes;
  composite report indexes; SQL pagination; price and cost snapshot at sale time; stock and order in one
  transaction; confirmed sales cancelled/refunded, never edited or deleted; secrets outside Git; human review of
  external book data.
- Money notes before financial sign-off: `TotalRevenue` means net on the sales page and gross on the dashboard (split
  into `GrossSales`, `COGS`, `OperatingExpenses`, `NetProfit`); `max(0, …)` hides losses; no tax, discount,
  shipping, gateway fee, returns, coupons or currencies; no invoice with lines; hard delete weakens audit.
- Owner decisions needed first: author share per book or fees only; price per channel; one store or several; whose
  QR is on the books; licensed metadata source; internal and online sales in the same reports (recommended yes, by
  channel); one author per book or several authors/translators/editors.
- README roadmap also lists Excel export (not built).

## Store integration (V2)

Status: Proposed (2026-12-14); nothing is built. Architecture, contract and mapping:
[integration.md](integration.md); tasks: [tasks/v2](tasks/v2/README.md).

Requirements, from Ziad's request (2026-12-14), in his words:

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

- Answered by this request (2026-12-14): the earlier open owner question "internal and online sales in the same
  reports" ([Future direction](#future-direction), owner decisions needed first) is answered by Ziad's request: store
  sales go to the same Sales records, marked by their source (R1, R2).
- Answered on 2026-12-14, each in its task: how data crosses (the admin pulls, V2-A06 Q1); when an order counts
  (Delivered and payment Approved, AlAsmaPro V2-33 Q1); how people come in (SuperAdmin creates every admin account by
  hand with the same email as on the store, V2-A07 Q1, R9); the admin keeps that email (V2-A05 Q1); store rows are
  read-only (V2-A03 Q1). Gmail sign-in needs nothing: people already register on the store with their own email, so
  AlAsmaPro V2-35 is Dropped.
- Everything else is open: which books, several authors, price per copy, `BasicExpenses`, the email of a deleted
  account, a store author with no store account, a store email matching an Admin account, texts, timing. Each
  question is asked once, with options and a recommendation, in the task it belongs to
  ([integration.md § Open questions](integration.md#open-questions); the [Now](tasks/README.md#now) table shows what
  each task waits on). No business rule here changes until Ziad answers them there.

## Notion vs code

The code wins; each row is a fact today.

| # | Notion says | Code does |
| --- | --- | --- |
| 1 | PRD/ERD: `TotalAmount = SalePrice × Quantity − BasicExpenses`, negative → warning | `max(0, (SalePrice − BasicExpenses) × Quantity)`, expenses per copy, clamped, no warning |
| 2 | PRD: author net profit = total sales − `BasicFees` | Also subtracts the author's operations |
| 3 | Calculation page: «المجموع» column shows `SalePrice × Quantity` | Tables show stored `TotalAmount` (net) |
| 4 | ERD: `Sale.AuthorId` required FK | `AuthorId` nullable |
| 5 | ERD/PRD: tables Authors and Sales only | Also Operations, and `CreatedById`/`CreatedByName` on sales and operations |
| 6 | PRD/Folder Structure: Bootstrap; JS only for the countdown (`countdown.js`) | Plain CSS tokens + one `app.js` (theme, overlays, picker, live totals, countdown); Bootstrap removed |
| 7 | Design handoff: Tailwind via CDN, components in `Views/Shared/Components/` | Plain CSS, partials in `Views/Shared/` |
| 8 | Folder Structure: `NotFound`/`Forbidden` views; `appsettings.json` holds connection string and SuperAdmin | One `Error.cshtml` via `ErrorController`; secrets from User Secrets / environment variables |
| 9 | PRD: Admin manages sales (and authors per the inventory page) | Admin views authors, adds/edits sales and operations; delete, bulk edit and author CRUD are SuperAdmin-only |
| 10 | Code Review: operations final profit = net revenue − operations | gross sales − (operations + sales expenses) |
| 11 | Prompts page: migrate after the seeder | Migrate runs before the seeder |
| 12 | README roadmap: Excel export (not ticked) | Not built; Word (`.doc` HTML) and PDF only |
| 13 | Home: SuperAdmin dashboard = Admins + statistics | SuperAdmin sees the Admin dashboard; Admins live on their own page; `GetSuperAdminDashboardAsync` unused |
| 14 | Code Review P1.4: AccountController should not use `AppDbContext` | Still uses it directly; bulk edit logic sits in `SaleController`, not a service |
| 15 | Phase 1: `SaleDate` default set in C# | DB default `GETUTCDATE()` + DTO default; no date input; edit keeps the date |
| 16 | Handoff: dark mode in deep green | Dark mode later changed to a graphite palette (`fbe2fed`) |

## Sources

Notion PRD (2026-03-07), Calculation methods (2026-04-10), Code Review (2026-04-04), Prompts (2026-04-05), inventory
+ plan (2026-09/10), Home; root `README.md`; `docs/design/HANDOFF.md`; the code (`Services/`, `Areas/`, `Models/`).

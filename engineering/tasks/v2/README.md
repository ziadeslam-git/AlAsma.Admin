# V2 · الربط مع المتجر (Store integration)

Status: Proposed (2026-12-14) · 0/10 Done (7 Blocked, 2 Ready, 1 To Do)

Goal: the admin and the online store (AlAsmaPro backend + alasma-web frontend) become one system for sales and authors,
as Ziad asked on 2026-12-14:

| ID  | Requirement                                                                                                                                     | Ziad's words                                                                                                                                                                                                                                                                                                                                                                                                                                   |
| --- | ----------------------------------------------------------------------------------------------------------------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| R1  | Every store sale is recorded in the admin's sales records.                                                                                      | «المبيعات اللي تحصل على المتجر وكده تتسجل في الاسم ادمن … في السجلات بتاع الادمن»                                                                                                                                                                                                                                                                                                                                                              |
| R2  | A store sale is marked as coming from the store; exhibition sales stay entered by hand.                                                         | «المبيعات اللي هتبقى من المتجر هيتكتب قصادها من المتجر … المبيعات اللي من المعرض كده كده هي بتتحدد من قلب الادمن»                                                                                                                                                                                                                                                                                                                              |
| R3  | The sale is credited to its author.                                                                                                             | «وبرضه تتسجل للمؤلف في الجزئية ديت»                                                                                                                                                                                                                                                                                                                                                                                                            |
| R4  | Authors who have a store account exist in the admin.                                                                                            | «المؤلف اللي هيتعمل له حساب على الاسم ادمن اللي معمولين على المتجر يبقوا موجودين في الاسم ادمن»                                                                                                                                                                                                                                                                                                                                                |
| R5  | Identity differs: the store and the admin create author accounts differently.                                                                   | «في شوية تعديلات كده في فكرة الايدنتيتي … هناك في تسجيل بالجيميل … في الاسماء ادمن مفيش الكلام ده، احنا اللي بنعمل الحسابات بايدينا»                                                                                                                                                                                                                                                                                                           |
| R6  | The backend gets new columns (the source of a sale).                                                                                            | «والباك اند ان في خانات هتبقى زيادة»                                                                                                                                                                                                                                                                                                                                                                                                           |
| R7  | The admin's MVC views change to show the new data.                                                                                              | «من ناحية الفرونت اند او من ناحية الفيو بقى، طالما احنا شغالين على الام في سي»                                                                                                                                                                                                                                                                                                                                                                 |
| R8  | Tasks live in the admin; the store side goes to V2 of AlAsmaPro and alasma-web.                                                                 | «هتبقى موجودة في الاسماء ادمن … وهنضيف برضو التاسكات ديت لفيرجن 2 في الاسماء برو … والاسماء ويب»                                                                                                                                                                                                                                                                                                                                               |
| R9  | Store admins and authors appear in the admin because SuperAdmin creates their admin accounts by hand with the same email they use on the store. | 16:57 «احنا عندنا في أدمن احنا معينين أدمن في الاسم أدمن والاسم برو … فأنا عايز اللي يكون عنده إيميل هنا الإيميل يتكريت هنا برضو … يعني الناس اللي متعينين ادمن في المتجر يظهروا في الاسم ادمن. الناس المؤلفين هكذا الامر»؛ 17:50 «ان الادمن اللي هو بيشتغل على السيستم بتاع الاسم ادمن، هو احنا اللي بنكريته واحنا اللي بنكريت المؤلفين … اما على المتجر انت فيك اصلا تكريت بالجيميل، وانا اديك رول ان انت تبقى ادمن … او اسيبك ككاستمر عادي» |

## Where the architecture lives

[`engineering/integration.md`](../../integration.md): the two systems today, the target picture, the
[Contract](../../integration.md#contract) (the only data that crosses), the
[mapping of a store line to an admin sale](../../integration.md#mapping-a-store-line-to-an-admin-sale) and
[authors and identity](../../integration.md#authors-and-identity).

Every open question lives in the `## Open Questions` of the one task it belongs to, with its options, the recommendation
(or why there is none) and `-> Answer: unanswered (Ziad)`. Another task that needs the answer does not ask it again: it
names it under `## Blockers` ("waits on V2-A07 Q2", or "waits on AlAsmaPro V2-33" for a store-side question) and stays
Blocked until Ziad's answer is written in the home task with its date. The [Now](../README.md#now) table shows what each
task waits on.

## Phases, no weeks

Ziad, 2026-12-14: «ما فيهوش اسابيع عشان تاسكاته مش كبيرة». So there are no week folders: the ten tasks are split into
six phases, one folder each, and each folder's README gives the goal, the order of its tasks, its link to the twin tasks
in AlAsmaPro and the phase acceptance. Task IDs `V2-A01`–`V2-A10` are repo-wide and never renumbered.

| Phase                                 | Folder                                                         | Tasks                  | Status             |
| ------------------------------------- | -------------------------------------------------------------- | ---------------------- | ------------------ |
| 1 · أساس الاختبارات (Test foundation) | [phase-01-test-foundation](phase-01-test-foundation/README.md) | V2-A01                 | Blocked · 0/1 Done |
| 2 · مصدر البيع (Sale source)          | [phase-02-sale-source](phase-02-sale-source/README.md)         | V2-A02, V2-A03, V2-A04 | Ready · 0/3 Done   |
| 3 · ربط المؤلف (Author link)          | [phase-03-author-link](phase-03-author-link/README.md)         | V2-A05                 | Ready · 0/1 Done   |
| 4 · عميل المتجر (Store client)        | [phase-04-store-client](phase-04-store-client/README.md)       | V2-A06                 | Blocked · 0/1 Done |
| 5 · مزامنة المتجر (Store sync)        | [phase-05-store-sync](phase-05-store-sync/README.md)           | V2-A07, V2-A08, V2-A09 | Blocked · 0/3 Done |
| 6 · توقيت مصر (Egypt time)            | [phase-06-egypt-time](phase-06-egypt-time/README.md)           | V2-A10                 | To Do · 0/1 Done   |

## Order of work

From [integration.md § Order of work](../../integration.md#order-of-work):

1. Ziad answers the open questions in each task (the [Now](../README.md#now) table names them) and in the AlAsmaPro twin
   tasks.
2. Store: AlAsmaPro V2-32 → V2-33, V2-34 (the contract exists and can be called).
3. Admin: Phase 1 (V2-A01, tests) and Phase 2 (V2-A02 → V2-A03 → V2-A04): the admin can hold and show store rows; still
   empty.
4. Admin: Phase 3 (V2-A05) → Phase 4 (V2-A06) → V2-A07 in Phase 5: accounts carry the store email and SuperAdmin sees
   which store authors have one.
5. Admin: V2-A08 → V2-A09 in Phase 5 (sales flow), then Phase 6 (V2-A10).
6. One run against a copy of production data before the first real run; the owner runs production migrations and
   switches `StoreIntegration:Enabled` on.

## Twin tasks on the store side

The store side is tracked in the AlAsmaPro repo (`engineering/tasks/v2/`) and the alasma-web repo
(`engineering/tasks/v2/`), not here:

- AlAsmaPro V2-32: `IntegrationKey` authentication scheme and policy for the admin client (needed by V2-A06, Phase 4).
- AlAsmaPro V2-33: Feed 1, delivered sales lines with the store's rules applied (delivered or confirmed, which books,
  several authors on one book, price per copy; those open questions live in V2-33). Needed by V2-A08 (Phase 5) and by
  the examples of V2-A01 (Phase 1).
- AlAsmaPro V2-34: Feed 2, store authors with their account `email`, the matching key (needed by V2-A07 and V2-A08,
  Phase 5).
- AlAsmaPro V2-35 and alasma-web V2-F35 (Google sign-in): Dropped. The store already registers people with their own
  email (register, confirm-email, login), so there is no Google sign-in to build; the admin matches that email.

## Tasks

| ID                                                                | Task                                                                                   | Phase | Depends on                                                       | Status  |
| ----------------------------------------------------------------- | -------------------------------------------------------------------------------------- | ----- | ---------------------------------------------------------------- | ------- |
| [V2-A01](phase-01-test-foundation/V2-A01-first-test-project.md)   | أول مشروع اختبارات (mapping + idempotent insert)                                       | 1     | —                                                                | Blocked |
| [V2-A02](phase-02-sale-source/V2-A02-sale-source-external-ref.md) | مصدر البيع ومرجع المتجر (`Sale.Source` + `ExternalRef`)                                | 2     | —                                                                | Ready   |
| [V2-A03](phase-02-sale-source/V2-A03-store-sales-read-only.md)    | مبيعات المتجر للقراءة فقط (no Edit, no Delete, skipped by bulk edit)                   | 2     | V2-A02                                                           | Blocked |
| [V2-A04](phase-02-sale-source/V2-A04-source-in-views-reports.md)  | المصدر في الشاشات والتقارير (column, filter, exports, dashboard split)                 | 2     | V2-A02                                                           | Blocked |
| [V2-A05](phase-03-author-link/V2-A05-author-email-column.md)      | إيميل الحساب (`Author.Email`، نفس إيميل المتجر)                                        | 3     | —                                                                | Ready   |
| [V2-A06](phase-04-store-client/V2-A06-store-client-settings.md)   | عميل المتجر والإعدادات (typed `HttpClient`, `StoreIntegration` settings, health check) | 4     | AlAsmaPro V2-32                                                  | Blocked |
| [V2-A07](phase-05-store-sync/V2-A07-store-authors-email-match.md) | مؤلفو المتجر بالإيميل (Feed 2 list, matched by email, SuperAdmin)                      | 5     | V2-A05, V2-A06, AlAsmaPro V2-34                                  | Blocked |
| [V2-A08](phase-05-store-sync/V2-A08-store-sales-sync-worker.md)   | عامل مزامنة المبيعات (hosted worker, Feed 1, unmapped lines, cursor)                   | 5     | V2-A02, V2-A05, V2-A06, V2-A01, AlAsmaPro V2-33, AlAsmaPro V2-34 | Blocked |
| [V2-A09](phase-05-store-sync/V2-A09-store-sync-status-page.md)    | صفحة حالة المزامنة (last run, errors, unmapped, run now)                               | 5     | V2-A08                                                           | Blocked |
| [V2-A10](phase-06-egypt-time/V2-A10-egypt-time-display.md)        | عرض التواريخ بتوقيت مصر                                                                | 6     | —                                                                | To Do   |

Every status change updates this table, the row in the phase README and the [Now](../README.md#now) table in the same
change ([task workflow](../../claude-skills/rules/task-workflow.md)).

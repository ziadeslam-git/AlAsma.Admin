# V2 · الربط مع المتجر (Store integration)
Status: Proposed (2026-12-14) · 0/10 Done · no task is Ready until Ziad answers D1–D12

Goal: the admin and the online store (AlAsmaPro backend + alasma-web frontend) become one system for sales and
authors, as Ziad asked on 2026-12-14:

| ID | Requirement | Ziad's words |
| --- | --- | --- |
| R1 | Every store sale is recorded in the admin's sales records. | «المبيعات اللي تحصل على المتجر وكده تتسجل في الاسم ادمن … في السجلات بتاع الادمن» |
| R2 | A store sale is marked as coming from the store; exhibition sales stay entered by hand. | «المبيعات اللي هتبقى من المتجر هيتكتب قصادها من المتجر … المبيعات اللي من المعرض كده كده هي بتتحدد من قلب الادمن» |
| R3 | The sale is credited to its author. | «وبرضه تتسجل للمؤلف في الجزئية ديت» |
| R4 | Authors who have a store account exist in the admin. | «المؤلف اللي هيتعمل له حساب على الاسم ادمن اللي معمولين على المتجر يبقوا موجودين في الاسم ادمن» |
| R5 | Identity differs: the store and the admin create author accounts differently. | «في شوية تعديلات كده في فكرة الايدنتيتي … هناك في تسجيل بالجيميل … في الاسماء ادمن مفيش الكلام ده، احنا اللي بنعمل الحسابات بايدينا» |
| R6 | The backend gets new columns (the source of a sale). | «والباك اند ان في خانات هتبقى زيادة» |
| R7 | The admin's MVC views change to show the new data. | «من ناحية الفرونت اند او من ناحية الفيو بقى، طالما احنا شغالين على الام في سي» |
| R8 | Tasks live in the admin; the store side goes to V2 of AlAsmaPro and alasma-web. | «هتبقى موجودة في الاسماء ادمن … وهنضيف برضو التاسكات ديت لفيرجن 2 في الاسماء برو … والاسماء ويب» |

## Where the architecture lives

[`engineering/integration.md`](../../integration.md): the two systems today, the target picture, the
[Contract](../../integration.md#contract) (the only data that crosses), the
[mapping of a store line to an admin sale](../../integration.md#mapping-a-store-line-to-an-admin-sale),
[authors and identity](../../integration.md#authors-and-identity) and the
[owner decisions D1–D12](../../integration.md#owner-decisions). A task here never restates a decision; it names the
D-id and stays Blocked until Ziad's answer is written there with its date.

## No weeks

Ziad, 2026-12-14: «ما فيهوش اسابيع عشان تاسكاته مش كبيرة». This work is one flat list of tasks (`T001`–`T010`) in
this folder, not weeks or phases.

## Order of work

From [integration.md § Order of work](../../integration.md#order-of-work):

1. Owner answers D1–D12.
2. Store: V2-32 → V2-33, V2-34 (the contract exists and can be called).
3. Admin: T010 (tests) and T001 → T002 → T003 (the admin can hold and show store rows; still empty).
4. Admin: T004 → T005 → T007 (authors linked).
5. Admin: T006 → T008 (sales flow), then T009.
6. One run against a copy of production data before the first real run; the owner runs production migrations and
   switches `StoreIntegration:Enabled` on.

## Twin tasks on the store side

The store side is tracked in the AlAsmaPro repo (`engineering/tasks/v2/`) and the alasma-web repo
(`engineering/tasks/v2/`), not here:

- AlAsmaPro V2-32: `IntegrationKey` authentication scheme and policy for the admin client (needed by T005).
- AlAsmaPro V2-33: Feed 1, delivered sales lines with D3/D4/D5 applied (needed by T006).
- AlAsmaPro V2-34: Feed 2, store authors (needed by T007).
- AlAsmaPro V2-35: Google (Gmail) sign-in, only if D9 says yes (no admin task; the admin links by `StoreAuthorId`).
- alasma-web V2-F35: Google sign-in button and callback, only if D9 says yes (no admin task).

## Tasks

| ID | Task | Depends on | Decisions (D-ids) | Status |
| --- | --- | --- | --- | --- |
| [T001](T001-sale-source-external-ref.md) | مصدر البيع ومرجع المتجر (`Sale.Source` + `ExternalRef`) | — | — (schema approval, Q1) | Blocked |
| [T002](T002-store-sales-read-only.md) | مبيعات المتجر للقراءة فقط (no Edit, no Delete, skipped by bulk edit) | T001 | D10 | Blocked |
| [T003](T003-source-in-views-reports.md) | المصدر في الشاشات والتقارير (column, filter, exports, dashboard split) | T001 | — (labels and split, Q1–Q2) | Blocked |
| [T004](T004-author-store-link-column.md) | ربط المؤلف بالمتجر (`Author.StoreAuthorId`, optional `Email`) | — | D7, D8 | Blocked |
| [T005](T005-store-client-settings.md) | عميل المتجر والإعدادات (typed `HttpClient`, `StoreIntegration` settings, health check) | AlAsmaPro V2-32 | D1, D12 | Blocked |
| [T006](T006-store-sales-sync-worker.md) | عامل مزامنة المبيعات (hosted worker, Feed 1, unmapped lines, cursor) | T001, T004, T005, T010, AlAsmaPro V2-33 | D1, D2, D3, D4, D5, D6, D11, D12 | Blocked |
| [T007](T007-store-authors-link-page.md) | ربط مؤلفي المتجر (Feed 2 list, link or create, SuperAdmin) | T004, T005, AlAsmaPro V2-34 | D7, D8 | Blocked |
| [T008](T008-store-sync-status-page.md) | صفحة حالة المزامنة (last run, errors, unmapped, run now) | T006 | D1, D12 | Blocked |
| [T009](T009-egypt-time-display.md) | عرض التواريخ بتوقيت مصر | — | — | To Do |
| [T010](T010-first-test-project.md) | أول مشروع اختبارات (mapping + idempotent insert) | — | D4, D5, D6, D11 (+ owner adds a test project, Q1) | Blocked |

Every status change updates this table and the [Now](../README.md#now) table in the same change
([task workflow](../../claude-skills/rules/task-workflow.md)).

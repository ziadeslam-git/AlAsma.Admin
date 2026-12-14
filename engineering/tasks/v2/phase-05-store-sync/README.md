# Phase 5 · مزامنة المتجر (Store sync)

Status: Blocked · 0/3 Done

## Goal

مؤلفين المتجر ومبيعاته بيوصلوا الأدمن:

1. صفحة SuperAdmin لمؤلفين المتجر (Feed 2): ربط بمؤلف أدمن موجود أو إنشاء مؤلف جديد بالفورم الموجود.
2. worker في الخلفية بيقرا Feed 1 من cursor محفوظ، يحوّل كل سطر لـ `Sale` (`Source = Store`، `ExternalRef = lineKey`)،
   يحفظ كل صفحة في transaction واحدة، والسطور اللي مؤلفها مش مربوط تستنى في `StoreSyncUnmapped`.
3. صفحة SuperAdmin لحالة المزامنة: آخر تشغيل، آخر نجاح، آخر خطأ، السطور المستنية، و"شغّل دلوقتي".

المتطلب: Phase 1 و 2 و 3 و 4 Done، والمهام التوأم AlAsmaPro V2-33 و V2-34 Done؛ Ziad يجاوب
[V2-A07](V2-A07-store-authors-link-page.md) Q1–Q2 و [V2-A08](V2-A08-store-sales-sync-worker.md) Q1–Q6 وأسئلة AlAsmaPro
V2-33.

بعد Phase 5: المبيعات بتمشي من المتجر للأدمن. بعد تشغيل واحد على نسخة من بيانات الإنتاج، Ziad بيطبّق الـ migrations
ويفتح `StoreIntegration:Enabled` (step 6) — وبعدها [Phase 6](../phase-06-egypt-time/README.md).

## How this phase runs

- الترتيب: V2-A07 (ربط المؤلفين، آخر step 4 في [ترتيب الشغل](../../../integration.md#order-of-work)) → V2-A08 (الـ
  worker) → V2-A09 (صفحة الحالة) (step 5).
- الربط مع AlAsmaPro: V2-A07 ↔ AlAsmaPro V2-34 (Feed 2)؛ V2-A08 ↔ AlAsmaPro V2-33 (Feed 1 بقواعده: أنهي كتب، أكتر من
  مؤلف للكتاب، سعر النسخة — الأسئلة دي عايشة هناك). V2-A09 مالهاش توأم.
- السطور بتتكتب بالـ worker بس ([integration contract rule](../../../claude-skills/rules/integration-contract.md))؛ الـ
  insert ما بيتكررش بفضل `ExternalRef` الـ unique.
- قبل أول تشغيل حقيقي: اختبارات V2-A01 ([Phase 1](../phase-01-test-foundation/README.md)) بتنجح، وتشغيل واحد على نسخة من
  بيانات الإنتاج (Ziad).

## Tasks

| ID                                          | Task                                                                 | Depends on                                      | Status  |
| ------------------------------------------- | -------------------------------------------------------------------- | ----------------------------------------------- | ------- |
| [V2-A07](V2-A07-store-authors-link-page.md) | ربط مؤلفي المتجر (Feed 2 list, link or create, SuperAdmin)           | V2-A05, V2-A06, AlAsmaPro V2-34                 | Blocked |
| [V2-A08](V2-A08-store-sales-sync-worker.md) | عامل مزامنة المبيعات (hosted worker, Feed 1, unmapped lines, cursor) | V2-A02, V2-A05, V2-A06, V2-A01, AlAsmaPro V2-33 | Blocked |
| [V2-A09](V2-A09-store-sync-status-page.md)  | صفحة حالة المزامنة (last run, errors, unmapped, run now)             | V2-A08                                          | Blocked |

## Phase acceptance

- [ ] SuperAdmin بيشوف كل مؤلف في Feed 2 بحالته (مربوط / مش مربوط) ويقدر يربط أو ينشئ؛ ربط مكرر مرفوض برسالة عربي؛ Admin
      و Author → AccessDenied
- [ ] تشغيل واحد بيدخّل `Sale` لكل سطر مؤلفه مربوط بكل عمود زي § Mapping؛ تشغيل تاني بنفس الـ feed ما بيدخلش حاجة
- [ ] سطر مؤلفه مش مربوط بيروح `StoreSyncUnmapped`، وبعد الربط بيتنقل لـ `Sales` في التشغيل اللي بعده
- [ ] فشل في نص صفحة → مفيش صف من الصفحة والـ cursor ما اتغيرش؛ `LastError` فيه الـ status code من غير المفتاح
- [ ] صفحة الحالة بتعرض آخر تشغيل وآخر نجاح وآخر خطأ والسطور المستنية (10 في الصفحة)؛ "شغّل دلوقتي" ما بيبدأش تشغيل تاني
      فوق تشغيل شغال
- [ ] `StoreIntegration:Enabled` مقفول → مفيش نداء للمتجر، والصفحة بتقول كده
- [ ] الـ migration بيضيف الجدولين والـ index بس؛ `Data/schema.sql` و [ERD](../../../ERD.md) متحدّثين؛ migration الإنتاج
      خطوة Ziad
- [ ] تشغيل على نسخة من بيانات الإنتاج، والمجاميع مطابقة لتقرير المتجر (Ziad)
- [ ] `dotnet build AlAsma.Admin/AlAsma.Admin.csproj`: 0 errors، مفيش warnings جديدة؛ فحص يدوي للصفحتين كـ SuperAdmin،
      موبايل ولابتوب، light و dark

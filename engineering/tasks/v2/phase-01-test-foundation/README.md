# Phase 1 · أساس الاختبارات (Test foundation)

Status: Blocked · 0/1 Done

## Goal

أول مشروع اختبارات في الـ solution، قبل أي سطر من الربط مع المتجر:

1. مشروع اختبارات جديد مضاف لـ `AlAsma.Admin.slnx`، بيشتغل بـ `dotnet test`.
2. اختبارات معادلة الفلوس اللي شغالة النهارده (`TotalAmount = max(0, (SalePrice − BasicExpenses) × Quantity)`).
3. اختبارات بأمثلة ثابتة لتحويل سطر المتجر لـ `Sale` وللـ insert اللي ما بيتكررش (idempotent)، بتنجح لما V2-A02 و V2-A08
   يخلصوا.

المتطلب: مفيش Phase قبلها؛ Ziad يوافق على مشروع الاختبارات ويختار الـ framework وقاعدة بيانات الاختبار
([V2-A01](V2-A01-first-test-project.md) Q1–Q3).

بعد Phase 1: قواعد الفلوس متغطية بأمثلة ثابتة قبل أول تشغيل حقيقي — جاهزين لـ
[Phase 5](../phase-05-store-sync/README.md) (المزامنة).

## How this phase runs

- مهمة واحدة: V2-A01. هي أول خطوة للأدمن في [ترتيب الشغل](../../../integration.md#order-of-work) (step 3)، جنب
  [Phase 2](../phase-02-sale-source/README.md).
- الاختبارات اللي محتاجة كود من Phase 2 و Phase 5 بتتكتب دلوقتي كأمثلة ثابتة، وبتنجح لما V2-A02 و V2-A08 يبقوا Done.
  المتجر في الاختبارات fake `IStoreClient` (الـ interface من V2-A06)؛ مفيش اختبار بينادي الشبكة.
- الربط مع AlAsmaPro: أمثلة الفلوس (أكتر من مؤلف للكتاب، سعر النسخة) هي نفس أرقام المهمة التوأم AlAsmaPro V2-33، عشان
  الريبوين يختبروا نفس السطور. الأمثلة دي مستنية أسئلة AlAsmaPro V2-33 و
  [V2-A08 Q5](../phase-05-store-sync/V2-A08-store-sales-sync-worker.md) و
  [V2-A04 Q1](../phase-02-sale-source/V2-A04-source-in-views-reports.md).

## Tasks

| ID                                     | Task                                             | Depends on | Status  |
| -------------------------------------- | ------------------------------------------------ | ---------- | ------- |
| [V2-A01](V2-A01-first-test-project.md) | أول مشروع اختبارات (mapping + idempotent insert) | —          | Blocked |

## Phase acceptance

- [ ] `dotnet test` على الـ solution بيبني ويشغّل مشروع الاختبارات؛ اختبارات معادلة الفلوس بتنجح على كود النهارده
- [ ] كل صف في [§ Mapping](../../../integration.md#mapping-a-store-line-to-an-admin-sale) له اختبار بمثال ثابت، بإجابات
      Ziad (AlAsmaPro V2-33، V2-A08 Q5، V2-A04 Q1)
- [ ] اختبارات الـ idempotency بتثبت: نفس `lineKey` مرتين → صف واحد؛ سطر unmapped بيتنقل بعد الربط؛ صفحة فاشلة → مفيش
      صفوف والـ cursor ما اتغيرش
- [ ] مفيش اختبار محتاج الشبكة أو قاعدة بيانات الإنتاج أو secret
- [ ] `dotnet build AlAsma.Admin/AlAsma.Admin.csproj`: 0 errors، مفيش warnings جديدة؛ فحص الـ packages الضعيفة نضيف
      للمشروعين
- [ ] testing.md و conventions.md و TRD و tasks/README.md بيوصفوا مشروع الاختبارات والأمر

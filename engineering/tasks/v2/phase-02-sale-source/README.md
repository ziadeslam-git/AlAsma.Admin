# Phase 2 · مصدر البيع (Sale source)

Status: Blocked · 0/3 Done

## Goal

كل `Sale` يعرف جه منين، والأدمن يقدر يشيل صفوف المتجر ويعرضها:

1. `Sale.Source` (Manual / Store) و `Sale.ExternalRef` (unique لما يتحط) في migration إضافي واحد.
2. صفوف المتجر للقراءة بس: مفيش Edit ولا Delete، والـ bulk edit بيتخطاها.
3. المصدر في الشاشات والتقارير: عمود وفلتر في المبيعات وتقرير المؤلف ولوحة المؤلف، في تصدير Word و PDF، وتقسيم لوحة
   الأدمن حسب المصدر.

المتطلب: مفيش Phase قبلها في الكود؛ Ziad يجاوب [V2-A02](V2-A02-sale-source-external-ref.md) Q1 (الموافقة على الـ schema)
و [V2-A03](V2-A03-store-sales-read-only.md) Q1 (قراءة بس ولا تعديل) و [V2-A04](V2-A04-source-in-views-reports.md) Q1–Q2
(نص صفوف المتجر، تقسيم اللوحة).

بعد Phase 2: الأدمن جاهز يشيل ويعرض صفوف المتجر (لسه فاضية) — جاهزين لـ [Phase 5](../phase-05-store-sync/README.md)
(المزامنة).

## How this phase runs

- الترتيب: V2-A02 الأول (العمودين والـ migration)، بعدها V2-A03 و V2-A04 (الاتنين معتمدين على V2-A02). ده step 3 في
  [ترتيب الشغل](../../../integration.md#order-of-work)، مع [Phase 1](../phase-01-test-foundation/README.md).
- الـ migration إضافي بس؛ تطبيقه على الإنتاج خطوة Ziad ([repo safety](../../../claude-skills/rules/repo-safety.md)).
- مفيش مهمة توأم في AlAsmaPro للـ Phase دي: الأعمدة في الأدمن بس. `ExternalRef` بياخد `lineKey` من Feed 1 (AlAsmaPro
  V2-33)، والنص اللي بيتكتب على صف المتجر (V2-A04 Q1) هو اللي V2-A08 بيكتبه في Phase 5.

## Tasks

| ID                                           | Task                                                                   | Depends on | Status  |
| -------------------------------------------- | ---------------------------------------------------------------------- | ---------- | ------- |
| [V2-A02](V2-A02-sale-source-external-ref.md) | مصدر البيع ومرجع المتجر (`Sale.Source` + `ExternalRef`)                | —          | Blocked |
| [V2-A03](V2-A03-store-sales-read-only.md)    | مبيعات المتجر للقراءة فقط (no Edit, no Delete, skipped by bulk edit)   | V2-A02     | Blocked |
| [V2-A04](V2-A04-source-in-views-reports.md)  | المصدر في الشاشات والتقارير (column, filter, exports, dashboard split) | V2-A02     | Blocked |

## Phase acceptance

- [ ] `Sales.Source` (tinyint، NOT NULL، default 1) و `Sales.ExternalRef` (nvarchar(100)، NULL) والـ unique filtered
      index في migration إضافي واحد؛ كل الصفوف القديمة `Source = Manual`
- [ ] صفين بنفس `ExternalRef` غير null ما ينفعش يتحفظوا؛ صفوف كتير بـ `ExternalRef = NULL` تنفع
- [ ] `Data/schema.sql` و [ERD](../../../ERD.md) متحدّثين؛ migration الإنتاج مكتوب كخطوة Ziad
- [ ] صف من المتجر: مفيش زرار تعديل أو حذف، والـ POST للتعديل أو الحذف مرفوض برسالة عربي والصف زي ما هو
- [ ] الـ bulk edit بيغيّر الصفوف اليدوية بس، والرسالة بتعدّها هي بس
- [ ] المصدر ظاهر في `/Admin/Sale` و `/Admin/Sale/ByAuthor/{id}` و `/Author/Dashboard` وفي تصدير Word و PDF؛ الفلتر
      بيغيّر الكروت والعدد والـ paging بيحافظ عليه
- [ ] `/Admin/Dashboard` بيعرض التقسيم المتفق عليه في V2-A04 Q2، والمجاميع مع بعض = مجاميع النهارده
- [ ] `dotnet build AlAsma.Admin/AlAsma.Admin.csproj`: 0 errors، مفيش warnings جديدة؛ فحص يدوي لكل صفحة بكل role، موبايل
      ولابتوب، light و dark

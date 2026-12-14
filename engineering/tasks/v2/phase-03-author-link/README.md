# Phase 3 · ربط المؤلف (Author link)

Status: Blocked · 0/1 Done

## Goal

مؤلف الأدمن يقدر يتربط بمؤلف المتجر:

1. `Author.StoreAuthorId` (nullable، unique لما يتحط) — الربط الوحيد بين النظامين؛ المتجر ما بيشيلش id الأدمن.
2. `Author.Email` بس لو Ziad سمح ([V2-A05](V2-A05-author-store-link-column.md) Q1).

المتطلب: مفيش Phase قبلها في الكود؛ Ziad يجاوب V2-A05 Q1–Q3 (الإيميل، المؤلف المحذوف، الموافقة على الـ schema) و
[V2-A07 Q1](../phase-05-store-sync/V2-A07-store-authors-link-page.md) (إزاي مؤلف المتجر يدخل الأدمن).

بعد Phase 3: العمود موجود (لسه فاضي) — جاهزين لصفحة ربط مؤلفي المتجر في [Phase 5](../phase-05-store-sync/README.md).

## How this phase runs

- مهمة واحدة: V2-A05. أول step 4 في [ترتيب الشغل](../../../integration.md#order-of-work): V2-A05 → V2-A06
  ([Phase 4](../phase-04-store-client/README.md)) → V2-A07.
- المهمة دي بتضيف العمود والـ index بس؛ الصفحة اللي بتكتب العمود هي V2-A07. Login الأدمن ما بيتغيرش (Code + password)،
  والحسابات لسه بتتعمل بالإيد («احنا اللي بنعمل الحسابات بايدينا»).
- الربط مع AlAsmaPro: القيمة هي `storeAuthorId` من Feed 2 (AlAsmaPro V2-34). تسجيل الدخول بالجيميل على المتجر (AlAsmaPro
  V2-35، alasma-web V2-F35) ما بيغيرش حاجة هنا: الأدمن بيربط بـ `StoreAuthorId`.

## Tasks

| ID                                           | Task                                                          | Depends on | Status  |
| -------------------------------------------- | ------------------------------------------------------------- | ---------- | ------- |
| [V2-A05](V2-A05-author-store-link-column.md) | ربط المؤلف بالمتجر (`Author.StoreAuthorId`, optional `Email`) | —          | Blocked |

## Phase acceptance

- [ ] `Author.StoreAuthorId` (و `Email` بس لو V2-A05 Q1 = yes) موجود؛ `dotnet ef migrations has-pending-model-changes`
      مفيش تغييرات
- [ ] الـ migration بيضيف العمود والـ unique filtered index بس؛ كل المؤلفين القدام `StoreAuthorId = NULL`
- [ ] مؤلفين بنفس `StoreAuthorId` غير null ما ينفعش يتحفظوا؛ كتير بـ NULL ينفع
- [ ] `Data/schema.sql` و [ERD](../../../ERD.md) متحدّثين؛ migration الإنتاج مكتوب كخطوة Ziad
- [ ] login و `/Admin/Author` والإنشاء والتعديل و `/SuperAdmin/AdminManagement` شغالين زي الأول (SuperAdmin، Admin،
      Author؛ موبايل ولابتوب؛ light و dark)
- [ ] `dotnet build AlAsma.Admin/AlAsma.Admin.csproj`: 0 errors، مفيش warnings جديدة

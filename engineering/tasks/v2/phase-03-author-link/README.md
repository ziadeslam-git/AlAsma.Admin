# Phase 3 · ربط المؤلف (Author link)

Status: Ready · 0/1 Done

## Goal

حساب الأدمن يبقى ليه نفس إيميل الشخص على المتجر:

1. `Author.Email` (nullable، unique لما يتحط، من غير فرق بين الحروف الكبيرة والصغيرة) — الربط الوحيد بين النظامين؛
   المتجر ما بيشيلش أي id من الأدمن.
2. SuperAdmin بيكتب الإيميل بإيده في فورم الإنشاء والتعديل الموجودين، لحسابات Admin و Author، وهو نفس الإيميل اللي الشخص
   مسجل بيه على المتجر (R9؛ Ziad 18:23: «أعمله باليد بنفس الإيميل»).

المتطلب: مفيش Phase قبلها في الكود، وأسئلة [V2-A05](V2-A05-author-email-column.md) اتجاوبت كلها: الأدمن بيشيل الإيميل
(Q1)، الحساب المحذوف إيميله يفضل محجوز (Q2)، و Ziad وافق على الـ schema (Q3، 2026-12-15).

بعد Phase 3: الإيميل بيتكتب في الحسابات — جاهزين لصفحة مؤلفي المتجر بالإيميل في
[Phase 5](../phase-05-store-sync/README.md).

## How this phase runs

- مهمة واحدة: V2-A05. أول step 4 في [ترتيب الشغل](../../../integration.md#order-of-work): V2-A05 → V2-A06
  ([Phase 4](../phase-04-store-client/README.md)) → V2-A07.
- المهمة دي بتضيف العمود والـ index وخانة الإيميل في الفورم الموجود. Login الأدمن ما بيتغيرش (Code + password)،
  والحسابات لسه بتتعمل بالإيد («احنا اللي بنعمل الحسابات بايدينا»)؛ مفيش حاجة بتعمل حساب لوحدها.
- الربط مع AlAsmaPro: Feed 2 (AlAsmaPro V2-34) بيبعت `email` بتاع حساب المؤلف على المتجر دايماً، والأدمن بيطابقه مع
  `Author.Email`. التسجيل بالجيميل على المتجر موجود أصلاً (تسجيل بالإيميل وكلمة السر وتأكيد الإيميل)، فمفيش Google
  sign-in يتبني (AlAsmaPro V2-35 و alasma-web V2-F35 بقوا Dropped).

## Tasks

| ID                                      | Task                                            | Depends on | Status  |
| --------------------------------------- | ----------------------------------------------- | ---------- | ------- |
| [V2-A05](V2-A05-author-email-column.md) | إيميل الحساب (`Author.Email`، نفس إيميل المتجر) | —          | Ready   |

## Phase acceptance

- [ ] `Author.Email` موجود؛ `dotnet ef migrations has-pending-model-changes` مفيش تغييرات
- [ ] الـ migration بيضيف العمود والـ unique filtered index بس؛ كل الحسابات القديمة `Email = NULL`
- [ ] SuperAdmin بيكتب الإيميل في فورم إنشاء وتعديل المؤلف والأدمن؛ نفس الإيميل (بأي حروف) على حسابين مرفوض برسالة عربي؛
      حسابات كتير من غير إيميل ينفع
- [ ] `Data/schema.sql` و [ERD](../../../ERD.md) متحدّثين؛ migration الإنتاج مكتوب كخطوة Ziad
- [ ] login و `/Admin/Author` والإنشاء والتعديل و `/SuperAdmin/AdminManagement` شغالين زي الأول (SuperAdmin، Admin،
      Author؛ موبايل ولابتوب؛ light و dark)
- [ ] `dotnet build AlAsma.Admin/AlAsma.Admin.csproj`: 0 errors، مفيش warnings جديدة

# PL-15 · مين سجّل العملية + منتقي المؤلف
Status: Done   Depends on: PL-14   Track: Post-launch · 2026-11-05

## Required
المصدر: commit `79df6fe` («Show who registered sales/operations, searchable author picker, phone fixes»)، اتدمج في `82908cd`:
- تسجيل وعرض الـ Admin اللي سجّل البيع/العملية (أعمدة nullable جديدة + migration).
- منتقي مؤلف بالبحث (بالاسم أو الكود، بيفهم العربي) كـ bottom sheet على الموبايل.
- كروت موبايل جديدة للمبيعات والعمليات؛ overflow guard عشان الصفحات ماتتسحبش جنب.
- Watermark على كارت الـ hero بس.
- فورم إضافة/تعديل الـ Admin من غير تواريخ عقد ولا رسوم.
- تحديث `schema.sql`.

## Implemented
- `Sale` و`Operation`: `CreatedById?` و`CreatedByName?`؛ migration `20261104221111_AddCreatedByToSalesAndOperations`.
- `SaleController`/`OperationController` بيبعتوا الـ id من `ClaimTypes.NameIdentifier` والاسم للـ Service؛ `SaleListDto`/`OperationListDto` فيهم `CreatedByName`.
- `UI/AuthorOptions.cs` (اختيارات «الاسم · الكود»)؛ الـ combobox في `app.js` و`_SaleForm`/`_OperationForm`.
- `ShowContract = false` في Create/Edit الـ Admin.

## Where
- `AlAsma.Admin/Models/Sale.cs`، `AlAsma.Admin/Models/Operation.cs`، `AlAsma.Admin/Data/Migrations/20261104221111_AddCreatedByToSalesAndOperations.cs`، `AlAsma.Admin/Data/schema.sql`
- `AlAsma.Admin/Services/SaleService.cs`، `AlAsma.Admin/Services/OperationService.cs`
- `AlAsma.Admin/UI/AuthorOptions.cs`، `AlAsma.Admin/wwwroot/js/app.js`، `AlAsma.Admin/Views/Shared/_SaleForm.cshtml`، `_OperationForm.cshtml`

## Acceptance
- [x] كل بيع/عملية جديدة بتسجّل مين أضافها
- [x] منتقي المؤلف بيبحث بالاسم أو الكود

## Notes
- السجلات القديمة `CreatedByName` فيها null.

## Bugs
None recorded.

# P4-05 · ربط Author Index بـ Sales
Status: Done   Depends on: P4-03   Track: Phase 4 · Sales Management · قسم 5

## Required
في `Areas/Admin/Views/Author/Index.cshtml`: أضف في عمود الإجراءات زر إضافي «عرض المبيعات» بيروح لـ `asp-area="Admin" asp-controller="Sale" asp-action="ByAuthor" asp-route-authorId="@author.Id"` (`btn btn-sm btn-info`).

## Implemented
- زر أيقونة `eye` («عرض صفحة المؤلف») في صف الجدول وفي كارت الموبايل، لينك لـ `Admin/Sale/ByAuthor?authorId={id}`.
- لينك إضافي لنفس الصفحة من شريط «عقود تنتهي قريباً» في لوحة الإدارة.

## Where
- `AlAsma.Admin/Areas/Admin/Views/Author/Index.cshtml` — سطرين بـ `asp-action="ByAuthor"`
- `AlAsma.Admin/Areas/Admin/Views/Dashboard/Index.cshtml` — badges المؤلفين في alert strip

## Acceptance
- [x] زر "عرض المبيعات" موجود في Author Index — evidence: `Author/Index.cshtml` (أيقونة بدل النص)

## Notes
- الزر بقى أيقونة من `010ccf7`.

## Bugs
None recorded.

# PL-14 · رسوم الداشبورد + فلتر حالة العقد
Status: Done   Depends on: PL-13   Track: Post-launch · 2026-10-26

## Required
المصدر: commit `7c23507`:
- Dashboard: رسم اتجاه متدرّج بـ tooltips، إحصائيات آخر/متوسط/أعلى وbadge للاتجاه؛ دونات العقود وكل صف في الـ legend لينك لقائمة المؤلفين بفلتر حالة العقد.
- Authors: فلتر حالة عقد server-side (active / soon / expired) بـ chip links تحافظ على الحالة بين الصفحات؛ shortcut في شريط التنبيه.
- Sales: كارت الصافي بقى الـ hero الأخضر الأول.
- Login: الكارت طاير فوق الخلفية وعلى الموبايل فوق الهيدر الأخضر.
- زر واتساب أخضر بأيقونته؛ watermark أخف.

## Implemented
- `AuthorController.Index(page, status)` بيقبل `active`/`soon`/`expired`/`undefined` بس، و`GetAllAuthorsPaginatedAsync(page, pageSize, status)` بيفلتر في SQL.
- داشبورد الإدارة: الرسم والدونات واللينكات ([P5-01](../phase-05-dashboards/P5-01-admin-dashboard.md)).

## Where
- `AlAsma.Admin/Areas/Admin/Controllers/AuthorController.cs`، `AlAsma.Admin/Interfaces/IAuthorService.cs`، `AlAsma.Admin/Services/AuthorService.cs`
- `AlAsma.Admin/Areas/Admin/Views/Dashboard/Index.cshtml`، `AlAsma.Admin/Areas/Admin/Views/Author/Index.cshtml`، `AlAsma.Admin/Areas/Admin/Views/Sale/Index.cshtml`

## Acceptance
- [x] لينكات الدونات بتفتح المؤلفين بالفلتر
- [x] الفلتر بيفضل مع الـ pagination

## Notes
- فيه حالة رابعة `undefined` (عقد من غير تاريخ نهاية) مش مذكورة في رسالة الـ commit.

## Bugs
None recorded.

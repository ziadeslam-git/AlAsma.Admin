# P4-04 · Views: Index, Create, Delete, ByAuthor
Status: Done   Depends on: P4-03   Track: Phase 4 · Sales Management · قسم 4

## Required
**المسار:** `Areas/Admin/Views/Sale/`

- **4.1 Index.cshtml** — `@model IEnumerable<SaleListDto>`: عنوان + زر "إضافة عملية بيع"؛ `TempData["Success"]` notification؛ جدول بالأعمدة: # · اسم الكتاب · الكاتب · كود الكاتب · السعر · المصروفات · المجموع · الكمية · المنفذ · التاريخ · إجراءات. **المجموع** يُعرَض بـ `@sale.TotalAmount.ToString("N2")`. **إجراءات:** زر Delete لكل صف. في أسفل الجدول: إجمالي كل المبيعات `SUM(TotalAmount)`.
- **4.2 Create.cshtml** — `@model SaleCreateDto`.
- **4.3 Delete.cshtml** — `@model SaleListDto`.
- **4.4 ByAuthor.cshtml** — `@model IEnumerable<SaleListDto>`: عنوان "مبيعات المؤلف"؛ Summary Cards: **إجمالي المبيعات** `@ViewBag.TotalSales.ToString("N2")`، **المصاريف الأساسية** من Author.BasicFees، **صافي الربح** `@ViewBag.NetProfit.ToString("N2")`؛ نفس جدول Index لكن مفلتر لمؤلف واحد؛ زر "رجوع إلى قائمة المؤلفين".

## Implemented
- `Index.cshtml` (`IEnumerable<SaleListDto>`): page head بأزرار تصدير (PDF/Word)، «تعديل المصروفات» (SuperAdmin)، «عملية جديدة» (drawer). 4 KPI: «إجمالي المبالغ (صافي)» = `Sum(TotalAmount)` hero، «إجمالي العمليات»، «كتب مباعة»، «إجمالي المصروفات». بحث GET بـ `q` وchips للحقل (اسم الكتاب، الكاتب، كود الكاتب، المنفذ). جدول: الكتاب (+ الكاتب والكود)، المنفذ، الكمية، السعر، المصروفات، المجموع (`TotalAmount`)، التاريخ · المسجِّل، إجراءات (تعديل، وحذف لـ SuperAdmin). كروت للموبايل، `_Pagination`، `_EmptyState`، drawers للإضافة والتعديل (`_SaleForm`)، `_DeleteModal` وmodal التعديل الجماعي.
- `Create.cshtml` (`SaleCreateDto`): صفحة بـ `_SaleForm` (المجموع النهائي بيتعرض live بالـ JS بس).
- `Delete.cshtml` (`SaleListDto`): صفحة تأكيد احتياطية (الكتاب، المؤلف، الإجمالي، التاريخ) بـ POST للـ `Delete`.
- `ByAuthor.cshtml` (`AuthorDashboardDto`): بيعرض `_AuthorDashboard` المشترك مع لوحة المؤلف وزر الرجوع للمؤلفين ([P5-02](../phase-05-dashboards/P5-02-author-dashboard.md)).

## Where
- `AlAsma.Admin/Areas/Admin/Views/Sale/Index.cshtml`، `Create.cshtml`، `Delete.cshtml`، `ByAuthor.cshtml`
- `AlAsma.Admin/Views/Shared/_SaleForm.cshtml`، `_DeleteModal.cshtml`، `_Kpi.cshtml`، `_Pagination.cshtml`، `_EmptyState.cshtml`، `_AuthorDashboard.cshtml`

## Acceptance
- [x] جدول المبيعات بعمود المجموع من `TotalAmount` — evidence: `Index.cshtml`
- [x] إجمالي `SUM(TotalAmount)` — كـ KPI أعلى الصفحة مش footer للجدول
- [x] صفحة ByAuthor بالإجمالي والمصاريف الأساسية وصافي الربح وزر الرجوع — evidence: `_AuthorDashboard.cshtml`
- [x] `TotalAmount` مش في أي input في الفورم — evidence: `_SaleForm.cshtml` (عرض live بس)

## Notes
- الشكل الحالي من `010ccf7` (Al-Asma Pro design system، [PL-12](../post-launch/PL-12-al-asma-pro-design-system.md)). قبله Tailwind CDN (من `dbdc91f` وما قبله).
- موديل `ByAuthor` بقى `AuthorDashboardDto` بدل `IEnumerable<SaleListDto>` + ViewBag.

## Bugs
- 2026-04-04 · Code Review P2.1: Delete Flow مش منتظم (جزء inline من الجدول وجزء صفحة تأكيد) → fix: نمط واحد في كل الصفحات: زر الحذف لينك لصفحة التأكيد والـ JS بيفتحه كـ modal (`_DeleteModal`) والصفحة fallback (`_ConfirmDeletePage`) (`AlAsma.Admin/Views/Shared/_DeleteModal.cshtml`، commit `010ccf7`) · status: Fixed
- 2026-04-10 · صفحة «طرق الحساب»: عمود «المجموع» في الجداول بيعرض `SalePrice × Quantity` مش `TotalAmount` فنفس السجل بيبان بقيمتين → fix: `411e0da` خلّى Index وByAuthor يحسبوا الصافي جوه الـ View، و`0dafd8c` رجّع لوحة المؤلف لـ `TotalAmount`، و`ea91a05` خلّى كل الـ Views تعرض `TotalAmount` المخزّن بدل إعادة الحساب ([PL-08](../post-launch/PL-08-row-total-display.md)) · status: Fixed

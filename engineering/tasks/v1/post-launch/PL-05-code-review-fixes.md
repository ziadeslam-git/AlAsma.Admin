# PL-05 · إصلاحات Code Review وتصحيحات الـ Prompts
Status: Done   Depends on: PL-04   Track: Post-launch · 2026-04-06

## Required
المصدر: صفحة Code Review في Notion (2026-04-04) + صفحة Prompts (Prompts 1–8 وcorrections 1–12) + commit `e273719` («update v2»).
- Code Review: P0.1 الـ bulk edit بيعدّل حقل غلط (`StoreLocation` بدل `BasicExpenses`) ولازم يتنقل لـ `ISaleService`؛ P1.1 معادلة الداشبورد؛ P1.2 أخطاء DB خام في العمليات؛ P1.3 صفحة المبيعات بتقع لما الـ validation يفشل؛ P1.4 الـ Login بيستخدم `DbContext` مباشرة؛ P1.5 الـ migrations مش متطبقة؛ P1.6 pagination المبيعات في الميموري؛ P1.7 HTML الـ export متكرر؛ P2.1 الحذف مش منتظم؛ P2.2 "Dashboard" بالإنجليزي في navbar المؤلف؛ P2.3 البحث بيعمل refresh كامل؛ P2.4 داشبورد SuperAdmin في الميموري؛ P2.5 الـ error handling مش موحّد.
- Prompts corrections: `GetAllSalesPaginatedAsync` يرجّع 5-tuple؛ في `AuthorService` خلّي حساب العقد واستخدم `Query()`؛ `AuthorSalesExportDto` للـ export؛ فلترة محلية (client-side) للصفحة الحالية في المبيعات والعمليات؛ مكان البحث في العمليات زي المبيعات؛ الـ bulk edit على الفلتر الحالي؛ `ILogger`؛ `Migrate()` في try/catch بعد الـ Seeder؛ أسماء واضحة (`GrossSales`/`NetSalesRevenue`/`FinalProfit`) أو تعليقات؛ رسالة خطأ العمليات كمشكلة schema؛ الحفاظ على الـ repository abstraction؛ الحذف بصفحة.

## Implemented
- `IRepository.Query(bool asNoTracking = true)` في `GenericRepository` للـ filtering والـ aggregates في SQL؛ `AuthorService` بقى يستخدمه.
- `SaleService`: projection + Count/Sums/Skip/Take في SQL و5-tuple، `UpdateSaleAsync` ([P4-02](../phase-04-sales-management/P4-02-sale-service.md)).
- `SaleController`: صفحة Index ترجع بكل الـ ViewBags لما الـ validation يفشل، الـ Edit من الـ Service، `BulkEditExpenses` على الفلتر الحالي (`q` + `field`) بـ `ExecuteUpdateAsync` على `BasicExpenses` و`TotalAmount` ([P4-03](../phase-04-sales-management/P4-03-sale-controller.md)).
- `ExportService` + `AuthorSalesExportDto` بدل HTML جوه الـ Controllers.
- الداشبورد: إيراد خام بتعليق ([P5-01](../phase-05-dashboards/P5-01-admin-dashboard.md))؛ navbar المؤلف «مبيعاتي» ([P6-04](../phase-06-polish-superadmin/P6-04-role-navbar.md)).
- `ErrorController` و`/Error` ([P6-01](../phase-06-polish-superadmin/P6-01-global-error-handling.md))؛ العمليات و`Migrate()` ([PL-04](PL-04-operations-module.md)).
- `appsettings.Example.json` بقيم placeholder.

## Where
- `AlAsma.Admin/Interfaces/IRepository.cs`، `AlAsma.Admin/Repositories/GenericRepository.cs`
- `AlAsma.Admin/Services/SaleService.cs`، `AuthorService.cs`، `DashboardService.cs`، `ExportService.cs`
- `AlAsma.Admin/Areas/Admin/Controllers/SaleController.cs`، `AlAsma.Admin/Areas/Author/Controllers/DashboardController.cs`
- `AlAsma.Admin/appsettings.Example.json`

## Acceptance
- [x] الـ bulk edit بيعدّل `BasicExpenses` على الفلتر الحالي
- [ ] الـ bulk edit في `ISaleService` — لسه في `SaleController`
- [x] pagination المبيعات في SQL
- [x] export في Service واحد
- [ ] فلترة محلية للصفحة الحالية — البحث GET form للسيرفر
- [ ] أسماء `GrossSales`/`NetSalesRevenue`/`FinalProfit` — تعليقات بس

## Notes
- مشاكل Code Review المتسجّلة في مهام تانية: P1.1 [P5-01](../phase-05-dashboards/P5-01-admin-dashboard.md)، P1.2 وP1.5 [PL-04](PL-04-operations-module.md)، P1.3 وP1.7 [P4-03](../phase-04-sales-management/P4-03-sale-controller.md)، P1.6 [P4-02](../phase-04-sales-management/P4-02-sale-service.md)، P2.1 [P4-04](../phase-04-sales-management/P4-04-sale-views.md)، P2.2 [P6-04](../phase-06-polish-superadmin/P6-04-role-navbar.md)، P2.4 [P5-03](../phase-05-dashboards/P5-03-superadmin-dashboard.md)، P2.5 [P6-01](../phase-06-polish-superadmin/P6-01-global-error-handling.md). P1.4 بتاعة Phase 2 (Login) ومش في الفولدر ده.
- Prompt «Migrate بعد الـ Seeder» اتنفّذ كده في `e273719`، وبعدين اتعكس في `ea91a05` (Seeder بعد Migrate) لأن الـ Seeder محتاج الجدول.

## Bugs
- 2026-04-04 · Code Review P0.1 (الحقل): الـ bulk edit كان بيكتب القيمة في `StoreLocation` بدل `BasicExpenses` → fix: `SetProperty(p => p.BasicExpenses, ...)` + إعادة حساب `TotalAmount` (`AlAsma.Admin/Areas/Admin/Controllers/SaleController.cs`، commit `e273719`) · status: Fixed
- 2026-04-04 · Code Review P0.1 (المكان): منطق الـ bulk edit ومعادلة `TotalAmount` لسه في `SaleController.BulkEditExpenses` مش في `ISaleService`، فالمعادلة مكتوبة مرتين (هنا وفي `CalculateTotal`) → `AlAsma.Admin/Areas/Admin/Controllers/SaleController.cs` · status: Open
- 2026-04-04 · Code Review P2.3 + Prompts: البحث بيعمل refresh كامل؛ المطلوب فلترة محلية للصفحة الحالية في المبيعات والعمليات → لسه GET form للسيرفر (`AlAsma.Admin/Areas/Admin/Views/Sale/Index.cshtml`، `AlAsma.Admin/Areas/Admin/Views/Operation/Index.cshtml`) · status: Open
- 2026-04-06 · Prompts correction (أسماء المعادلات): `GrossSales`/`NetSalesRevenue`/`FinalProfit` مش مستخدمة؛ الأسماء القديمة (`TotalRevenue`، `TotalSales`، `NetProfit`) مع تعليقات (`AlAsma.Admin/Services/DashboardService.cs`، commit `e273719`) · status: Open
- 2026-10-26 · الـ bulk edit كان بيقبل أي قيمة ومش بيحدّث `UpdatedAt` → fix: validation من 0 لـ 1,000,000 + `SetProperty(p => p.UpdatedAt, DateTime.UtcNow)` (`AlAsma.Admin/Areas/Admin/Controllers/SaleController.cs`، commit `ea91a05`) · status: Fixed

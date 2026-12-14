# P5-02 · Author Dashboard
Status: Done   Depends on: P5-01   Track: Phase 5 · Dashboards · قسم 2

## Required
**المسار:** `Areas/Author/Controllers/DashboardController.cs`

**2.1 AuthorDashboardDto** — `DTOs/Dashboard/AuthorDashboardDto.cs`: `AuthorId` int، `AuthorName` string، `AuthorCode` string، `ContractStart` DateTime?، `ContractEnd` DateTime?، `ContractStatus` string (Calculated)، `DaysRemaining` int? (Calculated)، `BasicFees` decimal (المصاريف الأساسية الثابتة)، `TotalSales` decimal (SUM(TotalAmount))، `NetProfit` decimal (TotalSales − BasicFees)، `SalesCount` int (عدد عمليات البيع)، `RecentSales` List<SaleListDto> (آخر 5 مبيعات).

`GetAuthorDashboardAsync(int authorId)`: 1. جلب Author بالـ Id 2. إذا null: throw أو return null 3. جلب Sales الخاص به 4. Return: AuthorId, AuthorName, AuthorCode, ContractStart, ContractEnd, BasicFees من Author؛ `ContractStatus = author.ContractStatus` و`DaysRemaining = author.DaysRemaining` (Calculated Properties)؛ `TotalSales = sales.Sum(s => s.TotalAmount)`؛ `NetProfit = TotalSales - author.BasicFees`؛ `SalesCount = sales.Count`؛ `RecentSales` = آخر 5 مرتبة بـ SaleDate تنازلياً.

**2.2 DashboardController — Author Area:** `[Area("Author")]`، `[Authorize(Roles = "Author")]`؛ `Index()`: استخرج AuthorId من `ClaimTypes.NameIdentifier`؛ لو مش رقم → `RedirectToAction("Login", "Account", new { area = "" })`؛ `GetAuthorDashboardAsync(authorId)`؛ null → `NotFound()`؛ `View(dashboard)`.

**2.3 Author Dashboard View** — `Areas/Author/Views/Dashboard/Index.cshtml`، `@model AuthorDashboardDto`:
- Header: مرحباً بك، `@Model.AuthorName` | كودك: `@Model.AuthorCode`.
- Contract Status Card: border/badge لونه success لـ "نشط" وwarning لـ "ينتهي قريباً" وdanger غير كده؛ "الأيام المتبقية" بـ `<span class="countdown" data-deadline="@Model.ContractEnd?.ToString("o")">` لو `DaysRemaining.HasValue`؛ من/إلى بـ `yyyy-MM-dd`.
- Financial Summary Cards: إجمالي المبيعات (قبل خصم المصاريف الأساسية)، المصاريف الأساسية (مُخصَومة مرة واحدة)، صافي الربح (الأخضر لو موجب، الأحمر لو سالب)، عدد المبيعات.
- جدول آخر 5 مبيعات: اسم الكتاب، السعر، المصروفات، المجموع، التاريخ.

## Implemented
- `AuthorDashboardDto`: كل الحقول + `SalesCurrentPage/SalesTotalPages`، `OperationsExpenses`، `OperationsCount`، `OperationsCurrentPage/OperationsTotalPages`، `RecentOperations`.
- `GetAuthorDashboardAsync(authorId, salesPage=1, operationsPage=1)`: null لو المؤلف مش موجود؛ `TotalSales = Sum(TotalAmount)` و`SalesCount` في SQL؛ مبيعات paginated (10)؛ مصروفات وعدد وصفحة عمليات المؤلف؛ `NetProfit = TotalSales − BasicFees − OperationsExpenses`.
- `Author/DashboardController.Index(salesPage, operationsPage)` زي Notion. `ExportWord(authorId)` و`ExportPdf(authorId)` بيرجّعوا `Forbid()` لو `authorId` مش بتاع الـ claim، وبيستخدموا `GetAuthorSalesExportAsync` (التاريخ الكامل).
- الـ View بيعرض `_AuthorDashboard` المشترك (نفسه في `Admin/Sale/ByAuthor`): العنوان «مبيعاتي» و«مرحباً، الاسم · كودك»؛ كارت العقد بـ badge الحالة وحلقة نسبة المدة والـ countdown (`.countdown[data-deadline]` في `app.js` كل ثانية)؛ KPI hero «صافي الربح» أو «صافي الخسارة» (`kpi--loss`) مع تفصيل المبيعات − الرسوم − العمليات؛ KPI «إجمالي المبيعات» و«المصروفات الأساسية» و«مصروفات العمليات»؛ جدول «سجل عمليات البيع» (الكتاب، السعر، المصروفات، المجموع، الكمية، المنفذ، التاريخ) وجدول «سجل العمليات الإضافية»، كل واحد paginated.

## Where
- `AlAsma.Admin/DTOs/Dashboard/AuthorDashboardDto.cs`، `AuthorSalesExportDto.cs`
- `AlAsma.Admin/Services/DashboardService.cs` (`GetAuthorDashboardAsync`، `GetAuthorSalesExportAsync`)
- `AlAsma.Admin/Areas/Author/Controllers/DashboardController.cs`
- `AlAsma.Admin/Areas/Author/Views/Dashboard/Index.cshtml`، `AlAsma.Admin/Views/Shared/_AuthorDashboard.cshtml`
- `AlAsma.Admin/wwwroot/js/app.js` — Contract countdown

## Acceptance
- [x] Contract Status بلون مناسب + Countdown — evidence: `Badges.Contract`، `app.js`
- [ ] `NetProfit = TotalSales − BasicFees` — بيطرح `OperationsExpenses` كمان
- [x] NetProfit أخضر لو موجب وأحمر لو سالب — evidence: `kpi--loss` و«صافي الخسارة»
- [x] AuthorId من الـ Claims — evidence: `User.FindFirst(ClaimTypes.NameIdentifier)`
- [ ] آخر 5 مبيعات — بقت كل المبيعات paginated (10 في الصفحة)

## Notes
- مصروفات العمليات والـ pagination و`AuthorSalesExportDto` اتضافوا في `e273719` ([PL-04](../post-launch/PL-04-operations-module.md)). الـ partial المشترك مع `ByAuthor` من `010ccf7`.
- الـ Export (Word) كان موجود في `f04d617` بـ `BuildExportHtml` جوه الـ Controller؛ اتنقل لـ `ExportService` في `e273719` (Bug P1.7 متسجّل في [P4-03](../phase-04-sales-management/P4-03-sale-controller.md))، وPDF حقيقي في `ea91a05`.
- `countdown.js` اللي في Notion اتشال؛ الـ countdown جزء من `app.js` من `010ccf7`.

## Bugs
- 2026-04-16 · لوحة المؤلف كانت بتعرض «المجموع» = `SalePrice × Quantity` (من `411e0da`) → fix: رجوع لـ `TotalAmount` (`Areas/Author/Views/Dashboard/Index.cshtml`، commit `0dafd8c`) · status: Fixed

# P5-01 · Admin Dashboard
Status: Done   Depends on: Phase 4   Track: Phase 5 · Dashboards · قسم 1

## Required
**المسار:** `Areas/Admin/Controllers/DashboardController.cs`

**1.1 DashboardStatsDto** — `DTOs/Dashboard/AdminDashboardDto.cs`:

| Property | Type | Notes |
| --- | --- | --- |
| TotalAuthors | int | عدد المؤلفين (بدون Admins/SuperAdmin) |
| TotalSales | int | عدد عمليات البيع |
| TotalRevenue | decimal | SUM(TotalAmount) لكل Sales |
| ActiveContracts | int | ContractStatus == "نشط" |
| EndingSoonContracts | int | ContractStatus == "ينتهي قريباً" |
| ExpiredContracts | int | ContractStatus == "منتهي" |
| RecentSales | List<SaleListDto> | آخر 5 عمليات بيع |
| ExpiringAuthors | List<AuthorListDto> | المؤلفون الذين عقدهم ينتهي خلال 20 يوم |

**1.2 IDashboardService + DashboardService** — `Interfaces/IDashboardService.cs` + `Services/DashboardService.cs`: `GetAdminDashboardAsync()` و`GetAuthorDashboardAsync(int authorId)`.
`GetAdminDashboardAsync()`: 1. جلب كل Authors (Role == "Author" فقط) 2. حساب ContractStatus لكل مؤلف 3. جلب كل Sales 4. Return: `TotalAuthors = authors.Count`، `TotalSales = sales.Count`، `TotalRevenue = sales.Sum(s => s.TotalAmount)`، العقود الثلاثة بالـ Count حسب ContractStatus، `RecentSales` = آخر 5 مرتبة بـ SaleDate تنازلياً، `ExpiringAuthors` = المؤلفون بـ ContractStatus == "ينتهي قريباً".

**1.3 DashboardController — Admin Area:** `[Area("Admin")]`، `[Authorize(Roles = "Admin,SuperAdmin")]`، `Index()` → `GetAdminDashboardAsync()` → `View(stats)`.

**1.4 Admin Dashboard View** — `Areas/Admin/Views/Dashboard/Index.cshtml`، `@model AdminDashboardDto`، **4 Cards + 2 جداول**:
- Summary Cards (Row 1): إجمالي المؤلفين `TotalAuthors` (Primary)، إجمالي المبيعات `TotalSales` (Success)، الإيرادات الكلية `TotalRevenue.ToString("N2")` (Info)، عقود نشطة `ActiveContracts` (Success).
- Warning Cards (Row 2): تنتهي قريباً `EndingSoonContracts` (Warning)، منتهية `ExpiredContracts` (Danger).
- جدول آخر 5 مبيعات: اسم الكتاب، الكاتب، المجموع، التاريخ؛ زر "عرض الكل" لـ `Sale/Index`.
- جدول عقود تنتهي قريباً: اسم المؤلف، تاريخ الانتهاء، الأيام المتبقية (Countdown)؛ زر "إدارة المؤلفين" لـ `Author/Index`.

## Implemented
- `AdminDashboardDto` بنفس الـ 8 خصائص.
- `GetAdminDashboardAsync()` كلها aggregates في SQL: المؤلفين `Role == "Author"`؛ `TotalRevenue = Sum(SalePrice * Quantity)` (إيراد خام) بتعليق «DO NOT change this back to TotalAmount»؛ العقود من `ContractEnd` مباشرة (نشط > 20 يوم، قريباً بين الآن و20 يوم، منتهي ≤ الآن، `null` = «غير محدد» مش محسوب)؛ آخر 5 مبيعات بـ `SaleDate` ثم `Id` تنازلي؛ `ExpiringAuthors` بـ `DaysRemaining`.
- `Admin/DashboardController.Index` زي Notion.
- الـ View: تحية + تاريخ + زر «عملية جديدة»؛ 4 KPI («الإيراد الخام» hero، «عدد العمليات»، «متوسط البيع»، «المؤلفون» مع إيراد المؤلف الواحد)؛ alert strip «عقود تنتهي قريباً» بـ badges (الاسم · الأيام) لينك لـ `ByAuthor` + زر للمؤلفين بفلتر `status=soon`؛ رسم اتجاه آخر المبيعات (SVG، آخر/متوسط/أعلى + نسبة عن المتوسط)؛ دونات «حالة العقود» كل صف فيه لينك لـ `Author/Index?status=`؛ قائمة «آخر المبيعات» (الكتاب، الكاتب، الكود، `TotalAmount`، التاريخ) + «عرض الكل».

## Where
- `AlAsma.Admin/DTOs/Dashboard/AdminDashboardDto.cs`
- `AlAsma.Admin/Interfaces/IDashboardService.cs`، `AlAsma.Admin/Services/DashboardService.cs` (`GetAdminDashboardAsync`)
- `AlAsma.Admin/Areas/Admin/Controllers/DashboardController.cs`
- `AlAsma.Admin/Areas/Admin/Views/Dashboard/Index.cshtml` — نفس الـ View بيستخدمه SuperAdmin

## Acceptance
- [x] إحصائيات المؤلفين من غير Admins — evidence: `Where(a => a.Role == "Author")`
- [ ] 6 Cards + جدولين — اتغيّر التصميم (انظر Notes)
- [x] آخر 5 مبيعات + زر "عرض الكل"
- [x] تنبيه العقود اللي تنتهي قريباً + لينك للمؤلفين — كـ alert strip مش جدول، ومن غير Countdown حي (عدد الأيام بس)

## Notes
- **الإيرادات الكلية** بقت إيراد خام `Σ(SalePrice × Quantity)` مش `SUM(TotalAmount)` بقرار Code Review P1.1 (`e273719`)؛ الـ KPI اسمه «الإيراد الخام» وعليه tip «قبل خصم المصروفات».
- الحساب كان في الميموري (`GetAllAsync` + `GetAllSalesAsync`) في `f04d617`؛ بقى aggregates في SQL في `e273719`.
- التصميم: رسم اتجاه اتضاف في `f847489` واتشال في `411e0da`، والشكل الحالي (KPI، الرسم، الدونات، اللينكات للفلتر) من `010ccf7` و`7c23507` ([PL-14](../post-launch/PL-14-dashboard-charts-contract-filter.md)).

## Bugs
- 2026-04-04 · Code Review P1.1: معادلة الـ Dashboard غلط: بيجمع `Sale.TotalAmount` (بعد المصروفات) والمطلوب Gross Sales `Σ(SalePrice × Quantity)` → fix: `TotalRevenue = Sum(SalePrice * Quantity)` مع تعليق تحذير، ونفس الشيء في `GetSuperAdminDashboardAsync` (`AlAsma.Admin/Services/DashboardService.cs`، commit `e273719`) · status: Fixed

# P5-03 · SuperAdmin Dashboard
Status: Done   Depends on: P5-01   Track: Phase 5 · Dashboards · قسم 3

## Required
**المسار:** `Areas/SuperAdmin/Controllers/DashboardController.cs`

**3.1 SuperAdminDashboardDto:** `TotalAdmins` int (Role == "Admin")، `TotalAuthors` int (Role == "Author")، `TotalRevenue` decimal (SUM كل Sales)، `AdminsList` List<AuthorListDto> (قائمة الـ Admins).

**3.2 DashboardController — SuperAdmin Area:** `[Area("SuperAdmin")]`، `[Authorize(Roles = "SuperAdmin")]`:
- `Index()` → `_dashboardService.GetSuperAdminDashboardAsync()` → `View(dashboard)`.
- CREATE ADMIN: `[HttpGet] CreateAdmin()` → `View(new AuthorCreateDto())`؛ `[HttpPost][ValidateAntiForgeryToken] CreateAdmin(AuthorCreateDto dto)`: نفس منطق CreateAuthor لكن `Role = "Admin"` يُضبط في Service بشكل صريح.
- DELETE ADMIN: `[HttpPost][ValidateAntiForgeryToken] DeleteAdmin(int id)` → `_authorService.SoftDeleteAuthorAsync(id)` → Redirect لـ Index.

**3.3 SuperAdmin Dashboard View** — `Areas/SuperAdmin/Views/Dashboard/Index.cshtml`: Summary Cards (عدد Admins، عدد Authors، الإيرادات الكلية)، جدول Admins مع زر حذف لكل صف، زر "إضافة Admin جديد".

## Implemented
- `SuperAdminDashboardDto` بالأربع خصائص.
- `DashboardService.GetSuperAdminDashboardAsync()`: بيجيب كل المؤلفين وكل المبيعات بـ `GetAllAsync()`، `AdminsList` = Role "Admin"، `TotalRevenue = Sum(SalePrice * Quantity)` (خام).
- `SuperAdmin/DashboardController.Index()` بينادي `GetAdminDashboardAsync()` وبيرجّع `~/Areas/Admin/Views/Dashboard/Index.cshtml` (تعليق: «SuperAdmin uses the same Admin view — no duplicate view needed»). مفيش `CreateAdmin` ولا `DeleteAdmin` هنا.
- إدارة الـ Admins (قائمة، إضافة، تعديل، حذف) في `AdminManagementController` ([P6-03](../phase-06-polish-superadmin/P6-03-admin-management.md))، ولينك «إدارة Admins» في قائمة الـ SuperAdmin.

## Where
- `AlAsma.Admin/DTOs/Dashboard/SuperAdminDashboardDto.cs`
- `AlAsma.Admin/Services/DashboardService.cs` (`GetSuperAdminDashboardAsync`)
- `AlAsma.Admin/Areas/SuperAdmin/Controllers/DashboardController.cs`

## Acceptance
- [x] `SuperAdminDashboardDto` موجود
- [ ] Summary Cards (Admins، Authors، الإيرادات) — الداشبورد بيعرض لوحة الإدارة
- [ ] جدول Admins + Create + Delete على الداشبورد — في `AdminManagement` بدلاً منه

## Notes
- كده من أول import (`f04d617`): الـ Controller بيعرض View الإدارة، وملف `Areas/SuperAdmin/Views/Dashboard/Index.cshtml` كان فاضي («intentionally empty») واتمسح في `010ccf7`.
- `GetSuperAdminDashboardAsync` و`SuperAdminDashboardDto` مش مستخدمين من أي Controller أو View (dead code).

## Bugs
- 2026-04-04 · Code Review P2.4: SuperAdmin Dashboard بيجيب كل البيانات في الميموري → cause: `GetAllAsync()` على المؤلفين والمبيعات في `GetSuperAdminDashboardAsync` → لسه في الكود (`AlAsma.Admin/Services/DashboardService.cs`)، والـ method مش مستخدمة · status: Open

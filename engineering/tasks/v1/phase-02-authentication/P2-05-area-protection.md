# P2-05 · حماية الـ Areas + Placeholder Controllers
Status: Done   Depends on: P2-01   Track: 🔐 Phase 2 · Notion §5

## Required
**5.1 `[Authorize]` على Controllers:** كل Controller في كل Area يحمل الـ Attribute المناسب:
- `Areas/SuperAdmin/Controllers` → `[Area("SuperAdmin")]` + `[Authorize(Roles = "SuperAdmin")]`
- `Areas/Admin/Controllers` → `[Area("Admin")]` + `[Authorize(Roles = "Admin,SuperAdmin")]`
- `Areas/Author/Controllers` → `[Area("Author")]` + `[Authorize(Roles = "Author")]`

> **قاعدة:** `SuperAdmin` يقدر يدخل على `/Admin` أيضاً — لأنه أعلى مستوى.
> **قاعدة:** `Author` لا يقدر يدخل على `/Admin` أو `/SuperAdmin` إطلاقاً.

**5.2 Placeholder Controllers** (عشان الـ Routing يشتغل في Phase 2): `DashboardController` بـ `Index() => View()` في كل Area بنفس الـ attributes فوق:
- `Areas/SuperAdmin/Controllers/DashboardController.cs`
- `Areas/Admin/Controllers/DashboardController.cs`
- `Areas/Author/Controllers/DashboardController.cs`

## Implemented
- كل الـ controllers في الـ Areas عليها `[Area]` + `[Authorize(Roles)]`:
  - SuperAdmin: `DashboardController`، `AdminManagementController` → `SuperAdmin`.
  - Admin: `DashboardController`، `AuthorController`، `SaleController`، `OperationController` → `Admin,SuperAdmin`.
  - Author: `DashboardController` → `Author`.
- الـ Dashboards مبقتش placeholders (اتبنت في Phase 5): Admin بيعرض `GetAdminDashboardAsync`، SuperAdmin بيعرض نفس view الـ Admin، Author بيعرض لوحته.
- صلاحيات على مستوى الـ action: `[Authorize(Roles = "SuperAdmin")]` على Create/Edit/Delete للمؤلفين وعلى بعض actions في `SaleController` و`OperationController`.

## Where
- `AlAsma.Admin/Areas/SuperAdmin/Controllers/DashboardController.cs`، `AdminManagementController.cs`
- `AlAsma.Admin/Areas/Admin/Controllers/DashboardController.cs`، `AuthorController.cs`، `SaleController.cs`، `OperationController.cs`
- `AlAsma.Admin/Areas/Author/Controllers/DashboardController.cs`

## Acceptance
- [x] `[Area]` + `[Authorize(Roles)]` على كل controller في Area — evidence: الملفات فوق
- [x] SuperAdmin يدخل Admin — evidence: `Roles = "Admin,SuperAdmin"` على controllers الـ Admin
- [x] Author ممنوع من Admin وSuperAdmin — evidence: أدوار الـ controllers

## Notes
- `ea91a05` (2026-10-26): الـ Admin بقى read-only على المؤلفين وبعض الحذف/التعديل الجماعي = SuperAdmin بس (attributes على الـ actions + إخفاء الأزرار).
- SuperAdmin بيعرض `~/Areas/Admin/Views/Dashboard/Index.cshtml` من أول commit `f04d617`.

## Bugs
None recorded.

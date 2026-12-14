# P6-04 · _Layout — Navbar ذكي
Status: Done   Depends on: P6-03   Track: Phase 6 · Polish · قسم 4

## Required
**المسار:** `Views/Shared/_Layout.cshtml` — navbar فيه brand "📚 AlAsma"، ولو `User.Identity?.IsAuthenticated == true`:
- SuperAdmin: الرئيسية (SuperAdmin/Dashboard)، إدارة الـ Admins (SuperAdmin/AdminManagement)، المؤلفون (Admin/Author)، المبيعات (Admin/Sale).
- Admin: الرئيسية (Admin/Dashboard)، المؤلفون، المبيعات.
- Author: داشبوردي (Author/Dashboard).
- `@User.Identity.Name` + form خروج `Logout` بـ POST (`asp-area=""`).

## Implemented
- `UI/Navigation.cs` بيبني القائمة حسب `User.IsInRole`:
  - SuperAdmin: الرئيسية (SuperAdmin/Dashboard)، المؤلفون، المبيعات، العمليات، إدارة Admins (مش في الـ bottom bar).
  - Admin: الرئيسية، المؤلفون، المبيعات، العمليات.
  - Author: «مبيعاتي»، «تقريري» (بيفتح report sheet)، «حسابي» (بيفتح more sheet).
  - `RoleLabel`: مدير النظام / مدير / مؤلف.
- `_Layout` بيعرض `_Sidebar` و`_TopBar` و`_BottomBar`؛ الخروج POST form في `_Sidebar` و`_MoreSheet`.

## Where
- `AlAsma.Admin/UI/Navigation.cs`
- `AlAsma.Admin/Views/Shared/_Layout.cshtml`، `_Sidebar.cshtml`، `_TopBar.cshtml`، `_BottomBar.cshtml`، `_MoreSheet.cshtml`، `_ReportSheet.cshtml`

## Acceptance
- [x] Navbar يعرض Links حسب Role
- [x] Logout بـ POST

## Notes
- في `f04d617` كان `_Navbar.cshtml` partial منفصل. اتشال في `010ccf7` واتبدّل بـ `Navigation.cs` + sidebar/bottom bar ([PL-12](../post-launch/PL-12-al-asma-pro-design-system.md)). لينك «العمليات» من `e273719`.

## Bugs
- 2026-04-04 · Code Review P2.2: لينك المؤلف في الـ navbar كان مكتوب بالإنجليزي "Dashboard" → fix: «مبيعاتي» (`AlAsma.Admin/Views/Shared/_Navbar.cshtml`، commit `e273719`؛ النهارده في `AlAsma.Admin/UI/Navigation.cs`) · status: Fixed

# P2-07 · زر Logout في الـ Layout
Status: Done   Depends on: P2-04   Track: 🔐 Phase 2 · Notion §7

## Required
**المسار:** `Views/Shared/_Layout.cshtml` — أضف في الـ Navbar:
- `@if (User.Identity.IsAuthenticated)` → form لـ `Account/Logout` بـ POST فيه زر "تسجيل الخروج" (`btn btn-outline-danger`).

> **مهم:** الـ Logout دايماً POST مع AntiForgeryToken — مش GET — لمنع CSRF.

## Implemented
- `_Layout.cshtml` بيضم `_Sidebar` و`_MoreSheet` (قائمة "المزيد" على الموبايل) جوه `@if (authenticated)`، والاتنين فيهم form لـ `asp-area="" asp-controller="Account" asp-action="Logout" method="post"` (الـ form tag helper بيضيف الـ antiforgery token).
- `_Sidebar`: زر "تسجيل الخروج" بأيقونة `log-out`.

## Where
- `AlAsma.Admin/Views/Shared/_Layout.cshtml`
- `AlAsma.Admin/Views/Shared/_Sidebar.cshtml`
- `AlAsma.Admin/Views/Shared/_MoreSheet.cshtml`

## Acceptance
- [x] Logout POST + antiforgery من الـ layout — evidence: forms في `_Sidebar.cshtml` و`_MoreSheet.cshtml`، و`[ValidateAntiForgeryToken]` على `AccountController.Logout`

## Notes
- `f04d617`: الزر كان في `Views/Shared/_Navbar.cshtml` (desktop + mobile) بـ `@Html.AntiForgeryToken()` صريح. `010ccf7` (2026-10-26) مسح `_Navbar.cshtml` ونقل الـ Logout لـ `_Sidebar` و`_MoreSheet`.

## Bugs
None recorded.

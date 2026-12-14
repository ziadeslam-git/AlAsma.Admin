# P2-06 · Views: Login والـ Dashboards المؤقتة وAccessDenied
Status: Done   Depends on: P2-03, P2-04, P2-05   Track: 🔐 Phase 2 · Notion §6

## Required
**6.1 `Views/Account/Login.cshtml`:**
- `@model LoginDto`
- `asp-for="Code"` + `asp-for="Password"`
- `asp-validation-for` على كل حقل
- `@Html.AntiForgeryToken()` أو `asp-antiforgery="true"`
- زر Submit
- رسالة خطأ عامة: `asp-validation-summary="All"`

تصميم مقترح: container فيه عنوان "AlAsma — تسجيل الدخول"، form لـ `Account/Login` بـ POST، validation summary، حقل "الكود"، حقل "كلمة المرور" (type password)، وزر "دخول".

**6.2 Placeholder Views للـ Dashboards:**
- `Areas/SuperAdmin/Views/Dashboard/Index.cshtml` → `<h2>SuperAdmin Dashboard</h2>`
- `Areas/Admin/Views/Dashboard/Index.cshtml` → `<h2>Admin Dashboard</h2>`
- `Areas/Author/Views/Dashboard/Index.cshtml` → `<h2>Author Dashboard</h2>`

**6.3 `Views/Account/AccessDenied.cshtml`:** عنوان "⛔ ليس لديك صلاحية للوصول لهذه الصفحة" + رابط "العودة لتسجيل الدخول" لـ `Account/Login`.

## Implemented
- `Login.cshtml`: `@model LoginDto`، `Layout = null`، صفحة RTL بالـ design system (لوحة brand + كارت). form بـ `asp-controller="Account" asp-action="Login" method="post"` (الـ form tag helper بيضيف الـ antiforgery token)، حقل "كود المستخدم" وحقل "كلمة المرور" مع زر إظهار/إخفاء، `asp-validation-for` على الاتنين، تنبيه الأخطاء العامة بـ `@Html.ValidationSummary(true)` لما يكون فيه خطأ model-level، زر "دخول للنظام"، ورابط واتساب للدعم.
- `AccessDenied.cshtml`: صفحة 403 "غير مصرح لك بالدخول" + "ليس لديك صلاحية للوصول إلى هذه الصفحة."، زر "العودة للرئيسية" للمسجّل، وزر "تسجيل الدخول بحساب آخر".
- الـ Dashboards: Admin وAuthor views حقيقية (Phase 5)؛ مفيش view للـ SuperAdmin Dashboard (الـ controller بيعرض view الـ Admin).

## Where
- `AlAsma.Admin/Views/Account/Login.cshtml`
- `AlAsma.Admin/Views/Account/AccessDenied.cshtml`
- `AlAsma.Admin/Areas/Admin/Views/Dashboard/Index.cshtml`، `AlAsma.Admin/Areas/Author/Views/Dashboard/Index.cshtml`

## Acceptance
- [x] Login view بالـ model والحقول والـ validation والـ antiforgery وزر submit — evidence: `Login.cshtml`
- [x] رسالة خطأ عامة — evidence: `ValidationSummary(true)` (model-only بدل "All"، انظر Notes)
- [x] AccessDenied موجودة — evidence: `AccessDenied.cshtml`
- [x] Dashboards للـ 3 Areas — evidence: views الـ Admin والـ Author، وSuperAdmin بيستخدم view الـ Admin

## Notes
- `f04d617`: الـ Login كان بـ `ValidationSummary(false)` (= All) و`@Html.AntiForgeryToken()` صريح وTailwind؛ وplaceholder الـ SuperAdmin كان تعليق فاضي.
- `8625d79` (2026-03-27): زر واتساب للدعم في الـ Login.
- `010ccf7` (2026-10-26): Login وAccessDenied اتعادوا بالـ Al-Asma Pro design system، وplaceholder الـ SuperAdmin Dashboard اتمسح. `547a81b` و`7c23507` (2026-10-26) لمسات للـ Login.

## Bugs
None recorded.

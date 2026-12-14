# P6-02 · TempData Notifications موحدة
Status: Done   Depends on: Phase 5   Track: Phase 6 · Polish · قسم 2

## Required
**2.1 Partial View للإشعارات** — `Views/Shared/_Notifications.cshtml`: لكل من `TempData["Success"]` و`TempData["Error"]` و`TempData["Warning"]` لو مش null: alert قابل للإغلاق (success / danger / warning) بأيقونة (check-circle / x-circle / exclamation-triangle) والنص.

**2.2 تضمين في `_Layout.cshtml`:** جوه `<main>`: `@await Html.RenderPartialAsync("_Notifications")` قبل `@RenderBody()`.

**2.3 استخدام موحد في كل Controllers:**
- نجاح: `TempData["Success"] = "تمت العملية بنجاح";`
- خطأ: `TempData["Error"] = "حدث خطأ أثناء التنفيذ";`
- تحذير: `TempData["Warning"] = "تنبيه: العملية تمت لكن تحقق من البيانات";`

## Implemented
- `_Notifications` بيجمع Success/Error/Warning ويعرضهم كـ toasts (`role="status"`، `aria-live="polite"`) بأيقونة وزر إغلاق.
- `_Layout` بيضمّنه في آخر الـ body بـ `<partial name="_Notifications" />` (بعد الـ sidebar والـ main والـ bottom bar).
- الـ Controllers بيستخدموا `TempData["Success"]` و`TempData["Error"]` بس؛ مفيش أي `TempData["Warning"]`.

## Where
- `AlAsma.Admin/Views/Shared/_Notifications.cshtml`
- `AlAsma.Admin/Views/Shared/_Layout.cshtml`
- `AlAsma.Admin/wwwroot/js/app.js` — إغلاق الـ toast

## Acceptance
- [x] الـ partial بيدعم الأنواع الثلاثة
- [x] مضمّن في الـ Layout مرة واحدة
- [ ] الثلاث أنواع مستخدمة في الـ Controllers — `Warning` مش مستخدم

## Notes
- من alerts فوق المحتوى (`f04d617`) لـ toasts في `010ccf7`.
- `8625d79` شال blocks الـ TempData اللي كانت مكتوبة جوه `Sale/Index` نفسها، فبقى العرض من الـ partial بس ([PL-02](../post-launch/PL-02-whatsapp-password-toggle.md)).

## Bugs
None recorded.

# P6-01 · Global Error Handling
Status: Done   Depends on: Phase 5   Track: Phase 6 · Polish · قسم 1

## Required
**1.1 Program.cs — Exception Middleware:** في بيئة Production `app.UseExceptionHandler("/Home/Error")` + `app.UseHsts()`؛ غير كده `app.UseDeveloperExceptionPage()`.

**1.2 ErrorController** — `Controllers/ErrorController.cs`، `[AllowAnonymous]`:
- `[Route("Error/{statusCode}")] HttpStatusCodeHandler(int statusCode)`: 404 → `View("NotFound")`، 403 → `View("Forbidden")`، غير كده → `View("Error")`.
- `[Route("Home/Error")] Error()` → `View("Error")`.

**1.3 Status Code Pages في Program.cs:** `app.UseStatusCodePagesWithRedirects("/Error/{0}");`

**1.4 Error Views** — `Views/Shared/`:
- `NotFound.cshtml` → "⚠️ الصفحة التي تبحث عنها غير موجودة" + زر الرجوع
- `Forbidden.cshtml` → "⛔ ليس لديك صلاحية" + زر الرجوع
- `Error.cshtml` → "❌ حدث خطأ غير متوقع" + زر الرجوع للرئيسية

## Implemented
- `ErrorController`: `[AllowAnonymous]`، `[Route("Error")]`، فيه `ILogger`.
  - `Index()` على `/Error`: بيسجّل الـ exception من `IExceptionHandlerPathFeature` (من غير ما يطلع تفاصيل للمستخدم)، StatusCode 500، «خطأ في النظام».
  - `StatusCodePage(int statusCode)` على `/Error/{statusCode:int}`: 404 «الصفحة غير موجودة»، 403، 500، وغير كده رسالة عامة؛ كلهم `View("Error")`.
- `Program.cs`: خارج Development `UseExceptionHandler("/Error")` + `UseHsts()`؛ `UseStatusCodePagesWithReExecute("/Error/{0}")` لكل البيئات. مفيش `UseDeveloperExceptionPage()` صريح.
- `Views/Shared/Error.cshtml`: صفحة مستقلة (`Layout = null`) بتقرأ `ViewBag.StatusCode/Title/Message` وفيها زر «العودة للرئيسية».
- صفحة الرفض بعد Login: `Views/Account/AccessDenied.cshtml` (مسار الـ cookie `AccessDeniedPath`).

## Where
- `AlAsma.Admin/Controllers/ErrorController.cs`
- `AlAsma.Admin/Views/Shared/Error.cshtml`
- `AlAsma.Admin/Program.cs`

## Acceptance
- [x] Error Pages لـ 404 و403 و500
- [x] Route صريح للـ Error — evidence: `[Route("Error")]` + `[Route("{statusCode:int}")]`
- [ ] `NotFound.cshtml` و`Forbidden.cshtml` منفصلين — View واحد بعنوان لكل كود

## Notes
- اختلافات عن Notion: `/Home/Error` → `/Error` (مفيش `HomeController`)، `Redirects` → `ReExecute` (الـ URL الأصلي بيفضل والكود الصحيح بيرجع)، View واحد بدل ثلاثة، مفيش `UseDeveloperExceptionPage` (ASP.NET Core بيفعّلها في Development لوحده). كل ده من `e273719`.
- `Models/ErrorViewModel.cs` (من القالب) اتشال في `010ccf7`.

## Bugs
- 2026-03-23 · في `f04d617` الـ Production كان بيوجّه للـ `/Home/Error` ومفيش `HomeController` ولا `ErrorController` ولا status code pages → أي exception في Production بتوصل لصفحة مش موجودة → fix: `ErrorController` على `/Error` + `UseStatusCodePagesWithReExecute("/Error/{0}")` (`AlAsma.Admin/Controllers/ErrorController.cs`، `AlAsma.Admin/Program.cs`، commit `e273719`) · status: Fixed
- 2026-04-04 · Code Review P2.5: الـ Error Handling مش موحّد → cause: أخطاء التشغيل بتظهر بطريقتين (TempData toast في الصفحة نفسها، أو صفحة `/Error`) من غير قرار واحد مكتوب → لسه كده في `SaleController` و`OperationController` و`ErrorController` · status: Open

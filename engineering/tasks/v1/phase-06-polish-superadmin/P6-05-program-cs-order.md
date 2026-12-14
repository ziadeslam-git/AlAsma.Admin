# P6-05 · Program.cs النهائي — الترتيب الصحيح
Status: Done   Depends on: P6-01   Track: Phase 6 · Polish · قسم 5

## Required
الترتيب:
1. DbContext — `AddDbContext<AppDbContext>` بـ `UseSqlServer(GetConnectionString("DefaultConnection"))`.
2. Authentication — Cookie: `LoginPath = "/Account/Login"`، `LogoutPath = "/Account/Logout"`، `AccessDeniedPath = "/Account/AccessDenied"`، `ExpireTimeSpan = 8 ساعات`، `SlidingExpiration = true`.
3. Authorization — `AddAuthorization()`.
4. MVC + Areas — `AddControllersWithViews()`.
5. Dependency Injection — `IUnitOfWork`، `IAuthorService`، `ISaleService`، `IDashboardService` كلهم Scoped.
6. Seeding — `SuperAdminSeeder.SeedAsync` في scope.
7. Middleware — الترتيب مهم جداً: خارج Development `UseExceptionHandler("/Home/Error")` + `UseHsts()`؛ `UseHttpsRedirection` → `UseStaticFiles` → `UseRouting` → `UseStatusCodePagesWithRedirects("/Error/{0}")` → `UseAuthentication` (قبل `UseAuthorization` دايماً) → `UseAuthorization`.
8. Routing — `areas`: `{area:exists}/{controller=Dashboard}/{action=Index}/{id?}`؛ `default`: `{controller=Account}/{action=Login}/{id?}`؛ `app.Run()`.

## Implemented
- Connection string مطلوبة: لو مش موجودة التطبيق بيرمي exception (بتيجي من User Secrets أو environment variable، [PL-16](../post-launch/PL-16-remove-connection-string.md)).
- DI: `IUnitOfWork`، `IAuthorService`، `ISaleService`، `IOperationService`، `IDashboardService`، `IExportService`، `IPdfExportService`.
- Cookie auth بالمسارات والـ 8 ساعات sliding المطلوبة + اسم cookie و`HttpOnly` و`SameSite=Lax` و`OnValidatePrincipal` (بيتأكد إن المستخدم لسه موجود ومش محذوف).
- Fallback authorization policy (`RequireAuthenticatedUser`) ورate limiter اسمه "login".
- بعد `Build()`: `Database.Migrate()` في try/catch، وبعدها `SuperAdminSeeder.SeedAsync` في try/catch.
- Middleware: خارج Development `UseExceptionHandler("/Error")` + `UseHsts()` → `UseStatusCodePagesWithReExecute("/Error/{0}")` → `UseHttpsRedirection` → `UseStaticFiles` → security headers (`X-Content-Type-Options`، `X-Frame-Options`، `Referrer-Policy`) → `UseRouting` → `UseRateLimiter` → `UseAuthentication` → `UseAuthorization` → `MapStaticAssets().AllowAnonymous()` → نفس الـ routes الاتنين → `Run()`.

## Where
- `AlAsma.Admin/Program.cs`

## Acceptance
- [x] `UseAuthentication` قبل `UseAuthorization`
- [x] الـ routes الاتنين زي Notion
- [x] الـ Seeder بيشتغل عند البداية — بعد الـ migrations

## Notes
- الـ status code pages قبل `UseRouting` مش بعده، و`ReExecute` مش `Redirects` (`e273719`).
- `Migrate()` اتضاف في `e273719` (Code Review P1.5، [PL-04](../post-launch/PL-04-operations-module.md))؛ الـ Seeder اتنقل بعد الـ migrations في `ea91a05`. الـ security كلها (fallback policy، rate limit، `OnValidatePrincipal`، headers) من `ea91a05` ([PL-10](../post-launch/PL-10-permissions-security-pdf.md)).

## Bugs
- 2026-10-26 · الـ Seeder كان بيشتغل قبل الـ migrations، فعلى DB جديدة جدول Authors مش موجود → fix: Seeder بعد `Migrate()` في try/catch منفصل (`AlAsma.Admin/Program.cs`، commit `ea91a05`) · status: Fixed

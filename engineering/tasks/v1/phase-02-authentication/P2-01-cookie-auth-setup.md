# P2-01 · Program.cs — إعداد Cookie Authentication والـ Middleware
Status: Done   Depends on: P1-07   Track: 🔐 Phase 2 · Notion §1

## Required
**المسار:** `Program.cs`

**قبل `builder.Build()`:**
1. Cookie Authentication: `AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(...)` بـ `LoginPath = "/Account/Login"`، `LogoutPath = "/Account/Logout"`، `AccessDeniedPath = "/Account/AccessDenied"`، `ExpireTimeSpan = 8 ساعات`، `SlidingExpiration = true`.
2. Authorization: `AddAuthorization()`.
3. تفعيل Areas: `AddControllersWithViews()`.

**بعد `app.Build()` — Middleware بالترتيب الصحيح:** `UseRouting()` ثم `UseAuthentication()` (لازم قبل `UseAuthorization`) ثم `UseAuthorization()`، ثم route `areas` (`{area:exists}/{controller=Dashboard}/{action=Index}/{id?}`) وroute `default` (`{controller=Account}/{action=Login}/{id?}`).

> ⚠️ ترتيب الـ Middleware مهم جداً — `UseAuthentication` قبل `UseAuthorization` دايماً.

## Implemented
- `AddControllersWithViews()`.
- `AddCookie` بكل الخيارات المطلوبة + `Cookie.Name = "AlAsma.Auth"`، `HttpOnly`، `SameSite = Lax`، `SecurePolicy = SameAsRequest`.
- `Events.OnValidatePrincipal`: مع كل request بيتأكد إن الـ Id والـ Role في الـ cookie لسه مطابقين لصف Author موجود (الـ query filter بيستبعد المحذوف)؛ لو لأ → `RejectPrincipal()` و`SignOutAsync()`.
- `AddAuthorization` بـ `FallbackPolicy = RequireAuthenticatedUser()` (أي endpoint محتاج دخول إلا لو `[AllowAnonymous]`).
- `AddRateLimiter` بسياسة `login`: 8 طلبات في الدقيقة لكل IP، ورفض بـ 429.
- Pipeline: `UseRouting()` → `UseRateLimiter()` → `UseAuthentication()` → `UseAuthorization()` → `MapStaticAssets().AllowAnonymous()` → الـ routes الاتنين.

## Where
- `AlAsma.Admin/Program.cs`

## Acceptance
- [x] Cookie Auth بالخيارات المطلوبة — evidence: `AddCookie` في `Program.cs`
- [x] `UseAuthentication()` قبل `UseAuthorization()` — evidence: `Program.cs`

## Notes
- `ea91a05` (2026-10-26): cookie flags، `OnValidatePrincipal`، `FallbackPolicy`، rate limiting للـ login، و`AllowAnonymous` على الـ static assets.
- `OnValidatePrincipal` بيستخدم `AppDbContext` مباشرة (مش عن طريق Service).

## Bugs
None recorded.

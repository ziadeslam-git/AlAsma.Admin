# P2-04 · AccountController (Login / Logout / AccessDenied)
Status: Done   Depends on: P2-01, P2-03, P1-05   Track: 🔐 Phase 2 · Notion §4

## Required
**المسار:** `Controllers/AccountController.cs` — خارج الـ Areas، مشترك بين كل الـ Roles.

**4.1 Login (GET)** — `[HttpGet]`، `[AllowAnonymous]`: لو المستخدم مسجل دخول بالفعل (`User.Identity.IsAuthenticated`) → Redirect حسب الـ Role (نفس منطق POST)؛ غير ذلك → `return View()`.

**4.2 Login (POST)** — `[HttpPost]`، `[AllowAnonymous]`، `[ValidateAntiForgeryToken]`، `Login(LoginDto dto)`:
1. تحقق من `ModelState.IsValid` → إذا خطأ: `return View(dto)`
2. ابحث عن Author في DB: `WHERE Code == dto.Code AND IsDeleted == false`
3. إذا لم يوجد: `ModelState.AddModelError("", "كود أو كلمة مرور غير صحيحة")` و`return View(dto)`
4. تحقق من الباسورد: `BCrypt.Verify(dto.Password, author.Password)` → إذا خطأ: نفس رسالة الخطأ السابقة (لا تفرّق بين الكود والباسورد)
5. أنشئ Claims: `ClaimTypes.NameIdentifier = author.Id`، `ClaimTypes.Name = author.Name`، `ClaimTypes.Role = author.Role` ("SuperAdmin" / "Admin" / "Author")، و`"Code" = author.Code` (Custom Claim)
6. أنشئ `ClaimsIdentity` + `ClaimsPrincipal`
7. `HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal)`
8. Redirect حسب الـ Role: "SuperAdmin" → `Index/Dashboard` في area `SuperAdmin`؛ "Admin" → area `Admin`؛ "Author" → area `Author`؛ غير ذلك → `RedirectToAction("Login")`

**4.3 Logout** — `[HttpPost]`، `[ValidateAntiForgeryToken]`: `HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme)` ثم `RedirectToAction("Login")`.

**4.4 AccessDenied** — `[HttpGet]`: يعرض صفحة بسيطة "ليس لديك صلاحية للوصول لهذه الصفحة".

## Implemented
- `AccountController` بيحقن `AppDbContext`.
- `GET Login` (`[AllowAnonymous]`): لو مسجّل → redirect للـ Dashboard بتاع الـ Role (SuperAdmin/Admin/Author)، وإلا `View()`.
- `POST Login` (`[AllowAnonymous]`، `[EnableRateLimiting("login")]`، `[ValidateAntiForgeryToken]`): ModelState؛ `_context.Authors.FirstOrDefaultAsync(a => a.Code == dto.Code && !a.IsDeleted)`؛ نفس الرسالة "كود أو كلمة مرور غير صحيحة" للحالتين؛ `BCrypt.Net.BCrypt.Verify(dto.Password, author.Password)`؛ الـ 4 claims؛ `SignInAsync` بـ `IsPersistent = true`؛ redirect حسب الـ Role وإلا `Login`.
- `POST Logout` (`[ValidateAntiForgeryToken]`): `SignOutAsync` ثم `Login`.
- `GET AccessDenied` (`[AllowAnonymous]`): `View()`.

## Where
- `AlAsma.Admin/Controllers/AccountController.cs`
- `AlAsma.Admin/Program.cs` — سياسة `login` للـ rate limiter

## Acceptance
- [x] BCrypt verify بالترتيب الصح — evidence: `BCrypt.Verify(dto.Password, author.Password)`
- [x] رسالة خطأ واحدة للكود والباسورد — evidence: `AccountController.Login`
- [x] الـ Claims الـ 4 وredirect حسب الـ Role — evidence: `AccountController.Login`
- [x] Logout بـ POST + antiforgery — evidence: `[HttpPost, ValidateAntiForgeryToken] Logout`

## Notes
- `IsPersistent = true` على الـ cookie مش مطلوب في Notion.
- `ea91a05` (2026-10-26): `[EnableRateLimiting("login")]` على POST Login، و`[AllowAnonymous]` على AccessDenied (لازم بعد الـ FallbackPolicy).
- الشرط `!a.IsDeleted` مكرر مع الـ global query filter.

## Bugs
- 2026-04-04 · الـ Login بيوصل لـ `DbContext` مباشرة وبيكسر الـ Architecture (Controller → DbContext بدل Controller → Service → Repository) (Code Review P1.4، السطور 14–18 و45–46) → المقترح: `IAuthService`/`AuthService` فيه `GetByCodeAsync` و`VerifyPasswordAsync` و`BuildClaimsAsync`، والـ `AccountController` يستخدمه بس → لسه `AccountController` بيحقن `AppDbContext` ومفيش `IAuthService` في الكود عند `e6f7771` (`AlAsma.Admin/Controllers/AccountController.cs`) · status: Open

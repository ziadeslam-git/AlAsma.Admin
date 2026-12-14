# P1-07 · Program.cs (DbContext + Seeder + Areas Routing)
Status: Done   Depends on: P1-05, P1-06   Track: 🏗️ Phase 1 · Notion §5

## Required
**المتطلبات:**
1. تسجيل `AppDbContext` مع Connection String من `appsettings.json`
2. استدعاء `SuperAdminSeeder.SeedAsync()` بعد `app.Build()`
3. تفعيل **Areas Routing**:
   - route `areas`: `{area:exists}/{controller=Dashboard}/{action=Index}/{id?}`
   - route `default`: `{controller=Account}/{action=Login}/{id?}`

> **ملاحظة:** الـ Default Route يوجه لـ `AccountController/Login` — المستخدم يرى Login أول ما يفتح الموقع.

## Implemented
- `GetConnectionString("DefaultConnection")`؛ لو فاضي بيرمي `InvalidOperationException` قبل التشغيل. `AddDbContext<AppDbContext>(UseSqlServer(connectionString))`.
- بعد `builder.Build()`: `db.Database.Migrate()` جوه scope و`try/catch` بيسجّل الخطأ، ثم `SuperAdminSeeder.SeedAsync(app.Services)` جوه `try/catch` تاني.
- الـ routes الاتنين بنفس الـ patterns، و`MapStaticAssets().AllowAnonymous()`.
- زيادة: `UseExceptionHandler("/Error")` + HSTS خارج Development، `UseStatusCodePagesWithReExecute("/Error/{0}")`، security headers (`X-Content-Type-Options`، `X-Frame-Options`، `Referrer-Policy`)، وتسجيل كل الـ services (انظر [P3-02](../phase-03-author-crud/P3-02-unit-of-work.md)) والـ auth (انظر [P2-01](../phase-02-authentication/P2-01-cookie-auth-setup.md)).

## Where
- `AlAsma.Admin/Program.cs`
- `AlAsma.Admin/Controllers/ErrorController.cs` — هدف `/Error`

## Acceptance
- [x] `AppDbContext` متسجّل بالـ connection string — evidence: `Program.cs`
- [x] الـ Seeder بيتنادى بعد `Build()` — evidence: `Program.cs`
- [x] Areas routing + default لـ Login — evidence: `MapControllerRoute("areas"...)` و`("default"...)`

## Notes
- `e273719` (2026-04-06): فحص الـ connection string الفاضي، `Database.Migrate()` عند التشغيل، `/Error` بدل `/Home/Error`، وstatus code pages.
- `ea91a05` (2026-10-26): الـ seeder اتنقل **بعد** الـ migrations وبقى في `try/catch`، وsecurity headers.
- الـ connection string دلوقتي من env var `ConnectionStrings__DefaultConnection` أو user-secrets أو `appsettings.Development.json` (انظر [P1-08](P1-08-appsettings-config.md)).

## Bugs
- 2026-04-04 · صفحة العمليات بتفشل بـ "Invalid object name 'Operations'" لما Migration `AddOperationsTable` ما تتطبقش (Code Review P1.5) → cause: `Program.cs` ما كانش بيطبّق الـ migrations عند التشغيل → fix: `db.Database.Migrate()` بعد `Build()` جوه `try/catch` بـ log واضح (Prompt 5 + تصحيح 8) في `e273719`، ثم `ea91a05` نقل الـ seeding بعد الـ migrations عشان جدول `Authors` يبقى موجود على DB جديدة (`AlAsma.Admin/Program.cs`) · status: Fixed

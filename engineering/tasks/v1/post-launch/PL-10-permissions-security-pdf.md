# PL-10 · الصلاحيات، الأمان، PDF حقيقي، تحديث الحزم
Status: Done   Depends on: PL-09   Track: Post-launch · 2026-10-26

## Required
المصدر: commit `ea91a05` («Role permissions, security hardening, real PDF export, package updates»)، اتدمج في `a7c8c3f`:
- Permissions: Admin يشوف كل حاجة ويضيف/يعدّل مبيعات وعمليات؛ حذف وتعديل المؤلفين والـ bulk edit لـ SuperAdmin بس (`[Authorize]` على الـ action + إخفاء الأزرار).
- Security: إعادة التحقق من المستخدم كل request؛ rate limit للدخول (8/دقيقة/IP)؛ fallback authorization policy؛ cookie flags؛ security headers؛ HTML-encode في تقارير Word؛ حد أدنى لكلمة المرور في تعديل المؤلف؛ كود المؤلف المحذوف ما يتعادش؛ `UpdateSale` يتحقق من المؤلف؛ الـ bulk edit يتحقق من القيمة ويحدّث `UpdatedAt`.
- Reports: PDF حقيقي (QuestPDF، A4، عربي RTL) لتقارير المؤلف والمبيعات والعمليات.
- Correctness: الـ Views تعرض `TotalAmount` المخزّن؛ Seed بعد الـ migrations؛ رقم الصفحة ≥ 1.
- Packages: EF Core 10.0.14، BCrypt.Net-Next 4.2.0، dotnet-ef 10.0.14، `System.Security.Cryptography.Pkcs` 10.0.14 لثغرة high-severity؛ LocalDB في `appsettings.Development.json`؛ تجاهل `LocalData/`.

## Implemented
- `[Authorize(Roles = "SuperAdmin")]` على Create/Edit/Delete المؤلف، `Sale/Delete`، `BulkEditExpenses`، `Operation/Delete`.
- `Program.cs`: `OnValidatePrincipal`، rate limiter "login"، fallback policy، cookie `HttpOnly`/`Lax`/`SameAsRequest`، `X-Content-Type-Options`/`X-Frame-Options`/`Referrer-Policy`، Seeder بعد `Migrate()`.
- `IPdfExportService`/`PdfExportService` + `ExportPdf` في المبيعات والعمليات ولوحة المؤلف و`ExportPdfByAuthor`.
- `AuthorEditDto` بـ `MinLength(6)`؛ `IgnoreQueryFilters` في فحص الكود؛ فحص المؤلف في `UpdateSaleAsync`؛ clamp للصفحة.

## Where
- `AlAsma.Admin/Program.cs`، `AlAsma.Admin/AlAsma.Admin.csproj`، `AlAsma.Admin/dotnet-tools.json`، `.gitignore`
- `AlAsma.Admin/Interfaces/IPdfExportService.cs`، `AlAsma.Admin/Services/PdfExportService.cs`، `AlAsma.Admin/Services/ExportService.cs`
- `AlAsma.Admin/Areas/Admin/Controllers/AuthorController.cs`، `SaleController.cs`، `OperationController.cs`، `AlAsma.Admin/Areas/Author/Controllers/DashboardController.cs`
- `AlAsma.Admin/Services/AuthorService.cs`، `AlAsma.Admin/Services/SaleService.cs`، `AlAsma.Admin/DTOs/Author/AuthorEditDto.cs`

## Acceptance
- [x] أزرار الحذف والـ bulk edit لـ SuperAdmin بس
- [x] مستخدم محذوف بيفقد الوصول في الـ request الجاي
- [x] PDF عربي RTL للتقارير الثلاثة

## Notes
- الـ bugs اللي اتصلحت هنا متسجّلة في مهامها: HtmlEncode والـ page clamp في [P4-03](../phase-04-sales-management/P4-03-sale-controller.md)، ترتيب الـ Seeder في [P6-05](../phase-06-polish-superadmin/P6-05-program-cs-order.md)، الـ bulk edit validation في [PL-05](PL-05-code-review-fixes.md).

## Bugs
- 2026-10-26 · كود مؤلف محذوف soft كان ممكن يتعاد استخدامه لأن فحص الكود بيعدّي على الـ global filter → fix: `IgnoreQueryFilters()` في فحص التفرّد (`AlAsma.Admin/Services/AuthorService.cs`، commit `ea91a05`) · status: Fixed
- 2026-10-26 · `UpdateSaleAsync` كان بيقبل `AuthorId` لمؤلف مش موجود/محذوف → fix: فحص المؤلف قبل التعديل (`AlAsma.Admin/Services/SaleService.cs`، commit `ea91a05`) · status: Fixed
- 2026-10-26 · ثغرة high-severity في `System.Security.Cryptography.Pkcs` (transitive) → fix: reference مباشر لـ 10.0.14 (`AlAsma.Admin/AlAsma.Admin.csproj`، commit `ea91a05`) · status: Fixed

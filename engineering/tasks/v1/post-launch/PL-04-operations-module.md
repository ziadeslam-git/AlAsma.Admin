# PL-04 · موديول العمليات الإضافية
Status: Done   Depends on: PL-03   Track: Post-launch · 2026-04-06

## Required
المصدر: commit `e273719` («update v2») + صفحة Prompts في Notion (ILogger في `OperationController`، رسالة خطأ واضحة لو الجدول مش موجود، `Migrate()` في try/catch، Operations search في نفس مكان Sales) + Code Review P1.2 وP1.5.
- جدول `Operations` (عملية بمصروف وكمية، مرتبطة اختيارياً بمؤلف وكتاب) + DTOs + Service + Controller + صفحة Index وmigration.
- مصروفات العمليات تدخل في صافي ربح المؤلف.

## Implemented
- `Operation : BaseEntity`: `BookTitle?`، `AuthorId?`، `OperationName`، `ExpenseAmount`، `Quantity`، `TotalAmount`، `OperationDate` (و`CreatedById/CreatedByName` من [PL-15](PL-15-who-registered-author-picker.md)).
- Migration `20260404032208_AddOperationsTable`، `IUnitOfWork.Operations`.
- `OperationService`: `TotalAmount = ExpenseAmount × Quantity`؛ paginated بـ 5-tuple (العمليات، العدد، إجمالي المصروفات = العمليات + Σ(مصروفات المبيعات × الكمية)، المبيعات الخام، الصافي)؛ البحث بـ `EF.Functions.Like` في العملية/الكتاب/المؤلف/الكود.
- `OperationController` (`Admin,SuperAdmin`): Index بفلتر `q`/`field`، Create، Edit، Delete (SuperAdmin من `ea91a05`)، Export؛ `ILogger` ورسالة عربية لو الـ migrations مش متطبقة.
- `GetAuthorDashboardAsync` بيطرح مصروفات عمليات المؤلف ([P5-02](../phase-05-dashboards/P5-02-author-dashboard.md)).
- `Program.cs`: `Database.Migrate()` في try/catch.

## Where
- `AlAsma.Admin/Models/Operation.cs`، `AlAsma.Admin/DTOs/Operation/`
- `AlAsma.Admin/Interfaces/IOperationService.cs`، `AlAsma.Admin/Services/OperationService.cs`
- `AlAsma.Admin/Areas/Admin/Controllers/OperationController.cs`، `AlAsma.Admin/Areas/Admin/Views/Operation/`
- `AlAsma.Admin/Data/Migrations/20260404032208_AddOperationsTable.cs`، `AlAsma.Admin/Data/AppDbContext.cs`، `AlAsma.Admin/Program.cs`

## Acceptance
- [x] جدول Operations بـ migration
- [x] صفحة العمليات paginated ببحث server-side
- [x] صافي ربح المؤلف بيطرح مصروفات العمليات

## Notes
- صفحة تأكيد الحذف اتضافت في `f847489` ([PL-06](PL-06-dashboard-chart-operation-delete.md))، والـ PDF في `ea91a05`.

## Bugs
- 2026-04-04 · Code Review P1.2: `OperationController` كان بيعرض رسالة خطأ الـ DB الخام للمستخدم → fix: `ILogger.LogError` + رسالة عربية (جدول مش متطبّق أو خطأ عام) (`AlAsma.Admin/Areas/Admin/Controllers/OperationController.cs`، commit `e273719`) · status: Fixed
- 2026-04-04 · Code Review P1.5: الـ migrations مش بتتطبق، فصفحة العمليات بتقع على DB قديمة → fix: `db.Database.Migrate()` عند البداية في try/catch مع log (`AlAsma.Admin/Program.cs`، commit `e273719`؛ الـ Seeder اتنقل بعده في `ea91a05`) · status: Fixed

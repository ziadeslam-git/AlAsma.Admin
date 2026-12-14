# P6-06 · Final Checklist — المشروع كامل
Status: Done   Depends on: P6-01, P6-02, P6-03, P6-04, P6-05   Track: Phase 6 · Polish · Final Checklist

## Required
**Phase 1 — Foundation:** BaseEntity, Author, Sale Models صح؛ `[NotMapped]` على ContractStatus و DaysRemaining؛ Global Query Filter على IsDeleted؛ SaveChangesAsync يضبط CreatedAt/UpdatedAt؛ SuperAdmin Seeder لا يتكرر؛ Migration تنشئ DB بدون أخطاء.

**Phase 2 — Auth:** Cookie Auth بالترتيب الصحيح في Middleware؛ Login يتحقق بـ BCrypt؛ Claims تحتوي على Role + NameIdentifier + Name؛ Redirect بعد Login حسب Role؛ Logout بـ POST + AntiForgeryToken؛ `[Authorize]` على كل Controllers.

**Phase 3 — Author CRUD:** Generic Repository + Unit of Work؛ CreateAuthor يضع Role = "Author" دايماً؛ SoftDelete فقط — مش Hard Delete؛ Code لا يتغير في Edit؛ Countdown Timer يعمل كل ثانية.

**Phase 4 — Sales:** TotalAmount = (SalePrice × Quantity) − BasicExpenses؛ TotalAmount يُحسَّب في Service فقط؛ Sales = Hard Delete؛ NetProfit = TotalSales − BasicFees.

**Phase 5 — Dashboards:** Admin Dashboard يعرض إحصائيات صحيحة؛ Author Dashboard يستخرج AuthorId من Claims؛ NetProfit بلون مناسب؛ SuperAdmin Dashboard يعرض Admins فقط.

**Phase 6 — Polish:** Error Pages: 404, 403, 500؛ TempData Notifications موحدة في كل الـ Controllers؛ Navbar يعرض Links حسب Role؛ SuperAdmin يستطيع Create/Delete Admin؛ لا يوجد SuperAdmin ثانٍ يمكن إنشاؤه؛ Program.cs مرتب بالترتيب الصحيح؛ `dotnet run` يعمل بدون أخطاء.

## Implemented
مراجعة البنود مقابل الكود الحالي (التفاصيل في الـ Acceptance تحت). بنود Phase 1–3 اتراجعت هنا بس كـ evidence؛ مهامها في فولدرات المراحل دي.

## Where
- `AlAsma.Admin/Models/Author.cs`، `AlAsma.Admin/Data/AppDbContext.cs`، `AlAsma.Admin/Data/Seeder/SuperAdminSeeder.cs`، `AlAsma.Admin/Data/Migrations/`
- `AlAsma.Admin/Controllers/AccountController.cs`، `AlAsma.Admin/Program.cs`
- `AlAsma.Admin/Services/AuthorService.cs`، `AlAsma.Admin/Services/SaleService.cs`، `AlAsma.Admin/Services/DashboardService.cs`، `AlAsma.Admin/wwwroot/js/app.js`
- `.github/workflows/build.yml`

## Acceptance
Phase 1:
- [x] `[NotMapped]` على `ContractStatus` و`DaysRemaining` — evidence: `Models/Author.cs`
- [x] Global Query Filter على `IsDeleted` — evidence: `HasQueryFilter(a => !a.IsDeleted)`
- [x] `SaveChangesAsync` يضبط CreatedAt/UpdatedAt
- [x] Seeder لا يتكرر — evidence: `AnyAsync(a => a.Role == "SuperAdmin")`
- [ ] Migration تنشئ DB بدون أخطاء — 3 migrations موجودة وبتتطبق عند البداية؛ مش متشغّلة هنا

Phase 2:
- [x] Login بـ BCrypt — evidence: `BCrypt.Net.BCrypt.Verify`
- [x] Claims: NameIdentifier + Name + Role (+ Code)
- [x] Redirect بعد Login حسب Role
- [x] Logout بـ POST + `[ValidateAntiForgeryToken]`
- [x] `[Authorize]` على كل Controllers — بالإضافة لـ fallback policy من `ea91a05`

Phase 3:
- [x] Generic Repository + Unit of Work
- [x] CreateAuthor يضع `Role = "Author"`
- [x] SoftDelete للمؤلفين
- [x] Code لا يتغير في Edit — `AuthorEditDto` من غير Code
- [x] Countdown كل ثانية — evidence: `setInterval(tick, 1000)` في `app.js`

Phase 4:
- [ ] `TotalAmount = (SalePrice × Quantity) − BasicExpenses` — الكود `Math.Max(0, SalePrice × Quantity − BasicExpenses × Quantity)`
- [ ] TotalAmount يُحسَّب في Service فقط — `BulkEditExpenses` بيحسبه في `SaleController`
- [x] Sales = Hard Delete — evidence: `_unitOfWork.Sales.Delete(sale); // Hard delete`
- [ ] `NetProfit = TotalSales − BasicFees` — بيطرح مصروفات العمليات كمان

Phase 5:
- [x] Admin Dashboard إحصائيات من الـ DB
- [x] Author Dashboard من الـ Claims
- [x] NetProfit بلون مناسب
- [ ] SuperAdmin Dashboard يعرض Admins فقط — بيعرض لوحة الإدارة

Phase 6:
- [x] Error Pages 404/403/500
- [ ] TempData Notifications موحدة في كل الـ Controllers — `Warning` مش مستخدم، P2.5 مفتوح
- [x] Navbar حسب Role
- [x] Create/Delete Admin
- [x] مفيش SuperAdmin تاني
- [x] Program.cs مرتب
- [ ] `dotnet run` بدون أخطاء — مش متحقق؛ الـ CI (`build.yml`) بيعمل build بس

## Notes
- الـ checklist في Notion كله مش متعلَّم عليه. البنود اللي مش متحققة متسجّلة بالتفصيل في [P4-02](../phase-04-sales-management/P4-02-sale-service.md) و[P5-02](../phase-05-dashboards/P5-02-author-dashboard.md) و[P5-03](../phase-05-dashboards/P5-03-superadmin-dashboard.md) و[P6-01](P6-01-global-error-handling.md).

## Bugs
None recorded.

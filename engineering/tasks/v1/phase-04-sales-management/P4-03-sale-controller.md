# P4-03 · SaleController في Admin Area
Status: Done   Depends on: P4-02   Track: Phase 4 · Sales Management · قسم 3

## Required
**المسار:** `Areas/Admin/Controllers/SaleController.cs` — `[Area("Admin")]`، `[Authorize(Roles = "Admin,SuperAdmin")]`.

- **`Index` (GET):** `sales = _saleService.GetAllSalesAsync()` → `View(sales)`.
- **`Create` (GET):** `authors = _authorService.GetAllAuthorsAsync()`؛ `ViewBag.Authors = new SelectList(authors, "Id", "Name")`؛ `View(new SaleCreateDto { SaleDate = DateTime.UtcNow })`.
- **`Create` (POST)** `[HttpPost] [ValidateAntiForgeryToken]`: 1. لو `!ModelState.IsValid` → أعد تحميل Authors في `ViewBag.Authors` و`return View(dto)`. 2. `success = _saleService.CreateSaleAsync(dto)`. 3. لو `!success` → `ModelState.AddModelError("", "حدث خطأ أثناء الحفظ — تحقق من بيانات المؤلف")` + أعد تحميل Authors + `return View(dto)`. 4. `TempData["Success"] = "تمت إضافة عملية البيع بنجاح"`. 5. `RedirectToAction("Index")`.
- **`Delete` (GET):** `sale = GetSaleByIdAsync(id)`؛ null → `NotFound()`؛ `View(sale)`.
- **`DeleteConfirmed` (POST)** `[HttpPost, ActionName("Delete")] [ValidateAntiForgeryToken]`: `DeleteSaleAsync(id)`؛ فشل → `NotFound()`؛ `TempData["Success"] = "تم حذف عملية البيع"`؛ Redirect لـ Index.
- **`ByAuthor` (GET) — مبيعات مؤلف محدد:** `GetSalesByAuthorAsync`، `GetTotalSalesByAuthorAsync`، `GetNetProfitByAuthorAsync`؛ `ViewBag.TotalSales`، `ViewBag.NetProfit`، `ViewBag.AuthorId`؛ `View(sales)`.

## Implemented
- `[Area("Admin")]` + `[Authorize(Roles = "Admin,SuperAdmin")]` على الكلاس.
- `GET /Admin/Sale?page&q&field`: `GetAllSalesPaginatedAsync` (10 في الصفحة، `page` أقل حاجة 1) و`ViewBag`: `Authors` (`AuthorOptions.From`: «الاسم · الكود»)، `CurrentPage`، `TotalPages`، `TotalCount`، `TotalRevenue`، `TotalExpenses`، `TotalQuantity`، `SearchQuery`، `SearchField`.
- `GET Create`: `ViewBag.Authors` + `SaleCreateDto { SaleDate = UtcNow }`. `POST Create`: لو الـ ModelState غلط بيرجّع `View("Index", sales)` بكل الـ ViewBag و`TempData["Error"]`؛ لو الحفظ فشل `TempData["Error"]` + Redirect؛ النجاح `TempData["Success"]`. بيمرّر `NameIdentifier` واسم المستخدم كـ «المسجِّل».
- `POST Edit` → `UpdateSaleAsync`. `GET/POST Delete` (`DeleteConfirmed`) بـ `[Authorize(Roles = "SuperAdmin")]`.
- `POST BulkEditExpenses(q, field, newBasicExpenses)` (SuperAdmin بس): `ExecuteUpdateAsync` على السجلات المطابقة للبحث الحالي.
- `GET ByAuthor(authorId, salesPage, operationsPage)` → `DashboardService.GetAuthorDashboardAsync` → `AuthorDashboardDto`.
- التصدير: `Export` (Word) و`ExportPdf` لكل المبيعات، و`ExportWordByAuthor` و`ExportPdfByAuthor` لمؤلف.

## Where
- `AlAsma.Admin/Areas/Admin/Controllers/SaleController.cs`
- `AlAsma.Admin/UI/AuthorOptions.cs` — قائمة المؤلفين
- `AlAsma.Admin/Services/ExportService.cs`، `AlAsma.Admin/Services/PdfExportService.cs` — التصدير

## Acceptance
- [x] `SaleController` في `Areas/Admin` مع `[Authorize(Roles="Admin,SuperAdmin")]`
- [x] `Create GET` يحمّل قائمة Authors في `ViewBag`
- [x] `Create POST` يُعيد تحميل Authors لو في خطأ — بيرجّع صفحة Index مش Create (انظر Notes)
- [x] `ByAuthor` Action موجود ويعرض الإجمالي + صافي الربح — عبر `AuthorDashboardDto`

## Notes
- اختلافات عن Notion: `Index` بقى paginated ببحث (من `f04d617`، والبحث في SQL من `e273719`)؛ الفورم بقى drawer في صفحة Index فـ`Create POST` الغلط بيرجّع `Index`؛ `ByAuthor` بيستخدم `DashboardService` بدل `ViewBag.TotalSales/NetProfit`، والـ NetProfit فيه بيطرح مصروفات العمليات كمان (`e273719`).
- زيادات مش في Notion: `Edit` و`Export` كانوا موجودين في `f04d617`؛ `BulkEditExpenses` في `e273719` ([PL-05](../post-launch/PL-05-code-review-fixes.md))؛ PDF في `ea91a05`.
- صلاحيات: Delete وBulkEdit بقوا SuperAdmin بس في `ea91a05` ([PL-10](../post-launch/PL-10-permissions-security-pdf.md)).

## Bugs
- 2026-03-23 · `Edit` كان بيحسب `TotalAmount` جوه الـ Controller (مكان تاني غير `CalculateTotal`) → fix: `UpdateSaleAsync` في الخدمة (`AlAsma.Admin/Services/SaleService.cs`، commit `e273719`) · status: Fixed
- 2026-04-04 · Code Review P1.3: صفحة المبيعات بتتكسر لو Validation فشل → cause: `Create POST` بيرجّع `View("Index", sales)` ومحضّر `ViewBag.Authors` بس، والـ View محتاج `TotalRevenue/TotalExpenses/TotalQuantity` وبيانات الصفحات → fix: تجهيز كل الـ ViewBag من `GetAllSalesPaginatedAsync(1, 10)` (الخمس قيم) + `TempData["Error"]` (`AlAsma.Admin/Areas/Admin/Controllers/SaleController.cs`، commit `e273719`) · status: Fixed
- 2026-04-04 · Code Review P1.7: Export HTML مكرر في `SaleController` و`Areas/Author/Controllers/DashboardController.cs` → fix: `IExportService` / `ExportService` (`BuildAuthorSalesHtml(AuthorSalesExportDto)`، `BuildAllSalesHtml`) والكنترولرين بيستخدموه (`AlAsma.Admin/Services/ExportService.cs`، commit `e273719`) · status: Fixed
- 2026-10-26 · رقم صفحة صفر أو سالب بيكسر الـ Skip → fix: `page = Math.Max(1, page)` (`SaleController.Index`، commit `ea91a05`) · status: Fixed
- 2026-10-26 · نص المستخدم في تقارير Word كان بيتحط HTML من غير encoding → fix: `WebUtility.HtmlEncode` في `ExportService` (`AlAsma.Admin/Services/ExportService.cs`، commit `ea91a05`) · status: Fixed

# P4-02 · ISaleService + SaleService
Status: Done   Depends on: P4-01   Track: Phase 4 · Sales Management · قسم 2

## Required
**2.1 ISaleService Interface** — `Interfaces/ISaleService.cs`:
`GetAllSalesAsync()`، `GetSalesByAuthorAsync(int authorId)`، `GetSaleByIdAsync(int id)` (`SaleListDto?`)، `CreateSaleAsync(SaleCreateDto dto)` (`bool`)، `DeleteSaleAsync(int id)` (`bool`)، `GetTotalSalesByAuthorAsync(int authorId)` (`decimal`)، `GetNetProfitByAuthorAsync(int authorId)` (`decimal`).

**2.2 SaleService Implementation** — `Services/SaleService.cs`

- **القاعدة الذهبية — `CalculateTotal` (Private Method):** الـ Method الوحيد المسؤول عن حساب TotalAmount في كل النظام: `gross = salePrice * quantity`، `total = gross - basicExpenses`، و`total < 0 ? 0 : total` (لا نسمح بقيمة سالبة).
- **`CreateSaleAsync(dto)`:** 1. تحقق أن Author موجود (`_unitOfWork.Authors.GetByIdAsync(dto.AuthorId)`؛ إذا null أو IsDeleted: return false). 2. `total = CalculateTotal(dto.SalePrice, dto.Quantity, dto.BasicExpenses)`. 3. أنشئ Sale: BookTitle, AuthorId, SalePrice, BasicExpenses من DTO؛ `TotalAmount = total` ← من الحساب؛ Quantity, StoreLocation, SaleDate من DTO. 4. `Sales.AddAsync(sale)` 5. `SaveChangesAsync()` 6. return true.
- **`GetAllSalesAsync()`:** 1. `Sales.GetAllAsync()` 2. لكل Sale، جلب Author بالـ AuthorId 3. Map إلى `List<SaleListDto>` مع AuthorName + AuthorCode 4. ترتيب تنازلي بـ SaleDate (الأحدث أولاً) 5. return.
- **`GetSalesByAuthorAsync(authorId)`:** `GetAllSalesAsync()` ثم `Where(s => s.AuthorId == authorId)`.
- **`DeleteSaleAsync(id)`:** `GetByIdAsync`؛ null → false؛ `Sales.Delete(sale)` ← Hard Delete للـ Sales؛ `SaveChangesAsync()`؛ true.
  > ⚠️ Sales تُحذَف Hard Delete — مش Soft Delete. المؤلف هو اللي عنده Soft Delete.
- **`GetTotalSalesByAuthorAsync(authorId)`:** `sales.Sum(s => s.TotalAmount)` لمبيعات المؤلف.
- **`GetNetProfitByAuthorAsync(authorId)`:** `totalSales = GetTotalSalesByAuthorAsync`؛ `author = Authors.GetByIdAsync`؛ null → 0؛ `return totalSales - author.BasicFees`.

**2.3 تسجيل في Program.cs:** `builder.Services.AddScoped<ISaleService, SaleService>();`

## Implemented
- `ISaleService`: الـ 7 methods + زيادات: `GetAllSalesPaginatedAsync(page, pageSize=10, q, searchField)` بيرجّع `(Sales, TotalCount, TotalRevenue, TotalExpenses, TotalQuantity)`، `UpdateSaleAsync(dto)`، و`CreateSaleAsync(dto, createdById?, createdByName?)`.
- `CalculateTotal(salePrice, quantity, basicExpenses)` = `Math.Max(0, salePrice*quantity − basicExpenses*quantity)`؛ بيستخدمه `CreateSaleAsync` و`UpdateSaleAsync`.
- `BuildSaleProjectionQuery()`: Left join `Sales.Query()` مع `Authors.Query()` لـ `SaleListDto` في SQL (`"بدون مؤلف"` / `"—"` لو المؤلف مش موجود).
- `GetAllSalesPaginatedAsync`: البحث في SQL حسب `field` (`book` افتراضي، `author`، `code`، `store`)، و`Count` و`Sum(TotalAmount)` و`Sum(BasicExpenses*Quantity)` و`Sum(Quantity)` في SQL، ثم `OrderByDescending(SaleDate).ThenByDescending(Id).Skip/Take`.
- `CreateSaleAsync`: بيرفض مؤلف null أو محذوف، وبيخزّن `CreatedById` و`CreatedByName`. `UpdateSaleAsync` بيتحقق من المؤلف الجديد وبيعيد الحساب (ما بيغيّرش `SaleDate`).
- `DeleteSaleAsync`: Hard delete. `GetTotalSalesByAuthorAsync`: `SumAsync(TotalAmount)` في SQL. `GetNetProfitByAuthorAsync`: الإجمالي − `BasicFees`.
- `Program.cs`: `AddScoped<ISaleService, SaleService>()`.

## Where
- `AlAsma.Admin/Interfaces/ISaleService.cs`
- `AlAsma.Admin/Services/SaleService.cs`
- `AlAsma.Admin/Program.cs` — التسجيل
- `AlAsma.Admin/Interfaces/IRepository.cs` — `Query(bool asNoTracking = true)` اللي بيبني عليه الـ projection

## Acceptance
- [x] `CalculateTotal` private وبيرجّع 0 كحد أدنى — evidence: `SaleService.cs`
- [ ] `TotalAmount = (SalePrice × Quantity) − BasicExpenses` — الكود بيطرح `BasicExpenses × Quantity` (انظر Notes)
- [x] `CreateSaleAsync` يتحقق من المؤلف — evidence: `author == null || author.IsDeleted` → false
- [x] Hard delete — evidence: `_unitOfWork.Sales.Delete(sale)`
- [x] `GetNetProfitByAuthorAsync` = الإجمالي − `BasicFees`
- [x] `ISaleService` مسجّل — evidence: `Program.cs`

## Notes
- **المعادلة مختلفة عن Notion من أول commit (`f04d617`):** `BasicExpenses` مصروف للنسخة الواحدة فبيتضرب في الكمية (تعليق الكود: «BasicExpenses is a per-unit cost»). صفحة «طرق الحساب» (2026-04-10) بتوثّق نفس المعادلة.
- في `f04d617` كانت `GetAllSalesAsync` والـ pagination بيجيبوا كل الصفوف والمؤلفين في الميموري؛ اتحوّلوا لـ SQL في `e273719` (انظر Bugs).
- `GetSalesByAuthorAsync` و`GetTotalSalesByAuthorAsync` و`GetNetProfitByAuthorAsync` موجودين بس مش مستخدمين من أي Controller دلوقتي: صفحة `ByAuthor` بتستخدم `DashboardService` ([P4-03](P4-03-sale-controller.md)).
- `UpdateSaleAsync` اتضاف في `e273719` (قبله `Edit` كان بيحسب في الـ Controller)، وفحص المؤلف فيه اتضاف في `ea91a05` ([PL-10](../post-launch/PL-10-permissions-security-pdf.md)).

## Bugs
- 2026-04-04 · Code Review P1.6: الـ Sales pagination بيجيب كل البيانات في الميموري (كل المبيعات + join + filter + paginate في C#) → cause: `GetAllAsync()` على كل الجداول → fix: projection في SQL عبر `Query()` الموجود (من غير `GetQueryable()` جديدة) مع Count/Sum/Skip/Take في SQL، ونفس الـ contract بخمس قيم (`AlAsma.Admin/Services/SaleService.cs`، commit `e273719`) · status: Fixed

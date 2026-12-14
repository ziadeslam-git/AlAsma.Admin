# P3-04 · IAuthorService + AuthorService
Status: Done   Depends on: P3-02, P3-03   Track: 🔖 Phase 3 · Notion §4

## Required
**4.1 `Interfaces/IAuthorService.cs`:**
- `Task<IEnumerable<AuthorListDto>> GetAllAuthorsAsync();`
- `Task<AuthorListDto?> GetAuthorByIdAsync(int id);`
- `Task<bool> CreateAuthorAsync(AuthorCreateDto dto);`
- `Task<bool> UpdateAuthorAsync(AuthorEditDto dto);`
- `Task<bool> SoftDeleteAuthorAsync(int id);`
- `Task<bool> IsCodeUniqueAsync(string code);`

**4.2 `Services/AuthorService.cs`:**
- `GetAllAuthorsAsync()`: (1) `_unitOfWork.Authors.GetAllAsync()` (2) فلتر: استبعاد `Role == "SuperAdmin"` و`Role == "Admin"` (نعرض Authors بس في القائمة) (3) Map إلى `List<AuthorListDto>` مع حساب `ContractStatus` و`DaysRemaining` (4) Return.
- `CreateAuthorAsync(dto)`: (1) تحقق إن Code مش موجود مسبقاً (`IsCodeUniqueAsync`) → إذا موجود: `return false` (2) Author جديد: Name وCode من الـ DTO، `Password = BCrypt.HashPassword(dto.Password)`، `Role = "Author"` دايماً عند الإنشاء من هنا، ContractStart وContractEnd وBasicFees من الـ DTO، `IsDeleted = false` (3) `_unitOfWork.Authors.AddAsync(author)` (4) `_unitOfWork.SaveChangesAsync()` (5) `return true`.
- `UpdateAuthorAsync(dto)`: (1) ابحث بالـ Id → إذا null: `return false` (2) حدّث Name وContractStart وContractEnd وBasicFees (3) إذا `dto.Password` ليس فاضياً → `Password = BCrypt.HashPassword(dto.Password)` (4) Code لا يتغير أبداً (5) `Update(author)` (6) `SaveChangesAsync()` (7) `return true`.
- `SoftDeleteAuthorAsync(id)`: (1) ابحث بالـ Id → إذا null: `return false` (2) `author.IsDeleted = true` (3) `Update(author)` (4) `SaveChangesAsync()` (5) `return true`.

> ⚠️ **لا نستخدم Delete الحقيقي للـ Authors** — Soft Delete دايماً.

## Implemented
- `IAuthorService`: الـ 6 methods + `GetAllAuthorsPaginatedAsync(int page, int pageSize = 10, string? status = null)` بيرجّع `(Authors, TotalCount)`.
- `GetAllAuthorsAsync`: query في SQL على `_unitOfWork.Authors.Query()` بـ `Role != "SuperAdmin" && Role != "Admin"`، projection فيه `SalesCount` و`OperationsCount` (subqueries)، ترتيب `Id` تنازلي، وبعدين `ContractStatus`/`DaysRemaining` بالـ helpers `ComputeContractStatus`/`ComputeDaysRemaining` (نفس قواعد الـ Model).
- `GetAllAuthorsPaginatedAsync`: نفس الفلتر + فلتر حالة اختياري (`active` نهاية بعد 20 يوم، `soon` خلال 20 يوم، `expired` انتهت، `undefined` من غير نهاية)، `CountAsync` ثم `Skip/Take` في SQL.
- `GetAuthorByIdAsync`: `GetByIdAsync` وبيرجّع `null` لو الصف SuperAdmin أو Admin.
- `CreateAuthorAsync`: `IsCodeUniqueAsync` ثم Author بـ `Role = "Author"` و`IsDeleted = false` وBCrypt.
- `UpdateAuthorAsync`: بيرفض SuperAdmin/Admin، بيحدّث Name والعقد والرسوم، الباسورد بس لو `!string.IsNullOrWhiteSpace`، والـ Code ما بيتلمسش.
- `SoftDeleteAuthorAsync`: بيرفض SuperAdmin/Admin، `IsDeleted = true` ثم `Update` و`SaveChangesAsync`.
- `IsCodeUniqueAsync`: `Query().IgnoreQueryFilters().AnyAsync(a => a.Code == code)` (الكود بتاع مؤلف محذوف soft محجوز برضه).

## Where
- `AlAsma.Admin/Interfaces/IAuthorService.cs`
- `AlAsma.Admin/Services/AuthorService.cs`

## Acceptance
- [x] Code uniqueness في Create — evidence: `CreateAuthorAsync` → `IsCodeUniqueAsync`
- [x] `Role = "Author"` دايماً — evidence: `CreateAuthorAsync`
- [x] Update ما بيغيرش الـ Code، والباسورد بس لو مش فاضي — evidence: `UpdateAuthorAsync`
- [x] Soft Delete بس — evidence: `SoftDeleteAuthorAsync`
- [x] استبعاد SuperAdmin وAdmin — evidence: `Where(a => a.Role != "SuperAdmin" && a.Role != "Admin")`

## Notes
- `f04d617`: `GetAllAuthorsAsync` كان بيحمّل كل المؤلفين وكل المبيعات في الميموري، والـ pagination كانت في الميموري. `e273719` (2026-04-06) نقل الفلتر والعدّ والـ pagination لـ SQL عن طريق `Query()`.
- `f847489` (2026-04-08): `OperationsCount`.
- `ea91a05` (2026-10-26): `IsCodeUniqueAsync` بـ `IgnoreQueryFilters()` (قبلها كود مؤلف محذوف كان بيعدّي الفحص ويخبط في الـ unique index).
- `7c23507` (2026-10-26): فلتر حالة العقد في `GetAllAuthorsPaginatedAsync`.
- الفلتر بيستبعد SuperAdmin وAdmin (`!=`) مش `== "Author"` زي جدول الأخطاء الشائعة؛ النتيجة واحدة طالما الأدوار 3 بس.

## Bugs
None recorded.

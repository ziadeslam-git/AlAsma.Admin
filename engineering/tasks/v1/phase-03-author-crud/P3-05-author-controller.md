# P3-05 · AuthorController في Admin Area
Status: Done   Depends on: P3-04, P2-05   Track: 🔖 Phase 3 · Notion §5

## Required
**المسار:** `Areas/Admin/Controllers/AuthorController.cs` — `[Area("Admin")]`، `[Authorize(Roles = "Admin,SuperAdmin")]`.

**Actions:**
- `Index` (GET): `var authors = await _authorService.GetAllAuthorsAsync()` ثم `return View(authors)`.
- `Create` (GET): `return View(new AuthorCreateDto())`.
- `Create` (POST): (1) `if (!ModelState.IsValid) return View(dto)` (2) `CreateAuthorAsync(dto)` (3) لو فشل → `ModelState.AddModelError("Code", "الكود مستخدم مسبقاً")` و`return View(dto)` (4) `TempData["Success"] = "تم إضافة المؤلف بنجاح"` (5) `RedirectToAction("Index")`.
- `Edit` (GET): (1) `GetAuthorByIdAsync(id)` (2) `if (author == null) return NotFound()` (3) Map author → `AuthorEditDto` (4) `return View(dto)`.
- `Edit` (POST): (1) `if (!ModelState.IsValid) return View(dto)` (2) `UpdateAuthorAsync(dto)` (3) `if (!success) return NotFound()` (4) `TempData["Success"] = "تم تعديل بيانات المؤلف"` (5) `RedirectToAction("Index")`.
- `Delete` (GET): (1) `GetAuthorByIdAsync(id)` (2) `if (author == null) return NotFound()` (3) `return View(author)` ← صفحة تأكيد.
- `Delete` (POST) — اسمه `DeleteConfirmed`، `[HttpPost, ActionName("Delete")]`، `[ValidateAntiForgeryToken]`: (1) `SoftDeleteAuthorAsync(id)` (2) `if (!success) return NotFound()` (3) `TempData["Success"] = "تم حذف المؤلف"` (4) `RedirectToAction("Index")`.

## Implemented
- `[Area("Admin")]`، `[Authorize(Roles = "Admin,SuperAdmin")]` على الـ class.
- `Index(int page = 1, string? status = null)`: `page` أقل حاجة 1، `status` لازم يكون `active`/`soon`/`expired`/`undefined` وإلا null، `GetAllAuthorsPaginatedAsync(page, 10, status)`، و`ViewBag.Status`/`CurrentPage`/`TotalPages`/`TotalCount`.
- Create/Edit/Delete (GET وPOST) عليهم `[Authorize(Roles = "SuperAdmin")]`، بنفس المنطق والرسائل المطلوبة؛ POSTs عليها `[ValidateAntiForgeryToken]`.
- `Edit` GET بيعمل map لـ `AuthorEditDto` وبيحط `ViewBag.Code` للعرض بس؛ `Edit` POST لو ModelState غلط بيرجّع `ViewBag.Code` قبل `View(dto)`.
- `DeleteConfirmed` بـ `[HttpPost, ActionName("Delete")]`.

## Where
- `AlAsma.Admin/Areas/Admin/Controllers/AuthorController.cs`

## Acceptance
- [x] الـ attributes على الـ controller — evidence: `AuthorController.cs`
- [x] الـ 7 actions بالمنطق والرسائل المطلوبة — evidence: `AuthorController.cs`

## Notes
- `Index` بيستخدم `GetAllAuthorsPaginatedAsync` (10 في الصفحة) بدل `GetAllAuthorsAsync` من أول commit `f04d617`.
- `ea91a05` (2026-10-26): Create/Edit/Delete بقوا SuperAdmin بس، والـ Admin بيشوف القائمة read-only (Notion كان مدّي الـ Admin الـ CRUD كله)؛ و`page` بقى أقل حاجة 1.
- `7c23507` (2026-10-26): بارامتر `status` لفلتر حالة العقد.

## Bugs
None recorded.

# P6-03 · SuperAdmin — Admin Management كامل
Status: Done   Depends on: Phase 5   Track: Phase 6 · Polish · قسم 3

## Required
**3.1 AdminManagementController** — `Areas/SuperAdmin/Controllers/AdminManagementController.cs`، `[Area("SuperAdmin")]`، `[Authorize(Roles = "SuperAdmin")]`.

Actions:
- `Index` (GET): جلب كل Authors بـ Role == "Admin" → `View(admins)`.
- `Create` (GET): `View(new AuthorCreateDto())`.
- `Create` (POST) `[ValidateAntiForgeryToken]`: 1. `if (!ModelState.IsValid) return View(dto)` 2. تحقق من Code uniqueness → إذا مكرر: ModelState Error + `return View(dto)` 3. أنشئ Author جديد: نفس منطق `AuthorService.CreateAuthorAsync` لكن `Role = "Admin"` (مش "Author") 4. `TempData["Success"] = "تم إنشاء Admin جديد"` 5. `RedirectToAction("Index")`.
  - ⚠️ قاعدة: SuperAdmin لا يستطيع إنشاء SuperAdmin آخر من هنا. `Role = "Admin"` ثابتة في هذا الـ Action — لا تأتي من الـ Form.
- `Delete` (GET): 1. جلب Author بـ Id مع التحقق أن Role == "Admin" 2. إذا null أو Role != "Admin": `return NotFound()` 3. `return View(author)` — صفحة تأكيد.
- `DeleteConfirmed` (POST) `[HttpPost, ActionName("Delete")]` `[ValidateAntiForgeryToken]`: 1. جلب Author بـ Id 2. تحقق أن Role == "Admin" (ليس SuperAdmin أو Author) 3. `author.IsDeleted = true` 4. `SaveChangesAsync()` 5. `TempData["Success"] = "تم حذف Admin بنجاح"` 6. `RedirectToAction("Index")`.

**3.2 Views** — `Areas/SuperAdmin/Views/AdminManagement/`:
- `Index.cshtml`: جدول Admins: الاسم، الكود، تاريخ الإنشاء، إجراءات (حذف)؛ زر "إضافة Admin جديد".
- `Create.cshtml`: نفس Create Author لكن العنوان "إضافة Admin جديد"، بدون ContractStart/ContractEnd/BasicFees (اختياري للـ Admin)، hint: "Role سيكون Admin تلقائياً".
- `Delete.cshtml`: تأكيد حذف Admin باسمه وكوده.

## Implemented
- Controller بالـ Area والـ Authorize المطلوبين.
- `Index`: Admins بـ `Role == "Admin" && !IsDeleted`.
- `Create` POST: Code unique (شامل المحذوفين soft)، `Role = "Admin"` ثابتة (تعليق «never from form»)، عقد null ورسوم 0، BCrypt للباسورد، `catch DbUpdateException` برسالة كود مكرر، `TempData["Success"] = "تم إنشاء Admin جديد بنجاح"`.
- زيادة عن Notion: `Edit` GET/POST (الاسم وكلمة المرور، Role لازم "Admin").
- `Delete` GET (Role لازم "Admin" وإلا `NotFound`) → `_ConfirmDeletePage`؛ `DeleteConfirmed` → `IsDeleted = true` + `TempData["Success"] = "تم حذف الـ Admin بنجاح"`.
- Views: `Index` (المدير، الكود، تعديل/حذف؛ كروت على الموبايل؛ زر «Admin جديد»)، `Create` («إضافة Admin جديد»، `ShowContract = false`)، `Edit`، `Delete`.

## Where
- `AlAsma.Admin/Areas/SuperAdmin/Controllers/AdminManagementController.cs`
- `AlAsma.Admin/Areas/SuperAdmin/Views/AdminManagement/Index.cshtml`، `Create.cshtml`، `Edit.cshtml`، `Delete.cshtml`
- `AlAsma.Admin/Views/Shared/_AuthorCreateForm.cshtml`، `_AuthorEditForm.cshtml`، `_ConfirmDeletePage.cshtml`

## Acceptance
- [x] SuperAdmin يستطيع Create/Delete Admin
- [x] لا يوجد SuperAdmin ثانٍ يمكن إنشاؤه — evidence: `Role = "Admin"` ثابتة
- [x] Delete بيرفض أي Role غير Admin — evidence: `author.Role != "Admin"` → `NotFound()`
- [ ] عمود «تاريخ الإنشاء» في الجدول — مش موجود
- [ ] hint «Role سيكون Admin تلقائياً» — الـ subtitle «المدير يدير الموقع نيابةً عنك دون صلاحيات الحذف»

## Notes
- الـ Controller بيستخدم `IUnitOfWork` مباشرة مش `AuthorService`.
- `dbdc91f` ضاف استبعاد المحذوفين من القائمة ورسالة الكود المكرر و`catch DbUpdateException` والحذف بـ `IsDeleted = true` ([PL-01](../post-launch/PL-01-ui-fixes-admin-management.md)). `8625d79` ضاف إظهار/إخفاء الباسورد. `ea91a05` خلّى كود المحذوف soft مش بيتعاد استخدامه. `79df6fe` شال حقول العقد والرسوم من فورم الـ Admin (كانت ظاهرة اختيارية).

## Bugs
- 2026-03-26 · Admins المحذوفين soft كانوا بيظهروا في القائمة، وإنشاء كود مكرر كان بيوقع بخطأ DB → fix: فلتر `!IsDeleted` + رسالة كود مكرر + `catch DbUpdateException` (`AlAsma.Admin/Areas/SuperAdmin/Controllers/AdminManagementController.cs`، commit `dbdc91f`) · status: Fixed

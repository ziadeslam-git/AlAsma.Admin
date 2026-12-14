# P3-06 · Views: Index / Create / Edit / Delete
Status: Done   Depends on: P3-05   Track: 🔖 Phase 3 · Notion §6

## Required
**المسار:** `Areas/Admin/Views/Author/`

**6.1 Index.cshtml** — `@model IEnumerable<AuthorListDto>`:
- عنوان + زر "إضافة مؤلف جديد" (رابط لـ Create)
- `TempData["Success"]` notification إذا موجود
- جدول بالأعمدة: # · الاسم · الكود · تاريخ العقد · حالة العقد · الأيام المتبقية · إجراءات
- **حالة العقد:** Badge ملوّن: "نشط" → `badge bg-success`؛ "ينتهي قريباً" → `badge bg-warning text-dark`؛ "منتهي" → `badge bg-danger`؛ "غير محدد" → `badge bg-secondary`
- **الأيام المتبقية:** إذا `DaysRemaining != null` → `<span class="countdown" data-deadline="@author.ContractEnd?.ToString("o")">جاري الحساب...</span>`؛ إذا `null` → "—"
- **إجراءات:** أزرار Edit + Delete لكل صف

**6.2 Create.cshtml** — `@model AuthorCreateDto`: عنوان "إضافة مؤلف جديد"، form بـ POST لـ Create فيه `asp-validation-summary="ModelOnly"`، وحقول: Name، Code ("الكود")، Password ("كلمة المرور"، type password)، ContractStart ("بداية العقد"، type date)، ContractEnd ("نهاية العقد"، type date)، BasicFees ("المصاريف الأساسية"، number step 0.01)، كل حقل معاه `asp-validation-for` للي عليهم validation؛ زر "إضافة" ورابط "إلغاء" للـ Index؛ و`_ValidationScriptsPartial` في section Scripts.

**6.3 Edit.cshtml** — `@model AuthorEditDto`: نفس Create لكن: بدون حقل Code (اعرضه كـ `<p>` فقط للقراءة)؛ Password حقل اختياري مع hint "اتركه فاضياً إذا لا تريد تغييره"؛ زر Submit "حفظ التعديلات".

**6.4 Delete.cshtml** — `@model AuthorListDto`: عنوان "تأكيد الحذف"، "هل أنت متأكد من حذف المؤلف: **@Model.Name**؟"، ملاحظة "سيتم إخفاء المؤلف ولن يُحذف نهائياً."، form بـ POST لـ Delete فيه hidden `Id`، زر "تأكيد الحذف" ورابط "إلغاء".

## Implemented
- **Index:** header "المؤلفون" وزر "مؤلف جديد" (للـ SuperAdmin بس)؛ toolbar فيه بحث في صفوف الصفحة الحالية (`data-filter-input`، بالاسم أو الكود) وchips لحالة العقد (الكل/نشط/ينتهي قريباً/منتهي) بتروح للسيرفر بـ `status`؛ جدول: المؤلف (اسم + كود)، العقد (البداية ← النهاية + progress bar)، الحالة (`Badges.Contract` + "متبقي N يوم")، الرسوم الأساسية، المبيعات، العمليات، إجراءات (عرض صفحة المؤلف `Sale/ByAuthor`، وEdit وDelete للـ SuperAdmin)؛ نسخة كروت للموبايل؛ empty state؛ `_Pagination`.
- **Create:** `_AuthorCreateForm` (Name، كود الدخول، كلمة المرور مع إظهار/إخفاء، بداية/نهاية العقد date، المصروفات الأساسية number step 0.01 min 0، validation summary ModelOnly و`asp-validation-for`)، زر "حفظ المؤلف" و"إلغاء"، و`_ValidationScriptsPartial`.
- **Edit:** `_AuthorEditForm`: الكود input read-only (`ViewBag.Code`) مع hint "الكود لا يتغير بعد الإنشاء."، "كلمة مرور جديدة (اختياري)" بـ placeholder "اتركها فارغة للإبقاء على الحالية"، زر "حفظ التعديلات".
- **Delete:** من الجدول بيفتح `_DeleteModal` ("حذف المؤلف؟"، "سيُحذف حساب المؤلف حذفاً ناعماً: يختفي من القوائم وتبقى مبيعاته وعملياته محفوظة.") بـ POST لـ `Delete`؛ و`Delete.cshtml` (`_ConfirmDeletePage`) هي صفحة التأكيد الاحتياطية لما JavaScript مقفول. الاتنين forms بـ tag helper (antiforgery تلقائي).
- رسائل `TempData` بتظهر toasts من `_Notifications` في الـ layout.

## Where
- `AlAsma.Admin/Areas/Admin/Views/Author/Index.cshtml`، `Create.cshtml`، `Edit.cshtml`، `Delete.cshtml`
- `AlAsma.Admin/Views/Shared/_AuthorCreateForm.cshtml`، `_AuthorEditForm.cshtml`، `_ConfirmDeletePage.cshtml`، `_DeleteModal.cshtml`، `_Notifications.cshtml`، `_Pagination.cshtml`
- `AlAsma.Admin/UI/Components.cs` — `Badges.Contract`
- `AlAsma.Admin/wwwroot/js/app.js` — فلتر الصفوف وفتح الـ modal

## Acceptance
- [x] الـ 4 Views — evidence: `Areas/Admin/Views/Author/`
- [x] Badge ملوّن حسب الحالة — evidence: `Badges.Contract` (success/warning/danger/neutral)
- [x] Code read-only في Edit والباسورد اختياري — evidence: `_AuthorEditForm.cshtml`
- [x] Delete بـ POST + antiforgery — evidence: `_DeleteModal.cshtml` و`_ConfirmDeletePage.cshtml`
- [ ] Countdown في عمود "الأيام المتبقية" — اتشال من الجدول في `010ccf7`، والمعروض "متبقي N يوم" ثابت + progress bar (الـ countdown الحي في كارت العقد، انظر [P3-07](P3-07-countdown-timer.md))

## Notes
- `f04d617`: الـ views كانت Tailwind (مش Bootstrap) وفيها الـ countdown في الجدول. `dbdc91f` (2026-03-26) أضاف كروت الموبايل، و`8625d79` (2026-03-27) عدّل Create/Edit.
- `010ccf7` (2026-10-26): الـ design system؛ الفورمات بقت partials مشتركة مع إدارة الـ Admins، والحذف بقى modal من الجدول مع صفحة احتياطية.
- `7c23507` (2026-10-26): chips فلتر حالة العقد.

## Bugs
- 2026-04-04 · Delete Flow مش منتظم: جزء من الحذف inline من الجدول وجزء بيروح صفحة تأكيد (Code Review P2.1) → fix: `010ccf7` وحّد الحذف في المؤلفين والـ Admins والمبيعات والعمليات على `_DeleteModal` من الصف، وكل واحد ليه صفحة تأكيد احتياطية لما JavaScript مقفول (`AlAsma.Admin/Views/Shared/_DeleteModal.cshtml`) · status: Fixed — ملاحظة: صفحة Prompts (تصحيح 12) كانت طالبة الحذف يفضل page-based، والتنفيذ اختار modal

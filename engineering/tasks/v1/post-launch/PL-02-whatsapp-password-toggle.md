# PL-02 · لينك دعم واتساب + إظهار/إخفاء كلمة المرور
Status: Done   Depends on: PL-01   Track: Post-launch · 2026-03-27

## Required
المصدر: commit `8625d79` («add Whatsup») والـ diff بتاعه؛ مفيش صفحة Notion.

## Implemented
- زر/لينك دعم واتساب في صفحة الدخول والـ footer والـ layout.
- زر إظهار/إخفاء كلمة المرور في فورم إضافة وتعديل المؤلف والـ Admin.
- شيل blocks الـ TempData المكتوبة جوه `Sale/Index` و`Author/Index` و`Sale/ByAuthor` (الإشعارات بقت من `_Notifications` بس).
- تعديلات كروت الموبايل في لوحة المؤلف.

## Where
- النهارده: `AlAsma.Admin/Views/Account/Login.cshtml` و`AlAsma.Admin/Views/Shared/_MoreSheet.cshtml` (واتساب)؛ `data-toggle-password` في `AlAsma.Admin/Views/Shared/_AuthorCreateForm.cshtml` و`_AuthorEditForm.cshtml` و`AlAsma.Admin/wwwroot/js/app.js`

## Acceptance
- [x] لينك الدعم موجود في الدخول وفي قائمة «حسابي»
- [x] زر إظهار كلمة المرور شغال من `app.js`

## Notes
- `_Footer.cshtml` اتشال في `010ccf7`؛ زر واتساب بقى أخضر بأيقونة واتساب في `7c23507`. رقم الدعم مش متسجّل هنا.

## Bugs
None recorded.

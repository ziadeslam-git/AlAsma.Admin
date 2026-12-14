# PL-01 · إصلاحات العرض على الموبايل + AdminManagement
Status: Done   Depends on: Phase 6   Track: Post-launch · 2026-03-26

## Required
المصدر: commit `dbdc91f` («fix bug») والـ diff بتاعه؛ مفيش صفحة Notion. الهدف من الـ diff: صفحات تشتغل على الموبايل، وإدارة الـ Admins ماتعرضش المحذوفين وماتقعش على كود مكرر.

## Implemented
- إعادة ترتيب 14 View (المؤلفون، المبيعات، الداشبورد، لوحة المؤلف، إدارة الـ Admins، `_Layout`) عشان تعرض كروت على الموبايل وجدول على الديسكتوب.
- صفحة إضافة بيع اتعملت من جديد، وبحث في جدول المبيعات على الديسكتوب والموبايل.
- `AdminManagementController`: استبعاد المحذوفين soft، رسالة للكود المكرر، `catch DbUpdateException`، الحذف بـ `IsDeleted = true` مباشرة.

## Where
- `AlAsma.Admin/Areas/SuperAdmin/Controllers/AdminManagementController.cs`
- Views المؤلفين والمبيعات والداشبورد والـ Admins و`_Layout` (الشكل ده اتبدّل كله في [PL-12](PL-12-al-asma-pro-design-system.md))

## Acceptance
- [x] قائمة الـ Admins من غير المحذوفين — evidence: `Role == "Admin" && !IsDeleted`
- [x] كود مكرر بيرجّع رسالة مش exception

## Notes
- منطق AdminManagement لسه زي ما هو؛ الـ Views اتكتبت من جديد في `010ccf7`.

## Bugs
- 2026-03-26 · Admins محذوفين بيظهروا وكود مكرر بيوقع بخطأ DB → متسجّل في [P6-03](../phase-06-polish-superadmin/P6-03-admin-management.md) (commit `dbdc91f`) · status: Fixed

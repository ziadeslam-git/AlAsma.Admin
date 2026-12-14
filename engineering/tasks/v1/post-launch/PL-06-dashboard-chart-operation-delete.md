# PL-06 · رسم المبيعات في الداشبورد + صفحة تأكيد حذف العملية
Status: Done   Depends on: PL-05   Track: Post-launch · 2026-04-08

## Required
المصدر: commit `f847489` («digram») والـ diff بتاعه؛ وCode Review P2.1 (الحذف بصفحة تأكيد).

## Implemented
- رسم SVG للمبيعات في داشبورد الإدارة (اتشال في `411e0da`، ورجع رسم جديد في [PL-14](PL-14-dashboard-charts-contract-filter.md)).
- `Operation/Delete.cshtml` + `Delete` GET و`DeleteConfirmed` POST في `OperationController`.
- `GetOperationByIdAsync` بيرجّع `OperationListDto`؛ `AuthorListDto.OperationsCount` في قائمة المؤلفين.

## Where
- `AlAsma.Admin/Areas/Admin/Controllers/OperationController.cs` (`Delete`، `DeleteConfirmed`)
- `AlAsma.Admin/Interfaces/IOperationService.cs`، `AlAsma.Admin/Services/OperationService.cs`
- `AlAsma.Admin/DTOs/Author/AuthorListDto.cs`، `AlAsma.Admin/Services/AuthorService.cs`

## Acceptance
- [x] حذف العملية بصفحة تأكيد — النهارده `_ConfirmDeletePage` + `_DeleteModal`
- [x] عدد العمليات في قائمة المؤلفين

## Notes
None.

## Bugs
None recorded.

# PL-08 · عرض «المجموع» في الجداول
Status: Done   Depends on: PL-06   Track: Post-launch · 2026-04-10 → 2026-04-16

## Required
المصدر: صفحة «طرق الحساب» في Notion (2026-04-10): معادلة كل شاشة، وعمود «المجموع» في الجداول كان بيعرض `SalePrice × Quantity` مش الصافي؛ + commits `411e0da` («SaleService updatr») و`0dafd8c` («TotalAmount»).

## Implemented
- `411e0da`: `Sale/Index` و`Sale/ByAuthor` يحسبوا الصافي جوه الـ View (`Math.Max(0, SalePrice × Quantity − BasicExpenses × Quantity)`)؛ لوحة المؤلف اتغيّرت لـ `SalePrice × Quantity`؛ رسم الداشبورد اتشال؛ عنوان «سجل المبيعات».
- `0dafd8c`: لوحة المؤلف رجعت لـ `TotalAmount`.
- النهائي (`ea91a05`): كل الـ Views بتعرض `TotalAmount` المخزّن.

## Where
- `AlAsma.Admin/Areas/Admin/Views/Sale/Index.cshtml`، `AlAsma.Admin/Views/Shared/_AuthorDashboard.cshtml`

## Acceptance
- [x] «المجموع» = `TotalAmount` في كل الجداول

## Notes
- المعادلة في الـ Service: `Math.Max(0, SalePrice × Quantity − BasicExpenses × Quantity)` ([P4-02](../phase-04-sales-management/P4-02-sale-service.md)).

## Bugs
- 2026-04-10 · عمود «المجموع» بقيمتين لنفس السجل → متسجّل في [P4-04](../phase-04-sales-management/P4-04-sale-views.md) (commits `411e0da`، `0dafd8c`، `ea91a05`) · status: Fixed
- 2026-04-16 · لوحة المؤلف عرضت `SalePrice × Quantity` بعد `411e0da` → متسجّل في [P5-02](../phase-05-dashboards/P5-02-author-dashboard.md) (commit `0dafd8c`) · status: Fixed

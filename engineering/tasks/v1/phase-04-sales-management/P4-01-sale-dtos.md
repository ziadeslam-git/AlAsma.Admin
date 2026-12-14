# P4-01 · Sale DTOs
Status: Done   Depends on: Phase 1–3   Track: Phase 4 · Sales Management · قسم 1

## Required
**المسار:** `DTOs/Sale/`

**1.1 SaleCreateDto**

| Property | Type | Validation |
| --- | --- | --- |
| BookTitle | string | `[Required]`, `[MaxLength(200)]` |
| AuthorId | int | `[Required]`, `[Range(1, int.MaxValue)]` |
| SalePrice | decimal | `[Required]`, `[Range(0.01, double.MaxValue)]` |
| BasicExpenses | decimal | `[Required]`, `[Range(0, double.MaxValue)]` |
| Quantity | int | `[Required]`, `[Range(1, int.MaxValue)]` |
| StoreLocation | string | `[Required]`, `[MaxLength(200)]` |
| SaleDate | DateTime | Default = DateTime.UtcNow |

> ⚠️ **TotalAmount غائب تماماً من الـ DTO** — لا يأتي من الـ Frontend أبداً.

**1.2 SaleListDto**

| Property | Type | Notes |
| --- | --- | --- |
| Id | int | |
| BookTitle | string | |
| AuthorId | int | |
| AuthorName | string | مجلوب من Author.Name |
| AuthorCode | string | مجلوب من Author.Code |
| SalePrice | decimal | |
| BasicExpenses | decimal | |
| TotalAmount | decimal | المحسوب في Service |
| Quantity | int | |
| StoreLocation | string | |
| SaleDate | DateTime | |

## Implemented
- `SaleCreateDto`: كل الحقول والـ validation زي الجدول، برسائل خطأ عربي (مثلاً «يجب اختيار مؤلف»)، و`SaleDate = DateTime.UtcNow` default. مفيش `TotalAmount`.
- زيادة على Notion: `Id` (0 = جديد، > 0 = تعديل) عشان نفس الـ DTO بيخدم `Edit`.
- `SaleListDto`: كل حقول الجدول + `CreatedByName` (string?, اسم اللي سجّل العملية).

## Where
- `AlAsma.Admin/DTOs/Sale/SaleCreateDto.cs`
- `AlAsma.Admin/DTOs/Sale/SaleListDto.cs`

## Acceptance
- [x] `SaleCreateDto` بدون `TotalAmount` — evidence: `SaleCreateDto.cs`
- [x] `SaleListDto` يشمل `AuthorName` + `AuthorCode` — evidence: `SaleListDto.cs`

## Notes
- `Id` على `SaleCreateDto` اتضاف قبل أول commit (موجود في `f04d617`) لدعم تعديل العملية من نفس الفورم.
- `CreatedByName` اتضاف في `79df6fe` (2026-11-05) — [PL-15](../post-launch/PL-15-who-registered-author-picker.md).

## Bugs
None recorded.

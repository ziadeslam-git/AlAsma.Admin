# P3-03 · Author DTOs (Create / Edit / List)
Status: Done   Depends on: P1-03   Track: 🔖 Phase 3 · Notion §3

## Required
**المسار:** `DTOs/Author/`

**3.1 AuthorCreateDto**

| Property | Type | Validation |
| --- | --- | --- |
| Name | string | `[Required]`, `[MaxLength(100)]` |
| Code | string | `[Required]`, `[MaxLength(50)]` |
| Password | string | `[Required]`, `[MinLength(6)]`, `[MaxLength(100)]` |
| ContractStart | DateTime? | Optional |
| ContractEnd | DateTime? | Optional |
| BasicFees | decimal | `[Range(0, double.MaxValue)]` |

**3.2 AuthorEditDto**

| Property | Type | Validation |
| --- | --- | --- |
| Id | int | Required |
| Name | string | `[Required]`, `[MaxLength(100)]` |
| Password | string? | Optional — إذا فاضي لا يتغير |
| ContractStart | DateTime? | Optional |
| ContractEnd | DateTime? | Optional |
| BasicFees | decimal | `[Range(0, double.MaxValue)]` |

> ⚠️ **Code لا يظهر في Edit** — لا يتغير بعد الإنشاء.

**3.3 AuthorListDto**

| Property | Type | Notes |
| --- | --- | --- |
| Id | int | |
| Name | string | |
| Code | string | |
| ContractStart | DateTime? | |
| ContractEnd | DateTime? | |
| BasicFees | decimal | |
| ContractStatus | string | يُحسَّب من Author Model |
| DaysRemaining | int? | يُحسَّب من Author Model |

## Implemented
- `AuthorCreateDto`: كل الحقول بالـ validation المطلوب، مع رسائل خطأ عربي ("الاسم مطلوب"، "الكود مطلوب"، "كلمة المرور مطلوبة"، "كلمة المرور يجب أن تكون 6 أحرف على الأقل"، "المصاريف الأساسية يجب أن تكون رقمًا موجبًا").
- `AuthorEditDto`: `Id` (int من غير attribute)، `Name`، `Password?` عليه `[MinLength(6)]` و`[MaxLength(100)]` (فاضي = من غير تغيير)، `ContractStart?`، `ContractEnd?`، `BasicFees`؛ **مفيش `Code`**.
- `AuthorListDto`: الحقول الـ 8 + `SalesCount` و`OperationsCount`.

## Where
- `AlAsma.Admin/DTOs/Author/AuthorCreateDto.cs`
- `AlAsma.Admin/DTOs/Author/AuthorEditDto.cs`
- `AlAsma.Admin/DTOs/Author/AuthorListDto.cs`

## Acceptance
- [x] الـ 3 DTOs بالـ Validation — evidence: الملفات فوق
- [x] مفيش `Code` في `AuthorEditDto` — evidence: `AuthorEditDto.cs`

## Notes
- `SalesCount` موجود من `f04d617`، و`OperationsCount` اتضاف في `f847489` (2026-04-08).
- `ea91a05` (2026-10-26): `[MinLength(6)]` و`[MaxLength(100)]` على `AuthorEditDto.Password` (Notion كان سايبه Optional من غير validation).
- `AuthorEditDto` و`AuthorCreateDto` بيستخدمهم كمان `AdminManagementController` (إدارة الـ Admins في SuperAdmin area).

## Bugs
None recorded.

# P2-03 · LoginDto
Status: Done   Depends on: P1-01   Track: 🔐 Phase 2 · Notion §3

## Required
**المسار:** `DTOs/Auth/LoginDto.cs`

| Property | Type | Validation |
| --- | --- | --- |
| Code | string | `[Required]`, `[MaxLength(50)]` |
| Password | string | `[Required]`, `[MaxLength(100)]` |

> **مهم:** الـ DTO فقط هو اللي يصل للـ Controller — مش الـ Author Entity مباشرة.

## Implemented
- `LoginDto`: `Code` (`[Required(ErrorMessage = "الكود مطلوب")]`، `[MaxLength(50)]`) و`Password` (`[Required(ErrorMessage = "كلمة المرور مطلوبة")]`، `[MaxLength(100)]`)، والاتنين default `string.Empty`.
- `AccountController.Login(LoginDto dto)` بياخد الـ DTO بس.

## Where
- `AlAsma.Admin/DTOs/Auth/LoginDto.cs`

## Acceptance
- [x] الـ Validation attributes — evidence: `LoginDto.cs`
- [x] الـ Controller بياخد الـ DTO — evidence: `AccountController.Login(LoginDto dto)`

## Bugs
None recorded.

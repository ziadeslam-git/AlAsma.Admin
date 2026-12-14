# P1-03 · Author Model
Status: Done   Depends on: P1-02   Track: 🏗️ Phase 1 · Notion §2.2

## Required
**المسار:** `Models/Author.cs`

**الـ Columns المخزنة في DB:**

| Property | Type | Constraints |
| --- | --- | --- |
| Id | int | PK — من BaseEntity |
| Name | string | Required, MaxLength(100) |
| Code | string | Required, Unique — كود الدخول |
| Password | string | Required — Hashed |
| Role | string | Required — "SuperAdmin" / "Admin" / "Author" |
| ContractStart | DateTime? | Nullable |
| ContractEnd | DateTime? | Nullable |
| BasicFees | decimal | Default = 0 — المصاريف الأساسية الثابتة |
| IsDeleted | bool | Default = false — Soft Delete |

**الـ Calculated Properties (لا تُخزَّن في DB — `[NotMapped]`):**
- `ContractStatus`: إذا `ContractEnd == null` → "غير محدد"؛ إذا `DateTime.UtcNow > ContractEnd` → "منتهي"؛ إذا `(ContractEnd - DateTime.UtcNow).TotalDays <= 20` → "ينتهي قريباً"؛ غير ذلك → "نشط".
- `DaysRemaining`: إذا `ContractEnd == null` → null؛ غير ذلك → `(int)(ContractEnd.Value - DateTime.UtcNow).TotalDays`؛ إذا كانت القيمة سالبة → 0.

**Navigation Property:** `ICollection<Sale> Sales` — One-to-Many.

## Implemented
- `Author : BaseEntity` بكل الأعمدة: `Name` (`[Required]`، `[MaxLength(100)]`)، `Code` (`[Required]`، `[MaxLength(100)]`)، `Password` (`[Required]`، BCrypt hash)، `Role` (`[Required]`، default `"Author"`)، `ContractStart?`، `ContractEnd?`، `BasicFees` (`[Required]`، default `0m`)، `IsDeleted` (default `false`).
- `[NotMapped] ContractStatus`: days = `(ContractEnd - UtcNow).TotalDays`؛ `<= 0` → "منتهي"، `<= 20` → "ينتهي قريباً"، غير كده "نشط"، ومن غير `ContractEnd` → "غير محدد".
- `[NotMapped] DaysRemaining`: `null` من غير `ContractEnd`، وإلا الأيام الصحيحة مع أقل قيمة 0.
- `ICollection<Sale> Sales = new List<Sale>()`.
- الـ Unique على `Code` في `AppDbContext` (`IX_Authors_Code`).

## Where
- `AlAsma.Admin/Models/Author.cs`
- `AlAsma.Admin/Data/AppDbContext.cs` — unique index وdefault values وquery filter

## Acceptance
- [x] كل الأعمدة بالـ constraints — evidence: `Models/Author.cs` و`20260322222609_InitialCreate`
- [x] `ContractStatus` و`DaysRemaining` عليهم `[NotMapped]` بالقواعد المطلوبة — evidence: `Models/Author.cs`

## Notes
- `Code` عليه `[MaxLength(100)]` (Notion ما حددش طول)، بينما `LoginDto` و`AuthorCreateDto` بيحدّوه بـ 50.
- نفس القواعد متكررة في `AuthorService.ComputeContractStatus` و`ComputeDaysRemaining` عشان الـ projection في SQL ما بيقدرش يستخدم الـ `[NotMapped]` (انظر [P3-04](../phase-03-author-crud/P3-04-author-service.md)).

## Bugs
None recorded.

# P1-04 · Sale Model
Status: Done   Depends on: P1-02, P1-03   Track: 🏗️ Phase 1 · Notion §2.3

## Required
**المسار:** `Models/Sale.cs`

**الـ Columns المخزنة في DB:**

| Property | Type | Constraints |
| --- | --- | --- |
| Id | int | PK — من BaseEntity |
| BookTitle | string | Required, MaxLength(200) |
| AuthorId | int | FK → Authors(Id) |
| SalePrice | decimal | Required, > 0 |
| BasicExpenses | decimal | Required, >= 0 — مصروفات تُخصَم |
| TotalAmount | decimal | Required — يُحسَّب في Service |
| Quantity | int | Required, > 0 |
| StoreLocation | string | Required — نص حر |
| SaleDate | DateTime | Default = DateTime.UtcNow |

**Navigation Property:** `Author Author` — Many-to-One.

> ⚠️ **قاعدة صارمة:** `TotalAmount` **لا يُحسَّب في الـ Model** — يُحسَّب في `SaleService` فقط: `TotalAmount = (SalePrice × Quantity) − BasicExpenses`

## Implemented
- `Sale : BaseEntity`: `BookTitle` (`[Required]`، `[MaxLength(200)]`)، `int? AuthorId`، `Author? Author`، `SalePrice` (`[Range(0.01, max)]`)، `BasicExpenses` (`[Range(0, max)]`)، `TotalAmount` (بدون حساب في الـ Model)، `Quantity` (`[Required]`، `[Range(1, max)]`)، `StoreLocation` (`[Required]`)، `SaleDate`.
- `CreatedById?` و`CreatedByName?` (`[MaxLength(100)]`) لاسم اللي سجّل البيعة.
- الحساب في `SaleService.CalculateTotal`.

## Where
- `AlAsma.Admin/Models/Sale.cs`
- `AlAsma.Admin/Services/SaleService.cs` — `CalculateTotal`
- `AlAsma.Admin/Data/AppDbContext.cs` — precision 18,2 والعلاقة والـ default لـ `SaleDate`

## Acceptance
- [x] الأعمدة والعلاقة — evidence: `Models/Sale.cs` و`20260322222609_InitialCreate`
- [x] `TotalAmount` مش بيتحسب في الـ Model — evidence: `Models/Sale.cs` (التعليق "Must be set by SaleService")

## Notes
- `AuthorId` في الكود `int?` (nullable) من أول commit `f04d617`، عشان البيعة تفضل موجودة لو المؤلف اتحذف soft؛ Notion طلب `int`.
- المعادلة في الكود: `TotalAmount = (SalePrice × Quantity) − (BasicExpenses × Quantity)` (المصروفات للنسخة، ومع حد أدنى 0 بـ `Math.Max`)، مش `− BasicExpenses` زي نص Phase 1؛ نفس المعادلة اللي صفحة Code Review اعتمدتها لـ "صافي الإيراد".
- `CreatedById` و`CreatedByName` اتضافوا في `79df6fe` (2026-11-05) مع Migration `20261104221111_AddCreatedByToSalesAndOperations`.

## Bugs
None recorded.

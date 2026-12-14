# P1-02 · BaseEntity
Status: Done   Depends on: P1-01   Track: 🏗️ Phase 1 · Notion §2.1

## Required
**المسار:** `Models/BaseEntity.cs`

**المتطلبات:**
- Abstract class (لا تُنشأ منها كائنات مباشرة)
- تحتوي على: `Id` (int PK)، `CreatedAt` (DateTime)، `UpdatedAt` (DateTime)
- `CreatedAt` يُضبط تلقائياً عند الإنشاء فقط
- `UpdatedAt` يُحدَّث تلقائياً عند كل تعديل
- يرثها كل Entity آخر في المشروع

## Implemented
- `public abstract class BaseEntity` فيه `int Id`، `DateTime CreatedAt`، `DateTime UpdatedAt`.
- الضبط التلقائي مش في الـ class نفسه؛ بيتعمل في `AppDbContext.SaveChangesAsync` (انظر [P1-05](P1-05-app-db-context.md)).
- اللي بيرثوه: `Author`، `Sale`، `Operation`.

## Where
- `AlAsma.Admin/Models/BaseEntity.cs`
- `AlAsma.Admin/Models/Author.cs`، `Sale.cs`، `Operation.cs` — `: BaseEntity`

## Acceptance
- [x] Abstract وفيه الـ 3 properties — evidence: `Models/BaseEntity.cs`
- [x] كل Entity بيرثه — evidence: `Author`، `Sale`، `Operation`

## Bugs
None recorded.

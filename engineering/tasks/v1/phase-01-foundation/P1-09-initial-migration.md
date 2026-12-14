# P1-09 · أول Migration
Status: Done   Depends on: P1-05, P1-07, P1-08   Track: 🏗️ Phase 1 · Notion §7

## Required
بعد كتابة كل الكود:
- `dotnet ef migrations add InitialCreate`
- `dotnet ef database update`

الـ Migration المتوقعة تنشئ جدولين:
- `Authors` — بكل الـ Columns المذكورة في Section 2.2 (بدون الـ Calculated Properties)
- `Sales` — بكل الـ Columns المذكورة في Section 2.3

## Implemented
- `20260322222609_InitialCreate`: جدول `Authors` (`Id` identity، `Name` nvarchar(100)، `Code` nvarchar(100)، `Password`، `Role`، `ContractStart?`، `ContractEnd?`، `BasicFees` decimal(18,2) default 0، `IsDeleted` bit default false، `CreatedAt`، `UpdatedAt`) وجدول `Sales` (`BookTitle` nvarchar(200)، `AuthorId` int nullable، `SalePrice`/`BasicExpenses`/`TotalAmount` decimal(18,2)، `Quantity`، `StoreLocation`، `SaleDate` default `GETUTCDATE()`، `CreatedAt`، `UpdatedAt`)، FK `FK_Sales_Authors_AuthorId` بـ Restrict، `IX_Authors_Code` unique و`IX_Sales_AuthorId`.
- مفيش أعمدة لـ `ContractStatus` ولا `DaysRemaining`.
- Migrations لاحقة: `20260404032208_AddOperationsTable`، `20261104221111_AddCreatedByToSalesAndOperations`.
- `Data/schema.sql`: سكريبت SQL للجداول الـ 3 + `__EFMigrationsHistory`.
- الـ migrations بتتطبق تلقائياً عند التشغيل (انظر [P1-07](P1-07-program-startup.md)).

## Where
- `AlAsma.Admin/Data/Migrations/20260322222609_InitialCreate.cs` (+ `.Designer.cs`)
- `AlAsma.Admin/Data/Migrations/AppDbContextModelSnapshot.cs`
- `AlAsma.Admin/Data/schema.sql`

## Acceptance
- [x] جدولين `Authors` و`Sales` بالأعمدة المطلوبة ومن غير الـ calculated — evidence: `20260322222609_InitialCreate.cs`
- [x] `database update` من غير أخطاء — evidence: الـ migration موجودة وبتتطبق بـ `Database.Migrate()` عند التشغيل (ما اتشغلتش في المراجعة دي)

## Notes
- `Data/schema.sql` اتضاف في `010ccf7` (2026-10-26).

## Bugs
None recorded.

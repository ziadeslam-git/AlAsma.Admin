# P1-05 · AppDbContext
Status: Done   Depends on: P1-03, P1-04   Track: 🏗️ Phase 1 · Notion §3

## Required
**المسار:** `Data/AppDbContext.cs`

**المتطلبات:**
1. يرث `DbContext`
2. يحتوي على: `DbSet<Author> Authors` و `DbSet<Sale> Sales`
3. **في `OnModelCreating`:**
   - `Author.Code` → Unique Index
   - `Author.IsDeleted` → Default Value = false
   - `Author.BasicFees` → Default Value = 0
   - `Sale.SaleDate` → Default Value = `DateTime.UtcNow`
   - العلاقة: Author → Sales (One-to-Many)
   - **Cascade Delete = Restrict** (لا نحذف السيلز لما نحذف المؤلف — Soft Delete بدل كده)
   - فلترة Global Query Filter على `Author`: `IsDeleted == false` (كل الـ Queries تتجاهل المحذوف)
4. **Override `SaveChangesAsync`:**
   - قبل الحفظ، اضبط `CreatedAt` للـ Entities الجديدة
   - اضبط `UpdatedAt` لكل Entities المعدَّلة
   - استخدم `ChangeTracker` لتحقيق ذلك

## Implemented
- `AppDbContext : DbContext` بـ `DbSet<Author> Authors`، `DbSet<Sale> Sales`، و`DbSet<Operation> Operations`.
- Author: `HasIndex(Code).IsUnique()`، `IsDeleted` default `false`، `BasicFees` default `0m` و`HasPrecision(18, 2)`، `HasQueryFilter(a => !a.IsDeleted)`.
- Sale: `SaleDate` `HasDefaultValueSql("GETUTCDATE()")`، precision 18,2 لـ `SalePrice` و`BasicExpenses` و`TotalAmount`، `HasOne(Author).WithMany(Sales).HasForeignKey(AuthorId).OnDelete(DeleteBehavior.Restrict)`.
- Operation: `OperationDate` default `GETUTCDATE()`، precision للمبالغ، FK لـ Author بـ Restrict.
- `SaveChangesAsync` override: على `ChangeTracker.Entries<BaseEntity>()`؛ Added → `CreatedAt` و`UpdatedAt` = `DateTime.UtcNow`؛ Modified → `CreatedAt.IsModified = false` و`UpdatedAt` = `UtcNow`.

## Where
- `AlAsma.Admin/Data/AppDbContext.cs`
- `AlAsma.Admin/Data/Migrations/AppDbContextModelSnapshot.cs`

## Acceptance
- [x] Unique index على `Code` — evidence: `IX_Authors_Code` في `20260322222609_InitialCreate`
- [x] Global Query Filter على `IsDeleted` — evidence: `HasQueryFilter` في `AppDbContext`
- [x] Restrict على العلاقة — evidence: `ReferentialAction.Restrict` في `InitialCreate`
- [x] `CreatedAt`/`UpdatedAt` تلقائي بـ `ChangeTracker` — evidence: `AppDbContext.SaveChangesAsync`

## Notes
- `SaleDate` default بـ SQL `GETUTCDATE()` بدل `DateTime.UtcNow` في الكود (نفس المعنى، بيتحسب في SQL Server).
- `Operations` والـ configuration بتاعها اتضافوا في `e273719` (2026-04-06) مع Migration `20260404032208_AddOperationsTable` (شغل Phase 6/post-launch).
- override لـ `SaveChangesAsync` بس؛ `SaveChanges()` المتزامن مش متغطي (الكود كله بيستخدم الـ async).

## Bugs
None recorded.

# P3-01 · Generic Repository (`IRepository<T>` + `GenericRepository<T>`)
Status: Done   Depends on: P1-05   Track: 🔖 Phase 3 · Notion §1

## Required
**1.1 IRepository Interface** — `Interfaces/IRepository.cs`، Generic: `IRepository<T> where T : BaseEntity`، بالـ Methods:
- `Task<IEnumerable<T>> GetAllAsync();`
- `Task<T?> GetByIdAsync(int id);`
- `Task AddAsync(T entity);`
- `void Update(T entity);`
- `void Delete(T entity);`
- `Task<bool> ExistsAsync(int id);`

**1.2 GenericRepository Implementation** — `Repositories/GenericRepository.cs`:
- يرث: `IRepository<T>`؛ Constructor يستقبل `AppDbContext`
- `GetAllAsync()` → `_context.Set<T>().ToListAsync()`
- `GetByIdAsync(id)` → `_context.Set<T>().FindAsync(id)`
- `AddAsync(entity)` → `_context.Set<T>().AddAsync(entity)`
- `Update(entity)` → `_context.Set<T>().Update(entity)`
- `Delete(entity)` → `_context.Set<T>().Remove(entity)` (لكن مع Author نستخدم Soft Delete — انظر Section 4)
- `ExistsAsync(id)` → `_context.Set<T>().AnyAsync(e => e.Id == id)`

## Implemented
- `IRepository<T> where T : BaseEntity` بالـ 6 methods المطلوبة + 3 زيادة:
  - `IQueryable<T> Query(bool asNoTracking = true)` — نقطة الدخول المعتمدة للـ queries في SQL (filter/aggregate/pagination)؛ default `AsNoTracking()`.
  - `Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null)`
  - `Task<bool> AnyAsync(Expression<Func<T, bool>> predicate)`
- `GenericRepository<T>` بينفّذهم كلهم على `_context.Set<T>()` بنفس الـ mapping المطلوب.

## Where
- `AlAsma.Admin/Interfaces/IRepository.cs`
- `AlAsma.Admin/Repositories/GenericRepository.cs`

## Acceptance
- [x] الـ Interface Generic بالـ constraint — evidence: `IRepository.cs`
- [x] كل الـ Methods متنفذة — evidence: `GenericRepository.cs`

## Notes
- `e273719` (2026-04-06): `Query()` و`CountAsync` و`AnyAsync` اتضافوا عشان الـ pagination والعدّ يتعملوا في SQL. صفحة Prompts (تصحيح 2 و11 على Prompt 6) طلبت استخدام `Query()` بدل `GetQueryable()` جديدة، والكود ماشي على ده (تعليق في الـ interface: "No extra GetQueryable() method is needed").

## Bugs
None recorded.

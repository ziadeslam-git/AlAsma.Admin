# P3-02 · Unit of Work + التسجيل في Program.cs
Status: Done   Depends on: P3-01   Track: 🔖 Phase 3 · Notion §2

## Required
**2.1 IUnitOfWork Interface** — `Interfaces/IUnitOfWork.cs`:
- `IRepository<Author> Authors { get; }`
- `IRepository<Sale> Sales { get; }`
- `Task<int> SaveChangesAsync();`

**2.2 UnitOfWork Implementation** — `Repositories/UnitOfWork.cs`:
- Constructor يستقبل `AppDbContext`
- يُنشئ الـ Repositories بـ Lazy Initialization (ينشئهم عند أول طلب بس)
- `SaveChangesAsync()` → `_context.SaveChangesAsync()`
- يُطبّق `IDisposable`

**2.3 تسجيل في Program.cs:**
- `builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();`
- `builder.Services.AddScoped<IAuthorService, AuthorService>();`

## Implemented
- `IUnitOfWork`: `Authors`، `Sales`، `Operations` (`IRepository<...>`) و`SaveChangesAsync()`.
- `UnitOfWork : IUnitOfWork, IDisposable`: الـ repositories lazy بـ `??= new GenericRepository<T>(_context)`، `SaveChangesAsync()` بيمرر لـ `_context`، و`Dispose()` بيعمل dispose للـ context.
- `Program.cs`: `AddScoped<IUnitOfWork, UnitOfWork>()` و`AddScoped<IAuthorService, AuthorService>()`، ومعاهم `ISaleService`، `IOperationService`، `IDashboardService`، `IExportService`، `IPdfExportService`.

## Where
- `AlAsma.Admin/Interfaces/IUnitOfWork.cs`
- `AlAsma.Admin/Repositories/UnitOfWork.cs`
- `AlAsma.Admin/Program.cs` — التسجيل

## Acceptance
- [x] الـ Interface والـ Implementation — evidence: الملفين فوق
- [x] Lazy initialization و`IDisposable` — evidence: `UnitOfWork.cs`
- [x] `AddScoped` في `Program.cs` — evidence: `Program.cs`

## Notes
- `e273719` (2026-04-06): `Operations` repository اتضاف.

## Bugs
None recorded.

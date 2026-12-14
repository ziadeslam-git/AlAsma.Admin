# P5-04 · تسجيل IDashboardService في Program.cs
Status: Done   Depends on: P5-01   Track: Phase 5 · Dashboards · قسم 4

## Required
`builder.Services.AddScoped<IDashboardService, DashboardService>();`

## Implemented
- `AddScoped<IDashboardService, DashboardService>()` في `Program.cs` (بالأسماء الكاملة للـ namespaces). `DashboardService` بيستقبل `IUnitOfWork` و`ISaleService` و`IAuthorService`.

## Where
- `AlAsma.Admin/Program.cs`

## Acceptance
- [x] `IDashboardService` مسجّل في `Program.cs`

## Notes
None.

## Bugs
None recorded.

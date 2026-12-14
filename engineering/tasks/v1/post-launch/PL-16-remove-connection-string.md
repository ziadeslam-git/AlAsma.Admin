# PL-16 · إخراج الـ connection string من appsettings.json
Status: Done   Depends on: PL-15   Track: Post-launch · 2026-12-10

## Required
المصدر: commit `4dcb1d6` («fix(security): remove database connection string from appsettings.json»)، اتدمج في `b01e148` (PR #1): الـ connection string تيجي بس من User Secrets (تطوير) أو environment variable `ConnectionStrings__DefaultConnection` (الاستضافة).

## Implemented
- `appsettings.json` من غير `ConnectionStrings`.
- `Program.cs` بيقرأ `DefaultConnection` وبيرمي exception برسالة واضحة لو مش موجودة.

## Where
- `AlAsma.Admin/appsettings.json`، `AlAsma.Admin/Program.cs`

## Acceptance
- [x] مفيش connection string في `appsettings.json`
- [x] التطبيق بيقف برسالة لو الـ connection string ناقصة

## Notes
- القيمة القديمة موجودة في تاريخ git قبل `4dcb1d6`؛ لو لسه شغالة لازم تتغيّر (مش بنكرّرها هنا).

## Bugs
- 2026-12-10 · connection string حقيقية كانت متسجّلة في `appsettings.json` → fix: شيلها واعتماد User Secrets / environment variable (`AlAsma.Admin/appsettings.json`، commit `4dcb1d6`) · status: Fixed

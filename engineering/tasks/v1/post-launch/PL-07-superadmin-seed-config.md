# PL-07 · إخراج بيانات الـ SuperAdmin من appsettings.json
Status: Done   Depends on: PL-05   Track: Post-launch · 2026-04-08

## Required
المصدر: commit `e587e92` («move super admin»). الـ Seeder من `e273719` بيقرأ `SuperAdmin:Name/Code/Password` من الـ configuration وبيتخطى الـ seeding لو قيمة ناقصة أو placeholder، والـ `appsettings.Example.json` بيشرح المفاتيح.

## Implemented
- قسم `SuperAdmin` اتشال من `appsettings.json`؛ القيم بتيجي من User Secrets أو environment variables.
- `SuperAdminSeeder`: لو فيه SuperAdmin خلاص بيرجع؛ لو قيمة ناقصة/placeholder بيكتب warning ويرجع؛ غير كده بيعمل hash بـ BCrypt ويضيف seeded SuperAdmin (credentials kept outside the repo).

## Where
- `AlAsma.Admin/Data/Seeder/SuperAdminSeeder.cs`، `AlAsma.Admin/appsettings.json`، `AlAsma.Admin/appsettings.Example.json`

## Acceptance
- [x] مفيش بيانات SuperAdmin في `appsettings.json`

## Notes
- القيم القديمة موجودة في تاريخ git قبل `e587e92`؛ لو لسه مستخدمة لازم تتغيّر (مش بنكرّرها هنا).

## Bugs
None recorded.

# P1-08 · appsettings.json
Status: Done   Depends on: P1-01   Track: 🏗️ Phase 1 · Notion §6

## Required
`appsettings.json` فيه:
- `ConnectionStrings:DefaultConnection` — اتصال SQL Server محلي (Trusted Connection) على قاعدة `AlAsmaDb`.
- `SuperAdmin`: `Name` و`Code` و`Password` — seeded SuperAdmin (credentials kept outside the repo).
- `Logging:LogLevel` (`Default` = Information، `Microsoft.AspNetCore` = Warning) و`AllowedHosts` = `*`.

## Implemented
- `appsettings.json` فيه `Logging` و`AllowedHosts` بس؛ مفيش connection string ولا section `SuperAdmin`.
- `appsettings.Example.json` بيوثّق الـ keys (`ConnectionStrings:DefaultConnection`، `SuperAdmin:Name/Code/Password`) بقيم placeholder.
- `appsettings.Development.json` فيه connection string محلي (LocalDB) للتطوير.
- القيم الحقيقية بتيجي من user-secrets (`UserSecretsId` في الـ csproj) أو env vars (`ConnectionStrings__DefaultConnection`، `SuperAdmin__*`).
- `.gitignore` بيتجاهل `LocalData/`.

## Where
- `AlAsma.Admin/appsettings.json`
- `AlAsma.Admin/appsettings.Example.json`
- `AlAsma.Admin/appsettings.Development.json`
- `AlAsma.Admin/AlAsma.Admin.csproj` — `UserSecretsId`

## Acceptance
- [x] `Logging` و`AllowedHosts` — evidence: `appsettings.json`
- [x] الـ app بيقرا `DefaultConnection` و`SuperAdmin:*` من الـ configuration — evidence: `Program.cs` و`SuperAdminSeeder.cs`
- [ ] `ConnectionStrings` و`SuperAdmin` جوه `appsettings.json` نفسه — اتشالوا عمداً (انظر Bugs)، والـ keys موثّقة في `appsettings.Example.json`

## Notes
- `e587e92` (2026-04-08) شال section `SuperAdmin` من `appsettings.json`.
- `ea91a05` (2026-10-26) أضاف `appsettings.Development.json` باتصال LocalDB.
- `4dcb1d6` (2026-12-10، PR #1) شال الـ connection string من `appsettings.json`؛ و`e6f7771` (رسالته `ConnectionStrings__DefaultConnection`) هو اسم الـ env var المستخدم.
- القيم القديمة لسه موجودة في الـ git history قبل `e587e92` و`4dcb1d6`.

## Bugs
- 2026-04-04 · secrets حقيقية (connection string السيرفر وبيانات دخول الـ SuperAdmin) جوه `appsettings.json` في الـ repo (Code Review: الـ P0 ده "مستثنى بقرار المشروع"، والـ Prompts استثنت تعديل `appsettings.json` عشان ما يكسرش السيرفر الخارجي) → fix: `e587e92` شال الـ SuperAdmin section، و`e273719` شال القيم الافتراضية من الـ seeder، و`4dcb1d6` شال الـ connection string؛ القيم بقت من user-secrets/env (`AlAsma.Admin/appsettings.json`) · status: Fixed

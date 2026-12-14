# P1-01 · إنشاء المشروع والـ Packages وهيكل الـ Folders
Status: Done   Depends on: —   Track: 🏗️ Phase 1 · Notion §1

## Required
**1.1 إنشاء المشروع:** `dotnet new mvc -n AlAsma.Admin` ثم `cd AlAsma.Admin`.

**1.2 Packages المطلوبة:**
- `Microsoft.EntityFrameworkCore.SqlServer`
- `Microsoft.EntityFrameworkCore.Tools`
- `BCrypt.Net-Next`

**1.3 هيكل الـ Folders (أنشئها يدوياً):**
- `Areas/SuperAdmin/{Controllers,Views}`، `Areas/Admin/{Controllers,Views}`، `Areas/Author/{Controllers,Views}`
- `Models/`
- `DTOs/Auth/`، `DTOs/Author/`، `DTOs/Sale/`
- `Interfaces/`، `Repositories/`، `Services/`
- `Data/Seeder/`
- `Controllers/`

## Implemented
- مشروع MVC واحد `AlAsma.Admin` (`Microsoft.NET.Sdk.Web`، `net10.0`، `Nullable` و`ImplicitUsings` enabled، `UserSecretsId` موجود)، داخل solution `AlAsma.Admin.slnx`.
- Packages: `BCrypt.Net-Next` 4.2.0، `Microsoft.EntityFrameworkCore` و`.SqlServer` و`.Tools` 10.0.14، و`QuestPDF` و`System.Security.Cryptography.Pkcs` (اتضافوا بعدين).
- كل الـ Folders المطلوبة موجودة، وزيادة عليها: `DTOs/Dashboard/`، `DTOs/Operation/`، `UI/` (helpers للـ Views)، `Data/Migrations/`.
- `dotnet-tools.json` فيه `dotnet-ef`.

## Where
- `AlAsma.Admin.slnx`، `AlAsma.Admin/AlAsma.Admin.csproj`
- `AlAsma.Admin/dotnet-tools.json`
- `AlAsma.Admin/Areas/`، `Models/`، `DTOs/`، `Interfaces/`، `Repositories/`، `Services/`، `Data/Seeder/`، `Controllers/`
- `.github/workflows/build.yml` — restore + build + فحص الـ packages المصابة

## Acceptance
- [x] المشروع بيتبني — evidence: `.github/workflows/build.yml`
- [x] الـ 3 Packages متثبتة — evidence: `AlAsma.Admin.csproj`
- [x] هيكل الـ Folders — evidence: الـ folders الموجودة في `AlAsma.Admin/`

## Notes
- `dotnet-tools.json` اتضاف في `881d9af` (2026-03-23).
- `ea91a05` (2026-10-26): ترقية EF Core لـ 10.0.14 و`BCrypt.Net-Next` لـ 4.2.0 و`dotnet-ef` لـ 10.0.14، وإضافة `System.Security.Cryptography.Pkcs` 10.0.14 مباشرة لحل advisory عالي الخطورة؛ و`QuestPDF` لتصدير PDF.
- `010ccf7` (2026-10-26): CI workflow اتضاف.

## Bugs
None recorded.

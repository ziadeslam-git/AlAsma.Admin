# P2-02 · Packages المطلوبة للـ Auth
Status: Done   Depends on: P1-01   Track: 🔐 Phase 2 · Notion §2

## Required
`dotnet add package Microsoft.AspNetCore.Authentication.Cookies`

> ملاحظة: في ASP.NET Core 8 ده موجود في الـ Framework — مش محتاج تضيفه إلا لو اتطلب.

## Implemented
- مفيش package منفصل: الـ Cookie Authentication جاي من الـ shared framework (`Microsoft.NET.Sdk.Web`، `net10.0`). الـ BCrypt من `BCrypt.Net-Next` (من [P1-01](../phase-01-foundation/P1-01-project-setup-packages.md)).

## Where
- `AlAsma.Admin/AlAsma.Admin.csproj`

## Acceptance
- [x] الـ Cookie Authentication متاح من غير package إضافي — evidence: `using Microsoft.AspNetCore.Authentication.Cookies` في `AccountController.cs` والـ csproj من غير الـ package

## Bugs
None recorded.

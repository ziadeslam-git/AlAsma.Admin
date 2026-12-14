# PL-09 · Service dependencies لـ SQL محلي
Status: Done   Depends on: PL-08   Track: Post-launch · 2026-04-16

## Required
المصدر: commit `00f7103` («LoclDB»)؛ مفيش صفحة Notion.

## Implemented
- `serviceDependencies.json` و`serviceDependencies.local.json` بيعرّفوا dependency من نوع mssql لـ Visual Studio.

## Where
- `AlAsma.Admin/Properties/serviceDependencies.json`، `AlAsma.Admin/Properties/serviceDependencies.local.json`

## Acceptance
- [x] الملفين موجودين

## Notes
- اتصال LocalDB للتطوير في `appsettings.Development.json` اتضاف بعدين في `ea91a05`.

## Bugs
None recorded.

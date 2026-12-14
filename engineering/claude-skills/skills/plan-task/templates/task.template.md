<!-- <ID> = the next repo-wide V2-ANN (highest V2-A number under engineering/tasks/ + 1). File: V2-ANN-short-english-slug.md inside engineering/tasks/v2/phase-NN-slug/, with its row in that phase README. No week folders. -->

# <ID> · <عنوان التاسك في سطر>

Status: To Do   Depends on: —

## What

<المشكلة اللي بنحلها: business case أو bug، في سطر أو اتنين. مفيش حلول هنا.>

## Why

<ليه دخلت دلوقتي. المصدر: `engineering/BRD.md` § <section> و/أو `engineering/TRD.md` § <section>.>

## How

1. Model: <entity / column / [NotMapped] field, or "no model change"> — `AlAsma.Admin/Models/<Type>.cs`.
2. DbContext / migration: <Fluent config, migration name, `Data/schema.sql` update, or "no schema change"> — `AlAsma.Admin/Data/`.
3. Repository / UoW: <new repository on `IUnitOfWork`, or "uses `Query()` as is"> — `AlAsma.Admin/Repositories/`.
4. Service: <method on `I<Name>Service` + calculation> — `AlAsma.Admin/Interfaces/`, `AlAsma.Admin/Services/`.
5. DTO: <create/list DTO + validation attributes> — `AlAsma.Admin/DTOs/<Module>/`.
6. Controller: <Area/Controller/Action, `[Authorize(Roles = "...")]`, TempData messages> — `AlAsma.Admin/Areas/<Area>/Controllers/`.
7. Razor view: <view + shared partials + `app.js` data attributes> — `AlAsma.Admin/Areas/<Area>/Views/`, `Views/Shared/`.

## Acceptance Criteria

- [ ] <سلوك يتقاس: Admin يفتح /Admin/Sale ويشوف ...>
- [ ] <حالة رفض: Author يفتح /Admin/... → AccessDenied>
- [ ] `dotnet build AlAsma.Admin/AlAsma.Admin.csproj`: 0 errors, no new warnings.
- [ ] Manual check of <page> as <role>, phone and laptop width, light and dark.

## Blockers

None. <أو: Waits on <ID> Qn (<السؤال باختصار>) — السؤال عايش في التاسك دي بس، مش بيتكرر هنا.>

## Open Questions

- Q1: <سؤال>؟ → waiting
- Q2: <سؤال>؟ → <الإجابة> (owner, YYYY-MM-DD) · recorded in `engineering/BRD.md` § <section>

## Bugs

None recorded.

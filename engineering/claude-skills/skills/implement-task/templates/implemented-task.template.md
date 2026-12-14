# <ID> · <عنوان التاسك>

Status: Done   Depends on: <IDs or —>

## Required

<What / Why / How / Acceptance Criteria من التاسك المخططة، منقولة زي ما هي، مش ملخص.>

## Implemented

- <Type / rule> — <what it does>
- `<Area>/<Controller>/<Action>` (`GET`/`POST`) → <roles, redirect, TempData message>
- <migration name and columns, or "no schema change">
- Verify: build <0 errors, N warnings>; manual check <page, role, width, theme>; tests absent (no test project).

## Where

- `AlAsma.Admin/Models/<Type>.cs` — <what it holds>
- `AlAsma.Admin/Services/<Name>Service.cs` — <calculation / query>
- `AlAsma.Admin/Areas/<Area>/Controllers/<Name>Controller.cs` — <actions>
- `AlAsma.Admin/Areas/<Area>/Views/<Name>/<View>.cshtml` — <page>

## Acceptance

- [x] <criterion> — evidence: `path:line` or manual check (<page, role>)
- [ ] <criterion not met> — <why>

## Notes

- Decided: <Q> → <answer> (owner, YYYY-MM-DD) · now in `engineering/BRD.md` § <section>
- Owner's step: <apply migration `<Name>` to production / deploy> — only if there is one.

## Bugs

None recorded.

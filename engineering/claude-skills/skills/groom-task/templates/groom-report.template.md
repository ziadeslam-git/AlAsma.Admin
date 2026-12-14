# Groom report · <ID> · <عنوان التاسك>

Date: YYYY-MM-DD   Status before: <To Do | Blocked | Ready>   Depends on: <IDs and their status>

## Current logic

- <الكود بيعمل إيه النهارده> — `path:line`

## Impact on the code

| Layer | Files | Change |
| --- | --- | --- |
| Model | `AlAsma.Admin/Models/...` | <new / changed / none> |
| DbContext / migration | `AlAsma.Admin/Data/...` | <schema change yes/no> |
| Repository / UoW | `AlAsma.Admin/Repositories/...` | |
| Service | `AlAsma.Admin/Services/...` | |
| DTO | `AlAsma.Admin/DTOs/...` | |
| Controller | `AlAsma.Admin/Areas/<Area>/Controllers/...` | |
| Razor view | `AlAsma.Admin/Areas/<Area>/Views/...`, `Views/Shared/...` | |

Roles affected: <SuperAdmin / Admin / Author>

## Drift

| Item | Task says | Code / BRD / TRD / earlier task says | Action |
| --- | --- | --- | --- |
| <field, formula, permission, page> | <...> | <...> (`path:line` or doc § section) | <ask Q1 / fix task / update BRD / none> |

## Questions

1. <سؤال>؟ Options: a) <...> b) <...>. Recommended: <a>, because <...>.

## Rewrite decision

- Rewrite: <yes / no>; sections: <What, How, Acceptance Criteria>
- Docs to update: <`engineering/BRD.md` § <section>, ... / none>
- Status after: <Ready | Blocked (Q1, Q2) | To Do (waits on <ID>) | Done or Cancelled (already in code: `path:line`)>

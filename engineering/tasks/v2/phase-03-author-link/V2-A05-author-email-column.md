# V2-A05 · إيميل الحساب (`Author.Email`، نفس إيميل المتجر)
Status: Ready   Depends on: —

## What

An admin account (an `Author` row of any role) has no email, so nothing says which admin account belongs to which store
account. Add a nullable `Author.Email`, unique when set and compared without letter case, that SuperAdmin types by hand
in the existing create and edit forms of Admin and Author accounts. It must be the same email the person uses for their
store account. The email is the only link between the two systems: the admin matches a store person to an admin account
by it (V2-A07, V2-A08). Nothing creates an admin account automatically.

## Why

- R3 «وبرضه تتسجل للمؤلف في الجزئية ديت».
- R4 «المؤلف اللي هيتعمل له حساب على الاسم ادمن اللي معمولين على المتجر يبقوا موجودين في الاسم ادمن».
- R5 «… في الاسماء ادمن مفيش الكلام ده، احنا اللي بنعمل الحسابات بايدينا».
- R9 (Ziad, 2026-12-14 16:57): «احنا عندنا في أدمن احنا معينين أدمن في الاسم أدمن والاسم برو … فأنا عايز اللي يكون عنده
  إيميل هنا الإيميل يتكريت هنا برضو … يعني الناس اللي متعينين ادمن في المتجر يظهروا في الاسم ادمن. الناس المؤلفين هكذا
  الامر».
- Ziad, 2026-12-14 18:23, asked whether the admin account of a store admin is made automatically from the store or by
  hand with the same email and linked by that email: «أعمله باليد بنفس الإيميل».
- [integration.md § Authors and identity](../../../integration.md#authors-and-identity) and
  [§ Changes in this repo](../../../integration.md#changes-in-this-repo), row V2-A05.
- Q1 is answered (the admin keeps the email); Q2 and Q3 below are unanswered.

## How

1. Model: `AlAsma.Admin/Models/Author.cs` (class at `:8`) gets `public string? Email { get; set; }` with
   `[MaxLength(256)]`, the length of the store's account email (`AspNetUsers.Email` nvarchar(256), AlAsmaPro
   `src/AlAsmaPro.Infrastructure/Persistence/Migrations/AppDbContextModelSnapshot.cs:2686-2688`); the length was
   approved in Q3. The `[NotMapped]` fields (`:36`, `:49`) do not change.
2. DbContext / migration: in the Author block of `AlAsma.Admin/Data/AppDbContext.cs:25-31` add a unique filtered index
   `HasIndex(a => a.Email).IsUnique().HasFilter("[Email] IS NOT NULL")`. Like `IX_Authors_Code`, the index covers
   soft-deleted rows (query filter `:30`), so a deleted account keeps its email (Q2).
   - The owner approved this schema change before any code (conventions § Data): Q3, Ziad 2026-12-15.
   - One migration in `AlAsma.Admin/Data/Migrations/`, additive only: `Authors.Email` nvarchar(256) NULL and one index.
     No row changes.
   - `AlAsma.Admin/Data/schema.sql`: same change in the idempotent style of `:109-116` (column) and `:78-88` (index),
     the new `__EFMigrationsHistory` row, header (`:3-9`).
   - [ERD](../../../ERD.md): move the column and the index from "Proposed (V2 store integration)" into § Authors and §
     Relations and indexes; add the migration to § Migrations.
   - The production migration is the owner's step ([repo safety](../../../claude-skills/rules/repo-safety.md)).
3. Repository / UoW: no change.
4. Service: `Services/AuthorService.cs` saves `Email` in `CreateAuthorAsync` (`:130-152`) and `UpdateAuthorAsync`
   (`:154-173`), trimmed and in lower case (`ToLowerInvariant()`), so the unique index holds without letter case
   whatever the database collation; an empty field saves `null`. New `IsEmailUniqueAsync(string email, int? exceptId)`
   in the style of `IsCodeUniqueAsync` (`:187-195`, `IgnoreQueryFilters()`, so a soft-deleted account's email is taken
   too, Q2), declared in `Interfaces/IAuthorService.cs`.
5. DTO: `DTOs/Author/AuthorCreateDto.cs` (`:6-27`) and `DTOs/Author/AuthorEditDto.cs` (`:6-24`) get
   `public string? Email` with `[EmailAddress]` and `[MaxLength(256)]` and Arabic error messages, as their other fields
   have.
6. Controller: author create and edit (`Areas/Admin/Controllers/AuthorController.cs:43-57`, `:82-101`) and admin create
   and edit (`Areas/SuperAdmin/Controllers/AdminManagementController.cs:52-91`, `:115-138`, which build the `Author` row
   themselves) save `Email` the same way and refuse an email that another account has, with an Arabic `ModelState` error
   as for a duplicate code (`AdminManagementController.cs:57-61`). Only SuperAdmin reaches these actions today; that
   does not change.
7. Razor view: the shared partials `Views/Shared/_AuthorCreateForm.cshtml` and `Views/Shared/_AuthorEditForm.cshtml`
   (used by `Areas/Admin/Views/Author/Create.cshtml:10`, `Edit.cshtml:9` and
   `Areas/SuperAdmin/Views/AdminManagement/Create.cshtml:11`, `Edit.cshtml:10`) get one optional email field,
   `dir="ltr"`, with an Arabic hint that it is the same email the person uses on the store. The admin login stays Code +
   password ([BRD § Users and roles](../../../BRD.md#users-and-roles)); the email is not a login.

## Acceptance Criteria

- [ ] `Author.Email` exists; `dotnet ef migrations has-pending-model-changes` reports no changes.
- [ ] The migration only adds the column and the unique filtered index; every existing account keeps its data with
      `Email = NULL`.
- [ ] SuperAdmin types an email in the author create and edit forms and in the admin create and edit forms; it is saved
      trimmed and in lower case and shows in the edit form.
- [ ] The same email on a second account, in any letter case, is refused with an Arabic message; many accounts with no
      email can be saved; a text that is not an email is refused by validation.
- [ ] `Data/schema.sql` runs on an empty database and on one that already has the schema.
- [ ] [ERD](../../../ERD.md) updated; the production migration is listed as the owner's step in this file.
- [ ] `dotnet build AlAsma.Admin/AlAsma.Admin.csproj`: 0 errors, no new warnings.
- [ ] Manual check: login, `/Admin/Author`, author create and edit, `/SuperAdmin/AdminManagement` create and edit work
      as before, with and without an email (SuperAdmin, Admin, Author; phone and laptop; light and dark).

## Blockers

None.

## Open Questions

- Q1: May the admin keep the person's store email (personal data copied between two systems)? Options: yes · no.
  Recommended then: no, link by the store's author id only. -> Answer: yes, the admin keeps the store email (Ziad,
  2026-12-14: «اكيد طبعا»); and since 18:23 («أعمله باليد بنفس الإيميل») the email is the link itself, typed by
  SuperAdmin.
- Q2: An admin account that is soft-deleted keeps its email (the unique index covers deleted rows, as it does for
  `Code`), so no new account can take that email and the person's store sales stay unmapped (as
  [V2-A08 Q3](../phase-05-store-sync/V2-A08-store-sales-sync-worker.md) recommends). Or is the email cleared on soft
  delete, so a new account can take it? Options: keep the email · clear it on soft delete. No recommendation: it decides
  whether a removed person can come back with a new account, which is Ziad's call. -> Answer: keep the email (Ziad,
  2026-12-15: «الإيميل يفضل محجوز»). A soft-deleted account keeps its email, no new account can take it, and that
  person's store sales stay unmapped.
- Q3: Do you approve adding `Authors.Email` (nvarchar(256), null, unique when set) in one additive migration? (schema
  approval, conventions § Data) -> Answer: approved (Ziad, 2026-12-15: «موافق»): `Authors.Email` nvarchar(256),
  null, unique when set, in one additive migration. Applying it to production stays Ziad's step.

## Bugs

None recorded.

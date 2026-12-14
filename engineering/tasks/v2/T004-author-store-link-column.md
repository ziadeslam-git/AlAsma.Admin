# T004 · ربط المؤلف بالمتجر (Author.StoreAuthorId, optional Email)
Status: Blocked   Depends on: —

## What

An admin `Author` has no link to the store's `Catalog.Author`, so a store sale cannot be credited to an admin author
and store authors cannot be matched to admin accounts. Add a nullable `Author.StoreAuthorId`, unique when set (the
only link between the two systems), and `Author.Email` only if D8 allows it.

## Why

- R3 «وبرضه تتسجل للمؤلف في الجزئية ديت».
- R4 «المؤلف اللي هيتعمل له حساب على الاسم ادمن اللي معمولين على المتجر يبقوا موجودين في الاسم ادمن».
- R5 «… في الاسماء ادمن مفيش الكلام ده، احنا اللي بنعمل الحسابات بايدينا».
- [integration.md § Authors and identity](../../integration.md#authors-and-identity) and
  [§ Changes in this repo](../../integration.md#changes-in-this-repo), row T004.
- Depends on D7 and D8, unanswered.

## How

1. Model: `AlAsma.Admin/Models/Author.cs` (class at `:8`) gets `public int? StoreAuthorId { get; set; }`; and, only if
   D8 is yes, `public string? Email { get; set; }` (length set when D8 is answered). The `[NotMapped]` contract fields
   (`:36`, `:49`) do not change.
2. DbContext / migration: in the Author block of `AlAsma.Admin/Data/AppDbContext.cs:25-31` add a unique filtered index
   `HasIndex(a => a.StoreAuthorId).IsUnique().HasFilter("[StoreAuthorId] IS NOT NULL")`. Like `IX_Authors_Code`, the
   index covers soft-deleted rows (query filter `:30`), see Q3.
   - The owner approves this schema change before any code (conventions § Data). Q4.
   - One migration in `AlAsma.Admin/Data/Migrations/`, additive only: `Authors.StoreAuthorId` int NULL (+ `Email` NULL
     if D8), one index. No row changes.
   - `AlAsma.Admin/Data/schema.sql`: same change in the idempotent style of `:109-116` (column) and `:78-88` (index),
     the new `__EFMigrationsHistory` row, header (`:3-9`).
   - [ERD](../../ERD.md): move the column(s) and the index from "Proposed (V2 store integration)" into § Authors and
     § Relations and indexes; add the migration to § Migrations.
   - The production migration is the owner's step ([repo safety](../../claude-skills/rules/repo-safety.md)).
3. Repository / UoW: no change.
4. Service: no change in this task; T007 reads and writes the column (`Services/AuthorService.cs`).
5. DTO: no change in this task (T007 adds what its page needs).
6. Controller: no change.
7. Razor view: no change. No login changes: the admin login stays Code + password
   ([BRD § Users and roles](../../BRD.md#users-and-roles)).

## Acceptance Criteria

- [ ] `Author.StoreAuthorId` (and `Email` only if D8 is yes) exists; `dotnet ef migrations has-pending-model-changes`
      reports no changes.
- [ ] The migration only adds the column(s) and the unique filtered index; every existing author row keeps its data
      with `StoreAuthorId = NULL`.
- [ ] Two author rows with the same non-null `StoreAuthorId` cannot both be saved (local database); many rows with
      NULL can.
- [ ] `Data/schema.sql` runs on an empty database and on one that already has the schema.
- [ ] [ERD](../../ERD.md) updated; the production migration is listed as the owner's step in this file.
- [ ] `dotnet build AlAsma.Admin/AlAsma.Admin.csproj`: 0 errors, no new warnings.
- [ ] Manual check: login, `/Admin/Author`, author create and edit, `/SuperAdmin/AdminManagement` work as before
      (SuperAdmin, Admin, Author; phone and laptop; light and dark).

## Blockers

- D7 and D8 unanswered ([owner decisions](../../integration.md#owner-decisions)).
- Q3 and Q4 unanswered (no D-id).

## Open Questions

- Q1: How does a store author come into the admin: SuperAdmin links or creates from the store list (recommended), or
  created automatically? (D7) -> Answer: unanswered (Ziad)
- Q2: May the admin keep the author's store email? Recommended: no, link by `StoreAuthorId` only. (D8)
  -> Answer: unanswered (Ziad)
- Q3: When a linked admin author is soft-deleted, does its `StoreAuthorId` stay (that store author then cannot be
  linked to another admin author) or is it cleared on delete? (no D-id; follows D7) -> Answer: unanswered (Ziad)
- Q4: Do you approve adding `Authors.StoreAuthorId` (int, unique when set), and `Authors.Email` if D8 is yes, in one
  additive migration? (schema approval, conventions § Data) -> Answer: unanswered (Ziad)

## Bugs

None recorded.

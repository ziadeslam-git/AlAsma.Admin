# V2-A07 · مؤلفو المتجر بالإيميل (store authors matched by email)
Status: Blocked   Depends on: V2-A05, V2-A06, AlAsmaPro V2-34

## What

SuperAdmin cannot see which store authors already have an admin account, so the sales of an author with no account would
wait unmapped (V2-A08) without anyone knowing why. Add a SuperAdmin page that reads Feed 2 and lists every store author
with their store account email and whether an admin account with the same email exists. The page creates nothing and
links nothing: SuperAdmin creates a missing account by hand in the existing create form and types the same email there
(V2-A05). The match is the email alone.

## Why

- R4 «المؤلف اللي هيتعمل له حساب على الاسم ادمن اللي معمولين على المتجر يبقوا موجودين في الاسم ادمن».
- R5 «… هناك في تسجيل بالجيميل … في الاسماء ادمن مفيش الكلام ده، احنا اللي بنعمل الحسابات بايدينا».
- R9 (Ziad, 2026-12-14 16:57): «… يعني الناس اللي متعينين ادمن في المتجر يظهروا في الاسم ادمن. الناس المؤلفين هكذا
  الامر».
- Ziad, 2026-12-14 17:50 and 18:23: Q1 below.
- [integration.md § Authors and identity](../../../integration.md#authors-and-identity),
  [§ Contract, Feed 2](../../../integration.md#feed-2--store-authors) and
  [§ Changes in this repo](../../../integration.md#changes-in-this-repo), row V2-A07.
- Waits on Q2 below and on AlAsmaPro V2-34 Q1 (an account email that changes on the store), unanswered.

## How

1. Model: none beyond `Author.Email` from V2-A05.
2. DbContext / migration: no schema change. The page reads Feed 2 when it opens; integration.md defines no table of
   store authors.
3. Repository / UoW: no change; `IUnitOfWork.Authors` (`Repositories/UnitOfWork.cs:21`), read only.
4. Service: `Services/StoreIntegration/StoreAuthorMatchService.cs` (+ interface in `Interfaces/`), read only:
   - Get the whole Feed 2 list through `IStoreClient` (V2-A06), without `updatedAfter`.
   - Load the admin accounts that have an `Email` (query filter on, so soft-deleted accounts are left out) and join in
     memory on the email, trimmed and compared without letter case (V2-A05 stores it in lower case).
   - Each store author gets one state: has an admin account (with the account's name, code and role) · no admin account
     yet (the store author has an email and no admin account has it) · no store account (`hasAccount` false, `email`
     null; Q2). `isDeleted` store authors are shown as such.
   - Nothing is written: no create, no link, no update of any admin row.
5. DTO: a list item for the page (Feed 2 fields + state + the matching account's name, code and role) in
   `DTOs/StoreIntegration/`.
6. Controller: new `Areas/SuperAdmin/Controllers/StoreAuthorsController.cs` with `[Authorize(Roles = "SuperAdmin")]` (as
   `AdminManagementController.cs:11`): `Index` (GET) only. A row with no admin account has a plain link to the existing
   author create form (`Areas/Admin/Controllers/AuthorController.cs:33-38`), with nothing filled in for SuperAdmin; a
   store admin's account is made in `/SuperAdmin/AdminManagement` the same way (R9). A store that cannot be reached
   shows an Arabic error, not an exception.
7. Razor view: `Areas/SuperAdmin/Views/StoreAuthors/Index.cshtml` (table on laptop, cards on phone, per
   [design-system](../../../design-system/README.md)), the email shown `dir="ltr"`, empty state (`_EmptyState`). Nav
   item in the SuperAdmin list of `UI/Navigation.cs:21-29`.

Twin task: AlAsmaPro V2-34 (Feed 2, which always sends `email`). There is no Google sign-in to build: the store already
registers people with their own email (a Gmail address or any other), and the admin matches that email.

## Acceptance Criteria

- [ ] SuperAdmin opens the store authors page and sees every Feed 2 author with name, store account email and state; a
      row that has an admin account names it (name, code, role).
- [ ] The match ignores letter case and spaces around the email; a soft-deleted admin account is not a match.
- [ ] A store author with no store account shows "no store account".
- [ ] The page writes nothing: after opening it the `Authors` rows are the same, and no button on it creates or links an
      account.
- [ ] After SuperAdmin creates an account by hand with the same email in the existing form, the page shows that store
      author as having an admin account.
- [ ] Admin and Author opening the page get AccessDenied.
- [ ] With the store stopped the page shows an Arabic error and the rest of the app works.
- [ ] `dotnet build AlAsma.Admin/AlAsma.Admin.csproj`: 0 errors, no new warnings.
- [ ] Manual check of the page as SuperAdmin, phone and laptop width, light and dark.

## Blockers

- Q2 unanswered.
- Waits on AlAsmaPro V2-34 Q1 (an account email that changes on the store).
- V2-A05, V2-A06 and AlAsmaPro V2-34 not Done.

## Open Questions

- Q1: How does a store author come into the admin? Options: SuperAdmin links a store author to an admin account or
  creates one by hand · created automatically. Recommended then: SuperAdmin links or creates («احنا اللي بنعمل الحسابات
  بايدينا»). -> Answer: by hand, linked by email (Ziad, 2026-12-14 17:50: «ان الادمن اللي هو بيشتغل على السيستم بتاع
  الاسم ادمن، هو احنا اللي بنكريته واحنا اللي بنكريت المؤلفين … اما على المتجر انت فيك اصلا تكريت بالجيميل، وانا اديك
  رول ان انت تبقى ادمن … او اسيبك ككاستمر عادي»; 18:23: «أعمله باليد بنفس الإيميل»): SuperAdmin creates every admin
  account by hand in the existing form with the same email the person uses on the store; nothing is created or linked
  automatically.
- Q2: A store author with no store account has no email, so no admin account can match them: where do their store sales
  go? Options: they wait in `StoreSyncUnmapped` until the author has a store account and an admin account with that
  email · they are credited some other way. Recommended: they wait in `StoreSyncUnmapped` (V2-A08), and this page shows
  the author as "no store account". -> Answer: unanswered (Ziad)

## Bugs

None recorded.

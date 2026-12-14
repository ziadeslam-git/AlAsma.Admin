# V2-A07 · ربط مؤلفي المتجر (store authors list, link or create)
Status: Blocked   Depends on: V2-A05, V2-A06, AlAsmaPro V2-34

## What

SuperAdmin cannot see which store authors exist or connect them to admin authors, so their store sales would stay
unmapped. Add a SuperAdmin page that reads Feed 2, lists every store author with its state (linked, not linked), and
lets SuperAdmin link one to an existing admin author or create a new admin author from it with the existing form.

## Why

- R4 «المؤلف اللي هيتعمل له حساب على الاسم ادمن اللي معمولين على المتجر يبقوا موجودين في الاسم ادمن».
- R5 «… هناك في تسجيل بالجيميل … في الاسماء ادمن مفيش الكلام ده، احنا اللي بنعمل الحسابات بايدينا».
- [integration.md § Authors and identity](../../../integration.md#authors-and-identity),
  [§ Contract, Feed 2](../../../integration.md#feed-2--store-authors) and
  [§ Changes in this repo](../../../integration.md#changes-in-this-repo), row V2-A07.
- Waits on Q1 below (how a store author comes into the admin) and on
  [V2-A05 Q1](../phase-03-author-link/V2-A05-author-store-link-column.md) (store email), unanswered.

## How

1. Model: none beyond `Author.StoreAuthorId` (and `Email` if V2-A05 Q1 allows it) from V2-A05.
2. DbContext / migration: no schema change. The page reads Feed 2 when it opens; integration.md defines no table of
   store authors.
3. Repository / UoW: no change; `IUnitOfWork.Authors` (`Repositories/UnitOfWork.cs:21`).
4. Service:
   - `Services/StoreIntegration/StoreAuthorLinkService.cs` (+ interface in `Interfaces/`): get Feed 2 through
     `IStoreClient` (V2-A06); join in memory with admin authors that have a `StoreAuthorId` (`Role == "Author"`) to give
     each store author its state and, when linked, the admin author's name and code; `isDeleted` store authors are
     shown as such.
   - Link: set `StoreAuthorId` on an admin author with `Role == "Author"` that has none; refuse when the store author
     is already linked (unique index from V2-A05, checked first with `IgnoreQueryFilters()` as the code check does,
     `Services/AuthorService.cs:187`).
   - Create: `AuthorService.CreateAuthorAsync` (`Services/AuthorService.cs:130-152`) takes the `StoreAuthorId` and
     saves it on the new row; Code and password stay typed by SuperAdmin. Nothing creates an admin login
     automatically («احنا اللي بنعمل الحسابات بايدينا»).
   - `Email` is copied only if V2-A05 Q1 is yes.
5. DTO: a list item for the page (store fields from Feed 2 + state + linked admin name/code) in
   `DTOs/StoreIntegration/`; `DTOs/Author/AuthorCreateDto.cs` (`:6-27`) gets an optional `StoreAuthorId`.
6. Controller: new `Areas/SuperAdmin/Controllers/StoreAuthorsController.cs` with
   `[Authorize(Roles = "SuperAdmin")]` (as `AdminManagementController.cs:11`): `Index` (list), `Link` (POST,
   `[ValidateAntiForgeryToken]`), and "create from store" that opens the existing author create flow
   (`Areas/Admin/Controllers/AuthorController.cs:33-57`) with Name prefilled and `StoreAuthorId` carried. Arabic
   `TempData` messages. A store that cannot be reached shows an Arabic error, not an exception.
7. Razor view: `Areas/SuperAdmin/Views/StoreAuthors/Index.cshtml` (table on laptop, cards on phone, per
   [design-system](../../../design-system/README.md)); author picker from `UI/AuthorOptions.cs`; the create form reuses
   `Views/Shared/_AuthorCreateForm.cshtml` with a hidden `StoreAuthorId`. Nav item in the SuperAdmin list of
   `UI/Navigation.cs:21-29`.

Twin task: AlAsmaPro V2-34 (Feed 2). Gmail sign-in (open question in AlAsmaPro V2-35) does not change this page: the
admin links by `StoreAuthorId`, not by how the author signs in to the store.

## Acceptance Criteria

- [ ] SuperAdmin opens the store authors page and sees every Feed 2 author with state linked / not linked; linked
      rows name the admin author (name, code).
- [ ] Admin and Author opening the page get AccessDenied.
- [ ] Link: SuperAdmin links a store author to an admin author with no link; the admin author's `StoreAuthorId` is set;
      linking the same store author again, or to an author that is already linked, is refused with an Arabic message.
- [ ] Create: the existing create form opens with Name prefilled; after SuperAdmin types Code and password the new
      author has the `StoreAuthorId`; nothing is created without that submit.
- [ ] With the store stopped the page shows an Arabic error and the rest of the app works.
- [ ] No email is stored or shown unless V2-A05 Q1 is yes.
- [ ] `dotnet build AlAsma.Admin/AlAsma.Admin.csproj`: 0 errors, no new warnings.
- [ ] Manual check of the page and the create form as SuperAdmin, phone and laptop width, light and dark.

## Blockers

- Q1 and Q2 unanswered.
- Waits on [V2-A05 Q1](../phase-03-author-link/V2-A05-author-store-link-column.md) (store email).
- V2-A05, V2-A06 and AlAsmaPro V2-34 not Done.

## Open Questions

- Q1: How does a store author come into the admin? Options: SuperAdmin links a store author to an existing admin
  author or creates a new admin author from the store list (Code and password still typed by hand) · created
  automatically. Recommended: SuperAdmin links or creates («احنا اللي بنعمل الحسابات بايدينا»). -> Answer: unanswered
  (Ziad)
- Q2: May SuperAdmin unlink or change a link once it is set (a wrong link credits store sales to the wrong author)?
  integration.md does not say. (follows Q1) -> Answer: unanswered (Ziad)

## Bugs

None recorded.

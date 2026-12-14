# PL-12 · نظام تصميم Al-Asma Pro لكل الواجهة
Status: Done   Depends on: PL-10   Track: Post-launch · 2026-10-26

## Required
المصدر: commit `010ccf7` («Apply the Al-Asma Pro design system to the whole front end»)، اتدمج مع `ea91a05` و`a433bd1` في `a7c8c3f` («Merge fix/permissions-security-pdf»):
- استبدال واجهة Tailwind-CDN بـ CSS عادي على design tokens (`design-tokens.css` + `app.css`) وJS من غير dependencies (`app.js`): sidebar وicon rail وbottom bar للموبايل حسب الـ Role، dark mode، drawers/bottom sheets، modals، toasts، empty states.
- إعادة كتابة كل الـ Views ومشاركة components كـ partials: KPI card، pagination، delete modal، فورمات البيع/العملية/المؤلف؛ لوحة مؤلف واحدة للـ Author area وللـ Admin «ByAuthor».
- UI helpers (`Icon`، `Navigation`، `Components`) للأيقونات SVG والقوائم حسب الـ Role والـ badges.
- شيل اللي مش مستخدم: `logo.png`، CSS/JS قديم، مكتبة Bootstrap، navbar/footer القديم، بقايا القالب، `ErrorViewModel`.
- Docs: README واحد بـ screenshots وMermaid diagrams؛ الـ design handoff في `docs/design`؛ `Data/schema.sql` و`.editorconfig` وCI build workflow؛ نقل التوثيق الأكاديمي برّه الـ repo.

## Implemented
- `wwwroot/css/design-tokens.css`، `wwwroot/css/app.css`، `wwwroot/js/app.js`.
- `UI/Icon.cs`، `UI/Navigation.cs`، `UI/Components.cs`.
- Partials: `_Kpi`، `_Pagination`، `_DeleteModal`، `_ConfirmDeletePage`، `_EmptyState`، `_SaleForm`، `_OperationForm`، `_AuthorCreateForm`، `_AuthorEditForm`، `_AuthorDashboard`، `_Sidebar`، `_TopBar`، `_BottomBar`، `_MoreSheet`، `_ReportSheet`، `_ThemeInit`.
- اتشالوا: `_Navbar`، `_Footer`، `ErrorViewModel`، `Areas/SuperAdmin/Views/Dashboard/Index.cshtml` (كان فاضي).
- `AlAsma.Admin/Data/schema.sql`، `.editorconfig`، `.github/workflows/build.yml`، `docs/design/`.

## Where
- `AlAsma.Admin/wwwroot/css/`، `AlAsma.Admin/wwwroot/js/app.js`، `AlAsma.Admin/UI/`، `AlAsma.Admin/Views/Shared/`
- `.github/workflows/build.yml`، `.editorconfig`، `docs/design/`

## Acceptance
- [x] مفيش Bootstrap ولا Tailwind في الـ runtime
- [x] القوائم حسب الـ Role من `Navigation.cs`
- [x] لوحة مؤلف واحدة للمؤلف و`ByAuthor`

## Notes
- Code Review P2.1 (الحذف) اتقفل هنا: متسجّل في [P4-04](../phase-04-sales-management/P4-04-sale-views.md).

## Bugs
- 2026-10-26 · مشاكل موبايل طلعت بعد التصميم الجديد (ترتيب صفحة الدخول، KPI بيخرج برّه الشاشة) → متسجّلة في [PL-13](PL-13-ui-polish-mobile-fixes.md) (commit `fbe2fed`) · status: Fixed

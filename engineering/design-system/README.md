# Design system

The Al-Asma Pro design system as applied to AlAsma.Admin in Oct–Nov 2026 (`010ccf7`, then `547a81b`, `fbe2fed`,
`7c23507`, `79df6fe`). Read this before any task that changes something visible. Sources: the code in `wwwroot/`,
`Views/Shared/`, `UI/`, and the owner's handoff `docs/design/HANDOFF.md` (with `al-asma-pro.tokens.json` and the
reference HTML). Where the handoff and the code differ, the code is today's truth (see [Differences](#differences-from-the-handoff)).

## Order of authority

1. Owner decisions made after the handoff, now in the code: graphite dark mode, green first KPI, feather watermark on
   the hero KPI only, phone cards for sales and operations, searchable author picker, WhatsApp button.
2. `docs/design/HANDOFF.md` rules (colours, typography, shell, components, implementation rules).
3. Tokens in `wwwroot/css/design-tokens.css`, components in `wwwroot/css/app.css`.

## Tokens (`wwwroot/css/design-tokens.css`)

Loaded once by `_Layout` before `app.css`. Views use `var(--…)` only; no hex values in views.

| Group | Tokens (light) |
| --- | --- |
| Surfaces | `--bg` #faf8f3, `--surface` #ffffff, `--surface-sunken` #f5f2ea, `--surface-brand` #004743, `--line` #e4dfd0, `--line-strong` #7d8b88 |
| Text | `--ink` #10211f, `--ink-muted` #4f605d, `--ink-subtle` #5f6f6c, `--on-brand` #f0ede4, `--on-brand-muted` #bcd3ce |
| Actions | `--primary` #004743, `--primary-hover` #003b38, `--on-primary` #f0ede4, `--green-500` #306963, `--chip-bg` #e1ece9, `--focus-ring` #004743 |
| Accent (brass, rare) | `--accent` #b5832e, `--accent-soft` #f7ecd5, `--accent-ink` #805619 |
| Status | `--success-ink` #1c6e4a, `--success-soft` #dcefe5, `--danger-ink` #a8322a, `--danger-soft` #f8e1dd, `--danger-fill` #a8322a, `--overlay` |
| Fonts | `--font-sans` IBM Plex Sans Arabic; `--font-display` Aref Ruqaa (greeting); `--font-reading` Amiri (Google Fonts import) |
| Type | `--text-h1` 36, `-h2` 28, `-h3` 22, `-h4` 18, `-body` 16, `-body-sm` 14, `-label` 14, `-caption` 12, `-kpi` 32, `-kpi-hero` 40 |
| Spacing | `--space-1` 4px … `--space-16` 64px (4px base) |
| Radius | `--radius-sm` 6, `-md` 10, `-lg` 16, `-xl` 24, `-pill` 999 |
| Shadow | `--shadow-sm`, `--shadow-md`, `--shadow-lg` (green-tinted) |
| Layout | `--sidebar-w` 264, `--rail-w` 72, `--topbar-h` 56, `--bottombar-h` 64, `--content-max` 1280, `--touch` 44 |

- Dark theme: `:root[data-theme="dark"]` in `design-tokens.css`, then overridden in `app.css` ("Calmer dark mode")
  to a neutral graphite (`--bg` #0e1312, `--surface` #161d1b, `--surface-sunken` #1c2523, `--line` #27322f,
  `--ink` #ecebe3) with brass `--accent` #e0b865 and cream `--primary` kept from the token file.
- Base: `html { direction: rtl }`, `.num` = tabular numbers, visible focus ring, reduced-motion respected.

## Rules

- Colours: green / cream / brass only. `--danger-*` only for delete and errors; `--accent-*` only for warnings
  («ينتهي قريباً») and small markers. Status always icon + text.
- Typography: min text 14px, captions 12px; every number `.num`; currency after the number (`27,485 ج.م`).
- Layout: logical properties only (`margin-inline-start`, `inset-inline-end`), never left/right.
- Gross vs net is always labelled on KPIs (tooltip «الإيراد الخام: قبل خصم المصروفات»).
- Exports live in one secondary «تصدير» menu.
- Icons: inline Lucide SVG from `UI/Icon.cs` (`Icon.Svg(name, size)`, `Icon.Whatsapp`), stroke 1.75, `currentColor`.
- Logos: SVGs in `wwwroot/images/brand/` (feather, lockup, wordmark green and cream); never redrawn or recoloured.
- Theme: `_ThemeInit` sets `data-theme` on `<html>` before paint from `localStorage` (`theme`), else the system
  preference; `data-theme-toggle` switches it. `theme-color` #004743, `viewport-fit=cover`, safe-area padding.

## Shell and navigation

| Width | Shell (`app.css`) |
| --- | --- |
| < 640px | Top bar 56px + bottom bar 64px + FAB «+» on Sales/Operations; tables become cards (`.mcards`) |
| 640–1023px | Green icon rail 72px |
| ≥ 1024px | Green sidebar 264px with logo, nav, user card (theme toggle, logout); collapsible to the rail |

Navigation per role (`UI/Navigation.cs`): SuperAdmin الرئيسية، المؤلفون، المبيعات، العمليات، إدارة Admins (not in the
bottom bar; in «المزيد»); Admin الرئيسية، المؤلفون، المبيعات، العمليات; Author مبيعاتي، تقريري (report sheet)، حسابي
(account sheet). Role labels: مدير النظام، مدير، مؤلف.

## Components

| Component | CSS (`app.css`) | Razor |
| --- | --- | --- |
| Button | `.btn` + `--primary`, `--secondary`, `--ghost`, `--danger`, `--icon`, `--sm`, `--onbrand`, `--whatsapp` | — |
| Field, input, select | `.field`, `.input`, `.select`, `.form-grid` | `_SaleForm`, `_OperationForm`, `_AuthorCreateForm`, `_AuthorEditForm` |
| Searchable author picker | `.combo` | `UI/AuthorOptions.cs` («الاسم · الكود») + `data-combobox` |
| Card, KPI | `.card`, `.kpi`, `.kpi--hero` (green, feather watermark), `.kpi--loss`, `.kpi-grid` | `_Kpi` + `KpiModel` |
| Badge, code chip, filter chip | `.badge` (success, warning, danger, neutral), `.code-chip`, `.chip`, `.chip--active` | `Badges.Contract`, `Badges.RingColor` |
| Search toolbar | `.toolbar`, `.searchbar` | list pages |
| Menu | `.menu` (export dropdown) | `data-menu` |
| Table / phone cards | `.table`, `.table-wrap--responsive`, `.mcards`, `.mcard` | list pages |
| Pagination | `.pager` | `_Pagination` + `PagerModel` |
| Drawer, modal, sheet | `.drawer` (480px), `.modal`, `.sheet` | `_DeleteModal` + `DeleteModalModel`, `_MoreSheet`, `_ReportSheet` |
| Toast | `.toasts` | `_Notifications` (`TempData` Success / Error / Warning) |
| Empty state, alert, skeleton | `.empty`, `.alert-strip`, `.skeleton` | `_EmptyState` + `EmptyModel` |
| Dashboard widgets | `.chart` (trend line), `.donut2` (contracts), `.contract`, `.countdown` | Admin dashboard, `_AuthorDashboard` |
| Login | `.auth` (brand panel + floating card) | `Views/Account/Login.cshtml` |
| Confirm / error pages | confirm and error cards | `_ConfirmDeletePage`, `Error.cshtml` |

Formatting helpers (`UI/Components.cs`): `Format.Money` (N2), `Format.Whole` (N0), `Format.Date` (`dd/MM/yyyy`),
`Format.DateTimeStamp`.

## Behaviour (`wwwroot/js/app.js`)

One dependency-free script; pages opt in with `data-*` attributes:

| Attribute | Does |
| --- | --- |
| `data-theme-toggle` | Light/dark switch, saved in `localStorage` |
| `data-open`, `data-close`, `data-autoopen`, `data-reset` | Open/close drawers, modals, sheets; reset a form |
| `data-sidebar-collapse`, `data-sidebar-brand` | Sidebar ↔ rail, remembered |
| `data-menu` | Dropdown menus |
| `data-toggle-password` | Show/hide password |
| `data-total` | Live total preview in sale/operation forms (display only; the service computes the saved value) |
| `data-edit`, `data-edit-target` | Fill the edit drawer from a row |
| `data-delete`, `data-delete-target`, `data-fact` | Fill the delete modal with the row's facts |
| `data-filter-scope`, `data-filter-input`, `data-filter-row`, `data-filter-chip`, `data-filter-empty`, `data-clear-search` | Client-side filtering on the page (authors) |
| `data-once` | Disable submit after the first click |
| `data-deadline` | Contract countdown |
| `data-combobox` | Arabic-normalised searchable select |

Toasts auto-dismiss (errors stay longer). jQuery validation (`wwwroot/lib`) runs on form pages through
`_ValidationScriptsPartial`.

## Differences from the handoff

- Handoff: Tailwind via CDN and partials under `Views/Shared/Components/`; code: plain CSS and partials directly in
  `Views/Shared/` (no Tailwind, no Bootstrap).
- Handoff: dark mode deep green, never grey; code: graphite dark mode (`fbe2fed`, owner feedback).
- Handoff: remove the WhatsApp footer from every page; code: WhatsApp button on login and in the account sheet
  (`7c23507`).
- Handoff: bottom bar of 4 items + «المزيد»; code: Author bar has مبيعاتي، تقريري + «حسابي».

# P3-07 · Countdown Timer (JavaScript)
Status: Done   Depends on: P3-06   Track: 🔖 Phase 3 · Notion §7

## Required
**المسار:** `wwwroot/js/countdown.js`

**المتطلبات:**
- يبحث عن كل عناصر `.countdown` في الصفحة
- لكل عنصر يقرأ `data-deadline` (ISO 8601 UTC string)
- يحسب الفرق بين الآن و deadline
- يعرض: "X يوم، Y ساعة، Z دقيقة" (الكود المقترح بيكتب `${days}ي ${hours}س ${minutes}د ${seconds}ث`)
- يتحدث كل ثانية بـ `setInterval`
- إذا انتهى الوقت → يعرض "منتهي" (ويضيف `text-danger`) ويوقف الـ interval
- الكود المقترح بيشتغل على `DOMContentLoaded`.

**تضمين في `_Layout.cshtml`:** `<script src="~/js/countdown.js"></script>`

## Implemented
- قسم "Contract countdown" في `wwwroot/js/app.js`: لكل `.countdown[data-deadline]` بيقرا التاريخ (ولو مش صالح بيسيبه)، `tick()` بيكتب `d + 'ي ' + h + 'س ' + m + 'د ' + s + 'ث'`، ولو الفرق `<= 0` بيكتب "منتهي" ويعمل `clearInterval`؛ `setInterval(tick, 1000)` ثم `tick()`.
- `app.js` متحمّل في `_Layout.cshtml`.
- العنصر `.countdown` موجود في كارت العقد في `_AuthorDashboard.cshtml` ("المتبقي") بـ `data-deadline="@Model.ContractEnd.Value.ToString("o")"`، واللي بيعرضه لوحة المؤلف وصفحة المؤلف عند الأدمن (`Sale/ByAuthor`).

## Where
- `AlAsma.Admin/wwwroot/js/app.js` — قسم Contract countdown
- `AlAsma.Admin/Views/Shared/_Layout.cshtml` — `<script src="~/js/app.js">`
- `AlAsma.Admin/Views/Shared/_AuthorDashboard.cshtml` — عنصر `.countdown`

## Acceptance
- [x] بيقرا `data-deadline` ISO ويتحدث كل ثانية — evidence: `app.js`
- [x] "منتهي" ووقف الـ interval — evidence: `app.js`
- [x] متضمّن في `_Layout` — evidence: `app.js` في `_Layout.cshtml` (كان `countdown.js` في `f04d617`)

## Notes
- `010ccf7` (2026-10-26): `countdown.js` اتمسح والكود اتنقل لـ `app.js` (vanilla JS واحد للـ front end)؛ مفيش `text-danger` على "منتهي"؛ والعداد اتشال من جدول المؤلفين واتحط في كارت العقد.

## Bugs
None recorded.

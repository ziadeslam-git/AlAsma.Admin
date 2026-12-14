# PL-13 · تلميع الواجهة وإصلاح الموبايل
Status: Done   Depends on: PL-12   Track: Post-launch · 2026-10-26

## Required
المصدر: commits `547a81b` و`fbe2fed`:
- `547a81b`: صفحة دخول بـ brand panel متدرّج ولوجو أكبر وشعار وقائمة مميزات وكارت فورم مرفوع؛ أيقونات ملونة للـ KPI؛ تدرّجات خفيفة في كروت الـ hero والـ sidebar؛ ظلال وhover lift؛ override لخلفية الـ autofill؛ glow خفيف أعلى الصفحة.
- `fbe2fed`: صفحة الدخول تترتب صح على الشاشات الصغيرة؛ كروت KPI ماتخرجش ولا تتسحب جنب على الموبايل والقيم تلف مع العملة؛ كروت القوائم منفصلة؛ dark mode بلون graphite محايد؛ watermark ريشة في كروت KPI؛ تحديث screenshots الـ README.

## Implemented
- التغييرات في `app.css` و`design-tokens.css` و`Login.cshtml` و`_Kpi.cshtml`.

## Where
- `AlAsma.Admin/wwwroot/css/app.css`، `AlAsma.Admin/wwwroot/css/design-tokens.css`، `AlAsma.Admin/Views/Account/Login.cshtml`، `AlAsma.Admin/Views/Shared/_Kpi.cshtml`

## Acceptance
- [x] صفحة الدخول بتترتب على الموبايل
- [x] KPI مابيخرجش برّه الشاشة

## Notes
- الـ watermark بقى على كارت الـ hero بس في `79df6fe`.

## Bugs
- 2026-10-26 · صفحة الدخول ماكانتش بتترتب فوق بعض على الشاشات الصغيرة → cause: grid rule متأخر كان بيلغي الـ mobile breakpoint → fix: ترتيب القواعد (`AlAsma.Admin/wwwroot/css/app.css`، commit `fbe2fed`) · status: Fixed
- 2026-10-26 · كروت KPI بتخرج برّه الشاشة وبتتسحب جنب على الموبايل → fix: القيم تلف مع العملة والكروت في حدود الشاشة (`AlAsma.Admin/wwwroot/css/app.css`، commit `fbe2fed`) · status: Fixed

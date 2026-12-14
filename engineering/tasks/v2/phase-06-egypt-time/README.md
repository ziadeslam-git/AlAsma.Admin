# Phase 6 · توقيت مصر (Egypt time)

Status: To Do · 0/1 Done

## Goal

التواريخ بتتخزن UTC وبتتعرض بتوقيت مصر:

1. تحويل واحد من UTC لتوقيت مصر (`Africa/Cairo`) بيستخدمه `Format` والتصدير ولوحة الأدمن.
2. القيم المتخزنة ما بتتغيرش: قاعدة البيانات لسه UTC.

المتطلب: مفيش مهمة تانية لازم تخلص في الكود؛ دورها بعد V2-A09 ([Phase 5](../phase-05-store-sync/README.md)) في ترتيب
الشغل، و `/groom-task` قبل ما تبدأ.

بعد Phase 6: مبيعات المتجر (`deliveredAt` بتاعها UTC) والمبيعات اليدوية بتظهر بنفس اليوم المصري في كل صفحة وتصدير.

## How this phase runs

- مهمة واحدة: V2-A10، آخر step 5 في [ترتيب الشغل](../../../integration.md#order-of-work). مالهاش أسئلة مفتوحة.
- مالهاش مهمة توأم في AlAsmaPro؛ بس `deliveredAt` في Feed 1 (AlAsmaPro V2-33) بييجي UTC وبيبقى `SaleDate`.
- لأن `Format` مشترك، تواريخ العمليات بتتغير بنفس الطريقة، وده مقصود.

## Tasks

| ID                                     | Task                    | Depends on | Status |
| -------------------------------------- | ----------------------- | ---------- | ------ |
| [V2-A10](V2-A10-egypt-time-display.md) | عرض التواريخ بتوقيت مصر | —          | To Do  |

## Phase acceptance

- [ ] بيع متسجل في وقت UTC معروف بيظهر بتوقيت مصر في `/Admin/Sale` و `/Admin/Dashboard` و `/Admin/Sale/ByAuthor/{id}` و
      `/Author/Dashboard`
- [ ] نفس الوقت في تصدير Word و PDF (كل المبيعات وكل مؤلف)
- [ ] بيع الساعة 23:30 UTC بيظهر بتاريخ اليوم اللي بعده
- [ ] تواريخ العمليات بتظهر بتوقيت مصر في `/Admin/Operation` وتصديرها
- [ ] قاعدة البيانات لسه UTC (`SaleDate`، `OperationDate`، `CreatedAt`، `UpdatedAt`)
- [ ] `dotnet build AlAsma.Admin/AlAsma.Admin.csproj`: 0 errors، مفيش warnings جديدة؛ فحص يدوي بكل role، موبايل ولابتوب،
      light و dark

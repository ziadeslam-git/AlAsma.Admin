# Phase 4 · عميل المتجر (Store client)

Status: Blocked · 0/1 Done

## Goal

الأدمن يقدر ينادي المتجر:

1. قسم إعدادات `StoreIntegration` (`BaseUrl`، `ApiKey`، `Enabled`، `IntervalMinutes`)؛ القيم في User Secrets وإعدادات
   الـ hosting بس.
2. `IStoreClient` كـ typed `HttpClient` بينادي Feed 1 و Feed 2 بالـ header `X-Integration-Key`، HTTPS بس.
3. health check بيقول المتجر بيرد بالمفتاح ولا لأ.

المتطلب: المهمة التوأم AlAsmaPro V2-32 (الـ `IntegrationKey` scheme) Done؛ [V2-A06](V2-A06-store-client-settings.md) Q1
(طريقة النقل) اتجاوب: الأدمن بيسحب، و Q2 اتجاوب: الـ health check في صفحة المزامنة بس؛ Ziad يجاوب
[V2-A08 Q6](../phase-05-store-sync/V2-A08-store-sales-sync-worker.md) (التوقيت).

بعد Phase 4: الأدمن بيقرا الـ feeds من غير ما يكتب حاجة — جاهزين لـ [Phase 5](../phase-05-store-sync/README.md).

## How this phase runs

- مهمة واحدة: V2-A06، في step 4 من [ترتيب الشغل](../../../integration.md#order-of-work) بعد V2-A05
  ([Phase 3](../phase-03-author-link/README.md)) وقبل V2-A07.
- الربط مع AlAsmaPro: AlAsmaPro V2-32 لازم يخلص الأول. الـ client بيتجرب على Feed 1 و Feed 2 لما AlAsmaPro V2-33 و V2-34
  يبقوا موجودين، وقبلها على fake في V2-A01.
- الـ DTOs بنفس أسماء حقول الـ [Contract](../../../integration.md#contract)؛ أي تغيير فيه twin task في الريبوين
  ([integration contract rule](../../../claude-skills/rules/integration-contract.md)).
- `Enabled` مقفول لحد ما Ziad يفتحه (step 6).

## Tasks

| ID                                        | Task                                                                                   | Depends on      | Status  |
| ----------------------------------------- | -------------------------------------------------------------------------------------- | --------------- | ------- |
| [V2-A06](V2-A06-store-client-settings.md) | عميل المتجر والإعدادات (typed `HttpClient`, `StoreIntegration` settings, health check) | AlAsmaPro V2-32 | Blocked |

## Phase acceptance

- [ ] `StoreIntegration:Enabled` مش متحط أو false → التطبيق بيشتغل ومفيش أي نداء للمتجر
- [ ] `IStoreClient` بيرجّع صفحة من Feed 1 وقائمة Feed 2 بكل حقول الـ Contract
- [ ] مفتاح غلط → فشل `401`؛ سطر الـ log فيه اسم الـ feed والـ status بس، من غير المفتاح أو الـ headers
- [ ] `BaseUrl` مش HTTPS مرفوض بخطأ في الـ log
- [ ] الـ health check healthy مع متجر شغال و unhealthy مع متجر واقف
- [ ] مفيش قيمة إعداد في `appsettings.json` أو الـ docs أو ملفات المهام؛ `appsettings.Example.json` placeholders بس
- [ ] `dotnet build AlAsma.Admin/AlAsma.Admin.csproj`: 0 errors، مفيش warnings جديدة؛ فحص الـ packages الضعيفة نضيف

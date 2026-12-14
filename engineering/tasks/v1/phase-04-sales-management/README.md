# Phase 4 · إدارة المبيعات (Sales Management: Service + Controller + Views)
Status: Done · 5/5 Done

## Goal
بناء Sales Management كامل:
1. Sale DTOs
2. ISaleService + SaleService (حساب TotalAmount هنا فقط)
3. SaleController في Admin Area
4. Views: List, Create, Delete

المتطلب: Phase 1 + 2 + 3 مكتملات — Models + Auth + Author CRUD جاهزين.
بعد Phase 4: Sales تعمل بالكامل — جاهزين لـ Phase 5 (Dashboards + Statistics).

## How this phase ran
- صفحة Notion للـ Phase هي «التعليمات الكاملة للـ AI لتنفيذ Phase 4 من الصفر»: أقسام مرقّمة 1–5 من غير Task IDs. الـ IDs هنا `P4-01`…`P4-05` بنفس ترتيب وأرقام الأقسام.
- الكود كله وصل الـ repo في أول import (`f04d617`، 2026-03-23، «Add project files.»)، فمفيش commit لكل مهمة. التغييرات اللاحقة متسجلة في `## Notes` و`## Bugs` لكل مهمة ومهام [post-launch](../post-launch/README.md).
- أخطاء شائعة حذّرت منها الصفحة:

| الخطأ | السبب | الحل |
| --- | --- | --- |
| TotalAmount يأتي من الـ Form | hidden input في الـ View | لا تضع TotalAmount في الـ Form نهائياً |
| BasicExpenses تُضاف مش تُخصَم | فهم خاطئ | `total = (price × qty) − expenses` |
| Author قائمة فاضية في Create | ViewBag لم يُحمَّل عند خطأ | أعد تحميل Authors في كل `return View(dto)` |
| NetProfit سالب بدون تحذير | ما فيش Business Rule | `CalculateTotal` يُرجع 0 كحد أدنى |
| Sales تُحذَف Soft Delete | خلط بين Author و Sale | Author = Soft Delete, Sale = Hard Delete |

## Tasks
| ID | Task | Depends on | Status |
| --- | --- | --- | --- |
| [P4-01](P4-01-sale-dtos.md) | Sale DTOs (`SaleCreateDto` + `SaleListDto`) | Phase 1–3 | Done |
| [P4-02](P4-02-sale-service.md) | `ISaleService` + `SaleService` (CalculateTotal) + التسجيل في Program.cs | P4-01 | Done |
| [P4-03](P4-03-sale-controller.md) | `SaleController` في Admin Area | P4-02 | Done |
| [P4-04](P4-04-sale-views.md) | Views: Index, Create, Delete, ByAuthor | P4-03 | Done |
| [P4-05](P4-05-author-sales-link.md) | ربط Author Index بـ Sales (زر عرض المبيعات) | P4-03 | Done |

## Phase acceptance
- [x] `SaleCreateDto` بدون `TotalAmount`
- [x] `SaleListDto` يشمل `AuthorName` + `AuthorCode`
- [ ] `SaleService.CalculateTotal()` هو المكان الوحيد للحساب — `BulkEditExpenses` في `SaleController` بيحسب `TotalAmount` في SQL بنفسه (`e273719`)
- [ ] `TotalAmount = (SalePrice × Quantity) − BasicExpenses` — الكود من `f04d617`: `max(0, SalePrice×Quantity − BasicExpenses×Quantity)` (المصروفات للنسخة)
- [x] `TotalAmount` لا يأتي من الـ Form أبداً
- [x] `CreateSaleAsync` يتحقق من وجود Author قبل الحفظ
- [x] Sales تُحذَف Hard Delete (مش Soft)
- [x] `GetNetProfitByAuthorAsync` يطرح `Author.BasicFees` من الإجمالي
- [x] `SaleController` في `Areas/Admin` مع `[Authorize(Roles="Admin,SuperAdmin")]`
- [x] `Create GET` يحمّل قائمة Authors في `ViewBag`
- [x] `Create POST` يُعيد تحميل Authors لو في خطأ
- [x] `ByAuthor` Action موجود ويعرض الإجمالي + صافي الربح
- [x] زر "عرض المبيعات" موجود في Author Index
- [x] `ISaleService` مسجّل في `Program.cs`

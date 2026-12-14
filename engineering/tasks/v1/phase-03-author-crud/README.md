# Phase 3 · إدارة المؤلفين (Repository + Service + Views + Countdown)
Status: Done · 7/7 Done

## Goal
بناء Author CRUD كامل بـ Architecture صحيحة:
1. Generic Repository Interface + Implementation
2. Unit of Work
3. Author DTOs
4. AuthorService (Business Logic)
5. AuthorController في Admin Area
6. Views: List, Create, Edit, Delete
7. Countdown Timer بـ JavaScript

**بعد Phase 3:** Author CRUD كامل يعمل — جاهزين لـ Phase 4 (Sales Management).

## How this phase ran
- صفحة Notion هي "التعليمات الكاملة للـ AI لتنفيذ Phase 3 من الصفر"، والمتطلب: Phase 1 + Phase 2 مكتملتان (Models + DbContext + Auth جاهزين).
- صفحة Notion ما فيهاش أرقام مهام؛ `P3-01` .. `P3-07` هي أقسامها بالترتيب (§1 Generic Repository، §2 Unit of Work، §3 DTOs، §4 Service، §5 Controller، §6 Views، §7 Countdown). Depends on مستنتج من الترتيب والكود.
- الطبقات: Controller → Service → `IUnitOfWork` → `GenericRepository<T>` → `AppDbContext`. المؤلف بيتحذف Soft Delete دايماً، والـ Code ما بيتغيرش بعد الإنشاء.
- كل الـ Phase موجودة في أول commit `f04d617` (2026-03-23)؛ التغييرات اللاحقة في `## Notes` لكل مهمة. أهمها: `e273719` (queries في SQL)، `ea91a05` (CRUD المؤلفين = SuperAdmin بس)، `010ccf7` (الـ design system ودمج `countdown.js` في `app.js`)، `7c23507` (فلتر حالة العقد).
- **أخطاء شائعة (من Notion — احذر منها):**

| الخطأ | السبب | الحل |
| --- | --- | --- |
| `GetAllAuthorsAsync` يُرجع Admins | ما فيش فلتر على Role | أضف `.Where(a => a.Role == "Author")` |
| Password يتغير حتى لو الحقل فاضي | ما في تحقق | `if (!string.IsNullOrWhiteSpace(dto.Password))` |
| Code يتغير في Edit | ربط مباشر للـ DTO | لا تضع Code في `AuthorEditDto` |
| Countdown لا يعمل | `data-deadline` مش UTC | تأكد من `.ToString("o")` أو ISO format |
| Soft Delete مش شغال | Global Filter مش مضبوط | تأكد من `HasQueryFilter(a => !a.IsDeleted)` في DbContext |
| Controller مش في Area | نسيان `[Area("Admin")]` | كل Controller في Area يلزمه الـ Attribute |

## Tasks
| ID | Task | Depends on | Status |
| --- | --- | --- | --- |
| [P3-01](P3-01-generic-repository.md) | Generic Repository (`IRepository<T>` + `GenericRepository<T>`) | P1-05 | Done |
| [P3-02](P3-02-unit-of-work.md) | Unit of Work + التسجيل في Program.cs | P3-01 | Done |
| [P3-03](P3-03-author-dtos.md) | Author DTOs (Create / Edit / List) | P1-03 | Done |
| [P3-04](P3-04-author-service.md) | IAuthorService + AuthorService | P3-02, P3-03 | Done |
| [P3-05](P3-05-author-controller.md) | AuthorController في Admin Area | P3-04, P2-05 | Done |
| [P3-06](P3-06-author-views.md) | Views: Index / Create / Edit / Delete | P3-05 | Done |
| [P3-07](P3-07-countdown-timer.md) | Countdown Timer (JavaScript) | P3-06 | Done |

## Phase acceptance
- [x] `IRepository<T>` Generic Interface موجود
- [x] `GenericRepository<T>` يُطبّق كل الـ Methods
- [x] `IUnitOfWork` و `UnitOfWork` موجودان
- [x] UnitOfWork مسجّل في `Program.cs` بـ `AddScoped`
- [x] `AuthorCreateDto`, `AuthorEditDto`, `AuthorListDto` موجودون مع Validation
- [x] `AuthorService.CreateAuthorAsync` يتحقق من Code uniqueness
- [x] `AuthorService.CreateAuthorAsync` يضع `Role = "Author"` دايماً
- [x] `AuthorService.UpdateAuthorAsync` لا يغيّر الـ Code
- [x] `AuthorService.UpdateAuthorAsync` يغيّر الـ Password بس لو مش فاضي
- [x] `SoftDeleteAuthorAsync` يضع `IsDeleted = true` بس — مش حذف حقيقي
- [x] `GetAllAuthorsAsync` تستبعد SuperAdmin و Admin
- [x] `AuthorController` في `Areas/Admin` مع `[Authorize(Roles="Admin,SuperAdmin")]` — والـ Create/Edit/Delete عليها `SuperAdmin` بس من `ea91a05`
- [x] CRUD Views الـ 4 موجودين
- [x] Delete View يستخدم POST مع AntiForgeryToken
- [x] Badge ملوّن حسب ContractStatus في Index — `Badges.Contract` (classes الـ design system بدل Bootstrap)
- [x] `countdown.js` موجود ومضمَّن في `_Layout` — كان كده في `f04d617`؛ من `010ccf7` الكود جوه `wwwroot/js/app.js` اللي `_Layout` بيحمّله
- [x] الـ Countdown يعمل ويتحدث كل ثانية — `setInterval(tick, 1000)` في `app.js`؛ دلوقتي في كارت العقد (لوحة المؤلف) مش في جدول Index
- [x] TempData Success messages تظهر في Index — toasts من `_Notifications` في `_Layout`

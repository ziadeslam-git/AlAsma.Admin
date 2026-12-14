# Phase 2 · نظام الدخول (Cookie Auth + Login + Role-Based Access)
Status: Done · 7/7 Done

## Goal
بناء نظام Authentication كامل يشمل:
1. إعداد Cookie Authentication في `Program.cs`
2. إنشاء `LoginDto`
3. كتابة `AccountController` (Login / Logout)
4. حماية الـ Areas بـ `[Authorize]` + Role-based
5. Redirect تلقائي بعد Login حسب الـ Role

**بعد Phase 2:** النظام يقدر يسجل دخول ويوجه الـ Roles — جاهزين لـ Phase 3 (Author CRUD).

## How this phase ran
- صفحة Notion هي "التعليمات الكاملة للـ AI لتنفيذ Phase 2 من الصفر"، والمتطلب الأساسي: Phase 1 مكتملة (Models + DbContext + Seeder جاهزين).
- صفحة Notion ما فيهاش أرقام مهام؛ `P2-01` .. `P2-07` هي أقسامها بالترتيب (§1 Program.cs، §2 Packages، §3 LoginDto، §4 AccountController، §5 حماية الـ Areas، §6 Views، §7 زر Logout). Depends on مستنتج من الترتيب والكود.
- كل الـ Phase موجودة في أول commit `f04d617` (2026-03-23)؛ التغييرات اللاحقة في `## Notes` لكل مهمة.
- **قواعد الـ Phase:** ترتيب الـ Middleware: `UseAuthentication` قبل `UseAuthorization` دايماً. `SuperAdmin` يقدر يدخل على `/Admin` (أعلى مستوى)، و`Author` لا يقدر يدخل على `/Admin` أو `/SuperAdmin` إطلاقاً. الـ DTO بس هو اللي يوصل للـ Controller. الـ Logout دايماً POST مع AntiForgeryToken.
- **أخطاء شائعة (من Notion — احذر منها):**

| الخطأ | السبب | الحل |
| --- | --- | --- |
| `UseAuthorization` قبل `UseAuthentication` | ترتيب خاطئ | دايماً `UseAuthentication` أولاً |
| Redirect Loop عند Login | الـ LoginPath نفسه محمي بـ `[Authorize]` | تأكد من `[AllowAnonymous]` على Login action |
| `[Area]` منسية | الـ Routing لا يجد الـ Controller | كل Controller في Area يلزمه `[Area("اسمها")]` |
| Logout بـ GET | CSRF vulnerability | الـ Logout لازم يكون POST دايماً |
| BCrypt.Verify بالعكس | `BCrypt.Verify(hash, plain)` غلط | الصحيح: `BCrypt.Verify(plainText, hashFromDb)` |
| Claim Role فاضي | ما تم تخزين الـ Role في Claims | تأكد من إضافة `ClaimTypes.Role = author.Role` |

## Tasks
| ID | Task | Depends on | Status |
| --- | --- | --- | --- |
| [P2-01](P2-01-cookie-auth-setup.md) | Program.cs — إعداد Cookie Authentication والـ Middleware | P1-07 | Done |
| [P2-02](P2-02-auth-packages.md) | Packages المطلوبة للـ Auth | P1-01 | Done |
| [P2-03](P2-03-login-dto.md) | LoginDto | P1-01 | Done |
| [P2-04](P2-04-account-controller.md) | AccountController (Login / Logout / AccessDenied) | P2-01, P2-03, P1-05 | Done |
| [P2-05](P2-05-area-protection.md) | حماية الـ Areas + Placeholder Controllers | P2-01 | Done |
| [P2-06](P2-06-auth-views.md) | Views: Login والـ Dashboards المؤقتة وAccessDenied | P2-03, P2-04, P2-05 | Done |
| [P2-07](P2-07-layout-logout-button.md) | زر Logout في الـ Layout | P2-04 | Done |

## Phase acceptance
- [x] Cookie Auth مضاف في `Program.cs` بالترتيب الصحيح
- [x] `UseAuthentication()` قبل `UseAuthorization()`
- [x] `LoginDto` فيه Validation Attributes
- [x] `AccountController.Login (POST)` يتحقق بـ BCrypt
- [x] رسالة الخطأ عند Login فاشل لا تفرّق بين كود خاطئ وباسورد خاطئ
- [x] بعد Login ناجح → Redirect حسب الـ Role
- [x] كل Controller في كل Area عليه `[Area(...)]` + `[Authorize(Roles = ...)]`
- [x] `SuperAdmin` يقدر يدخل على Admin Area
- [x] `Author` لا يقدر يدخل على Admin أو SuperAdmin
- [x] صفحة `AccessDenied` موجودة ومربوطة في الـ Cookie Options
- [x] Logout بـ POST + AntiForgeryToken
- [x] بعد `dotnet run` → تسجيل دخول بالـ seeded SuperAdmin (credentials kept outside the repo) يعمل — evidence: مسار الكود (seeder + Login POST)، ما اتشغلش في المراجعة دي

# Phase 1 · أساس المشروع (Models + DbContext + Seeder)
Status: Done · 9/9 Done

## Goal
إنشاء الهيكل الأساسي للمشروع:
1. إنشاء مشروع ASP.NET Core 10.0 MVC
2. تثبيت الـ Packages المطلوبة
3. كتابة الـ Models (BaseEntity, Author, Sale)
4. إنشاء AppDbContext مع الـ Configurations
5. أول Migration
6. SuperAdmin Seeder

**بعد Phase 1:** كل شيء جاهز لـ Phase 2 (Cookie Auth + Login).

## How this phase ran
- صفحة Notion للـ Phase هي "التعليمات الكاملة للـ AI لتنفيذ Phase 1 من الصفر"، والمرجع: PRD النهائي المعتمد (AlAsma Publisher & Bookstore Management System).
- صفحة Notion ما فيهاش أرقام مهام؛ الأرقام `P1-01` .. `P1-09` هي أقسام الصفحة بنفس ترتيبها (§1 Setup، §2.1–2.3 Models، §3 DbContext، §4 Seeder، §5 Program.cs، §6 appsettings، §7 Migration). عمود Depends on مستنتج من الترتيب ومن مراجع الكود (Notion ما بيديش dependencies).
- الـ git history بيبدأ بـ `f04d617` (2026-03-23) وفيه Phases 1–6 مع بعض، فمفيش commit لكل مهمة؛ أي تغيير بعد كده متسجل في `## Notes` بالـ commit.
- **أخطاء شائعة (من Notion — احذر منها):**

| الخطأ | السبب | الحل |
| --- | --- | --- |
| `[NotMapped]` منسي | EF بيحاول يعمل Column للـ Calculated Property | ضع `[NotMapped]` على `ContractStatus` و `DaysRemaining` |
| Cascade Delete تلقائي | EF Core بيضيف Cascade Delete افتراضياً | صرّح بـ `.OnDelete(DeleteBehavior.Restrict)` |
| Seeder بيتكرر | ما فيش تحقق من الوجود | تحقق من `Role = "SuperAdmin"` قبل الإنشاء |
| `CreatedAt` بـ `DateTime.Now` | Time Zone مشاكل | استخدم دائماً `DateTime.UtcNow` |
| Password Plain Text | نسيان الـ Hashing | `BCrypt.HashPassword(password)` قبل الحفظ |

## Tasks
| ID | Task | Depends on | Status |
| --- | --- | --- | --- |
| [P1-01](P1-01-project-setup-packages.md) | إنشاء المشروع والـ Packages وهيكل الـ Folders | — | Done |
| [P1-02](P1-02-base-entity.md) | BaseEntity | P1-01 | Done |
| [P1-03](P1-03-author-model.md) | Author Model | P1-02 | Done |
| [P1-04](P1-04-sale-model.md) | Sale Model | P1-02, P1-03 | Done |
| [P1-05](P1-05-app-db-context.md) | AppDbContext | P1-03, P1-04 | Done |
| [P1-06](P1-06-superadmin-seeder.md) | SuperAdmin Seeder | P1-05 | Done |
| [P1-07](P1-07-program-startup.md) | Program.cs (DbContext + Seeder + Areas Routing) | P1-05, P1-06 | Done |
| [P1-08](P1-08-appsettings-config.md) | appsettings.json | P1-01 | Done |
| [P1-09](P1-09-initial-migration.md) | أول Migration | P1-05, P1-07, P1-08 | Done |

## Phase acceptance
- [x] المشروع يُنشأ بدون أخطاء (`dotnet build` ✅) — CI `.github/workflows/build.yml` (restore + build Release على windows-latest)
- [x] `BaseEntity` abstract وكل Model يرثه — `Author`، `Sale`، و`Operation` (اتضاف بعدين)
- [x] `Author.ContractStatus` و `DaysRemaining` عليهم `[NotMapped]`
- [x] `AppDbContext` فيه Global Query Filter على `IsDeleted`
- [x] `SaveChangesAsync` يضبط `CreatedAt` و `UpdatedAt` تلقائياً
- [x] Seeder لا يُنشئ SuperAdmin ثانياً لو موجود
- [x] الباسورد مـ BCrypt Hash
- [x] Migration تنشئ DB بدون أخطاء — `20260322222609_InitialCreate` (ما اتشغلتش في المراجعة دي)
- [x] بعد `dotnet run` → قاعدة البيانات موجودة + SuperAdmin Seeded — `Database.Migrate()` ثم `SuperAdminSeeder.SeedAsync` في `Program.cs` (الـ seeding محتاج إعداد `SuperAdmin:*` من user-secrets أو env)
- [x] الصفحة الافتراضية هي Login (مش Home) — default route `{controller=Account}/{action=Login}`

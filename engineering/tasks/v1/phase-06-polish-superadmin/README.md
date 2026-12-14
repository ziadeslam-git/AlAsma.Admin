# Phase 6 · Polish, Error Handling & SuperAdmin Admin Management
Status: Done · 6/6 Done (P6-06 فيها بنود مش متحققة، انظر المهمة)

## Goal
إنهاء المشروع بشكل احترافي:
1. Global Error Handling
2. TempData Notifications موحدة
3. SuperAdmin — Create/Delete Admin كامل
4. `_Layout` موحد مع Navbar ذكي
5. Program.cs نظيف ومرتب
6. Final Checklist للمشروع كله

المتطلب: Phase 1–5 مكتملة — النظام يعمل بالكامل. بعد Phase 6: المشروع AlAsma.Admin مكتمل 100%.

## How this phase ran
- صفحة Notion هي «التعليمات الكاملة للـ AI لتنفيذ Phase 6»، بأقسام مرقّمة من غير Task IDs؛ الـ IDs هنا `P6-01`…`P6-06` بنفس الترتيب (P6-06 = الـ Final Checklist). الصفحة بتبدأ بـ callout لدليل Microsoft «Quickstart: Deploy an ASP.NET web app — Azure App Service».
- `AdminManagement` و`_Notifications` و`_Navbar` و`Error.cshtml` وصلوا في أول import (`f04d617`، 2026-03-23). `ErrorController` و`/Error` و`UseStatusCodePagesWithReExecute` وصلوا في `e273719`. الـ `_Navbar` اتشال واتبدّل بـ `UI/Navigation.cs` + `_Sidebar`/`_BottomBar` في `010ccf7`.
- النشر: `881d9af` «host project» (2026-03-23) عدّل `appsettings.json` وضاف `dotnet-tools.json` لاستضافة المشروع؛ تفاصيل الاستضافة مش متسجّلة هنا.
- أخطاء شائعة حذّرت منها الصفحة:

| الخطأ | السبب | الحل |
| --- | --- | --- |
| Navbar يعرض كل Links للجميع | ما فيش Role check | `User.IsInRole("...")` على كل Section |
| TempData لا يظهر | `_Notifications` مش مضمّن في Layout | تأكد من `RenderPartialAsync("_Notifications")` |
| Error Page مش شغالة | Route غلط | `[Route("Error/{statusCode}")]` صريح |
| SuperAdmin يُنشئ SuperAdmin ثانٍ | Role تأتي من Form | Role = "Admin" ثابتة في الكود — مش من الـ Form |
| `UseAuthentication` بعد `UseAuthorization` | ترتيب خاطئ | دايماً Authentication أولاً |

## Tasks
| ID | Task | Depends on | Status |
| --- | --- | --- | --- |
| [P6-01](P6-01-global-error-handling.md) | Global Error Handling: middleware + `ErrorController` + Error Views | Phase 5 | Done |
| [P6-02](P6-02-tempdata-notifications.md) | TempData Notifications موحدة: `_Notifications` | Phase 5 | Done |
| [P6-03](P6-03-admin-management.md) | SuperAdmin — `AdminManagementController` + Views | Phase 5 | Done |
| [P6-04](P6-04-role-navbar.md) | `_Layout` — Navbar ذكي حسب Role | P6-03 | Done |
| [P6-05](P6-05-program-cs-order.md) | Program.cs النهائي — الترتيب الصحيح | P6-01 | Done |
| [P6-06](P6-06-final-checklist.md) | Final Checklist — المشروع كامل (Phase 1–6) | P6-01..P6-05 | Done |

## Phase acceptance
- [x] Error Pages: 404, 403, 500 — صفحة واحدة `Error.cshtml` بعنوان ورسالة لكل كود
- [ ] TempData Notifications موحدة في كل الـ Controllers — الـ toasts موحدة، بس `Warning` مش مستخدم وCode Review P2.5 لسه مفتوح
- [x] Navbar يعرض Links حسب Role
- [x] SuperAdmin يستطيع Create/Delete Admin
- [x] لا يوجد SuperAdmin ثانٍ يمكن إنشاؤه — `Role = "Admin"` ثابتة
- [x] Program.cs مرتب بالترتيب الصحيح — Authentication قبل Authorization
- [ ] `dotnet run` يعمل بدون أخطاء — مش متحقق في التوثيق ده (CI بيعمل build بس)

# Phase 5 · لوحات التحكم (Dashboards: Admin + Author + Statistics)
Status: Done · 4/4 Done (P5-03 مختلفة عن Notion، انظر المهمة)

## Goal
بناء Dashboards مخصصة لكل Role:
1. Admin/SuperAdmin Dashboard — إحصائيات عامة + تنبيهات
2. Author Dashboard — بيانات شخصية + مالية + حالة العقد
3. SuperAdmin Dashboard — إدارة Admins

المتطلب: Phase 1 + 2 + 3 + 4 مكتملات — Auth + Author CRUD + Sales جاهزين.
بعد Phase 5: كل الـ Dashboards شغالة — جاهزين لـ Phase 6 (Polish + Error Handling + SuperAdmin Admin Management).

## How this phase ran
- صفحة Notion هي «التعليمات الكاملة للـ AI لتنفيذ Phase 5 من الصفر»، بأقسام مرقّمة 1–4 من غير Task IDs؛ الـ IDs هنا `P5-01`…`P5-04` بنفس الأرقام.
- الكود وصل في أول import (`f04d617`، 2026-03-23). بعدها: معادلة الإيراد الخام والـ aggregates في SQL ومصروفات العمليات في `e273719`، والتصميم الحالي في `010ccf7` و`7c23507`.
- أخطاء شائعة حذّرت منها الصفحة:

| الخطأ | السبب | الحل |
| --- | --- | --- |
| Dashboard يعرض Admins في إحصائيات المؤلفين | ما فيش فلتر على Role | `.Where(a => a.Role == "Author")` دايماً |
| AuthorId من Claims خطأ | NameIdentifier مش متخزَّن صح | تأكد من `ClaimTypes.NameIdentifier = author.Id.ToString()` عند Login |
| NetProfit سالب بدون تحذير | ما فيش UI indicator | لون أحمر + رسالة تحذير لو `NetProfit < 0` |
| Countdown مش شغال في Dashboard | JS مش محمّل | تأكد من `countdown.js` في `_Layout.cshtml` |

## Tasks
| ID | Task | Depends on | Status |
| --- | --- | --- | --- |
| [P5-01](P5-01-admin-dashboard.md) | Admin Dashboard: `AdminDashboardDto` + `DashboardService` + Controller + View | Phase 4 | Done |
| [P5-02](P5-02-author-dashboard.md) | Author Dashboard: `AuthorDashboardDto` + Controller + View | P5-01 | Done |
| [P5-03](P5-03-superadmin-dashboard.md) | SuperAdmin Dashboard: `SuperAdminDashboardDto` + Admins | P5-01 | Done |
| [P5-04](P5-04-register-dashboard-service.md) | تسجيل `IDashboardService` في Program.cs | P5-01 | Done |

## Phase acceptance
- [x] `AdminDashboardDto` + `AuthorDashboardDto` + `SuperAdminDashboardDto` موجودون
- [x] `DashboardService` يحسب كل الإحصائيات من الـ DB
- [ ] Admin Dashboard يعرض 6 Cards + جدولين — الحالي 4 KPI + شريط عقود + رسم اتجاه + دونات العقود + قائمة آخر المبيعات (`010ccf7`، `7c23507`)
- [x] Author Dashboard يعرض Contract Status بلون مناسب + Countdown
- [ ] Author Dashboard يعرض NetProfit = TotalSales − BasicFees — الحالي بيطرح مصروفات العمليات كمان (`e273719`)
- [x] NetProfit يظهر بالأخضر لو موجب والأحمر لو سالب
- [ ] SuperAdmin Dashboard يعرض قائمة Admins + Create + Delete — موجودين في صفحات `AdminManagement` ([P6-03](../phase-06-polish-superadmin/P6-03-admin-management.md)) مش في الداشبورد
- [x] `GetAuthorDashboardAsync` يستخرج AuthorId من الـ Claims — الاستخراج في الـ Controller
- [x] `IDashboardService` مسجّل في `Program.cs`

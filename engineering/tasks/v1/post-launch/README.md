# Post-launch · الشغل بعد Phase 6
Status: Done · 17/17 Done (فيه Bugs مفتوحة، انظر الجدول تحت)

## Goal
تسجيل كل تغيير اتعمل في الكود بعد ما Phases 1–6 وصلت في أول import (`f04d617`، 2026-03-23): إصلاحات، موديول العمليات، مراجعة الكود، الأمان، الـ PDF، التصميم الجديد، والتوثيق.

## How this phase ran
- مفيش صفحة Notion واحدة للمرحلة دي. المصادر: رسائل الـ commits والـ diffs، وصفحات Notion: Code Review (2026-04-04)، Prompts (Prompts 1–8 + corrections 1–12)، وطرق الحساب (2026-04-10). كل مهمة بتقول مصدرها في `## Required`.
- مهمة لكل change set حقيقي، والـ IDs `PL-01`… بترتيب التاريخ. لما commit واحد فيه أكتر من هدف (`e273719`) اتقسم لمهمتين؛ ولما commits ورا بعض بيكمّلوا نفس الهدف اتجمعوا.
- Merge commits (`a7c8c3f`، `82908cd`، `b01e148`) مالهاش مهام لوحدها؛ متسجّلة جوه المهمة اللي دمجتها.
- `e273719` اتعمل على كود محلي اتراجع في Code Review قبل ما يتعمله commit، فأغلب مشاكل Code Review اتصلحت في نفس الـ commit.

## Tasks
| ID | Task | Depends on | Status |
| --- | --- | --- | --- |
| [PL-01](PL-01-ui-fixes-admin-management.md) | إصلاحات العرض على الموبايل + AdminManagement (`dbdc91f`) | Phase 6 | Done |
| [PL-02](PL-02-whatsapp-password-toggle.md) | لينك دعم واتساب + إظهار/إخفاء كلمة المرور (`8625d79`) | PL-01 | Done |
| [PL-03](PL-03-readme-file.md) | ملف README للمشروع (`0fd42ed`) | PL-02 | Done |
| [PL-04](PL-04-operations-module.md) | موديول العمليات الإضافية (`e273719`) | PL-03 | Done |
| [PL-05](PL-05-code-review-fixes.md) | إصلاحات Code Review وتصحيحات الـ Prompts (`e273719`) | PL-04 | Done |
| [PL-06](PL-06-dashboard-chart-operation-delete.md) | رسم المبيعات في الداشبورد + صفحة تأكيد حذف العملية (`f847489`) | PL-05 | Done |
| [PL-07](PL-07-superadmin-seed-config.md) | إخراج بيانات الـ SuperAdmin من `appsettings.json` (`e587e92`) | PL-05 | Done |
| [PL-08](PL-08-row-total-display.md) | عرض «المجموع» في الجداول (`411e0da`، `0dafd8c`) | PL-06 | Done |
| [PL-09](PL-09-localdb-service-dependencies.md) | Service dependencies لـ SQL محلي (`00f7103`) | PL-08 | Done |
| [PL-10](PL-10-permissions-security-pdf.md) | الصلاحيات، الأمان، PDF حقيقي، تحديث الحزم (`ea91a05`) | PL-09 | Done |
| [PL-11](PL-11-academic-documentation.md) | التوثيق الأكاديمي وتحليل المشروع (`a433bd1`) | PL-10 | Done |
| [PL-12](PL-12-al-asma-pro-design-system.md) | نظام تصميم Al-Asma Pro لكل الواجهة (`010ccf7`، merge `a7c8c3f`) | PL-10 | Done |
| [PL-13](PL-13-ui-polish-mobile-fixes.md) | تلميع الواجهة وإصلاح الموبايل (`547a81b`، `fbe2fed`) | PL-12 | Done |
| [PL-14](PL-14-dashboard-charts-contract-filter.md) | رسوم الداشبورد + فلتر حالة العقد (`7c23507`) | PL-13 | Done |
| [PL-15](PL-15-who-registered-author-picker.md) | مين سجّل العملية + منتقي المؤلف (`79df6fe`، merge `82908cd`) | PL-14 | Done |
| [PL-16](PL-16-remove-connection-string.md) | إخراج الـ connection string من `appsettings.json` (`4dcb1d6`، merge `b01e148`) | PL-15 | Done |
| [PL-17](PL-17-features-scalability-doc.md) | ملف المميزات والتوسّع + `libman.json` (`e6f7771`) | PL-16 | Done |

## Phase acceptance
- [x] كل commit بعد `f04d617` ليه مهمة (أو جوه مهمة)
- [x] كل مشكلة في Code Review تخص الكود ده متسجّلة في `## Bugs`
- [ ] كل مشاكل Code Review اتقفلت — مفتوح: P0.1 (نقل الـ bulk edit للـ Service)، P2.3 (البحث المحلي) في [PL-05](PL-05-code-review-fixes.md)؛ P2.4 في [P5-03](../phase-05-dashboards/P5-03-superadmin-dashboard.md)؛ P2.5 في [P6-01](../phase-06-polish-superadmin/P6-01-global-error-handling.md)

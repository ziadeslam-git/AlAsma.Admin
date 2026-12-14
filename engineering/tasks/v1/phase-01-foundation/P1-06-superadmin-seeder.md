# P1-06 · SuperAdmin Seeder
Status: Done   Depends on: P1-05   Track: 🏗️ Phase 1 · Notion §4

## Required
**المسار:** `Data/Seeder/SuperAdminSeeder.cs`

**المتطلبات:**
1. Static method اسمه `SeedAsync(IServiceProvider serviceProvider)`
2. يتحقق أولاً: هل يوجد Author بـ `Role = "SuperAdmin"`؟ إذا نعم → لا يفعل شيئاً (يمنع التكرار)؛ إذا لا → يُنشئ الـ SuperAdmin الوحيد
3. بيانات الـ SuperAdmin تأتي من `appsettings.json` (section `SuperAdmin` فيه `Name` و`Code` و`Password`؛ القيم: seeded SuperAdmin (credentials kept outside the repo))
4. الباسورد يُخزَّن بعد **BCrypt Hashing** فقط — أبداً Plain Text
5. بعد الإنشاء → `SaveChangesAsync()`

## Implemented
- `public static class SuperAdminSeeder` و`SeedAsync(IServiceProvider)`: بيعمل scope، بيجيب `IConfiguration` و`AppDbContext` وlogger.
- لو فيه Author بـ `Role == "SuperAdmin"` بيرجع من غير حاجة.
- بيقرا `SuperAdmin:Name` و`SuperAdmin:Code` و`SuperAdmin:Password` من الـ configuration؛ لو أي قيمة فاضية أو placeholder (`PlaceholderPatterns`) بيسجّل warning ويوقف من غير ما ينشئ حساب.
- `BCrypt.Net.BCrypt.HashPassword(password)` ثم `db.Authors.Add` و`SaveChangesAsync()`، وlog نجاح.

## Where
- `AlAsma.Admin/Data/Seeder/SuperAdminSeeder.cs`
- `AlAsma.Admin/Program.cs` — الاستدعاء بعد الـ migrations
- `AlAsma.Admin/appsettings.Example.json` — أسماء الـ keys بقيم placeholder

## Acceptance
- [x] مفيش SuperAdmin تاني لو موجود — evidence: `AnyAsync(a => a.Role == "SuperAdmin")`
- [x] الباسورد BCrypt — evidence: `BCrypt.Net.BCrypt.HashPassword`
- [x] البيانات من الـ configuration — evidence: `config.GetSection("SuperAdmin")`

## Notes
- `f04d617`: الـ seeder كان فيه قيم افتراضية hard-coded لو الـ config ناقص. `e273719` (2026-04-06) شالها وحط فحص الـ placeholder والـ logging؛ والقيم بقت من user-secrets أو env vars (مش من `appsettings.json`، انظر [P1-08](P1-08-appsettings-config.md)).
- ترتيب الاستدعاء اتغير في `ea91a05` (بعد الـ migrations، انظر [P1-07](P1-07-program-startup.md)).

## Bugs
None recorded.

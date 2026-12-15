# V2-A06 · عميل المتجر والإعدادات (store client, settings, health check)
Status: Blocked   Depends on: AlAsmaPro V2-32

## What

The admin has no way to call another system: no `HttpClient`, no API key, no background service
([integration.md § The two systems today](../../../integration.md#the-two-systems-today-read-from-the-code-2026-12-14)).
Add the `StoreIntegration` settings section, a typed `HttpClient` behind `IStoreClient` that calls the two
[Contract](../../../integration.md#contract) feeds with the integration key, and a health check.

## Why

- R1 «المبيعات اللي تحصل على المتجر وكده تتسجل في الاسم ادمن …» and R4 (store authors in the admin): both need the
  admin to read from the store.
- [integration.md § Target picture](../../../integration.md#target-picture) (the admin pulls, Q1) and
  [§ Changes in this repo](../../../integration.md#changes-in-this-repo), row V2-A06.
- [Integration contract rule](../../../claude-skills/rules/integration-contract.md): no controller talks to the store;
  the key is never logged and never in Git.
- Q1 (transport) and Q2 (health check place) below are answered. Waits on
  [V2-A08 Q6](../phase-05-store-sync/V2-A08-store-sales-sync-worker.md) (sync timing), unanswered; needs AlAsmaPro
  V2-32 (the `IntegrationKey` scheme) to be callable.

## How

1. Model: no change.
2. DbContext / migration: no schema change.
3. Settings: options class `StoreIntegrationOptions` (`BaseUrl`, `ApiKey`, `Enabled`, `IntervalMinutes`) bound to the
   section `StoreIntegration` in `AlAsma.Admin/Program.cs`. `Enabled` is off unless set; the owner switches it on
   ([order of work](../../../integration.md#order-of-work), step 6). Values live in User Secrets locally and in hosting
   settings (`StoreIntegration__ApiKey` …), like `ConnectionStrings:DefaultConnection` ([TRD § Configuration and
   hosting](../../../TRD.md#configuration-and-hosting)); `AlAsma.Admin/appsettings.Example.json` gets the section with
   placeholders only. `IntervalMinutes` default comes from
   [V2-A08 Q6](../phase-05-store-sync/V2-A08-store-sales-sync-worker.md).
4. Service: `Interfaces/IStoreClient.cs` with one method per feed (Feed 1 `after` + `limit`, Feed 2 `updatedAfter`);
   `Services/StoreIntegration/StoreClient.cs` as a typed client (`AddHttpClient<IStoreClient, StoreClient>()`),
   registered in `Program.cs` beside the other services (`:28-35`).
   - Sends header `X-Integration-Key` from the options; refuses a `BaseUrl` that is not HTTPS.
   - Errors per [Contract § Errors](../../../integration.md#errors): `401`, `400`, `429`, `5xx` come back to the caller
     as a failure with the status code; the client logs the status and the feed name only, never the key, the headers or
     the full request.
   - Health check (`AddHealthChecks()`): reports whether the store answers with the key. Shown only on the SuperAdmin
     sync page (V2-A09); no health endpoint is mapped (Q2).
   - `AddHttpClient` and health checks come with the ASP.NET Core shared framework; confirm at build that no package
     is added (`AlAsma.Admin.csproj:11-19`).
5. DTO: `DTOs/StoreIntegration/` with the Contract fields exactly as named there (Feed 1 element, Feed 1 page
   `{ items, nextCursor }`, Feed 2 element). A Contract change is a twin-task change
   ([integration contract rule](../../../claude-skills/rules/integration-contract.md)).
6. Controller: none (no controller calls the client).
7. Razor view: none (V2-A09 shows the health result).

Twin task: AlAsmaPro V2-32 (`IntegrationKey` scheme, key hash setting `Integration:AdminClient:KeyHash`). The client is
tested against Feed 1 and Feed 2 once V2-33 and V2-34 exist; until then against a fake in V2-A01.

## Acceptance Criteria

- [ ] With `StoreIntegration:Enabled` unset or false the app starts and makes no call to the store.
- [ ] With the settings in User Secrets and a local store, `IStoreClient` returns a Feed 1 page and the Feed 2 list
      with every Contract field filled.
- [ ] A wrong key gives a `401` failure; the log line names the feed and the status, and contains no key or header
      value (search the log for the key: no match).
- [ ] A `BaseUrl` that is not HTTPS is refused with a logged error.
- [ ] The health check reports healthy with a working store and unhealthy with the store stopped.
- [ ] No setting value is in `appsettings.json`, `appsettings.Example.json` (placeholders only), docs or task files.
- [ ] `dotnet build AlAsma.Admin/AlAsma.Admin.csproj`: 0 errors, no new warnings; `dotnet list ... package --vulnerable
      --include-transitive` clean.

## Blockers

- Waits on [V2-A08 Q6](../phase-05-store-sync/V2-A08-store-sales-sync-worker.md) (sync timing and history).
- AlAsmaPro V2-32 not Done.

## Open Questions

- Q1: How does data cross between the store and the admin? Options: A the admin pulls from the store (two read-only
  store endpoints, a hosted worker here, the cursor kept here) · B the store pushes to the admin (outbox and sender on
  the store, the admin's first public API) · C shared database or cross-database queries. Recommended: A, fewest
  moving parts and nothing lost when either side is down
  ([integration.md § Target picture](../../../integration.md#target-picture)). -> Answer: A stays, the admin pulls
  read-only feeds with the integration key (2026-12-14). Ziad's words on this question were about which people reach
  the admin, not about the transport: 16:57 «احنا عندنا في أدمن احنا معينين أدمن في الاسم أدمن والاسم برو … فأنا عايز
  اللي يكون عنده إيميل هنا الإيميل يتكريت هنا برضو … يعني الناس اللي متعينين ادمن في المتجر يظهروا في الاسم ادمن.
  الناس المؤلفين هكذا الامر», and 18:23, asked whether those admin accounts are made automatically from the store or
  by hand with the same email: «أعمله باليد بنفس الإيميل». So accounts stay made by hand by SuperAdmin with the store
  email (V2-A05, R9), and the way data crosses stays A, a technical choice he did not reopen.
- Q2: Is the health check exposed as its own endpoint (which path, and who may call it) or shown only on the SuperAdmin
  sync page (V2-A09)? Recommended: the sync page only, so the admin opens no new public address. -> Answer: the
  SuperAdmin sync page only (Ziad, 2026-12-15: «صفحة المزامنة بس»); no `MapHealthChecks` endpoint.

## Bugs

None recorded.

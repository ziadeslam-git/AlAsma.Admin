# T005 · عميل المتجر والإعدادات (store client, settings, health check)
Status: Blocked   Depends on: AlAsmaPro V2-32

## What

The admin has no way to call another system: no `HttpClient`, no API key, no background service
([integration.md § The two systems today](../../integration.md#the-two-systems-today-read-from-the-code-2026-12-14)).
Add the `StoreIntegration` settings section, a typed `HttpClient` behind `IStoreClient` that calls the two
[Contract](../../integration.md#contract) feeds with the integration key, and a health check.

## Why

- R1 «المبيعات اللي تحصل على المتجر وكده تتسجل في الاسم ادمن …» and R4 (store authors in the admin): both need the
  admin to read from the store.
- [integration.md § Target picture](../../integration.md#target-picture) (recommended: the admin pulls, D1) and
  [§ Changes in this repo](../../integration.md#changes-in-this-repo), row T005.
- [Integration contract rule](../../claude-skills/rules/integration-contract.md): no controller talks to the store; the
  key is never logged and never in Git.
- Depends on D1 and D12, unanswered; needs AlAsmaPro V2-32 (the `IntegrationKey` scheme) to be callable.

## How

1. Model: no change.
2. DbContext / migration: no schema change.
3. Settings: options class `StoreIntegrationOptions` (`BaseUrl`, `ApiKey`, `Enabled`, `IntervalMinutes`) bound to the
   section `StoreIntegration` in `AlAsma.Admin/Program.cs`. `Enabled` is off unless set; the owner switches it on
   ([order of work](../../integration.md#order-of-work), step 6). Values live in User Secrets locally and in hosting
   settings (`StoreIntegration__ApiKey` …), like `ConnectionStrings:DefaultConnection` ([TRD § Configuration and
   hosting](../../TRD.md#configuration-and-hosting)); `AlAsma.Admin/appsettings.Example.json` gets the section with
   placeholders only. `IntervalMinutes` default comes from D12.
4. Service: `Interfaces/IStoreClient.cs` with one method per feed (Feed 1 `after` + `limit`, Feed 2 `updatedAfter`);
   `Services/StoreIntegration/StoreClient.cs` as a typed client (`AddHttpClient<IStoreClient, StoreClient>()`),
   registered in `Program.cs` beside the other services (`:28-35`).
   - Sends header `X-Integration-Key` from the options; refuses a `BaseUrl` that is not HTTPS.
   - Errors per [Contract § Errors](../../integration.md#errors): `401`, `400`, `429`, `5xx` come back to the caller as a
     failure with the status code; the client logs the status and the feed name only, never the key, the headers or
     the full request.
   - Health check (`AddHealthChecks()`): reports whether the store answers with the key. Where it is shown is Q3.
   - `AddHttpClient` and health checks come with the ASP.NET Core shared framework; confirm at build that no package
     is added (`AlAsma.Admin.csproj:11-19`).
5. DTO: `DTOs/StoreIntegration/` with the Contract fields exactly as named there (Feed 1 element, Feed 1 page
   `{ items, nextCursor }`, Feed 2 element). A Contract change is a twin-task change
   ([integration contract rule](../../claude-skills/rules/integration-contract.md)).
6. Controller: none (no controller calls the client).
7. Razor view: none (T008 shows the health result).

Twin task: AlAsmaPro V2-32 (`IntegrationKey` scheme, key hash setting `Integration:AdminClient:KeyHash`). The client is
tested against Feed 1 and Feed 2 once V2-33 and V2-34 exist; until then against a fake in T010.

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

- D1 and D12 unanswered ([owner decisions](../../integration.md#owner-decisions)); Q3 unanswered.
- AlAsmaPro V2-32 not Done.

## Open Questions

- Q1: How does data cross: admin pulls (recommended), store pushes, or shared database? (D1) -> Answer: unanswered (Ziad)
- Q2: Sync timing and history: every 15 minutes from the store's first delivered order (recommended), or another
  interval or start date? (D12) -> Answer: unanswered (Ziad)
- Q3: Is the health check exposed as its own endpoint (which path, and who may call it) or shown only on the SuperAdmin
  sync page (T008)? (no D-id) -> Answer: unanswered (Ziad)

## Bugs

None recorded.

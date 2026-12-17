Version 0.38.10 adds terminal opening hours and creation and modification times for reservations.

Version 0.38.9 adds resident number checks, notes, camera file management, installer activity, unit state history and Street View settings.

Version 0.38.8 adds the authorized installer tag review operation.

Version 0.38.7 updates the .NET Standard dependency to security-patched System.Text.Json 10.0.16.

Version 0.38.4 adds individual posting and tag lookups, the latest purchase and personal Wallboard view, and positioned SVG gradients.

Version 0.38.1 adds the authorized WashDoc preview operation and includes CycleInfo error codes.

Version 0.35.0 includes protected manager activity and application load widgets.

Version 0.30.0 adds authorized Plex operations; Plex is not public.

Version 0.28.0 updates the widget type contract with Plex (52); server availability is controlled separately.

Version 0.27.0 adds GetPublicReservedMachines and includes 221 operations. The enum includes values 47–51; only implemented widget types are enabled by the server.

Version 0.25.0 updates the Wallboard contract: c contains separate light and dark color palettes. Regenerate callers and migrate flat c arrays when saving; the API retains existing layouts on read. The client contains 220 operations. See the API changelog.

Version 0.24.0 synchronizes 217 API operations with the 60 by 60 Wallboard model: ordered display IDs and rectangle arrays replace the older scalar/coordinate fields. Personal and public Portal wallboards have separate authorized, revision-checked saves. New operations expose public layouts and the protected storage, load, map and reservation-calendar projections. Preserve stored geometry and retry conflicts only after reloading. UserBalance remains compatible.

Version 0.24.0 covers 217 operations, including GetUnitTimeline and GetUnitTimelineFields. Wallboard responses identify the exact approved display; screen sessions expose minimal identity without ordinary manager permissions. Use a normal manager login for Portal operations. Permanent device approval and UserBalance remain compatible. See the [API changelog](https://api.team.kombine.technology/docs#changelog).

Version 0.18.0 adds FindWallboardPairings and GetWallboardDevice (200 operations total), plus optional location metadata when approving a screen. Central Wallboard setup uses one QR scan; private location is available only to the approving manager through the device endpoint. Device approval has no automatic expiry and still checks revocation, manager credentials and tenant/environment binding. Existing UserBalance clients remain compatible. See the [API changelog](https://api.team.kombine.technology/docs#changelog) and [Wallboard guide](https://api.team.kombine.technology/docs#wallboard-pairing).

Version 0.17.0 adds seven Wallboard pairing/device operations (198 operations total). An active manager approves a screen once; its device approval has no automatic expiry. Keep the non-exportable ECDSA P-256 private key on the screen, sign one-use challenges to reconnect, and keep manager credentials and bearer tokens out of URLs and browser storage. Explicit revocation and manager credential/account checks remain enforced. Ten-day bearer sessions do not limit device approval. UserBalance remains compatible. See the [API changelog](https://api.team.kombine.technology/docs#changelog) and [Wallboard guide](https://api.team.kombine.technology/docs#wallboard-pairing).

Version 0.16.0 adds the read-only settlement checklist, machine error history and acknowledgement, out-of-service listing and restore, and authorized eVaskeri resident delegation. Resident search includes bankKid. All operations retain manager, tenant and resource authorization. eVaskeri links are sensitive bearer credentials: open immediately without opener/referrer and never log or persist them. Never replay mutation requests automatically after an uncertain response. UserBalance remains compatible. See the [API changelog](https://api.team.kombine.technology/docs#changelog).

Version 0.15.0 uses GetPublicCycleWidget and GetCycleChartPresentation. Replace the retired WashDoc widget/presentation routes with /api/v1/public/widgets/cycle and /api/v1/public/cycle-chart/presentation. Document path parameters and table/graph/widget fields use cycleKid; the widget display field is cycleKidText. Existing KID values and document operation IDs remain valid. Rebuild callers and update property bindings. UserBalance remains compatible. See the [API changelog](https://api.team.kombine.technology/docs#changelog).

Version 0.14.0 synchronizes personal language, date/time, number and line-spacing preferences. WashDoc widgets replace unitKidText with documentKidText; graphSvg may be null when no measurements exist. Treat refreshAfterSeconds=0 as stop polling; running documents use 15 seconds. Manager sessions last ten days: use the returned expiresIn and renew only after activity. UserBalance remains compatible. See the [API changelog](/docs#changelog).

Version 0.13.0 moves ConvertToolTime and InspectToolKid to /api/v1/tenant/tools/time and /api/v1/tenant/tools/kid. Remove the bankKid argument when rebuilding callers; the site selects the tenant. Active manager, More1, Bank Read and a resource grant in the site tenant remain required. JSON bodies and responses are unchanged. GetUnitDocumentNeighbors adds authorized same-unit document navigation. See the [API changelog](/docs#changelog).

## Location reservation calendars · 0.13.0

`GetLocationBookingCalendars` returns dated calendars with opening hours applied by the API. Pass optional from=yyyy-MM-dd and days=1-31 (default 14); responses include timeZone, from, days and a date on each day. Render these dates directly; fetch another range when navigating instead of repeating weeks or merging opening hours in the client. Groups contain authorized units and Configured status; malformed stored calendars are omitted. Slot startMinute is 0-1439, durationMinutes is positive and their sum is at most 1440. Type 0 is reservation time, 1 chance, 2 closed and 3 unknown opening hours. Show unknown periods as unavailable, never bookable. Requires Bookings1, Location Read, Unit Read and matching scope. Show each machine separately. This is configuration, not occupancy or booking availability. Handle 400/401/403/404/503 explicitly. See [reservation calendars](/docs#location-booking-calendars) and the [changelog](/docs#changelog).

Version 0.13.0 covers 182 operations. SaveCameraCapture accepts optional background processing; HTTP 202 only acknowledges temporary staging. Retain the original bytes and upload token, then call ConfirmCameraCapture until confirmed is true. processingPercent is an estimate and may be null; errorCode can indicate failure. After a host restart, retry with the same original bytes and ticket when publication is unconfirmed. Rebuild callers against the updated SaveCameraCapture signatures and use named arguments where available. The default synchronous API behavior remains unchanged. See /docs#camera-captures and /docs#changelog.

Version 0.13.0 includes GetCameraNearestLocation for GPS-based location capture and GetRecentCameraPhotoMetadata for authenticated thumbnail information. Camera resources include proximity-check and nullable location coordinates. New capture filenames are opaque GUIDs; never parse region or original names from filenames. Location selection requires Camera1 and Location Read/Write; metadata requires resource Read. Handle unavailable GPS and 404/409 by choosing the location manually. See /docs#camera-captures and /docs#changelog.

## Recent camera photos · 0.13.0

Adds `GetPublicRecentCameraPhotos` and `GetPublicCameraThumbnail`. These public operations need no login and are bound to the site tenant. The list returns at most ten photos, with short-lived thumbnail URLs and portal workspace paths. Thumbnails are public; originals and metadata remain protected. Opening a workspace requires normal manager permissions. Handle 503 when the complete list is unavailable and 400/404 for invalid, expired or missing thumbnails. See [public widgets](/docs#public-widgets).

All manager role changes require Read and Write on both Tabs and Kids. Handle missing-tabs-read, missing-tabs-write, missing-kids-read and missing-kids-write (HTTP 403).

GetTerminals uses the reported ComputerName for name, filtering and sorting; missing names are empty. Request fields=versionMinor,bootReason,booted,firmware,storageCardSerialNumber,page,backLight for terminal telemetry. Values are strings, null when not selected, and empty when missing. Keep fields unchanged during paging and restart old cursors. Location names remain part of every row. See /docs#changelog for all migration requirements.

Version 0.13.0 targets 181 API operations. GetUnits adds the authorized unit directory: keep filters and fields unchanged while paging and restart after invalid-cursor. Manager role requests require all nine expectedFlags categories, including Tabs and Kids; handle their independent read/write permissions and 403 responses. Service access assignments are removed; stop sending assignment requests and reading the access object. Logo part selectors are path segments before the color, not query parameters. UserBalance remains compatible. See /docs#changelog for migration and /docs#unit-directory for paging and examples.

Version 0.8.0: GetLocations now requires fields=vismaCustNo,bankActivationCode,locationActivationCode to retain the previous optional values; accept null for unselected fields. Keep fields unchanged while paging and restart old cursors. New resident-number suggestions are read-only and do not reserve a number. Activation responses include qrCodeDataV1 and qrCodeDataV2 (five values with 30-bit noise/checksum); treat both as credentials. See /docs#changelog for migration and /docs for permissions and error handling.

Version 0.8.0 synchronizes GetBankUserBalances documentation with its 20-second database deadline. Request and response fields are unchanged. Allow extra time for transport and authorization; HTTP 503 still returns no partial balances.

Version 0.3.3 uses the [official Kombine logo](https://static.kombine.services/kombinelogotext1/black.svg), preserved as logo.svg and rendered to icon.png for NuGet. API contracts and client behavior are unchanged.

Version 0.3.2 adds the official Kombine logo, publisher metadata and company contact information. API contracts and client behavior are unchanged.

Version 0.3.1 synchronizes GetBankUserBalances documentation with its 20-second database deadline. Request and response fields are unchanged. Allow extra time for transport and authorization; HTTP 503 still returns no partial balances.

Version 0.2.5 adds optional latestPostingMs2000 and hasActiveSubscription fields to GetBankUserBalances. The posting time is a 64-bit UTC millisecond count since 2000-01-01; zero means no postings. Null or an absent field means unknown, and missing or hidden residents return null. Subscription status is not payment confirmation. Keep existing balance handling and permissions; see /docs#user-balances.

[English](README.md) · [Dansk](README.da.md) · [Español](README.es.md)

Version 0.2.5 adds `GetUserReceipts` and `GetHostingMetrics` for API releases that expose these operations. Load receipts on demand: request offset 0, then use `nextOffset` with the same `revision`. On HTTP 409 (`receipts-changed`), discard earlier pages and restart at offset 0. Keep currencies separate and amounts as signed 64-bit minor units. See [receipts](/docs#user-receipts) and [hosting metrics](/docs#hosting) for permissions and limits.

<!-- api-contract-changelog -->
[API contract changelog](https://api.team.kombine.technology/docs#changelog)

Use the same tenant and environment as your client: append /docs#changelog to its API base URL. The link above uses Team as the public example. This log covers potentially breaking request/response changes to existing endpoints, not internal functional fixes.
<!-- /api-contract-changelog -->

# Kombine.Flex.Portal.Client

Typed .NET Standard 2.0 / .NET 8 / .NET 10 client for the Flex Portal public integration API. **No dependencies on other Kombine packages or projects**: no enums, KID, database, ORM, API-server or Web assemblies. Authentication, data access and business authorization run on the selected tenant's HTTPS API.

Version 0.13.0 targets the current API contract (182 operations). Migrate response fields `icon`, `bankIcon` and `unitIcon` to `iconKid`, `bankIconKid` and `unitIconKid`. Use the explicit-set icon routes described in the [API changelog](/docs#changelog). The generated `RenewManagerSession` operation renews an unexpired manager session; assign its returned access token to the same client before further calls. There is no separate refresh token or automatic renewal. Windows application downloads return streams; these clients request complete files, without range or conditional headers.

Version 0.2.5 adds GetLocationOpeningHours and GetLocationBookingRules. Both require Location Read, Unit Read and the authorized location scope. Reservation rules contain plain text plus ordered parts with text/isValue for optional value emphasis; never render these strings as HTML. Keep text as the fallback for older responses. See /docs#location-opening-hours and /docs#location-booking-rules for permissions, examples and limits.

## Current weather for a location

Version 0.13.0 includes `GetLocationWeatherAsync`; the SDK covers 182 operations. The API uses the authorized location's stored coordinates, or its stored address/postal code. It accepts only `locationKid`; callers cannot supply coordinates or select another tenant. An active manager, assigned Tab, Bank Read, Location Read, matching scope and retention visibility are required. Unit Read and Write are not required.

```csharp
var weather = await api.GetLocationWeatherAsync(locationKid, cancellationToken);
if (weather.Status == "Available" && weather.Current != null)
    Console.WriteLine($"{weather.Current.TemperatureCelsius} °C");
```

```vbnet
Dim weather = Await api.GetLocationWeatherAsync(locationKid, cancellationToken)
If weather.Status = "Available" AndAlso weather.Current IsNot Nothing Then
    Console.WriteLine("{0} °C", weather.Current.TemperatureCelsius)
End If
```

Check `status` before using `current`: `Available` has current measurements, while `LocationUnknown` and `Unavailable` have `current = null`. Optional measurements are null when unknown; preserve legitimate zero values. Times are UTC, temperatures Celsius, wind metres/second, precipitation millimetres and humidity percent. `positionSource = "Address"` indicates approximate address/postal positioning. Display **Weather data by Open-Meteo, CC BY 4.0**; this is model data, not an on-site sensor.

Refresh on navigation. The API caches successful results for ten minutes and failures for one minute; HTTP responses are no-store. A provider failure can return HTTP 200 with `Unavailable`; storage failures or the twelve-second deadline return HTTP 503, code `location-weather-unavailable`. Do not replace missing weather with zero or automatically retry. Keep the rest of the application usable. See [location weather](/docs#location-weather) for all permission/error details.

## Camera capture and private media

Version 0.8.0 introduced six typed camera operations. Camera1 and the resource's Read permission are required; preparing and saving also require Write. Obtain `resourceKid` from the API. The server selects the tenant and owner.

The following example sends a newly captured JPEG using its actual capture time. Hash the exact original bytes; do not re-encode the file after preparation. The API validates the file and metadata. Camera capture itself remains the application's responsibility.

```csharp
using (var original = File.OpenRead(capturedJpegPath))
using (var sha256 = System.Security.Cryptography.SHA256.Create())
{
    var hash = BitConverter.ToString(sha256.ComputeHash(original)).Replace("-", "");
    original.Position = 0;
    var prepared = await api.PrepareCameraCaptureAsync(new CameraPrepareRequest
    {
        ResourceKid = resourceKid,
        Kind = "photo",
        OriginalFileName = Path.GetFileName(capturedJpegPath),
        OriginalNameAvailable = true,
        CapturedAtUtc = capturedAtUtc,
        MediaLength = original.Length,
        MediaSha256 = hash,
        SensorData = new Dictionary<string, object>()
    }, cancellationToken);
    var saved = await api.SaveCameraCaptureAsync(uploadToken: prepared.UploadToken,
        original: new FileParameter(original, Path.GetFileName(capturedJpegPath), "image/jpeg"),
        cancellationToken: cancellationToken);
}

var gallery = await api.GetCameraCapturesAsync(resourceKid, cancellationToken: cancellationToken);
foreach (var item in gallery.Items ?? Array.Empty<CameraCaptureItem>())
{
    using (var download = await api.GetCameraCaptureContentAsync(item.Id!, part: "thumbnail",
        cancellationToken: cancellationToken))
    using (var destination = File.Create(item.CaptureId + ".jpg"))
        await download.Stream.CopyToAsync(destination, 81920, cancellationToken);
}
```

`motion` is omitted for ordinary photos/videos. For a supported Live Photo, prepare `kind = "live-photo"`, `motionLength` and `motionSha256`, then supply the matching QuickTime stream as `new FileParameter(motionStream, "capture.mov", "video/quicktime")`. The generated upload disposes its file streams; reopen them for a deliberate retry with the same token and identical bytes. Uploads never retry automatically. The default transport timeout is 30 seconds. For larger video uploads, inject an `HttpClient` with a suitable timeout, `AllowAutoRedirect = false` and `UseCookies = false`, and keep a cancellation deadline. Use `motion-playback` for the portable MP4 derived from Live Photo motion.

A successful save means the complete media/JSON set exists in at least one region. Follow `nextCursor` unchanged with the same resource, even after an empty page; `isDegraded` means a region was unavailable, so refresh from the beginning after recovery. Omitting `resourceKid` lists the current manager's own captures. Use the returned opaque `id` for authorized content; `part` can be `original`, `thumbnail`, `metadata`, `preview`, `motion`, `motion-playback` or `playback`, as indicated by the flags. Optional `range: "bytes=0-1023"` sends a Range header; HTTP 206 returns a `FileResponse` with `IsPartial`. Dispose every returned download. Never turn storage paths into public URLs. See the API's [camera guide](/docs#camera-captures) for limits and error codes.

## Compatibility and dependencies

One NuGet package contains all three targets; NuGet selects the appropriate DLL.

| Consumer | Selected client asset | Dependencies |
| --- | --- | --- |
| .NET Framework 4.7.2 / 4.8 / 4.8.1 | `netstandard2.0` | Microsoft `System.Text.Json` 10.0.16 and its Microsoft dependencies |
| .NET 8 / 9 | `net8.0` | No package dependencies |
| .NET 10 | `net10.0` | No package dependencies |

Framework 4.7.2 and 4.8 consumers are compiled against their respective reference assemblies and tested on the installed .NET Framework 4.8.1 runtime. .NET 8, 9 and 10 tests run on their corresponding runtimes. This does not claim testing on an original, unpatched 4.7.2 installation. Other .NET Standard-compatible runtimes, including older .NET Core/.NET versions, are not in the verified matrix. Microsoft's [compatibility guidance](https://learn.microsoft.com/en-us/dotnet/standard/net-standard) recommends Framework 4.7.2 or later for .NET Standard libraries.

NuGet must be able to restore Microsoft dependencies from nuget.org or your approved mirror. Framework applications using an injected `HttpClient` also need the framework `System.Net.Http` reference. Enable automatic binding redirects for Framework executables when required by their dependency graph. For customers without NuGet, or on Framework 2.0–4.5 or Windows CE/Mobile, use the existing separate Net20, Net45 or Compact20 DLL packages.

## First select the tenant API URL

Obtain the exact URL from your administrator: the API address, not the portal website. Production normally uses `https://api.{tenant}.kombine.technology/`; beta uses `https://beta.api.{tenant}.kombine.technology/`. Tenant and environment are fixed by the hostname. Never reuse a token on another endpoint.

```csharp
using Kombine.Flex.Portal.Client;

// Ask for the tenant API URL before credentials. The URL must end in '/'.
using (var api = new PortalApiClient(new Uri(tenantApiUrl)))
{
    var session = await api.LoginAsync(email, password, cancellationToken);
    var manager = await api.GetCurrentManagerAsync(cancellationToken);
    if (manager.TabDetails != null)
        foreach (var tab in manager.TabDetails)
            Console.WriteLine($"{tab.Id}: {tab.Name}");
    api.ClearSession();
}
```

`LoginAsync` wraps `LoginManagerAsync` and keeps the returned token in memory. Raw `LoginManagerAsync` only returns the response; assign its token to `api.AccessToken` yourself when using that method. `IPortalApiClient` exposes all generated operations. Every method accepts cancellation.

`ClearSession` and `Dispose` forget the token. The API has no separate refresh token or server-side logout/revocation operation. Removing a saved session does not invalidate another copy; expiry and API account checks still apply. Never log tokens, put them in URLs, decode them for authorization or persist them unencrypted. The client does not retain passwords.

## Operations and identifiers

The public and manager OpenAPI documents currently expose **182 operations**. Each has an `OperationIdAsync` method, typed requests/responses and XML IntelliSense documentation. See [OPERATIONS.md](OPERATIONS.md) for the complete list.

```csharp
var locations = await api.GetBankLocationsAsync(bankKid, cancellationToken);
var balances = await api.GetBankUserBalancesAsync(bankKid,
    body: new UserBalancesRequest { UserKids = residentKids },
    cancellationToken: cancellationToken);

using (var download = await api.DownloadBankSettlementAsync(bankKid, period,
    format: "zip", cancellationToken: cancellationToken))
using (var destination = File.Create("settlement.zip"))
    await download.Stream.CopyToAsync(destination, 81920, cancellationToken);
```

KIDs come from API responses: keep them opaque, unchanged and case-sensitive. Cursors and revisions are also opaque. Follow cursors until absent, even after an empty page. Balance batches accept 1–50 residents from one bank. Money is signed integer minor units; keep currencies separate. API permission, retention, paging, scope, revision and limit rules remain authoritative.

Public anonymous operations can run without login. Local-ID developer login and operator diagnostics are not public integrations and are excluded. This package grants no special privileges: manager account, tab, KID scope and operation permissions are checked by the API.

## Errors and transport

```csharp
try { var manager = await api.GetCurrentManagerAsync(cancellationToken); }
catch (PortalApiException error)
{
    Console.WriteLine($"HTTP {error.StatusCode}: {error.Code}");
}
```

* `400`: correct the input. `401`: sign in again. `403`: access denied.
* `404`: unavailable under the current scope. `409`: reload the resource/revision before editing.
* `429`: respect `Retry-After`. `503`: temporary unavailability; use bounded, user-controlled retries.
* `HttpRequestException`: connection/TLS failure. `OperationCanceledException`: cancellation or timeout.

There are **no automatic retries**, particularly for mutations: a lost response can leave their outcome unknown. Invalid success JSON is an error, not empty data. Typed errors expose `PortalApiException<T>.Result`; `Code` also reads streamed typed errors. `Response` contains raw text only when captured. Exception messages and `ToString()` exclude response content. Do not indiscriminately log response bodies, credentials or headers.

The URI constructor owns its transport, uses a 30-second timeout and disables cookies/redirects. It requires HTTPS with normal certificate validation. HTTP is allowed only on loopback for tests. Changing tenant requires a new client.

To configure timeouts/proxies, inject a dedicated `HttpClient` with a fixed `BaseAddress` ending in `/`. Configure its handler with redirects/cookies disabled and normal TLS validation. Do not set a shared default Authorization header. The injected transport remains caller-owned; the SDK sets authorization per request. Never forward a bearer to another tenant or an untrusted redirect.

## Build and regeneration

```powershell
dotnet pack Kombine.Flex.Portal.Client -c Release -o artifacts/packages
dotnet nuget add source <local-package-directory> --name flex-local
dotnet add package Kombine.Flex.Portal.Client --version 0.13.0
```

Production releases publish this package to [nuget.org](https://www.nuget.org/packages/Kombine.Flex.Portal.Client). After publication, install with `dotnet add package Kombine.Flex.Portal.Client --version 0.13.0 --source https://api.nuget.org/v3/index.json`. For a beta version not yet listed there, use the reviewed `.nupkg` from your API documentation in a local NuGet source as shown above. `OpenApi/portal.openapi.json` is the source snapshot. Run `pwsh -File scripts/Update-PortalClient.ps1` to regenerate; optionally add `-ApiBaseUrl https://localhost:7241/` to first refresh both public Swagger documents. Review the generated changes and run `scripts/Test-PortalClients.ps1` before packing. NSwag 14.7.1 is a pinned development tool, not a package dependency. Generated code is checked in: consumer builds need neither NSwag, a running API nor private feeds.

`scripts/Test-PortalClients.ps1` runs client and sample-app tests, builds the package and invokes `scripts/Test-PortalClientPackage.ps1`. The latter verifies all three package assets and dependency groups, then repeats the client contract/session/error tests in a separate NuGet-only consumer with a fresh package cache. No API/server projects or private package feeds are referenced; tests use synthetic data only.

## Publisher and support

![Kombine](https://raw.githubusercontent.com/KombineTech/Kombine.Flex.Portal.Client/5c87078b8a0b2439a4e68a0b432537d458dd31f4/Kombine.Flex.Portal.Client/icon.png)

**Kombine Technology ApS**  
Finlandsvej 61 st. th.  
DK-7100 Vejle, Denmark  
CVR: 44637928  
+45 76 43 70 20  
[support@kombinetech.com](mailto:support@kombinetech.com)  
[kombinetech.com](https://kombinetech.com/)

## Managed sessions — 0.13.0 (unreleased)

`SendRequestAsync` also supports downloads, streaming responses and operations added after the bundled generated contract. It checks that the request stays within the client's fixed API endpoint, preserves application headers and never retries. The caller owns the request and response. Pass `HttpCompletionOption.ResponseHeadersRead` for streaming. Application-specific response models may be used with this transport; permissions remain enforced by the API.

Keep one `PortalSession` per API endpoint and account/login. Clients created from it renew on use shortly before expiry; concurrent authentication is serialized. No background timer runs. Disposing a client does not log out the shared session; call `session.ClearSession()` to log out. Pending authentication cannot restore a cleared session. Do not log tokens or credentials.

Interactive applications call `Login`/`LoginAsync` once. Expired sessions require a new login. Web applications may `Restore` a trusted token and expiry from their protected cookie, call `Renew`/`RenewAsync` only after verified user activity, then update that cookie. Background status checks must use a separate anonymous client. Session renewal grants no additional API permissions.

Configured-account applications can pass a credential provider to `PortalSession`: `PortalCredentialsProvider` on legacy frameworks, or `Func<CancellationToken, Task<PortalCredentials>>` on modern .NET. It returns a new `PortalCredentials(email, password)` read from the application's current secure configuration only when login is needed. The library does not retain the returned password. No credentials provider is needed for interactive browser sessions.

Use `ExecuteRead`/`ExecuteReadAsync` only for explicitly side-effect-free callbacks: HTTP 401 invalidates the matching session and permits one new login and one retry when a provider exists. HTTP 403, 409, 429, 503, transport failures and timeouts are not retried. Ordinary client methods never automatically retry business operations, including writes. Without a provider, an expired/cleared session raises `InvalidOperationException`; an API rejection retains its `PortalApiException` status/code. Handle these by asking the user to log in again, never by looping indefinitely.

C# and VB.NET use the same DLL. The following interactive examples use caller-supplied credentials:

```csharp
using Kombine.Flex.Portal.Client;

async Task Example(Uri apiUrl, string email, string password)
{
    var session = new PortalSession(apiUrl);
    await session.LoginAsync(email, password);
    using (var api = await session.CreateClientAsync())
    {
        var profile = await api.GetCurrentManagerAsync();
        // Keep this client for later user actions; it renews on use.
    }
    session.ClearSession();
}
```

```vbnet
Imports Kombine.Flex.Portal.Client

Async Function Example(apiUrl As Uri, email As String, password As String) As Task
    Dim session = New PortalSession(apiUrl)
    Await session.LoginAsync(email, password)
    Using api = Await session.CreateClientAsync()
        Dim profile = Await api.GetCurrentManagerAsync()
        ' Keep this client for later user actions; it renews on use.
    End Using
    session.ClearSession()
End Function
```

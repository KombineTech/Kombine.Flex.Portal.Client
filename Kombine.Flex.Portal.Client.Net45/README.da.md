Version 0.36.9 tilføjer terminalens åbningstider og tidspunkter for oprettelse og ændring af reservationer.

Version 0.36.8 tilføjer kontrol af beboernumre, noter, håndtering af kamerafiler, installatøraktivitet, statushistorik for enheder og indstillinger for Street View.

Version 0.36.7 tilføjer opslag af installatørbrikker med adgangskontrol.

Version 0.36.6 tilføjer valgfrie beboernummermasker til bankens lokationsliste og beskriver maskesøgning i beboerlisten.

Version 0.36.4 tilføjer opslag af enkeltposteringer og brikker, seneste køb, personlig Wallboard-visning og SVG-gradienter med placerbart centrum.

Version 0.36.1 tilføjer en adgangskontrolleret WashDoc-forhåndsvisning og medtager fejlkoder fra CycleInfo.

Version 0.36.0 bringer assembly-versionen i overensstemmelse med pakkeversionen.

Version 0.33.0 indeholder beskyttede widgets til administratoraktivitet og driftsbelastning.

Version 0.30.0 tilføjer autoriserede Plex-operationer; Plex er ikke offentligt tilgængelig.

Version 0.28.0 opdaterer widgettypen med Plex (52); serveren bestemmer separat, hvilke typer der er tilgængelige.

Version 0.27.0 tilføjer GetPublicReservedMachines og omfatter 221 operationer. Enum indeholder værdierne 47–51; serveren aktiverer kun implementerede widgettyper.

Version 0.25.0 opdaterer Wallboard-kontrakten: c indeholder separate lyse og mørke farvepaletter. Genbyg kald og konvertér flade c-arrays ved gemning; API’et bevarer eksisterende layouts ved læsning. Klienten indeholder 220 operationer. Se API-changelog.

Version 0.24.0 synkroniserer 217 API-operationer med Wallboards 60 gange 60-model: ordnede skærm-id’er og rektangel-arrays erstatter de tidligere enkelt-id’er og koordinatfelter. Personlige og offentlige Portal-wallboards gemmes separat med rettigheds- og revisionskontrol. Nye operationer giver adgang til offentlige layouts og de beskyttede lager-, belastnings-, kort- og reservationsvisninger. Bevar gemt geometri, og genindlæs efter konflikter før et nyt forsøg. UserBalance er fortsat kompatibel.

Version 0.24.0 indeholder 217 operationer, herunder GetUnitTimeline og GetUnitTimelineFields. Wallboard-svar identificerer den præcise godkendte skærm; skærmsessioner viser kun minimal identitet uden normale administratorrettigheder. Brug et normalt administratorlogin til Portal-operationer. Permanent enhedsgodkendelse og UserBalance er fortsat kompatible. Se [API-changelog](https://api.team.kombine.technology/docs#changelog).

Version 0.18.0 tilføjer FindWallboardPairings og GetWallboardDevice (200 operationer i alt) samt valgfri lokationsmetadata ved skærmgodkendelse. Den samlede Wallboard-opsætning bruger én QR-skanning; privat lokation er kun tilgængelig for den godkendende administrator via enheds-endpointet. Enhedsgodkendelsen udløber ikke automatisk og kontrollerer fortsat tilbagekaldelse, administratoroplysninger samt tenant og miljø. Eksisterende UserBalance-klienter er fortsat kompatible. Se [API-changelog](https://api.team.kombine.technology/docs#changelog) og [Wallboard-vejledningen](https://api.team.kombine.technology/docs#wallboard-pairing).

Version 0.17.0 tilføjer syv operationer til Wallboard-godkendelse og enheder (198 i alt). En aktiv administrator godkender skærmen én gang; enhedens godkendelse udløber ikke automatisk. Behold den ikke-eksporterbare private ECDSA P-256-nøgle på skærmen, underskriv engangsudfordringer ved genforbindelse, og hold administratoroplysninger og bearer-tokens ude af URL’er og browserlager. Tilbagekaldelse og kontrol af administratorens konto og legitimationsoplysninger bevares. Sessionsvarigheden på ti dage begrænser ikke enhedsgodkendelsen. UserBalance er fortsat kompatibel. Se [API-changelog](https://api.team.kombine.technology/docs#changelog) og [Wallboard-vejledningen](https://api.team.kombine.technology/docs#wallboard-pairing).

Version 0.16.0 tilføjer afregningschecklisten med læseadgang, maskinfejlhistorik og kvittering, visning og genåbning af maskiner ude af drift samt autoriseret adgang til beboerens eVaskeri. Beboersøgning inkluderer bankKid. Alle operationer bevarer administrator-, tenant- og ressourcekontrol. eVaskeri-links er følsomme adgangsoplysninger: åbn straks uden opener/referrer, og gem eller log dem aldrig. Gentag aldrig ændringskald automatisk efter et usikkert svar. UserBalance er fortsat kompatibel. Se [API-changelog](https://api.team.kombine.technology/docs#changelog).

Version 0.15.0 bruger GetPublicCycleWidget og GetCycleChartPresentation. Erstat de udgåede WashDoc-widget-/præsentationsruter med /api/v1/public/widgets/cycle og /api/v1/public/cycle-chart/presentation. Dokumenternes stiparametre og tabel-/graf-/widgetfelter bruger cycleKid; widgettens visningsfelt hedder cycleKidText. Eksisterende KID-værdier og dokumentoperationernes ID er bevaret. Genbyg klienterne, og opdater feltbindingerne. UserBalance er fortsat kompatibel. Se [API-changelog](https://api.team.kombine.technology/docs#changelog).

Version 0.14.0 synkroniserer personlige valg af sprog, dato/tid, talformat og linjeafstand. WashDoc-widgets erstatter unitKidText med documentKidText; graphSvg kan være null uden målinger. Stop polling ved refreshAfterSeconds=0; igangværende dokumenter bruger 15 sekunder. Administratorsessioner varer ti dage: brug svarets expiresIn og forny kun efter aktivitet. UserBalance er fortsat kompatibel. Se [API-changelog](/docs#changelog).

Version 0.13.0 flytter ConvertToolTime og InspectToolKid til /api/v1/tenant/tools/time og /api/v1/tenant/tools/kid. Fjern bankKid-argumentet ved genbygning; sitet vælger tenant. Aktiv manager, More1, Bank Read og et ressourcegrant i sitets tenant kræves fortsat. JSON-input og -svar er uændrede. GetUnitDocumentNeighbors giver autoriseret dokumentnavigation for samme enhed. Se [API-changelog](/docs#changelog).

## Lokationens reservationskalendere · 0.13.0

`GetLocationBookingCalendars` returnerer daterede kalendere med åbningstider anvendt af API’et. Angiv valgfrit from=yyyy-MM-dd og days=1-31 (standard 14); svaret indeholder timeZone, from, days og date for hver dag. Vis datoerne direkte og hent et nyt interval ved navigation uden at gentage uger eller kombinere åbningstider i klienten. Grupper har autoriserede enheder og status Configured; ugyldige gemte kalendere udelades. startMinute er 0-1439, durationMinutes er positiv, og summen er højst 1440. Type 0 er reservationstid, 1 chance, 2 lukket og 3 ukendt åbningstid. Ukendt må ikke vises som reserverbart. Kræver Bookings1, Lokation Læs, Enhed Læs og korrekt ressourceadgang. Vis hver maskine separat. Dette er opsætning, ikke aktuelle reservationer eller ledighed. Håndter 400/401/403/404/503 eksplicit. Se [reservationskalendere](/docs#location-booking-calendars) og [changelog](/docs#changelog).

Version 0.13.0 omfatter 182 operationer. SaveCameraCapture understøtter valgfri baggrundsbehandling; HTTP 202 bekræfter kun midlertidig lagring. Behold originalfiler og uploadtoken, og kald ConfirmCameraCapture, indtil confirmed er true. processingPercent er et skøn og kan være null; errorCode kan angive fejl. Efter genstart af værten gentages upload med de samme originalfiler og token, hvis publicering ikke er bekræftet. Genbyg kald mod de opdaterede SaveCameraCapture-signaturer, og brug navngivne argumenter, hvor det er muligt. API-standardens synkrone adfærd er uændret. Se /docs#camera-captures og /docs#changelog.

Version 0.13.0 indeholder GetCameraNearestLocation til GPS-baseret lokationsvalg og GetRecentCameraPhotoMetadata til beskyttet billedinformation. Kameraressourcer indeholder afstandskontrol og nullable lokationskoordinater. Nye filnavne er uigennemsigtige GUID’er; udled ikke region eller oprindeligt navn. Lokationsvalg kræver Camera1 og Location Læs/Skriv; metadata kræver ressourcens Læs. Ved manglende GPS og 404/409 vælges lokationen manuelt. Se /docs#camera-captures og /docs#changelog.

## Seneste kamerabilleder · 0.13.0

Tilføjer `GetPublicRecentCameraPhotos` og `GetPublicCameraThumbnail`. De offentlige operationer kræver ikke login og er bundet til sitets tenant. Listen returnerer højst ti billeder med kortlivede miniature-URL’er og arbejdsområdestier. Miniaturer er offentlige; originaler og metadata forbliver beskyttede. Åbning af arbejdsområdet kræver normale administratorrettigheder. Håndtér 503 ved utilgængelig liste og 400/404 ved ugyldige, udløbne eller manglende miniaturer. Se [offentlige widgets](/docs#public-widgets).

## Lokationens vejr · 0.13.0

Version 0.13.0 omfatter alle 182 operationer og indeholder `GetLocationWeather` til et kanonisk lokations-KID. Genbrug administratorsessionen. API’et kræver tildelt Tab, Bank Læs, Lokation Læs, matchende adgangsområde samt synlig lokation og bank. Den bruger gemte koordinater eller lokationens adresse; klienten sender aldrig udbydernøgler eller koordinater. Kontrollér `status`: `Available` har `current`; `LocationUnknown` og `Unavailable` har ingen målinger. Ukendte værdier er null, aldrig nul. Temperatur er Celsius, vind m/s, nedbør mm og fugtighed procent; tidspunkter er UTC. Adressebaseret position kan være omtrentlig. Vis kildeangivelsen: Weather data by Open-Meteo, CC BY 4.0. Håndter HTTP 400/401/403/404/503 normalt, og gentag kun bevidst; udbyderfejl kan også give HTTP 200 med `Unavailable`. Se [lokationens vejr](/docs#location-weather).

```csharp
LocationWeatherResponse weather = api.GetLocationWeather(locationKid);
if (weather.Status == "Available" && weather.Current != null)
    Console.WriteLine(weather.Current.TemperatureCelsius);
```

```vbnet
Dim weather As LocationWeatherResponse = api.GetLocationWeather(locationKid)
If weather.Status = "Available" AndAlso weather.Current IsNot Nothing Then
    Console.WriteLine(weather.Current.TemperatureCelsius)
End If
```

## Camera1 · 0.8.0

Version 0.8.0 indeholder alle 148 offentlige operationer, inklusive Camera1. Kald PrepareCameraCapture med originalens præcise SHA-256, længde, UTC-optagelsestid, ressource-KID og sensorobjekt. Upload derefter de samme bytes med uploadToken. Live Photos kræver også matchende længde/hash og den oprindelige MOV-fil. Behold samme token og bytes ved et bevidst genforsøg; klienten gentager aldrig automatisk. Forøg tidsfristen ved videobehandling. API’et kontrollerer Camera1 og præcise Read/Write-rettigheder til ressourcen. Lister kan være ufuldstændige eller have tomme sider med nextCursor; fortsæt, indtil cursor mangler. Hent medier gennem API’et; Range-kald kan give HTTP 206. Se /docs#camera-captures for grænser og fejl.

```csharp
// uploadToken comes from PrepareCameraCapture; originalPath points to those exact bytes.
using (System.IO.FileStream original = System.IO.File.OpenRead(originalPath))
{
    PortalMultipart body = new PortalMultipart();
    body.AddField("uploadToken", uploadToken);
    body.AddFile("original", System.IO.Path.GetFileName(originalPath), original);
    CameraSaveResponse saved = api.SaveCameraCapture(body);
}
```

```vbnet
' uploadToken comes from PrepareCameraCapture; originalPath contains the same bytes.
Using original As System.IO.FileStream = System.IO.File.OpenRead(originalPath)
    Dim body As New PortalMultipart()
    body.AddField("uploadToken", uploadToken)
    body.AddFile("original", System.IO.Path.GetFileName(originalPath), original)
    Dim saved As CameraSaveResponse = api.SaveCameraCapture(body)
End Using
```

Streams remain caller-owned. Use seekable streams, rewind and create a new multipart body before retrying. For Live Photos, add a second file named `motion`. Maximum multipart body: 140 MiB; text fields: 512 KiB each.

Alle administratorrolleskift kræver Læs og Skriv på både Tabs og Kids. Håndter missing-tabs-read, missing-tabs-write, missing-kids-read og missing-kids-write (HTTP 403).

GetTerminals bruger rapporteret ComputerName til navn, filtrering og sortering; manglende navne er tomme. Bed om fields=versionMinor,bootReason,booted,firmware,storageCardSerialNumber,page,backLight for terminaldata. Værdier er strenge, null ved fravalg og tomme ved manglende data. Behold fields under sideskift, og genstart gamle cursors. Lokationsnavne følger altid med. Se /docs#changelog for alle migreringskrav.

Version 0.8.0 omfatter 148 API-operationer. GetUnits tilføjer en autoriseret enhedsoversigt: behold filtre og fields under sideskift, og genstart ved invalid-cursor. Administratorroller kræver alle ni expectedFlags-kategorier, inklusive Tabs og Kids; håndter deres særskilte læse-/skriverettigheder og 403-svar. Serviceadgangstildelinger er fjernet; stop tildelingskald og læsning af access-objektet. Logodele angives i stien før farven, ikke som query-parametre. UserBalance er fortsat kompatibel. Se /docs#changelog for migrering og /docs#unit-directory for sideskift og eksempler.

Version 0.8.0: GetLocations kræver nu fields=vismaCustNo,bankActivationCode,locationActivationCode for at bevare de tidligere valgfrie værdier; accepter null for fravalgte felter. Behold samme fields under sideskift, og start gamle cursors forfra. Nye forslag til beboernumre er skrivebeskyttede og reserverer ikke et nummer. Aktiveringssvar indeholder qrCodeDataV1 og qrCodeDataV2 (fem værdier med 30-bit støj/kontrolsum); behandl begge som legitimationsoplysninger. Se /docs#changelog for migrering og /docs for rettigheder og fejlhåndtering.

Version 0.8.0 opdaterer dokumentationen for GetBankUserBalances til den nye databasefrist på 20 sekunder. Felter i kald og svar er uændrede. Giv ekstra tid til transport og adgangskontrol; HTTP 503 returnerer fortsat ingen delvise saldoer.

Version 0.2.5 tilføjer de valgfrie felter latestPostingMs2000 og hasActiveSubscription til GetBankUserBalances. Posteringstidspunktet er et 64-bit antal UTC-millisekunder siden 2000-01-01; nul betyder ingen posteringer. Null eller et manglende felt betyder ukendt, og manglende eller skjulte beboere giver null. Abonnementsstatus bekræfter ikke en betaling. Bevar eksisterende saldohåndtering og rettigheder; se /docs#user-balances.

[English](README.md) · [Dansk](README.da.md) · [Español](README.es.md)

Version 0.2.5 tilføjer `GetUserReceipts` og `GetHostingMetrics` til API-releases, som tilbyder disse operationer. Indlæs kvitteringer efter behov: hent offset 0 og fortsæt med `nextOffset` og samme `revision`. Ved HTTP 409 (`receipts-changed`) skal tidligere sider kasseres, og indlæsningen genstartes ved offset 0. Hold valutaer adskilt og beløb som 64-bit heltal i mindste valutaenhed. Se [kvitteringer](/docs#user-receipts) og [driftsmålinger](/docs#hosting) for rettigheder og grænser.

<!-- api-contract-changelog -->
[Changelog for API-kontrakten (engelsk)](https://api.team.kombine.technology/docs#changelog)

Brug samme tenant og miljø som klienten: tilføj /docs#changelog til API’ets basis-URL. Linket ovenfor bruger Team som offentligt eksempel. Loggen omfatter ændringer i eksisterende endpoints’ request/response, der kan bryde kundekode, ikke interne funktionsrettelser.
<!-- /api-contract-changelog -->

# Flex Portal-klient til .NET Framework 4.5

`Kombine.Flex.Portal.Client.Net45.dll` indeholder typede, synkrone metoder til alle **181 offentlige API-operationer**. Biblioteket kommunikerer kun via HTTPS/JSON og har ingen forretningslogik, databaseadgang eller afhængighed af andre Kombine-biblioteker.

Version 0.13.0 følger den aktuelle beta-kandidat (182 operationer). Skift svarfelterne `icon`, `bankIcon` og `unitIcon` til `iconKid`, `bankIconKid` og `unitIconKid`. Brug ikonruter med eksplicit ikonsæt som beskrevet i [API-changelog](/docs#changelog). Den genererede operation `RenewManagerSession` fornyer en administratorsession, som endnu ikke er udløbet; tildel det returnerede token til samme klient før næste kald. Der er ingen separat refresh-token eller automatisk fornyelse. Windows-appdownloads returnerer streams; klienterne henter hele filer uden range- eller conditional-headere.

Version 0.2.5 tilføjer GetLocationOpeningHours og GetLocationBookingRules. Begge kræver Location Read, Unit Read og adgang til lokationen. Reservationsregler indeholder ren tekst samt ordnede parts med text/isValue til valgfri fremhævning; vis aldrig strengene som HTML. Brug text som fallback for ældre svar. Se /docs#location-opening-hours og /docs#location-booking-rules for rettigheder, eksempler og grænser.

## Visual Studio-version

**Visual Studio 2008 understøtter .NET Framework 2.0, 3.0 og 3.5. .NET Framework 4.5 hører til Visual Studio 2012.** Åbn derfor denne variants `Kombine.Flex.Portal.Client.2012.sln` i VS2012 med .NET Framework 4.5-targetingbiblioteker, eller brug et andet kompatibelt buildværktøj. Se [Microsofts versionsoversigt](https://learn.microsoft.com/en-us/dotnet/framework/install/versions-and-dependencies) og [Microsofts beskrivelse af VS2008-multitargeting](https://devblogs.microsoft.com/dotnet/multi-targeting-of-web-projects-using-visual-studio-2010-beta1/).

Kunder, som bliver på VS2008, kan bruge den eksisterende `Client.Net20`-DLL fra både .NET 2.0- og 3.5-projekter. Windows CE/Mobile bruger den separate `Client.Compact20`. Denne DLL målretter desktop **.NET Framework 4.5**, ikke Compact Framework eller .NET Standard.

## Brug uden NuGet

Pak ZIP-filen ud, og vælg **Add Reference → Browse → Kombine.Flex.Portal.Client.Net45.dll**. Lad XML-filen ligge ved DLL'en for IntelliSense. Kun frameworkets `mscorlib` og `System` kræves; kunden behøver ingen NuGet-pakker. Kildefiler, solution og en selvstændig testapplikation ligger i ZIP'ens `Source`-mappe.

Projektet er et klassisk MSBuild 4.0-projekt med `TargetFrameworkVersion=v4.5`. Det har ingen `PackageReference` eller projekt-reference til andre klienter. De 100 metoder fremgår af [OPERATIONS.md](OPERATIONS.md).

## Tenant-URL, login og tabs

Vælg først tenantens API-adresse, fx `https://api.team.kombine.technology/`. Brug API-adressen, ikke portalens webadresse. Adressen skal slutte med `/`. Ved tenantskift oprettes en ny klient og et separat login.

Placér using/Imports øverst i filen og resten af koden inde i en metode. Inputvariabler (tenantApiUrl, loginoplysninger og KIDs) kommer fra din applikation. Begge sprog bruger den samme DLL.

**C#**

```csharp
using System;
using Kombine.Flex.Portal.Client.Net45;

using (PortalApiClient api = new PortalApiClient(new Uri(tenantApiUrl)))
{
    ManagerSessionResponse session = api.Login(email, password);
    ManagerProfileResponse manager = api.GetCurrentManager();
    Console.WriteLine(manager.Name);
    if (manager.TabDetails != null)
    {
        foreach (ManagerTabResponse tab in manager.TabDetails)
            Console.WriteLine("{0}: {1}", tab.Id, tab.Name);
    }
    api.ClearSession();
}
```

**VB.NET**

```vbnet
Imports System
Imports Kombine.Flex.Portal.Client.Net45

Using api As New PortalApiClient(New Uri(tenantApiUrl))
    Dim session As ManagerSessionResponse = api.Login(email, password)
    Dim manager As ManagerProfileResponse = api.GetCurrentManager()
    Console.WriteLine(manager.Name)
    If manager.TabDetails IsNot Nothing Then
        For Each tab As ManagerTabResponse In manager.TabDetails
            Console.WriteLine("{0}: {1}", tab.Id, tab.Name)
        Next
    End If
    api.ClearSession()
End Using
```

`Login` gemmer sessionens token i klientens hukommelse. Den rå operation `LoginManager(request)` returnerer kun svaret; brug `api.AccessToken = response.AccessToken`, hvis du anvender den. Adgangskoden gemmes ikke efter login-kaldet. Del eller log ikke tokenet. Klienten sender ikke tokens til en anden tenant eller via redirects.

`ClearSession()` og `Dispose()` fjerner tokenet lokalt. API'et har ingen separat refresh-token eller server-side logout/revokering. En anden kopi af tokenet beholder sit udløbstidspunkt. Et igangværende login kan ikke genskabe en session, der er ryddet i mellemtiden. `Dispose()` stopper nye kald, men afbryder ikke et allerede afsendt kald.

Managerens kontostatus, tabs, KID-afgrænsning og operationsrettigheder kontrolleres fortsat af API'et. Lokal udviklerlogin med numerisk bruger-ID er ikke tilgængelig i klienten.

## Data, filtre og downloads

**C#**

```csharp
GetBankUsersOptions options = new GetBankUsersOptions();
options.PageSize = 25;
options.Sort = "number";
BankUsersResponse page = api.GetBankUsers(bankKid, options);

UserBalancesRequest request = new UserBalancesRequest();
request.UserKids = new string[] { residentKid1, residentKid2 };
UserBalancesResponse balances = api.GetBankUserBalances(bankKid, request);
```

**VB.NET**

```vbnet
Dim options As New GetBankUsersOptions()
options.PageSize = 25
options.Sort = "number"
Dim page As BankUsersResponse = api.GetBankUsers(bankKid, options)

Dim request As New UserBalancesRequest()
request.UserKids = New String() {residentKid1, residentKid2}
Dim balances As UserBalancesResponse = api.GetBankUserBalances(bankKid, request)
```

- Valgfrie filtre ligger i operationens `Options`-klasse. `null` bruger API'ets standard.
- KIDs, cursors og revisioner er opaque strenge og sendes uændret. Fortsæt paging, indtil cursor mangler, også efter en tom side.
- Saldi er nullable `Int64` i mindsteenheder. `null` er ikke nul; forskellige valutaer bevares separat.
- Datoer/tidsstempler er ISO 8601-strenge, så offset og præcision bevares ens i de ældre klientvarianter. Enum-identiteter er heltal; ingen enum-pakke kræves.
- Kald er synkrone og bør køres på en worker-tråd i en grafisk app. Denne variant har samme synkrone kaldemønster som 2.0-klienten.
- JSON har en standardgrænse på 16 MiB, justerbar med `MaxJsonResponseBytes`. `TimeoutMilliseconds` styrer request- og stream-I/O-timeout, som standard 30 sekunder.

Eksporter returnerer `PortalDownload`. Kopiér `download.Stream` i små blokke, og luk download med `using`/`Dispose`. Hele filen bufferes ikke af klienten. Ingen kald gentages automatisk.

## Fejl og HTTPS

`PortalApiException` har `StatusCode`, `Code`, `Headers` og det rå `Response`. `Message`/`ToString()` indeholder ikke response-body; log ikke det rå svar ukritisk.

- 400: ret input. 401: log ind igen. 403: manglende adgang.
- 404: ressourcen er ikke tilgængelig under den aktuelle adgang.
- 409: læs ny revision, før brugeren forsøger en ændring igen.
- 429: respekter `Retry-After`, hvis headeren findes. 503: midlertidig fejl.
- `WebException`/I/O-fejl: netværk, TLS, timeout eller fejl under læsning.
- `InvalidDataException`: mangelfuldt/ugyldigt svar eller overskredet JSON-grænse.

På ældre .NET 4.5-værter kan applikationen eksplicit vælge TLS 1.2 **før første HTTPS-kald**:

**C#**

```csharp
PortalApiClient.EnableTls12();
```

**VB.NET**

```vbnet
PortalApiClient.EnableTls12()
```

Det bruger .NET 4.5's `SecurityProtocolType.Tls12` og påvirker **hele værtsprocessens** `ServicePointManager`. Biblioteket ændrer ikke indstillingen automatisk, maskinens certifikater eller registry. Værts-Windows skal understøtte serverens TLS/cipher suites og stole på certifikatet. Der er ingen usikker fallback; HTTP er kun tilladt på loopback til tests. Se [Microsofts TLS-vejledning](https://learn.microsoft.com/en-us/dotnet/framework/network-programming/tls).

## Byg og test

Åbn `Source/Kombine.Flex.Portal.Client.2012.sln`, byg Release, og start test-EXE'en i `tests/Kombine.Flex.Portal.Client.Net45.Tests/bin/Release`. Testprogrammet bruger syntetiske data og lokale HTTP-fixtures uden produktionslogin eller databaseændringer.

I udviklingsrepoet kører `scripts/Test-PortalClientNet45.ps1` build, tests og ZIP-pakning. Scriptet kræver PowerShell 7 på udviklings-pc'en og anvender Microsofts referencebiblioteker 4.5. Hvis targetingpakken mangler, hentes Microsofts udviklingspakke `Microsoft.NETFramework.ReferenceAssemblies.net45` 1.0.3 til `artifacts`; den bliver ikke en kunde-/runtimeafhængighed og følger ikke med ZIP'en.

`scripts/Generate-PortalClientNet20.py --net45` opdaterer de indtjekkede kontraktklasser. Kunder behøver hverken generator, Python eller NuGet for at bruge DLL'en eller bygge med det normale VS2012-targetingkit.

**Verificeret:** build mod .NET 4.5-referencebiblioteker; kontroller af alle 100 kald, datatyper, login/sessioner, fejl, escaping, downloads og lokale HTTP-forløb. HTTPS-status mod det eksisterende lokale API bestod med TLS 1.2 og normal certifikatkontrol. Testene kørte på den installerede nyere CLR 4-runtime; en uopdateret .NET 4.5-maskine og VS2012-IDE'et er ikke afprøvet.

## Automatisk sessionshåndtering — 0.13.0 (ikke udgivet)

Behold én `PortalSession` pr. API-adresse og konto/login. Klienter oprettet fra den fornyer ved brug kort før udløb; samtidige login og fornyelser samles. Der kører ingen baggrundstimer. Dispose af en klient logger ikke den fælles session ud; brug `session.ClearSession()`. Et igangværende login kan ikke genoprette en ryddet session. Log aldrig tokens eller adgangskoder.

Interaktive programmer kalder `Login`/`LoginAsync` én gang. Udløb kræver nyt login. Webprogrammer kan bruge `Restore` med et betroet token og udløbstid fra deres beskyttede cookie, kalde `Renew`/`RenewAsync` efter verificeret brugeraktivitet og derefter opdatere cookien. Statuskontrol i baggrunden skal bruge en separat anonym klient. Fornyelse giver ingen ekstra API-rettigheder.

Programmer med en konfigureret konto kan give `PortalSession` en callback: `PortalCredentialsProvider` på ældre frameworks eller `Func<CancellationToken, Task<PortalCredentials>>` på moderne .NET. Den returnerer `PortalCredentials(email, password)` fra programmets aktuelle sikre konfiguration, når nyt login er nødvendigt. Biblioteket gemmer ikke den returnerede adgangskode. Browserbaserede brugerlogin behøver ingen sådan callback.

Brug kun `ExecuteRead`/`ExecuteReadAsync` til udtrykkeligt sikre læsninger: HTTP 401 rydder den berørte session og tillader ét nyt login og ét genforsøg, hvis en callback findes. HTTP 403, 409, 429, 503, netværksfejl og timeout gentages ikke. Almindelige klientmetoder gentager aldrig automatisk forretningskald, heller ikke skrivninger. Uden callback giver udløbet/ryddet session `InvalidOperationException`; afvisning fra API'et bevarer status og kode i `PortalApiException`. Bed da brugeren logge ind igen; lav ikke en uendelig løkke.

C# og VB.NET bruger samme DLL. De interaktive eksempler modtager loginoplysninger fra kalderen:

```csharp
using Kombine.Flex.Portal.Client.Net45;

void Example(Uri apiUrl, string email, string password)
{
    PortalSession session = new PortalSession(apiUrl);
    session.Login(email, password);
    using (PortalApiClient api = session.CreateClient())
    {
        ManagerProfileResponse profile = api.GetCurrentManager();
        // Keep this client for later user actions; it renews on use.
    }
    session.ClearSession();
}
```

```vbnet
Imports Kombine.Flex.Portal.Client.Net45

Sub Example(ByVal apiUrl As Uri, ByVal email As String, ByVal password As String)
    Dim session As New PortalSession(apiUrl)
    session.Login(email, password)
    Using api As PortalApiClient = session.CreateClient()
        Dim profile As ManagerProfileResponse = api.GetCurrentManager()
        ' Keep this client for later user actions; it renews on use.
    End Using
    session.ClearSession()
End Sub
```

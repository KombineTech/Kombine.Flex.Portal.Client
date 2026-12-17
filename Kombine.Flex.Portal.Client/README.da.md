Version 0.38.10 tilføjer terminalens åbningstider og tidspunkter for oprettelse og ændring af reservationer.

Version 0.38.9 tilføjer kontrol af beboernumre, noter, håndtering af kamerafiler, installatøraktivitet, statushistorik for enheder og indstillinger for Street View.

Version 0.38.8 tilføjer opslag af installatørbrikker med adgangskontrol.

Version 0.38.7 opdaterer .NET Standard-afhængigheden til den sikkerhedsrettede System.Text.Json 10.0.16.

Version 0.38.4 tilføjer opslag af enkeltposteringer og brikker, seneste køb, personlig Wallboard-visning og SVG-gradienter med placerbart centrum.

Version 0.38.1 tilføjer en adgangskontrolleret WashDoc-forhåndsvisning og medtager fejlkoder fra CycleInfo.

Version 0.35.0 indeholder beskyttede widgets til administratoraktivitet og driftsbelastning.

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

Alle administratorrolleskift kræver Læs og Skriv på både Tabs og Kids. Håndter missing-tabs-read, missing-tabs-write, missing-kids-read og missing-kids-write (HTTP 403).

GetTerminals bruger rapporteret ComputerName til navn, filtrering og sortering; manglende navne er tomme. Bed om fields=versionMinor,bootReason,booted,firmware,storageCardSerialNumber,page,backLight for terminaldata. Værdier er strenge, null ved fravalg og tomme ved manglende data. Behold fields under sideskift, og genstart gamle cursors. Lokationsnavne følger altid med. Se /docs#changelog for alle migreringskrav.

Version 0.13.0 omfatter 181 API-operationer. GetUnits tilføjer en autoriseret enhedsoversigt: behold filtre og fields under sideskift, og genstart ved invalid-cursor. Administratorroller kræver alle ni expectedFlags-kategorier, inklusive Tabs og Kids; håndter deres særskilte læse-/skriverettigheder og 403-svar. Serviceadgangstildelinger er fjernet; stop tildelingskald og læsning af access-objektet. Logodele angives i stien før farven, ikke som query-parametre. UserBalance er fortsat kompatibel. Se /docs#changelog for migrering og /docs#unit-directory for sideskift og eksempler.

Version 0.8.0: GetLocations kræver nu fields=vismaCustNo,bankActivationCode,locationActivationCode for at bevare de tidligere valgfrie værdier; accepter null for fravalgte felter. Behold samme fields under sideskift, og start gamle cursors forfra. Nye forslag til beboernumre er skrivebeskyttede og reserverer ikke et nummer. Aktiveringssvar indeholder qrCodeDataV1 og qrCodeDataV2 (fem værdier med 30-bit støj/kontrolsum); behandl begge som legitimationsoplysninger. Se /docs#changelog for migrering og /docs for rettigheder og fejlhåndtering.

Version 0.8.0 opdaterer dokumentationen for GetBankUserBalances til den nye databasefrist på 20 sekunder. Felter i kald og svar er uændrede. Giv ekstra tid til transport og adgangskontrol; HTTP 503 returnerer fortsat ingen delvise saldoer.

Version 0.3.3 bruger det [officielle Kombine-logo](https://static.kombine.services/kombinelogotext1/black.svg), bevaret som logo.svg og gengivet som icon.png til NuGet. API-kontrakter og klientens funktion er uændrede.

Version 0.3.2 tilføjer det officielle Kombine-logo, udgiveroplysninger og virksomhedens kontaktoplysninger. API-kontrakter og klientens funktion er uændrede.

Version 0.3.1 opdaterer dokumentationen for GetBankUserBalances til den nye databasefrist på 20 sekunder. Felter i kald og svar er uændrede. Giv ekstra tid til transport og adgangskontrol; HTTP 503 returnerer fortsat ingen delvise saldoer.

Version 0.2.5 tilføjer de valgfrie felter latestPostingMs2000 og hasActiveSubscription til GetBankUserBalances. Posteringstidspunktet er et 64-bit antal UTC-millisekunder siden 2000-01-01; nul betyder ingen posteringer. Null eller et manglende felt betyder ukendt, og manglende eller skjulte beboere giver null. Abonnementsstatus bekræfter ikke en betaling. Bevar eksisterende saldohåndtering og rettigheder; se /docs#user-balances.

[English](README.md) · [Dansk](README.da.md) · [Español](README.es.md)

Version 0.2.5 tilføjer `GetUserReceipts` og `GetHostingMetrics` til API-releases, som tilbyder disse operationer. Indlæs kvitteringer efter behov: hent offset 0 og fortsæt med `nextOffset` og samme `revision`. Ved HTTP 409 (`receipts-changed`) skal tidligere sider kasseres, og indlæsningen genstartes ved offset 0. Hold valutaer adskilt og beløb som 64-bit heltal i mindste valutaenhed. Se [kvitteringer](/docs#user-receipts) og [driftsmålinger](/docs#hosting) for rettigheder og grænser.

<!-- api-contract-changelog -->
[Changelog for API-kontrakten (engelsk)](https://api.team.kombine.technology/docs#changelog)

Brug samme tenant og miljø som klienten: tilføj /docs#changelog til API’ets basis-URL. Linket ovenfor bruger Team som offentligt eksempel. Loggen omfatter ændringer i eksisterende endpoints’ request/response, der kan bryde kundekode, ikke interne funktionsrettelser.
<!-- /api-contract-changelog -->

# Kombine Flex Portal — .NET-klient

Typet HTTPS/JSON-klient til alle 181 offentlige API-operationer. Ingen afhængigheder til andre Kombine-pakker, databaseadgang eller forretningslogik. Den primære, detaljerede reference er [den engelske vejledning](README.md); alle operationer fremgår af [OPERATIONS.md](OPERATIONS.md).

Version 0.13.0 følger den aktuelle API-kontrakt (182 operationer). Skift svarfelterne `icon`, `bankIcon` og `unitIcon` til `iconKid`, `bankIconKid` og `unitIconKid`. Brug ikonruter med eksplicit ikonsæt som beskrevet i [API-changelog](/docs#changelog). Den genererede operation `RenewManagerSession` fornyer en administratorsession, som endnu ikke er udløbet; tildel det returnerede token til samme klient før næste kald. Der er ingen separat refresh-token eller automatisk fornyelse. Windows-appdownloads returnerer streams; klienterne henter hele filer uden range- eller conditional-headere.

Version 0.2.5 tilføjer GetLocationOpeningHours og GetLocationBookingRules. Begge kræver Location Read, Unit Read og adgang til lokationen. Reservationsregler indeholder ren tekst samt ordnede parts med text/isValue til valgfri fremhævning; vis aldrig strengene som HTML. Brug text som fallback for ældre svar. Se /docs#location-opening-hours og /docs#location-booking-rules for rettigheder, eksempler og grænser.

## Aktuelt vejr for en lokation

Version 0.13.0 indeholder `GetLocationWeatherAsync`; SDK'et omfatter 182 operationer. API'et bruger den autoriserede lokations gemte koordinater eller dens gemte adresse/postnummer. Kun `locationKid` kan angives; klienten kan ikke sende koordinater eller vælge en anden tenant. Det kræver en aktiv administrator, tildelt Tab, Bank Read, Location Read, korrekt ressourceadgang og synlighed inden for retention. Unit Read og Write kræves ikke.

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

Kontrollér `status`, før `current` bruges: `Available` indeholder aktuelle målinger, mens `LocationUnknown` og `Unavailable` har `current = null`. Valgfrie målinger er null, når de er ukendte; bevar reelle nulværdier. Tidspunkter er UTC, temperaturer Celsius, vind meter/sekund, nedbør millimeter og fugtighed procent. `positionSource = "Address"` angiver en omtrentligt fundet adresse/postnummer-position. Vis **Weather data by Open-Meteo, CC BY 4.0**; data er modelbaserede og kommer ikke fra en sensor på stedet.

Opdatér ved navigation. API'et cacher succes i ti minutter og fejl i ét minut; HTTP-svar er no-store. En udbyderfejl kan give HTTP 200 med `Unavailable`; lagerfejl eller fristen på tolv sekunder giver HTTP 503 med koden `location-weather-unavailable`. Erstat aldrig manglende vejr med nul, og gentag ikke automatisk. Resten af programmet skal kunne bruges. Se [lokationsvejr](/docs#location-weather) for alle rettigheder og fejlkoder.

## Kameraoptagelser og private medier

Version 0.8.0 tilføjede seks typede kameraoperationer. Camera1 og Læs på ressourcen kræves; klargøring og lagring kræver også Skriv. Hent `resourceKid` fra API'et. Serveren vælger tenant og ejer.

Eksemplet sender et nyoptaget JPEG med det faktiske optagelsestidspunkt. Hash de præcise originalbytes, og omkod ikke filen efter klargøring. API'et validerer fil og metadata. Selve kameraoptagelsen håndteres af programmet.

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

Udelad `motion` ved almindelige billeder og videoer. Ved en understøttet Live Photo klargøres `kind = "live-photo"`, `motionLength` og `motionSha256`; send derefter den matchende QuickTime-stream som `new FileParameter(motionStream, "capture.mov", "video/quicktime")`. Uploadmetoden lukker filstreams; åbn dem igen ved et bevidst genforsøg med samme token og identiske bytes. Upload gentages aldrig automatisk. Standardtransportens timeout er 30 sekunder. Ved større videouploads indsprøjtes en `HttpClient` med passende timeout, `AllowAutoRedirect = false` og `UseCookies = false`; behold en annulleringsfrist. Brug `motion-playback` til den portable MP4 af Live Photo-bevægelsen.

Et vellykket gem betyder, at hele medie/JSON-sættet findes i mindst én region. Følg `nextCursor` uændret med samme ressource, også efter en tom side. `isDegraded` betyder, at en region ikke svarede; begynd forfra efter genoprettelse. Uden `resourceKid` vises den aktuelle administrators egne optagelser. Brug det returnerede, uigennemsigtige `id` til adgangskontrolleret indhold. `part` kan være `original`, `thumbnail`, `metadata`, `preview`, `motion`, `motion-playback` eller `playback` efter svarenes flag. Valgfri `range: "bytes=0-1023"` sender en Range-header; HTTP 206 giver en `FileResponse` med `IsPartial`. Luk alle downloadobjekter med Dispose. Lav aldrig offentlige URL'er af lagerstier. Se API'ets [kameravejledning](/docs#camera-captures) for grænser og fejlkoder.

## Installation og platforme

Produktionsudgaver publiceres på [nuget.org](https://www.nuget.org/packages/Kombine.Flex.Portal.Client). Installér den publicerede version med kommandoen nedenfor og nuget.org som pakkekilde. Hvis en beta-version endnu ikke findes dér, lægges den kontrollerede Kombine.Flex.Portal.Client.0.13.0.nupkg fra API-dokumentationen i en lokal NuGet-kilde.

```powershell
dotnet nuget add source ./packages --name flex-local
dotnet add package Kombine.Flex.Portal.Client --version 0.13.0
```

.NET Framework 4.7.2/4.8/4.8.1 bruger netstandard2.0 med Microsoft System.Text.Json 10.0.16 og dets afhængigheder. .NET 8/9 bruger net8.0; .NET 10 bruger net10.0 uden ekstra pakker. Behold nuget.org eller en godkendt mirror til Microsoft-afhængigheder. Framework-programmer kan have brug for automatiske binding redirects og System.Net.Http-reference ved egen HttpClient. Framework-tests er bygget mod 4.7.2/4.8 og kørt på installeret 4.8.1; en oprindelig 4.7.2-installation er ikke afprøvet.

## Forbindelse og login

Vælg først tenantens HTTPS API-URL, afsluttet med /, derefter e-mail og adgangskode. Brug API-adressen, ikke portalens adresse. Opret ny klient og nyt login ved skift af tenant eller miljø.

```csharp
using Kombine.Flex.Portal.Client;
using (var api = new PortalApiClient(new Uri(tenantApiUrl)))
{
    await api.LoginAsync(email, password, cancellationToken);
    var manager = await api.GetCurrentManagerAsync(cancellationToken);
    if (manager.TabDetails != null)
        foreach (var tab in manager.TabDetails)
            Console.WriteLine($"{tab.Id}: {tab.Name}");
    api.ClearSession();
}
```

LoginAsync gemmer kun token i hukommelsen. LoginManagerAsync er det rå kald og gemmer ikke token automatisk. ClearSession/Dispose glemmer token; API'et har ingen separat refresh-token eller server-side logout/revokering. Andre kopier kan stadig virke indtil udløb eller afvisning ved kontokontrol. Gem eller log aldrig adgangskoder/tokens ukritisk.

## Kald, data og fejl

Metoderne hedder OperationIdAsync og modtager cancellationToken. KIDs, cursors og revisioner er uændrede opaque strenge. Fortsæt paging indtil cursor mangler, også efter en tom side. GetBankUserBalancesAsync accepterer 1–50 beboere fra samme bank; saldi er heltal i mindsteenheder, null er ikke nul, og valutaer skal holdes adskilt. API'et kontrollerer konto, tabs, Kids, retentionsregler og rettigheder. Lokal udviklerlogin og diagnoser er ikke med.

PortalApiException har StatusCode og Code. 400: ret input; 401: nyt login; 403: ingen adgang; 404: utilgængelig; 409: genindlæs revision; 429/503: respekter Retry-After. HttpRequestException betyder netværks-/TLS-fejl; OperationCanceledException betyder annullering/timeout. Der er ingen automatiske retries; en ændring kan være gennemført selv om svaret gik tabt. Ugyldigt JSON er en fejl, ikke tomme data. Typed fejl har Result; rå Response kan indeholde persondata og udelades fra Message/ToString.

Downloads er streams, der skal lukkes med using/Dispose. URI-konstruktøren ejer HttpClient, bruger 30 sekunders timeout og afviser cookies/redirects. HTTPS bruger normal certifikatkontrol; HTTP er kun tilladt på loopback til tests. Ved egen HttpClient skal BaseAddress være fast med afsluttende /, redirects/cookies slået fra og normal TLS-kontrol bevaret. Transporten ejes da af kalderen. Brug ikke delt Authorization-header.

## Vedligeholdelse

scripts/Update-PortalClient.ps1 opdaterer fra OpenAPI-snapshottet og den fastlåste NSwag-version. Genereret kode følger med; kunder behøver ingen generator eller privat feed. scripts/Test-PortalClients.ps1 bygger og tester klient/app-projekter samt NuGet-pakken i en separat forbruger med frisk pakkecache og syntetiske data. Se den engelske reference for detaljer.

## Udgiver og support

![Kombine](https://raw.githubusercontent.com/KombineTech/Kombine.Flex.Portal.Client/5c87078b8a0b2439a4e68a0b432537d458dd31f4/Kombine.Flex.Portal.Client/icon.png)

**Kombine Technology ApS**  
Finlandsvej 61 st. th.  
DK-7100 Vejle, Danmark  
CVR: 44637928  
+45 76 43 70 20  
[support@kombinetech.com](mailto:support@kombinetech.com)  
[kombinetech.com](https://kombinetech.com/)

## Automatisk sessionshåndtering — 0.13.0 (ikke udgivet)

`SendRequestAsync` understøtter også downloads, streaming og operationer tilføjet efter den medfølgende genererede kontrakt. Den kontrollerer, at kaldet holder sig til klientens faste API-adresse, bevarer applikationens headers og gentager aldrig kald. Den kaldende kode ejer request og response. Brug `HttpCompletionOption.ResponseHeadersRead` til streaming. Applikationen kan bruge egne svarmodeller med denne transport; API'et håndhæver fortsat rettighederne.

Behold én `PortalSession` pr. API-adresse og konto/login. Klienter oprettet fra den fornyer ved brug kort før udløb; samtidige login og fornyelser samles. Der kører ingen baggrundstimer. Dispose af en klient logger ikke den fælles session ud; brug `session.ClearSession()`. Et igangværende login kan ikke genoprette en ryddet session. Log aldrig tokens eller adgangskoder.

Interaktive programmer kalder `Login`/`LoginAsync` én gang. Udløb kræver nyt login. Webprogrammer kan bruge `Restore` med et betroet token og udløbstid fra deres beskyttede cookie, kalde `Renew`/`RenewAsync` efter verificeret brugeraktivitet og derefter opdatere cookien. Statuskontrol i baggrunden skal bruge en separat anonym klient. Fornyelse giver ingen ekstra API-rettigheder.

Programmer med en konfigureret konto kan give `PortalSession` en callback: `PortalCredentialsProvider` på ældre frameworks eller `Func<CancellationToken, Task<PortalCredentials>>` på moderne .NET. Den returnerer `PortalCredentials(email, password)` fra programmets aktuelle sikre konfiguration, når nyt login er nødvendigt. Biblioteket gemmer ikke den returnerede adgangskode. Browserbaserede brugerlogin behøver ingen sådan callback.

Brug kun `ExecuteRead`/`ExecuteReadAsync` til udtrykkeligt sikre læsninger: HTTP 401 rydder den berørte session og tillader ét nyt login og ét genforsøg, hvis en callback findes. HTTP 403, 409, 429, 503, netværksfejl og timeout gentages ikke. Almindelige klientmetoder gentager aldrig automatisk forretningskald, heller ikke skrivninger. Uden callback giver udløbet/ryddet session `InvalidOperationException`; afvisning fra API'et bevarer status og kode i `PortalApiException`. Bed da brugeren logge ind igen; lav ikke en uendelig løkke.

C# og VB.NET bruger samme DLL. De interaktive eksempler modtager loginoplysninger fra kalderen:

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

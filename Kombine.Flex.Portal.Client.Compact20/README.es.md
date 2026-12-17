La versión 0.36.9 añade el horario de apertura del terminal y las fechas de creación y modificación de las reservas.

La versión 0.36.8 incorpora la comprobación de números de residentes, notas, gestión de archivos de cámara, actividad de instaladores, historial de estados de unidades y ajustes de Street View.

Versión 0.36.7 añade la consulta autorizada de fichas de instaladores.

La versión 0.36.6 añade máscaras opcionales de números de residente a la lista de ubicaciones del banco y documenta la búsqueda por máscara.

La versión 0.36.4 añade consultas de movimientos y etiquetas, la última compra, la vista personal de Wallboard y degradados SVG con centro configurable.

La versión 0.36.1 agrega la vista previa autorizada de WashDoc e incluye los códigos de error de CycleInfo.

La versión 0.36.0 ajusta la versión del ensamblado a la del paquete.

La versión 0.33.0 incluye widgets protegidos de actividad y carga.

La versión 0.30.0 agrega operaciones Plex autorizadas; Plex no es público.

La versión 0.28.0 actualiza el tipo de widget con Plex (52); el servidor controla por separado los tipos disponibles.

La versión 0.27.0 añade GetPublicReservedMachines e incluye 221 operaciones. El enum contiene los valores 47–51; el servidor solo habilita los tipos de widget implementados.

La versión 0.25.0 actualiza el contrato Wallboard: c contiene paletas claras y oscuras separadas. Regenere las llamadas y migre los arrays c planos al guardar; la API conserva los diseños existentes al leer. El cliente contiene 220 operaciones. Consulte el registro de cambios de la API.

La versión 0.24.0 sincroniza 217 operaciones con el modelo Wallboard de 60 por 60: listas ordenadas de pantallas y matrices de rectángulos sustituyen los antiguos campos individuales. Los wallboards personales y públicos del Portal se guardan por separado con autorización y control de revisión. Las nuevas operaciones incluyen diseños públicos y proyecciones protegidas de almacenamiento, carga, mapas y reservas. Conserve la geometría guardada y recargue tras un conflicto antes de reintentar. UserBalance sigue siendo compatible.

La versión 0.24.0 incluye 217 operaciones, entre ellas GetUnitTimeline y GetUnitTimelineFields. Las respuestas de Wallboard identifican la pantalla aprobada exacta; las sesiones de pantalla exponen solo una identidad mínima, sin permisos de administrador. Use una sesión normal para las operaciones de Portal. La aprobación permanente y UserBalance siguen siendo compatibles. Consulte el [registro de cambios](https://api.team.kombine.technology/docs#changelog).

La versión 0.18.0 añade FindWallboardPairings y GetWallboardDevice (200 operaciones en total), además de metadatos opcionales de ubicación al aprobar una pantalla. La configuración central de Wallboard utiliza un único escaneo QR; la ubicación privada solo está disponible para el administrador que aprobó el dispositivo. La aprobación no caduca automáticamente y conserva las comprobaciones de revocación, credenciales, tenant y entorno. Los clientes UserBalance existentes siguen siendo compatibles. Consulte el [registro de cambios](https://api.team.kombine.technology/docs#changelog) y la [guía Wallboard](https://api.team.kombine.technology/docs#wallboard-pairing).

La versión 0.17.0 añade siete operaciones para vincular y gestionar pantallas Wallboard (198 en total). Un administrador activo aprueba cada pantalla una vez; la aprobación del dispositivo no caduca automáticamente. Mantenga la clave privada ECDSA P-256 no exportable en la pantalla, firme desafíos de un solo uso para reconectar y no incluya credenciales ni tokens bearer en URL o almacenamiento del navegador. Se conservan la revocación y las comprobaciones de la cuenta y credenciales del administrador. La sesión de diez días no limita la aprobación. UserBalance mantiene la compatibilidad. Consulte el [registro de cambios](https://api.team.kombine.technology/docs#changelog) y la [guía Wallboard](https://api.team.kombine.technology/docs#wallboard-pairing).

La versión 0.16.0 añade la lista de liquidaciones de solo lectura, el historial y reconocimiento de errores, la consulta y restauración de máquinas fuera de servicio y el acceso autorizado a eVaskeri del residente. La búsqueda de residentes incluye bankKid. Todas las operaciones mantienen la autorización del administrador, tenant y recurso. Los enlaces de eVaskeri son credenciales sensibles: ábralos inmediatamente sin opener/referrer y nunca los registre ni almacene. No repita automáticamente solicitudes de modificación tras una respuesta incierta. UserBalance conserva la compatibilidad. Consulte el [registro de cambios](https://api.team.kombine.technology/docs#changelog).

La versión 0.15.0 utiliza GetPublicCycleWidget y GetCycleChartPresentation. Sustituya las rutas retiradas de widgets/presentación WashDoc por /api/v1/public/widgets/cycle y /api/v1/public/cycle-chart/presentation. Los parámetros de ruta y los campos de tablas/gráficos/widgets usan cycleKid; el campo de visualización del widget es cycleKidText. Se mantienen los valores KID y los ID de las operaciones de documentos. Recompile los clientes y actualice las referencias a campos. UserBalance conserva la compatibilidad. Consulte el [registro de cambios](https://api.team.kombine.technology/docs#changelog).

La versión 0.14.0 sincroniza idioma, fecha/hora, formato numérico y espaciado personal. Los widgets WashDoc sustituyen unitKidText por documentKidText; graphSvg puede ser null sin mediciones. Detenga el sondeo con refreshAfterSeconds=0; los documentos en curso usan 15 segundos. Las sesiones de administrador duran diez días: use expiresIn de la respuesta y renueve solo tras actividad. UserBalance sigue siendo compatible. Consulte el [registro de cambios](/docs#changelog).

La versión 0.13.0 mueve ConvertToolTime e InspectToolKid a /api/v1/tenant/tools/time y /api/v1/tenant/tools/kid. Quite el argumento bankKid al recompilar; el sitio selecciona el tenant. Se mantienen manager activo, More1, Bank Read y un permiso de recurso del tenant del sitio. Los cuerpos y respuestas JSON no cambian. GetUnitDocumentNeighbors añade navegación autorizada entre documentos de la misma unidad. Consulte el [registro de cambios](/docs#changelog).

## Calendarios de reservas de la ubicación · 0.13.0

`GetLocationBookingCalendars` devuelve calendarios con fechas y horarios de apertura aplicados por la API. Parámetros opcionales: from=yyyy-MM-dd y days=1-31 (14 por defecto); la respuesta contiene timeZone, from, days y date para cada día. Muestre las fechas directamente y solicite otro intervalo al navegar, sin repetir semanas ni combinar horarios en el cliente. Los grupos incluyen unidades autorizadas y estado Configured; se omiten los calendarios almacenados no válidos. startMinute es 0-1439, durationMinutes es positivo y su suma no supera 1440. Tipo 0=reserva, 1=oportunidad, 2=cerrado, 3=horario desconocido. No muestre lo desconocido como reservable. Requiere Bookings1, Location Read, Unit Read y acceso al recurso. Muestre cada máquina por separado. Es configuración, no ocupación ni disponibilidad. Gestione 400/401/403/404/503 explícitamente. Consulte [calendarios](/docs#location-booking-calendars) y [changelog](/docs#changelog).

La versión 0.13.0 incluye 182 operaciones. SaveCameraCapture admite procesamiento opcional en segundo plano; HTTP 202 solo confirma almacenamiento temporal. Conserve los archivos originales y el token de carga y llame a ConfirmCameraCapture hasta que confirmed sea true. processingPercent es una estimación y puede ser null; errorCode puede indicar un fallo. Tras reiniciar el servidor, reintente con los mismos archivos y token si la publicación no está confirmada. Recompile las llamadas con las firmas actualizadas de SaveCameraCapture y use argumentos con nombre cuando estén disponibles. El comportamiento síncrono predeterminado de la API no cambia. Consulte /docs#camera-captures y /docs#changelog.

La versión 0.13.0 incluye GetCameraNearestLocation para seleccionar ubicación mediante GPS y GetRecentCameraPhotoMetadata para información protegida. Los recursos incluyen control de proximidad y coordenadas anulables. Los nuevos nombres son GUID opacos; no extraigas región ni nombre original. La selección exige Camera1 y Location Read/Write; los metadatos exigen Read del recurso. Sin GPS o con 404/409, elige la ubicación manualmente. Consulta /docs#camera-captures y /docs#changelog.

## Fotos recientes de la cámara · 0.13.0

Añade `GetPublicRecentCameraPhotos` y `GetPublicCameraThumbnail`. Estas operaciones públicas no requieren inicio de sesión y están vinculadas al tenant del sitio. La lista devuelve hasta diez fotos con URL temporales de miniaturas y rutas del portal. Las miniaturas son públicas; los originales y metadatos siguen protegidos. Abrir el espacio requiere los permisos normales del administrador. Gestione 503 si la lista no está disponible y 400/404 para miniaturas no válidas, caducadas o ausentes. Consulte [widgets públicos](/docs#public-widgets).

## Tiempo de la ubicación · 0.13.0

La versión 0.13.0 incluye las 182 operaciones y contiene `GetLocationWeather` para un KID canónico de ubicación. Reutilice la sesión del administrador. La API exige Tab asignado, Bank Read, Location Read, ámbito autorizado y ubicación/banco visibles. Resuelve coordenadas guardadas o la dirección de la ubicación; el cliente nunca envía claves del proveedor ni coordenadas. Compruebe `status`: `Available` contiene `current`; `LocationUnknown` y `Unavailable` no contienen mediciones. Los valores desconocidos son null, nunca cero. Temperatura en Celsius, viento en m/s, precipitación en mm, humedad en porcentaje y horas UTC. La posición obtenida de la dirección puede ser aproximada. Muestre: Weather data by Open-Meteo, CC BY 4.0. Gestione HTTP 400/401/403/404/503 normalmente y reintente de forma deliberada; un fallo del proveedor también puede devolver HTTP 200 con `Unavailable`. Consulte [tiempo de la ubicación](/docs#location-weather).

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

La versión 0.8.0 incluye las 148 operaciones públicas, incluida Camera1. Llame a PrepareCameraCapture con SHA-256 y longitud exactos del original, fecha UTC, KID del recurso y objeto de sensores; cargue los mismos bytes con uploadToken. Live Photos requiere además la longitud/hash y el MOV original asociado. Conserve el token y los bytes para un reintento deliberado; no hay reintentos automáticos. Aumente el plazo para procesar vídeo. La API exige Camera1 y permisos Read/Write del recurso exacto. Las listas pueden estar degradadas o devolver páginas vacías con nextCursor; continúe hasta que no haya cursor. Descargue por la API; Range puede devolver HTTP 206. Consulte /docs#camera-captures para límites y errores.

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

Todos los cambios de rol de administrador requieren Read y Write tanto de Tabs como de Kids. Gestione missing-tabs-read, missing-tabs-write, missing-kids-read y missing-kids-write (HTTP 403).

GetTerminals usa el ComputerName comunicado para el nombre, el filtro y la ordenación; los nombres ausentes están vacíos. Solicite fields=versionMinor,bootReason,booted,firmware,storageCardSerialNumber,page,backLight para los datos del terminal. Son cadenas, null si no se seleccionan y vacías si faltan. Mantenga fields al paginar y reinicie los cursores anteriores. Cada fila incluye el nombre de la ubicación. Consulte /docs#changelog para todos los requisitos de migración.

La versión 0.8.0 incluye 148 operaciones. GetUnits añade el directorio de unidades autorizado: mantenga filtros y fields al paginar y reinicie ante invalid-cursor. Los roles de administrador requieren las nueve categorías de expectedFlags, incluidas Tabs y Kids; gestione sus permisos independientes y las respuestas 403. Se eliminan las asignaciones de acceso de servicios: deje de enviar esas solicitudes y de leer el objeto access. Las partes del logotipo se indican en la ruta antes del color, no en parámetros de consulta. UserBalance sigue siendo compatible. Consulte /docs#changelog para la migración y /docs#unit-directory para paginación y ejemplos.

Versión 0.8.0: GetLocations requiere ahora fields=vismaCustNo,bankActivationCode,locationActivationCode para conservar los valores opcionales anteriores; acepte null para campos no seleccionados. Mantenga fields al paginar y reinicie los cursores anteriores. Las nuevas sugerencias de números de residentes son de solo lectura y no reservan un número. Las respuestas de activación incluyen qrCodeDataV1 y qrCodeDataV2 (cinco valores con ruido y suma de comprobación de 30 bits); trate ambos como credenciales. Consulte /docs#changelog para la migración y /docs para permisos y errores.

La versión 0.8.0 actualiza la documentación de GetBankUserBalances al plazo de base de datos de 20 segundos. Los campos de solicitud y respuesta no cambian. Reserve tiempo adicional para transporte y autorización; HTTP 503 sigue sin devolver saldos parciales.

La versión 0.2.5 añade los campos opcionales latestPostingMs2000 y hasActiveSubscription a GetBankUserBalances. La fecha del asiento es un entero de 64 bits en milisegundos UTC desde 2000-01-01; cero indica que no hay asientos. Null o un campo ausente significa desconocido; los residentes inexistentes u ocultos devuelven null. El estado de suscripción no confirma un pago. Mantenga el tratamiento de saldos y los permisos existentes; consulte /docs#user-balances.

[English](README.md) · [Dansk](README.da.md) · [Español](README.es.md)

La versión 0.2.5 añade `GetUserReceipts` y `GetHostingMetrics` para versiones de la API que ofrecen estas operaciones. Cargue los recibos bajo demanda: solicite offset 0 y continúe con `nextOffset` y la misma `revision`. Ante HTTP 409 (`receipts-changed`), descarte las páginas anteriores y reinicie en offset 0. Mantenga las monedas separadas y los importes como enteros de 64 bits en unidades menores. Consulte [recibos](/docs#user-receipts) y [métricas](/docs#hosting) para los permisos y límites.

<!-- api-contract-changelog -->
[Changelog del contrato de la API (inglés)](https://api.team.kombine.technology/docs#changelog)

Use el mismo tenant y entorno que su cliente: añada /docs#changelog a la URL base de la API. El enlace anterior usa Team como ejemplo público. Este registro cubre cambios de solicitud/respuesta de endpoints existentes que pueden romper el código del cliente, no correcciones internas de funciones.
<!-- /api-contract-changelog -->

# Cliente Flex Portal para .NET Compact Framework 2.0

`Kombine.Flex.Portal.Client.Compact20` ofrece métodos síncronos y tipados para las **182 operaciones públicas**. No requiere NuGet, bibliotecas Kombine, acceso a bases de datos ni cálculos de KID. Las reglas de negocio y los permisos se aplican en la API. Consulte [OPERATIONS.md](OPERATIONS.md).

La versión 0.13.0 corresponde al candidato beta actual (182 operaciones). Cambie los campos de respuesta `icon`, `bankIcon` y `unitIcon` por `iconKid`, `bankIconKid` y `unitIconKid`. Use las rutas de iconos con un conjunto explícito descritas en el [registro de cambios de la API](/docs#changelog). La operación generada `RenewManagerSession` renueva una sesión de administrador que aún no ha caducado; asigne el token devuelto al mismo cliente antes de continuar. No existe un token de renovación separado ni renovación automática. Las descargas de Windows devuelven streams; estos clientes solicitan archivos completos, sin cabeceras de rango ni condicionales.

La versión 0.2.5 añade GetLocationOpeningHours y GetLocationBookingRules. Ambas requieren Location Read, Unit Read y acceso a la ubicación. Las reglas contienen texto plano y parts ordenadas con text/isValue para resaltar valores de forma opcional; nunca interprete estas cadenas como HTML. Use text como alternativa para respuestas anteriores. Consulte /docs#location-opening-hours y /docs#location-booking-rules para permisos, ejemplos y límites.

## Instalación

Extraiga `Kombine.Flex.Portal.Client.Compact20.0.13.0.zip` y seleccione **Add Reference → Browse → Kombine.Flex.Portal.Client.Compact20.dll**. Conserve el XML junto a la DLL para IntelliSense y distribuya la DLL con su aplicación. `Source` contiene el código y `Kombine.Flex.Portal.Client.Compact2008.sln`. Cree un proyecto Smart Device para CF 2.0; no es .NET Framework de escritorio ni .NET Standard.

## Primero la URL de la API, después las credenciales

Solicite al administrador la URL HTTPS de la API del tenant, terminada en `/`; no use la dirección del portal. Por ejemplo, `https://api.team.kombine.technology/`. Seleccione el tenant antes de introducir correo y contraseña. Al cambiar de tenant o entorno, cree otro cliente e inicie sesión de nuevo.

Coloque using/Imports al principio del archivo y el resto del código dentro de un método. Las variables de entrada (tenantApiUrl, credenciales y KIDs) proceden de su aplicación. Ambos lenguajes usan la misma DLL.

**C#**

```csharp
using System;
using Kombine.Flex.Portal.Client.Compact20;

using (PortalApiClient api = new PortalApiClient(new Uri(tenantApiUrl)))
{
    api.TimeoutMilliseconds = 30000;
    ApiStatusResponse status = api.GetPortalStatus();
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
Imports Kombine.Flex.Portal.Client.Compact20

Using api As New PortalApiClient(New Uri(tenantApiUrl))
    api.TimeoutMilliseconds = 30000
    Dim status As ApiStatusResponse = api.GetPortalStatus()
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

`Login` conserva el token en memoria. `LoginManager(request)` solo devuelve la respuesta; con esa operación debe asignar `api.AccessToken = response.AccessToken`. No se conserva la contraseña. `ClearSession` y `Dispose` eliminan el token local e impiden que un inicio de sesión pendiente lo restablezca. No existe renovación ni cierre de sesión/revocación en el servidor: otras copias siguen sujetas a caducidad y controles de cuenta. Nunca registre credenciales. El inicio de sesión local por ID y los diagnósticos no forman parte del cliente.

## Datos y descargas

Los métodos conservan los identificadores de operación, sin Async. Los filtros opcionales se encuentran en la clase Options correspondiente; null usa el valor predeterminado de la API. `GetBankUsersOptions` permite PageSize, Sort y Cursor; `UserBalancesRequest.UserKids` contiene los KIDs para `GetBankUserBalances`.

- Conserve KIDs, cursores y revisiones exactamente, incluidas las mayúsculas. Continúe hasta que no haya cursor, incluso después de una página vacía.
- Los saldos son Int64 anulables en unidades monetarias menores. Null no es cero; mantenga separadas las monedas. Se admiten 1–50 residentes del mismo banco por lote.
- Las fechas son cadenas ISO 8601 con su zona y precisión. Los filtros de fecha usan yyyy-MM-dd; los enums son enteros. Los campos adicionales desconocidos se ignoran.
- Las llamadas son bloqueantes: use un hilo de trabajo en interfaces gráficas y actualice la pantalla en su hilo de interfaz. Dispose impide nuevas llamadas, pero no cancela las que ya están en curso.
- JSON está limitado a **2 MiB** por defecto, configurable con MaxJsonResponseBytes. El uso total de memoria puede ser mayor.
- PortalDownload proporciona Stream. Copie en bloques pequeños y use siempre Dispose; no se carga todo el archivo en memoria. `TimeoutMilliseconds` es un plazo total HTTP, incluida la lectura de respuestas y descargas, normalmente 30 segundos. CF 2.0 no dispone de ReadWriteTimeout: un temporizador interrumpe la solicitud; el controlador del dispositivo también debe admitir la interrupción de E/S bloqueante.

## Errores y permisos

PortalApiException expone StatusCode, Code, Headers y Response. Message/ToString no incluyen el cuerpo; Response puede contener datos personales. 400: corrija la entrada; 401: inicie sesión; 403: acceso denegado; 404: recurso no disponible para el alcance actual; 409: recargue la revisión; 429/503: respete Retry-After y espere. WebException y errores de E/S indican problemas de red, TLS, tiempo de espera o lectura. PortalProtocolException indica JSON inválido o demasiado grande.

No hay reintentos automáticos. Si se pierde la respuesta de una modificación, su resultado puede ser desconocido. Cookies y redirecciones están desactivadas y no se envían credenciales de Windows automáticamente. La API sigue comprobando cuenta, pestañas, KIDs, retención y permisos de operación.

## Compatibilidad HTTPS

Compilar para CF 2.0 **no garantiza** conectividad con un servidor HTTPS moderno. El sistema operativo y la imagen OEM deben admitir TLS, los algoritmos criptográficos, los certificados, la hora correcta y SNI. El cliente usa HttpWebRequest del dispositivo y no actualiza su pila de red. No existe `EnableTls12()` en esta variante. Pruebe `GetPortalStatus()` en el dispositivo real antes del inicio de sesión. No se permite omitir la validación de certificados ni usar HTTP inseguro; HTTP de loopback solo se admite para pruebas sintéticas.

La [guía de Microsoft sobre Compact Framework](https://learn.microsoft.com/en-us/archive/msdn-magazine/2007/july/share-code-write-code-once-for-both-mobile-and-desktop-apps) explica la compilación específica para dispositivos. La [actualización TLS para Compact 7](https://support.microsoft.com/en-gb/topic/update-to-add-support-for-tls-1-1-and-tls-1-2-in-windows-embedded-compact-7-608b4129-2081-ddde-d078-a94665853b9b) no demuestra compatibilidad con cualquier dispositivo CE 5/6 o Windows Mobile.

## Compilación y pruebas

Use Visual Studio 2008 Professional con Smart Device y el SDK CF 2.0. Extraiga el código en una ruta corta, como C:\FlexCF. Las referencias son mscorlib/System 2.0 de Compact Framework; no use la DLL Net20 de escritorio en CE/Mobile. El código es managed AnyCPU y requiere el runtime y la pila de red del dispositivo.

Copie el EXE, la DLL y ContractCases.tsv de DeviceTests al mismo directorio del dispositivo. El host de pruebas de escritorio usa datos sintéticos y HTTP local; no sustituye una prueba en el dispositivo.

Verificados: compilación con MSBuild 3.5 y referencias CF 2.0, las 182 operaciones y comprobaciones sintéticas en escritorio, incluidas las identidades de ensamblado. El programa para dispositivos compila. **No se han verificado la ejecución ni HTTPS en dispositivos o emuladores CE/Mobile.** No se realizaron inicios de sesión reales ni cambios en bases de datos.

En el repositorio de desarrollo, `scripts/Test-PortalClientCompact20.ps1` compila, prueba y empaqueta el ZIP; PowerShell 7 no es necesario en el equipo cliente. `scripts/Generate-PortalClientNet20.py --compact` regenera los contratos desde OpenAPI. Para usar o compilar la DLL, el cliente no necesita Python, generadores ni una API en ejecución. El idioma principal de la documentación es inglés; se incluyen alternativas en danés y español.

## Gestión automática de sesiones — 0.13.0 (sin publicar)

Mantenga una `PortalSession` por dirección API y cuenta/inicio de sesión. Los clientes creados a partir de ella renuevan al usarse poco antes de caducar; la autenticación simultánea se coordina. No hay temporizador en segundo plano. Dispose del cliente no cierra la sesión compartida; use `session.ClearSession()`. La autenticación pendiente no puede restaurar una sesión borrada. No registre tokens ni contraseñas.

Las aplicaciones interactivas llaman a `Login`/`LoginAsync` una vez. Una sesión caducada requiere otro inicio de sesión. Una aplicación web puede usar `Restore` con el token y vencimiento fiables de su cookie protegida, llamar a `Renew`/`RenewAsync` después de actividad verificada del usuario y actualizar la cookie. Las comprobaciones de estado en segundo plano deben usar otro cliente anónimo. La renovación no concede permisos adicionales.

Las aplicaciones con cuenta configurada pueden proporcionar una función: `PortalCredentialsProvider` para frameworks antiguos o `Func<CancellationToken, Task<PortalCredentials>>` para .NET moderno. Devuelve `PortalCredentials(email, password)` desde la configuración segura y actual de la aplicación solo cuando hace falta iniciar sesión. La biblioteca no conserva la contraseña devuelta. Las sesiones interactivas del navegador no necesitan esta función.

Use `ExecuteRead`/`ExecuteReadAsync` solo para lecturas explícitamente seguras: HTTP 401 invalida la sesión correspondiente y permite un nuevo inicio y un único reintento si existe un proveedor. No se reintentan HTTP 403, 409, 429, 503, fallos de red ni tiempos de espera. Los métodos normales nunca repiten automáticamente operaciones de negocio, incluidas escrituras. Sin proveedor, una sesión caducada o borrada produce `InvalidOperationException`; un rechazo de la API conserva estado y código en `PortalApiException`. Solicite otro inicio de sesión, sin bucles ilimitados.

C# y VB.NET usan la misma DLL. Los ejemplos interactivos reciben las credenciales del llamador:

```csharp
using Kombine.Flex.Portal.Client.Compact20;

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
Imports Kombine.Flex.Portal.Client.Compact20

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

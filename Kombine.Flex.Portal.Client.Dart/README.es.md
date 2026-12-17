La versión 0.30.10 añade el horario de apertura del terminal y las fechas de creación y modificación de las reservas.

La versión 0.30.9 incorpora la comprobación de números de residentes, notas, gestión de archivos de cámara, actividad de instaladores, historial de estados de unidades y ajustes de Street View.

Versión 0.30.8 añade la consulta autorizada de fichas de instaladores.

La versión 0.30.7 añade máscaras opcionales de números de residente a la lista de ubicaciones del banco y documenta la búsqueda por máscara.

La versión 0.30.5 añade consultas de movimientos y etiquetas, la última compra, la vista personal de Wallboard y degradados SVG con centro configurable.

La versión 0.30.1 agrega la vista previa autorizada de WashDoc e incluye los códigos de error de CycleInfo.

La versión 0.30.0 incluye widgets protegidos de actividad y carga.

La versión 0.20.0 agrega operaciones Plex autorizadas; Plex no es público.

La versión 0.19.0 actualiza el tipo de widget con Plex (52); el servidor controla por separado los tipos disponibles.

La versión 0.18.0 incluye GetPublicReservedMachines e incluye 221 operaciones. El enum contiene los valores 47–51; el servidor solo habilita los tipos de widget implementados.

La versión 0.15.0 usa paletas c claras y oscuras separadas en diseños Wallboard; migre los arrays c planos antes de guardar. El cliente cubre 220 operaciones. Consulte el registro de cambios de la API.

La versión 0.14.0 sincroniza 217 operaciones con el modelo Wallboard de 60 por 60: listas ordenadas de pantallas y matrices de rectángulos sustituyen los antiguos campos individuales. Los wallboards personales y públicos del Portal se guardan por separado con autorización y control de revisión. Las nuevas operaciones incluyen diseños públicos y proyecciones protegidas de almacenamiento, carga, mapas y reservas. Conserve la geometría guardada y recargue tras un conflicto antes de reintentar. UserBalance sigue siendo compatible.

La versión 0.14.0 incluye 217 operaciones, entre ellas GetUnitTimeline y GetUnitTimelineFields. Las respuestas de Wallboard identifican la pantalla aprobada exacta; las sesiones de pantalla exponen solo una identidad mínima, sin permisos de administrador. Use una sesión normal para las operaciones de Portal. La aprobación permanente y UserBalance siguen siendo compatibles. Consulte el [registro de cambios](https://api.team.kombine.technology/docs#changelog).

La versión 0.8.0 añade FindWallboardPairings y GetWallboardDevice (200 operaciones en total), además de metadatos opcionales de ubicación al aprobar una pantalla. La configuración central de Wallboard utiliza un único escaneo QR; la ubicación privada solo está disponible para el administrador que aprobó el dispositivo. La aprobación no caduca automáticamente y conserva las comprobaciones de revocación, credenciales, tenant y entorno. Los clientes UserBalance existentes siguen siendo compatibles. Consulte el [registro de cambios](https://api.team.kombine.technology/docs#changelog) y la [guía Wallboard](https://api.team.kombine.technology/docs#wallboard-pairing).

La versión 0.7.0 añade siete operaciones para vincular y gestionar pantallas Wallboard (198 en total). Un administrador activo aprueba cada pantalla una vez; la aprobación del dispositivo no caduca automáticamente. Mantenga la clave privada ECDSA P-256 no exportable en la pantalla, firme desafíos de un solo uso para reconectar y no incluya credenciales ni tokens bearer en URL o almacenamiento del navegador. Se conservan la revocación y las comprobaciones de la cuenta y credenciales del administrador. La sesión de diez días no limita la aprobación. UserBalance mantiene la compatibilidad. Consulte el [registro de cambios](https://api.team.kombine.technology/docs#changelog) y la [guía Wallboard](https://api.team.kombine.technology/docs#wallboard-pairing).

La versión 0.6.0 añade la lista de liquidaciones de solo lectura, el historial y reconocimiento de errores, la consulta y restauración de máquinas fuera de servicio y el acceso autorizado a eVaskeri del residente. La búsqueda de residentes incluye bankKid. Todas las operaciones mantienen la autorización del administrador, tenant y recurso. Los enlaces de eVaskeri son credenciales sensibles: ábralos inmediatamente sin opener/referrer y nunca los registre ni almacene. No repita automáticamente solicitudes de modificación tras una respuesta incierta. UserBalance conserva la compatibilidad. Consulte el [registro de cambios](https://api.team.kombine.technology/docs#changelog).

La versión 0.5.0 utiliza GetPublicCycleWidget y GetCycleChartPresentation. Sustituya las rutas retiradas de widgets/presentación WashDoc por /api/v1/public/widgets/cycle y /api/v1/public/cycle-chart/presentation. Los parámetros de ruta y los campos de tablas/gráficos/widgets usan cycleKid; el campo de visualización del widget es cycleKidText. Se mantienen los valores KID y los ID de las operaciones de documentos. Recompile los clientes y actualice las referencias a campos. UserBalance conserva la compatibilidad. Consulte el [registro de cambios](https://api.team.kombine.technology/docs#changelog).

La versión 0.4.0 sincroniza idioma, fecha/hora, formato numérico y espaciado personal. Los widgets WashDoc sustituyen unitKidText por documentKidText; graphSvg puede ser null sin mediciones. Detenga el sondeo con refreshAfterSeconds=0; los documentos en curso usan 15 segundos. Las sesiones de administrador duran diez días: use expiresIn de la respuesta y renueve solo tras actividad. UserBalance sigue siendo compatible. Consulte el [registro de cambios](/docs#changelog).

La versión 0.3.0 mueve ConvertToolTime e InspectToolKid a /api/v1/tenant/tools/time y /api/v1/tenant/tools/kid. Quite el argumento bankKid al recompilar; el sitio selecciona el tenant. Se mantienen manager activo, More1, Bank Read y un permiso de recurso del tenant del sitio. Los cuerpos y respuestas JSON no cambian. GetUnitDocumentNeighbors añade navegación autorizada entre documentos de la misma unidad. Consulte el [registro de cambios](/docs#changelog).

# Cliente Dart de Kombine Flex Portal

La versión **0.30.10** incluye **279 operaciones** del contrato OpenAPI adjunto. Extraiga el ZIP junto a su aplicación, añada la dependencia local y ejecute `dart pub get` o `flutter pub get`. La aplicación proporciona las credenciales del ejemplo.

```yaml
dependencies:
  kombine_flex_portal_client:
    path: ../Kombine.Flex.Portal.Client.Dart
```

```dart
import 'package:kombine_flex_portal_client/kombine_flex_portal_client.dart';

final client = PortalClient('https://api.team.kombine.technology/');
try {
  await client.login({'email': email, 'password': password});
  final result = await client.getBanks();
  print(result); // Synthetic examples only: do not log personal data.
} finally {
  client.close();
}
```

Los objetos son mapas con los nombres JSON exactos, no clases con campos tipados. int64 siempre usa `BigInt`, int32 usa `int` y las fechas son cadenas ISO. Utilice `encodeApiJson` y `decodeApiJson` para conservar los enteros y la diferencia entre null y campos ausentes. Consulte [OPERATIONS.md](OPERATIONS.md).

`login` conserva el token bearer; `clearSession()` lo elimina. Los métodos generados de inicio o renovación no actualizan la sesión automáticamente. Aplique el token renovado deliberadamente. Una respuesta tardía no restaura una sesión eliminada. El servidor siempre verifica identidad, tenant y permisos.

Capture `ApiException` y examine `status`, `code` y `headers`. Trate HTTP 400 como entrada inválida, 401 como problema de sesión, 403 como permiso insuficiente, 404 como recurso ausente y 409 como conflicto. Respete Retry-After para 429/503 cuando corresponda. No repita automáticamente una mutación cuyo resultado sea incierto. No registre credenciales ni cuerpos sensibles.

El plazo absoluto predeterminado es de 30 segundos, incluida la descarga, y el límite JSON es de 8 MiB; ambos son configurables. Cada método admite `cancel: completer.future`. La cancelación produce `ApiCancelledException`, el vencimiento `TimeoutException` y los datos inválidos `ApiProtocolException`. Cierre el cliente con `close()`; un transporte inyectado sigue perteneciendo a su aplicación.

Los archivos binarios usan `ApiDownload`: consuma `chunks` una vez y cierre en finally. Multipart usa `ApiUploadFile` con una fábrica de streams nueva y longitud exacta. Se requiere HTTPS salvo loopback local. No hay reintentos ni redirecciones automáticos. Flutter Web necesita CORS autorizado por el servidor y almacena las subidas en memoria; el transporte nativo permite streaming. Se probaron Dart 3.6.2 y 3.13.6 y precisión numérica en JavaScript, pero no dispositivos Flutter.

La [guía inglesa](README.md) documenta generación, pruebas y empaquetado. El ZIP incluye código, contrato, pruebas y las tres guías. El empaquetado no publica ni despliega nada. HTTP 202 de captura de cámara significa aceptada, no completada. Compruebe ConfirmCameraCapture explícitamente; no hay sondeo automático.

[Guía API](https://api.team.kombine.technology/docs/es) · [Cambios del contrato, en inglés](https://api.team.kombine.technology/docs#changelog) · [English](README.md) · [Dansk](README.da.md)

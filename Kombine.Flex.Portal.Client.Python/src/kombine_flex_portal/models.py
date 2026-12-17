"""Generated wire models. Dictionary keys match JSON; dates remain ISO 8601 strings."""
from __future__ import annotations
from typing import Any, TypedDict, Required

AccountDayCount = TypedDict('AccountDayCount', {
    'through': 'str | None',
    'entries': 'int',
}, total=False)

AccountDocumentResponse = TypedDict('AccountDocumentResponse', {
    'key': 'str | None',
    'docId': 'int | None',
    'lines': 'list[AccountEntryResponse] | None',
    'totals': 'list[AccountTotal] | None',
}, total=False)

AccountEntryResponse = TypedDict('AccountEntryResponse', {
    'kid': 'str | None',
    'locationKid': 'str | None',
    'unitKid': 'str | None',
    'userKid': 'str | None',
    'recordedAtUtc': 'str',
    'amountMinor': 'int',
    'currency': 'str | None',
    'description': 'str | None',
    'transactionType': 'str | None',
    'period': 'int',
    'reversed': 'bool',
    'reversalOfKid': 'str | None',
    'userName': 'str | None',
    'userNumber': 'str | None',
    'locationName': 'str | None',
    'unitName': 'str | None',
    'canReverse': 'bool',
    'locationIconKid': 'str | None',
    'unitIconKid': 'str | None',
    'documentKey': 'str | None',
    'documentId': 'int | None',
    'hasTag': 'bool',
    'isAnonymized': 'bool',
    'paymentKind': 'str | None',
    'reversalCandidate': 'bool',
}, total=False)

AccountEntryTagResponse = TypedDict('AccountEntryTagResponse', {
    'userKid': 'str | None',
    'tagKid': 'str | None',
    'number': 'str | None',
}, total=False)

AccountIconResponse = TypedDict('AccountIconResponse', {
    'currency': 'str | None',
    'iconKid': 'str | None',
}, total=False)

AccountLatestPurchaseDetails = TypedDict('AccountLatestPurchaseDetails', {
    'recordedAtUtc': 'str',
    'locationName': 'str | None',
    'locationIconKid': 'str | None',
    'unitName': 'str | None',
    'unitIconKid': 'str | None',
    'entryKid': 'str | None',
    'period': 'int | None',
}, total=False)

AccountLatestPurchaseResponse = TypedDict('AccountLatestPurchaseResponse', {
    'date': 'str | None',
    'timeZone': 'str | None',
    'purchase': 'AccountLatestPurchaseDetails',
}, total=False)

AccountResponse = TypedDict('AccountResponse', {
    'items': 'list[AccountEntryResponse] | None',
    'units': 'list[AccountUnitResponse] | None',
    'periods': 'list[int] | None',
    'totals': 'list[AccountTotal] | None',
    'from': 'str',
    'through': 'str | None',
    'timeZone': 'str | None',
    'period': 'int | None',
    'offset': 'int',
    'limit': 'int',
    'hasMore': 'bool',
    'revision': 'str | None',
    'dayCount': 'AccountDayCount',
    'selectionMetadataDeferred': 'bool',
    'previousPostingKid': 'str | None',
    'previousPostingPeriod': 'int | None',
    'reversalsPending': 'bool',
    'documents': 'list[AccountDocumentResponse] | None',
}, total=False)

AccountReversalStatusResponse = TypedDict('AccountReversalStatusResponse', {
    'kid': 'str | None',
    'reversed': 'bool',
    'canReverse': 'bool',
}, total=False)

AccountRevisionResponse = TypedDict('AccountRevisionResponse', {
    'revision': 'str | None',
}, total=False)

AccountTagStateResponse = TypedDict('AccountTagStateResponse', {
    'kid': 'str | None',
    'period': 'int',
    'state': 'str | None',
}, total=False)

AccountTotal = TypedDict('AccountTotal', {
    'currency': 'str | None',
    'entries': 'int',
    'amountMinor': 'int',
}, total=False)

AccountUnitResponse = TypedDict('AccountUnitResponse', {
    'locationKid': 'str | None',
    'unitKid': 'str | None',
    'locationName': 'str | None',
    'name': 'str | None',
}, total=False)

AcknowledgeErrorRequest = TypedDict('AcknowledgeErrorRequest', {
    'expectedRevision': Required['str | None'],
}, total=False)

ActivationLetterTemplateOption = TypedDict('ActivationLetterTemplateOption', {
    'id': 'str | None',
    'fileName': 'str | None',
}, total=False)

ActivationLetterTemplateOptions = TypedDict('ActivationLetterTemplateOptions', {
    'items': 'list[ActivationLetterTemplateOption] | None',
    'nextCursor': 'str | None',
}, total=False)

ActiveBankCountResponse = TypedDict('ActiveBankCountResponse', {
    'count': 'int',
    'iconKid': 'str | None',
}, total=False)

ActiveLocationCountResponse = TypedDict('ActiveLocationCountResponse', {
    'count': 'int',
    'iconKid': 'str | None',
}, total=False)

ActiveManagerStatisticsResponse = TypedDict('ActiveManagerStatisticsResponse', {
    'count': 'int',
    'measuredAtUtc': 'str',
    'refreshAfterSeconds': 'int',
    'activeWithinMinutes': 'int',
}, total=False)

ActiveUnitCountResponse = TypedDict('ActiveUnitCountResponse', {
    'count': 'int',
    'iconKid': 'str | None',
}, total=False)

AddResourceNoteRequest = TypedDict('AddResourceNoteRequest', {
    'text': Required['str | None'],
    'files': 'list[str] | None',
}, total=False)

ApplicationLoadHistoryResponse = TypedDict('ApplicationLoadHistoryResponse', {
    'fromUtc': 'str',
    'toUtc': 'str',
    'fetchedAtUtc': 'str',
    'refreshAfterSeconds': 'int',
    'cpuSeries': 'list[ApplicationLoadHistorySeries] | None',
    'memorySeries': 'list[ApplicationLoadHistorySeries] | None',
    'scope': 'str | None',
    'unavailableRegions': 'list[str] | None',
}, total=False)

ApplicationLoadHistorySeries = TypedDict('ApplicationLoadHistorySeries', {
    'points': 'list[HostingPoint] | None',
    'region': 'str | None',
}, total=False)

ApproveWallboardPairing = TypedDict('ApproveWallboardPairing', {
    'location': 'WallboardScanLocation',
}, total=False)

ArchiveEntry = TypedDict('ArchiveEntry', {
    'id': 'str | None',
    'committedAt': 'str',
    'createCount': 'int',
    'updateCount': 'int',
    'unchangedCount': 'int',
}, total=False)

AssistantLink = TypedDict('AssistantLink', {
    'kid': 'str | None',
    'path': 'str | None',
    'name': 'str | None',
    'bankKid': 'str | None',
    'iconKid': 'str | None',
}, total=False)

AssistantMessage = TypedDict('AssistantMessage', {
    'role': 'str | None',
    'content': 'str | None',
}, total=False)

AssistantRequest = TypedDict('AssistantRequest', {
    'question': Required['str'],
    'history': 'list[AssistantMessage] | None',
}, total=False)

AssistantResponse = TypedDict('AssistantResponse', {
    'answer': 'str | None',
    'operations': 'list[str] | None',
    'links': 'list[AssistantLink] | None',
}, total=False)

BankDirectoryItem = TypedDict('BankDirectoryItem', {
    'kid': 'str | None',
    'name': 'str | None',
    'iconKid': 'str | None',
    'enabled': 'bool',
    'deleted': 'bool | None',
    'deletedAt': 'str | None',
    'fields': 'dict[str, str | None] | None',
}, total=False)

BankDirectoryResponse = TypedDict('BankDirectoryResponse', {
    'items': 'list[BankDirectoryItem] | None',
    'nextCursor': 'str | None',
    'fields': 'list[str] | None',
    'canReadBankActivationCode': 'bool',
}, total=False)

BankDocumentItem = TypedDict('BankDocumentItem', {
    'kid': 'str | None',
    'locationKid': 'str | None',
    'unitKid': 'str | None',
    'locationName': 'str | None',
    'unitName': 'str | None',
    'unitType': 'int | None',
    'lastActivityUtc': 'str',
    'unitIconKid': 'str | None',
}, total=False)

BankDocumentPage = TypedDict('BankDocumentPage', {
    'items': 'list[BankDocumentItem] | None',
    'locations': 'list[BankLocationResponse] | None',
    'units': 'list[DocumentUnitOption] | None',
    'from': 'str',
    'through': 'str',
    'offset': 'int',
    'limit': 'int',
    'hasMore': 'bool',
}, total=False)

BankIconResponse = TypedDict('BankIconResponse', {
    'kid': 'str | None',
    'iconKid': 'str | None',
    'offline': 'bool | None',
    'status': 'int',
}, total=False)

BankIconsResponse = TypedDict('BankIconsResponse', {
    'items': 'list[BankIconResponse] | None',
}, total=False)

BankLocationResponse = TypedDict('BankLocationResponse', {
    'kid': 'str | None',
    'name': 'str | None',
    'iconKid': 'str | None',
}, total=False)

BankLocationStatusResponse = TypedDict('BankLocationStatusResponse', {
    'kid': 'str | None',
    'name': 'str | None',
    'enabled': 'bool',
    'deleted': 'bool | None',
    'deletedAt': 'str | None',
    'accessMask': 'str | None',
    'iconKid': 'str | None',
}, total=False)

BankLocationUnitStatus = TypedDict('BankLocationUnitStatus', {
    'state': 'str | None',
    'iconKid': 'str | None',
}, total=False)

BankNavigationResponse = TypedDict('BankNavigationResponse', {
    'kid': 'str | None',
    'name': 'str | None',
    'iconKid': 'str | None',
}, total=False)

BankNumberFormatsRequest = TypedDict('BankNumberFormatsRequest', {
    'formats': Required['list[list[ResidentNumberFormatPart]] | None'],
    'expectedRevision': Required['str | None'],
}, total=False)

BankNumberFormatsResponse = TypedDict('BankNumberFormatsResponse', {
    'bankKid': 'str | None',
    'formats': 'list[list[ResidentNumberFormatPart]] | None',
    'revision': 'str | None',
    'canWrite': 'bool',
}, total=False)

BankSettingResponse = TypedDict('BankSettingResponse', {
    'kid': 'str | None',
    'group': 'str | None',
    'setting': 'str | None',
    'value': 'str | None',
    'ms2000': 'int',
    'revision': 'str | None',
    'sync': 'int | None',
    'changedBy': 'UnitSettingEditorResponse',
}, total=False)

BankUserResponse = TypedDict('BankUserResponse', {
    'kid': 'str | None',
    'name': 'str | None',
    'number': 'str | None',
    'deletedAt': 'str | None',
    'locations': 'list[UserLocationResponse] | None',
    'tags': 'list[UserTagResponse] | None',
    'attributes': 'list[UserAttributeResponse] | None',
    'email': 'str | None',
    'sms': 'str | None',
    'address': 'str | None',
    'zip': 'str | None',
    'activationCode': 'str | None',
    'iconKid': 'str | None',
}, total=False)

BankUsersResponse = TypedDict('BankUsersResponse', {
    'items': 'list[BankUserResponse] | None',
    'previousCursor': 'str | None',
    'nextCursor': 'str | None',
    'scanLimitReached': 'bool',
    'canReadActivationCodes': 'bool',
}, total=False)

BookingCommand = TypedDict('BookingCommand', {
    'action': 'str | None',
}, total=False)

BookingResponse = TypedDict('BookingResponse', {
    'kid': 'str | None',
    'locationKid': 'str | None',
    'unitKid': 'str | None',
    'userKid': 'str | None',
    'startLocal': 'str | None',
    'endLocal': 'str | None',
    'weeklyMinute': 'int | None',
    'durationMinutes': 'int',
    'recordedAtUtc': 'str',
    'cancelled': 'bool',
    'synced': 'bool',
    'source': 'str | None',
    'userName': 'str | None',
    'userNumber': 'str | None',
    'locationName': 'str | None',
    'unitName': 'str | None',
    'canCancel': 'bool',
    'canRestore': 'bool',
    'unitIconKid': 'str | None',
}, total=False)

BookingRuleUnit = TypedDict('BookingRuleUnit', {
    'kid': 'str | None',
    'name': 'str | None',
}, total=False)

BookingUnitResponse = TypedDict('BookingUnitResponse', {
    'locationKid': 'str | None',
    'unitKid': 'str | None',
    'locationName': 'str | None',
    'name': 'str | None',
}, total=False)

BookingsResponse = TypedDict('BookingsResponse', {
    'items': 'list[BookingResponse] | None',
    'units': 'list[BookingUnitResponse] | None',
    'from': 'str',
    'through': 'str',
    'offset': 'int',
    'limit': 'int',
    'hasMore': 'bool',
}, total=False)

CameraAvailabilityResponse = TypedDict('CameraAvailabilityResponse', {
    'hasCaptures': 'bool',
    'isDegraded': 'bool',
    'canCapture': 'bool',
}, total=False)

CameraCaptureItem = TypedDict('CameraCaptureItem', {
    'id': 'str | None',
    'captureId': 'str | None',
    'resourceKid': 'str | None',
    'ownerKid': 'str | None',
    'fileName': 'str | None',
    'kind': 'str | None',
    'capturedAtUtc': 'str',
    'hasPreview': 'bool',
    'hasMotion': 'bool',
    'hasPlayback': 'bool',
    'bankName': 'str | None',
    'locationName': 'str | None',
    'unitName': 'str | None',
    'canMove': 'bool',
}, total=False)

CameraCapturePage = TypedDict('CameraCapturePage', {
    'items': 'list[CameraCaptureItem] | None',
    'nextCursor': 'str | None',
    'isDegraded': 'bool',
}, total=False)

CameraConfirmationRequest = TypedDict('CameraConfirmationRequest', {
    'uploadToken': 'str | None',
}, total=False)

CameraConfirmationResponse = TypedDict('CameraConfirmationResponse', {
    'confirmed': 'bool',
    'errorCode': 'str | None',
    'processingPercent': 'int | None',
}, total=False)

CameraMigrationRequest = TypedDict('CameraMigrationRequest', {
    'cursor': 'str | None',
    'expectedCaptureId': 'str | None',
}, total=False)

CameraMigrationResult = TypedDict('CameraMigrationResult', {
    'captureId': 'str | None',
    'complete': 'bool',
    'nextCursor': 'str | None',
}, total=False)

CameraPrepareRequest = TypedDict('CameraPrepareRequest', {
    'resourceKid': 'str | None',
    'kind': 'str | None',
    'originalFileName': 'str | None',
    'originalNameAvailable': 'bool',
    'capturedAtUtc': 'str',
    'mediaLength': 'int',
    'mediaSha256': 'str | None',
    'sensorData': 'Any',
    'motionLength': 'int | None',
    'motionSha256': 'str | None',
    'text': 'str | None',
    'noteAttachment': 'bool',
}, total=False)

CameraPrepareResponse = TypedDict('CameraPrepareResponse', {
    'uploadToken': 'str | None',
    'textBound': 'bool',
    'attachmentBound': 'bool',
}, total=False)

CameraResourceResponse = TypedDict('CameraResourceResponse', {
    'resourceKid': 'str | None',
    'name': 'str | None',
    'iconKid': 'str | None',
    'requiresProximityCheck': 'bool',
    'latitude': 'float | None',
    'longitude': 'float | None',
}, total=False)

CameraSaveResponse = TypedDict('CameraSaveResponse', {
    'captureId': 'str | None',
    'resourceKid': 'str | None',
}, total=False)

ChecklistItem = TypedDict('ChecklistItem', {
    'kid': 'str | None',
    'bankKid': 'str | None',
    'locationKid': 'str | None',
    'period': 'int',
    'isLatest': 'bool',
    'bankName': 'str | None',
    'locationName': 'str | None',
    'hardware': 'str | None',
    'periodDateUtc': 'str | None',
    'nextSettlementUtc': 'str | None',
    'lastRunUtc': 'str | None',
    'updatedAtUtc': 'str | None',
    'hidden': 'bool',
    'onChecklist': 'bool',
    'scheduleStatus': 'str | None',
    'processing': 'ChecklistProcessing',
}, total=False)

ChecklistPage = TypedDict('ChecklistPage', {
    'items': 'list[ChecklistItem] | None',
    'nextCursor': 'str | None',
    'readAtUtc': 'str',
}, total=False)

ChecklistProcessing = TypedDict('ChecklistProcessing', {
    'invoice': 'ChecklistStatus',
    'soapInvoice': 'ChecklistStatus',
    'soapCredit': 'ChecklistStatus',
    'easyPay': 'ChecklistStatus',
}, total=False)

ChecklistStatus = TypedDict('ChecklistStatus', {
    'code': 'int | None',
    'state': 'str | None',
}, total=False)

ControllerHoursValue = TypedDict('ControllerHoursValue', {
    'setting': 'str | None',
    'value': Required['int'],
    'expectedRevision': 'str | None',
}, total=False)

DatabaseAccessResponse = TypedDict('DatabaseAccessResponse', {
    'canWrite': 'bool | None',
    'checkedAtUtc': 'str',
}, total=False)

DatabaseLoadHistoryResponse = TypedDict('DatabaseLoadHistoryResponse', {
    'fromUtc': 'str',
    'toUtc': 'str',
    'fetchedAtUtc': 'str',
    'refreshAfterSeconds': 'int',
    'series': 'list[DatabaseLoadHistorySeries] | None',
    'cpuSeries': 'list[DatabaseLoadHistorySeries] | None',
}, total=False)

DatabaseLoadHistorySeries = TypedDict('DatabaseLoadHistorySeries', {
    'points': 'list[HostingPoint] | None',
    'region': 'str | None',
}, total=False)

DirectoryExportCountResponse = TypedDict('DirectoryExportCountResponse', {
    'count': 'int',
}, total=False)

DocumentCell = TypedDict('DocumentCell', {
    'value': 'float | None',
    'text': 'str | None',
    'isCalculated': 'bool',
}, total=False)

DocumentColumn = TypedDict('DocumentColumn', {
    'kind': 'str | None',
    'name': 'str | None',
    'localization': 'str | None',
    'color': 'str | None',
    'onlyNumericValues': 'bool',
    'iconKid': 'str | None',
}, total=False)

DocumentMeasurement = TypedDict('DocumentMeasurement', {
    'ms2000': 'int',
    'source': 'str | None',
    'fieldId': 'int',
    'field': 'str | None',
    'text': 'str | None',
}, total=False)

DocumentMeasurements = TypedDict('DocumentMeasurements', {
    'cycleKid': 'str | None',
    'unitKid': 'str | None',
    'finished': 'bool',
    'rows': 'list[DocumentMeasurement] | None',
}, total=False)

DocumentNeighbor = TypedDict('DocumentNeighbor', {
    'kid': 'str | None',
    'lastActivityUtc': 'str',
}, total=False)

DocumentNeighbors = TypedDict('DocumentNeighbors', {
    'previous': 'DocumentNeighbor',
    'next': 'DocumentNeighbor',
}, total=False)

DocumentTable = TypedDict('DocumentTable', {
    'cycleKid': 'str | None',
    'unitKid': 'str | None',
    'unitName': 'str | None',
    'finished': 'bool',
    'fromMs2000': 'int',
    'toMs2000': 'int',
    'columns': 'list[DocumentColumn] | None',
    'rows': 'list[DocumentTableRow] | None',
}, total=False)

DocumentTableRow = TypedDict('DocumentTableRow', {
    'ms2000': 'int',
    'cells': 'list[DocumentCell] | None',
}, total=False)

DocumentUnitOption = TypedDict('DocumentUnitOption', {
    'kid': 'str | None',
    'locationKid': 'str | None',
    'name': 'str | None',
    'unitType': 'int | None',
}, total=False)

EditResourceNoteRequest = TypedDict('EditResourceNoteRequest', {
    'text': Required['str | None'],
    'expectedMs2000': Required['int'],
    'files': 'list[str] | None',
}, total=False)

HostingBandwidth = TypedDict('HostingBandwidth', {
    'dateUtc': 'str',
    'bytes': 'str | None',
    'errorCode': 'str | None',
}, total=False)

HostingLogsResponse = TypedDict('HostingLogsResponse', {
    'environment': 'str | None',
    'application': 'str | None',
    'fetchedAtUtc': 'str',
    'lines': 'list[str] | None',
    'truncated': 'bool',
}, total=False)

HostingMetric = TypedDict('HostingMetric', {
    'name': 'str | None',
    'unit': 'str | None',
    'series': 'list[HostingSeries] | None',
    'errorCode': 'str | None',
}, total=False)

HostingMetricsResponse = TypedDict('HostingMetricsResponse', {
    'environment': 'str | None',
    'application': 'str | None',
    'fromUtc': 'str',
    'toUtc': 'str',
    'fetchedAtUtc': 'str',
    'refreshAfterSeconds': 'int',
    'metrics': 'list[HostingMetric] | None',
    'bandwidth': 'HostingBandwidth',
}, total=False)

HostingPoint = TypedDict('HostingPoint', {
    'timestampUtc': 'str',
    'value': 'float | None',
}, total=False)

HostingSeries = TypedDict('HostingSeries', {
    'component': 'str | None',
    'instance': 'str | None',
    'points': 'list[HostingPoint] | None',
}, total=False)

InstallerActivity = TypedDict('InstallerActivity', {
    'placeKid': 'str | None',
    'activeAtUtc': 'str',
}, total=False)

InstallerChangeHistoryResponse = TypedDict('InstallerChangeHistoryResponse', {
    'items': 'list[InstallerChangeItem] | None',
    'nextBeforeMs2000': 'int | None',
    'nextBeforeUnit': 'int | None',
}, total=False)

InstallerChangeItem = TypedDict('InstallerChangeItem', {
    'unitId': 'int',
    'setting': 'str | None',
    'changedUtc': 'str',
    'previous': 'str | None',
    'current': 'str | None',
    'targetKid': 'str | None',
    'settingGroup': 'str | None',
}, total=False)

InstallerChangesResponse = TypedDict('InstallerChangesResponse', {
    'items': 'list[InstallerFieldChange] | None',
    'nextAfter': 'int | None',
}, total=False)

InstallerDetailsResponse = TypedDict('InstallerDetailsResponse', {
    'installer': 'InstallerDirectoryItem',
    'canEditIcon': 'bool',
    'iconRevision': 'str | None',
    'availableIcons': 'list[str] | None',
}, total=False)

InstallerDirectoryItem = TypedDict('InstallerDirectoryItem', {
    'kid': 'str | None',
    'name': 'str | None',
    'email': 'str | None',
    'locations': 'list[InstallerLocationResponse] | None',
    'tags': 'list[InstallerTagResponse] | None',
    'deleted': 'bool',
    'deletedAt': 'str | None',
    'enabled': 'bool | None',
    'lastActiveAt': 'str | None',
    'lastActivePlaceKid': 'str | None',
    'markerRevision': 'str | None',
    'canEditMarkers': 'bool',
    'canAddTag': 'bool',
    'canRename': 'bool',
    'nameRevision': 'str | None',
    'activationCode': 'str | None',
    'iconKid': 'str | None',
}, total=False)

InstallerDirectoryResponse = TypedDict('InstallerDirectoryResponse', {
    'items': 'list[InstallerDirectoryItem] | None',
    'nextCursor': 'str | None',
}, total=False)

InstallerFieldChange = TypedDict('InstallerFieldChange', {
    'unitId': 'int',
    'setting': 'str | None',
    'count': 'int',
    'latestUtc': 'str',
}, total=False)

InstallerIconRequest = TypedDict('InstallerIconRequest', {
    'icon': Required['str | None'],
    'expectedRevision': Required['str | None'],
}, total=False)

InstallerIconResponse = TypedDict('InstallerIconResponse', {
    'kid': 'str | None',
    'iconRevision': 'str | None',
    'availableIcons': 'list[str] | None',
    'iconKid': 'str | None',
}, total=False)

InstallerLocationResponse = TypedDict('InstallerLocationResponse', {
    'kid': 'str | None',
    'state': 'str | None',
}, total=False)

InstallerMarkerRequest = TypedDict('InstallerMarkerRequest', {
    'action': Required['str | None'],
    'expectedRevision': Required['str | None'],
    'tagId': 'str | None',
    'name': 'str | None',
}, total=False)

InstallerMarkerResponse = TypedDict('InstallerMarkerResponse', {
    'installerKid': 'str | None',
    'markerRevision': 'str | None',
    'nameRevision': 'str | None',
}, total=False)

InstallerTagResponse = TypedDict('InstallerTagResponse', {
    'kid': 'str | None',
    'state': 'str | None',
}, total=False)

InstallerTagReviewResponse = TypedDict('InstallerTagReviewResponse', {
    'installerKid': 'str | None',
    'name': 'str | None',
    'iconKid': 'str | None',
    'tagKid': 'str | None',
    'lastUsedAt': 'str | None',
}, total=False)

LiveLogCard = TypedDict('LiveLogCard', {
    'server': 'str | None',
    'errorCode': 'str | None',
    'events': 'list[LiveLogEvent] | None',
}, total=False)

LiveLogEvent = TypedDict('LiveLogEvent', {
    'timestamp': 'str',
    'level': 'str | None',
    'message': 'str | None',
    'category': 'str | None',
    'statusCode': 'int | None',
    'elapsedMilliseconds': 'int | None',
    'bankId': 'int | None',
    'userIds': 'list[int] | None',
    'traceId': 'str | None',
    'question': 'str | None',
    'fields': 'dict[str, Any] | None',
}, total=False)

LiveLogsResponse = TypedDict('LiveLogsResponse', {
    'tenantKid': 'str | None',
    'fetchedAtUtc': 'str',
    'refreshAfterSeconds': 'int',
    'servers': 'list[LiveLogCard] | None',
}, total=False)

LocationBookingCalendarDayResponse = TypedDict('LocationBookingCalendarDayResponse', {
    'dayOfWeek': 'int',
    'slots': 'list[LocationBookingCalendarSlotResponse] | None',
    'date': 'str',
}, total=False)

LocationBookingCalendarGroup = TypedDict('LocationBookingCalendarGroup', {
    'units': 'list[LocationBookingCalendarUnit] | None',
    'status': 'str | None',
    'days': 'list[LocationBookingCalendarDayResponse] | None',
}, total=False)

LocationBookingCalendarSlotResponse = TypedDict('LocationBookingCalendarSlotResponse', {
    'startMinute': 'int',
    'durationMinutes': 'int',
    'type': 'int',
}, total=False)

LocationBookingCalendarUnit = TypedDict('LocationBookingCalendarUnit', {
    'kid': 'str | None',
    'name': 'str | None',
}, total=False)

LocationBookingCalendarsResponse = TypedDict('LocationBookingCalendarsResponse', {
    'locationKid': 'str | None',
    'groups': 'list[LocationBookingCalendarGroup] | None',
    'timeZone': 'str | None',
    'from': 'str',
    'days': 'int',
}, total=False)

LocationBookingRule = TypedDict('LocationBookingRule', {
    'code': 'str | None',
    'text': 'str | None',
    'warning': 'bool',
    'parts': 'list[LocationBookingRulePart] | None',
}, total=False)

LocationBookingRuleGroup = TypedDict('LocationBookingRuleGroup', {
    'name': 'str | None',
    'units': 'list[BookingRuleUnit] | None',
    'rules': 'list[LocationBookingRule] | None',
    'common': 'bool',
    'help': 'str | None',
}, total=False)

LocationBookingRulePart = TypedDict('LocationBookingRulePart', {
    'text': 'str | None',
    'isValue': 'bool',
}, total=False)

LocationBookingRulesResponse = TypedDict('LocationBookingRulesResponse', {
    'locationKid': 'str | None',
    'calculatedAt': 'str',
    'groups': 'list[LocationBookingRuleGroup] | None',
}, total=False)

LocationCountResponse = TypedDict('LocationCountResponse', {
    'count': 'int',
}, total=False)

LocationCreationRequest = TypedDict('LocationCreationRequest', {
    'requestId': Required['str'],
}, total=False)

LocationCreationResponse = TypedDict('LocationCreationResponse', {
    'requestId': 'str',
    'state': 'str | None',
    'locationKid': 'str | None',
    'name': 'str | None',
}, total=False)

LocationDirectoryItem = TypedDict('LocationDirectoryItem', {
    'kid': 'str | None',
    'bankKid': 'str | None',
    'bankName': 'str | None',
    'name': 'str | None',
    'vismaCustNo': 'str | None',
    'bankActivationCode': 'str | None',
    'locationActivationCode': 'str | None',
    'enabled': 'bool',
    'deleted': 'bool | None',
    'deletedAt': 'str | None',
    'address': 'str | None',
    'zip': 'str | None',
    'longitude': 'float | None',
    'latitude': 'float | None',
    'teltonikaSms': 'str | None',
    'alternativeBankName': 'str | None',
    'mask': 'str | None',
    'timeZone': 'str | None',
    'online': 'bool | None',
    'lastContactAt': 'str | None',
    'vismaCrAcNo': 'str | None',
    'vismaInvoiceVersion': 'str | None',
    'vismaOrdre': 'str | None',
    'vismaPNTurnover': 'str | None',
    'vismaPNSettlement': 'str | None',
    'vismaSettlement': 'str | None',
    'vismaVAT': 'str | None',
    'vismaServiceKey': 'str | None',
    'vismaStart': 'str | None',
    'vismaNote': 'str | None',
    'hiddenNote': 'str | None',
    'vismaGuaranteeMonth': 'str | None',
    'vismaGuaranteeUnder': 'str | None',
    'vismaGuarantee': 'str | None',
    'vismaGuaranteeCustomer': 'str | None',
    'vismaGuaranteeOver': 'str | None',
    'gift': 'str | None',
    'giftBegin': 'str | None',
    'giftEnd': 'str | None',
    'giftSplit': 'str | None',
    'giftPN': 'str | None',
    'soapEnd': 'str | None',
    'iconKid': 'str | None',
    'bankIconKid': 'str | None',
    'unitIcons': 'list[LocationDirectoryUnitIcon] | None',
    'bankStatus': 'BankLocationUnitStatus',
}, total=False)

LocationDirectoryResponse = TypedDict('LocationDirectoryResponse', {
    'items': 'list[LocationDirectoryItem] | None',
    'nextCursor': 'str | None',
    'hasAllBanksAccess': 'bool',
    'fields': 'list[str] | None',
}, total=False)

LocationDirectoryUnitIcon = TypedDict('LocationDirectoryUnitIcon', {
    'kid': 'str | None',
    'name': 'str | None',
    'iconKid': 'str | None',
    'bankStatus': 'BankLocationUnitStatus',
}, total=False)

LocationIconResponse = TypedDict('LocationIconResponse', {
    'kid': 'str | None',
    'iconKid': 'str | None',
    'offline': 'bool | None',
    'status': 'int',
}, total=False)

LocationIconsResponse = TypedDict('LocationIconsResponse', {
    'items': 'list[LocationIconResponse] | None',
}, total=False)

LocationNameRequest = TypedDict('LocationNameRequest', {
    'name': Required['str | None'],
    'expectedRevision': Required['str | None'],
}, total=False)

LocationNameValue = TypedDict('LocationNameValue', {
    'name': 'str | None',
    'revision': 'str | None',
}, total=False)

LocationNumberMaskRequest = TypedDict('LocationNumberMaskRequest', {
    'mask': Required['str | None'],
    'expectedRevision': Required['str | None'],
}, total=False)

LocationNumberMaskResponse = TypedDict('LocationNumberMaskResponse', {
    'locationKid': 'str | None',
    'mask': 'str | None',
    'revision': 'str | None',
    'canWrite': 'bool',
}, total=False)

LocationOpeningHoursResponse = TypedDict('LocationOpeningHoursResponse', {
    'locationKid': 'str | None',
    'timeZone': 'str | None',
    'calculatedAt': 'str',
    'groups': 'list[OpeningHoursGroup] | None',
}, total=False)

LocationReservationHistoryItem = TypedDict('LocationReservationHistoryItem', {
    'unitKid': 'str | None',
    'startMinute': 'int',
    'durationMinutes': 'int',
    'revision': 'int',
    'cancelled': 'bool',
    'userNumber': 'str | None',
    'userName': 'str | None',
    'userKid': 'str | None',
}, total=False)

LocationReservationHistoryResponse = TypedDict('LocationReservationHistoryResponse', {
    'locationKid': 'str | None',
    'from': 'str',
    'days': 'int',
    'items': 'list[LocationReservationHistoryItem] | None',
}, total=False)

LocationReservationResponse = TypedDict('LocationReservationResponse', {
    'unitKid': 'str | None',
    'startMinute': 'int',
    'durationMinutes': 'int',
    'userNumber': 'str | None',
    'userName': 'str | None',
    'userKid': 'str | None',
    'revision': 'int',
}, total=False)

LocationReservationsResponse = TypedDict('LocationReservationsResponse', {
    'locationKid': 'str | None',
    'from': 'str',
    'days': 'int',
    'items': 'list[LocationReservationResponse] | None',
}, total=False)

LocationUnitsResponse = TypedDict('LocationUnitsResponse', {
    'location': 'BankLocationResponse',
    'items': 'list[UnitOverviewResponse] | None',
}, total=False)

LocationWeatherCurrent = TypedDict('LocationWeatherCurrent', {
    'observedAtUtc': 'str',
    'retrievedAtUtc': 'str',
    'temperatureCelsius': 'float',
    'apparentTemperatureCelsius': 'float | None',
    'windSpeedMetresPerSecond': 'float | None',
    'precipitationMillimetres': 'float | None',
    'relativeHumidityPercent': 'float | None',
    'weatherCode': 'int | None',
    'isDay': 'bool | None',
}, total=False)

LocationWeatherResponse = TypedDict('LocationWeatherResponse', {
    'locationKid': 'str | None',
    'status': 'str | None',
    'address': 'str | None',
    'zip': 'str | None',
    'positionSource': 'str | None',
    'current': 'LocationWeatherCurrent | None',
}, total=False)

ManagerCreationResponse = TypedDict('ManagerCreationResponse', {
    'kid': 'str | None',
}, total=False)

ManagerDirectoryItem = TypedDict('ManagerDirectoryItem', {
    'kid': 'str | None',
    'name': 'str | None',
    'email': 'str | None',
    'resourceGrants': 'list[ManagerResourceGrantResponse] | None',
    'tabs': 'list[ManagerTabResponse] | None',
    'iconKid': 'str | None',
    'gravatarUrl': 'str | None',
    'organisation': 'str | None',
    'enabled': 'bool | None',
    'deleted': 'bool',
    'deletedAt': 'str | None',
    'lastActiveAt': 'str | None',
    'operationPermissions': 'list[ManagerOperationPermissionResponse] | None',
    'retentionDays': 'int',
    'activationCodePdfTemplate': 'str | None',
    'isCurrentManager': 'bool',
    'canEditPermissions': 'bool',
    'canEditTabs': 'bool',
    'canEditProfile': 'bool',
    'profileRevision': 'str | None',
    'tabsRevision': 'str | None',
    'kidsRevision': 'str | None',
    'canEditKids': 'bool',
    'availableTabs': 'list[ManagerTabResponse] | None',
    'availableIcons': 'list[str] | None',
}, total=False)

ManagerDirectoryResponse = TypedDict('ManagerDirectoryResponse', {
    'items': 'list[ManagerDirectoryItem] | None',
    'nextCursor': 'str | None',
}, total=False)

ManagerEmailMatch = TypedDict('ManagerEmailMatch', {
    'kid': 'str | None',
    'name': 'str | None',
    'iconKid': 'str | None',
    'gravatarUrl': 'str | None',
}, total=False)

ManagerForgotPasswordRequest = TypedDict('ManagerForgotPasswordRequest', {
    'email': Required['str'],
    'language': 'str | None',
}, total=False)

ManagerInvitationRequest = TypedDict('ManagerInvitationRequest', {
    'expectedRevision': Required['str'],
    'language': 'str | None',
}, total=False)

ManagerInvitationResponse = TypedDict('ManagerInvitationResponse', {
    'code': 'str | None',
}, total=False)

ManagerKidChangeRequest = TypedDict('ManagerKidChangeRequest', {
    'resourceKid': Required['str | None'],
    'enabled': 'bool | None',
    'expectedRevision': Required['str | None'],
}, total=False)

ManagerKidChangeResponse = TypedDict('ManagerKidChangeResponse', {
    'resourceGrants': 'list[ManagerResourceGrantResponse] | None',
    'kidsRevision': 'str | None',
    'canEditKids': 'bool',
}, total=False)

ManagerLoginErrorResponse = TypedDict('ManagerLoginErrorResponse', {
    'code': 'str | None',
}, total=False)

ManagerLoginRequest = TypedDict('ManagerLoginRequest', {
    'email': 'str | None',
    'password': 'str | None',
    'kid': 'str | None',
    'apiKey': 'str | None',
}, total=False)

ManagerOperationPermissionResponse = TypedDict('ManagerOperationPermissionResponse', {
    'resource': 'str | None',
    'level': 'str | None',
    'canRead': 'bool',
    'canWrite': 'bool',
    'canCreate': 'bool',
    'flags': 'int | None',
    'canDelete': 'bool',
    'canRenameExternalId': 'bool',
    'canRename': 'bool',
}, total=False)

ManagerPasswordResetResponse = TypedDict('ManagerPasswordResetResponse', {
    'code': 'str | None',
}, total=False)

ManagerPermissionChangeRequest = TypedDict('ManagerPermissionChangeRequest', {
    'flag': 'int | None',
    'enabled': 'bool | None',
    'expectedFlags': Required['int | None'],
}, total=False)

ManagerPermissionRoleRequest = TypedDict('ManagerPermissionRoleRequest', {
    'role': Required['str | None'],
    'expectedFlags': Required['dict[str, int | None] | None'],
    'expectedTabsRevision': 'str | None',
    'expectedKidsRevision': 'str | None',
}, total=False)

ManagerPermissionRoleResponse = TypedDict('ManagerPermissionRoleResponse', {
    'role': 'str | None',
    'operationPermissions': 'list[ManagerOperationPermissionResponse] | None',
    'canEditPermissions': 'bool',
    'tabs': 'list[ManagerTabResponse] | None',
    'tabsRevision': 'str | None',
    'canEditTabs': 'bool',
    'resourceGrants': 'list[ManagerResourceGrantResponse] | None',
    'kidsRevision': 'str | None',
    'canEditKids': 'bool',
}, total=False)

ManagerProfileChangeRequest = TypedDict('ManagerProfileChangeRequest', {
    'value': Required['Any'],
    'expectedRevision': Required['str | None'],
}, total=False)

ManagerProfileChangeResponse = TypedDict('ManagerProfileChangeResponse', {
    'field': Required['str | None'],
    'name': Required['str | None'],
    'organisation': Required['str | None'],
    'email': Required['str | None'],
    'iconKid': Required['str | None'],
    'gravatarUrl': 'str | None',
    'availableIcons': 'list[str] | None',
    'enabled': 'bool | None',
    'deleted': 'bool',
    'deletedMs2000': 'int',
    'deletedAt': 'str | None',
    'retentionDays': 'int',
    'activationCodePdfTemplate': 'str | None',
    'profileRevision': Required['str | None'],
    'canEditProfile': 'bool',
}, total=False)

ManagerProfileResponse = TypedDict('ManagerProfileResponse', {
    'kid': 'str | None',
    'name': 'str | None',
    'tabs': 'list[int] | None',
    'hasBankAccess': 'bool',
    'wallboardDisplayId': 'str | None',
    'iconKid': 'str | None',
    'databaseAccess': 'DatabaseAccessResponse',
    'navigationBanks': 'list[BankNavigationResponse] | None',
    'organisation': 'str | None',
    'gravatarUrl': 'str | None',
    'retentionDays': 'int',
    'themeMode': 'EThemeMode',
    'iconSet': 'str | None',
    'language': 'int | None',
    'dateFormat': 'str | None',
    'numberFormat': 'str | None',
    'lineSpacing': 'float',
    'portalMaxOpenBanks': 'int | None',
    'tabDetails': 'list[ManagerTabResponse] | None',
    'resourceGrants': 'list[ManagerResourceGrantResponse] | None',
    'operationPermissions': 'list[ManagerOperationPermissionResponse] | None',
}, total=False)

ManagerResetPasswordRequest = TypedDict('ManagerResetPasswordRequest', {
    'token': Required['str'],
    'password': Required['str'],
    'confirmPassword': Required['str'],
}, total=False)

ManagerResourceGrantResponse = TypedDict('ManagerResourceGrantResponse', {
    'kid': 'str | None',
    'scope': 'str | None',
}, total=False)

ManagerSessionResponse = TypedDict('ManagerSessionResponse', {
    'accessToken': 'str | None',
    'expiresIn': 'int',
    'tokenType': 'str | None',
}, total=False)

ManagerSignUpConfirmation = TypedDict('ManagerSignUpConfirmation', {
    'token': 'str | None',
}, total=False)

ManagerSignUpRequest = TypedDict('ManagerSignUpRequest', {
    'email': 'str | None',
    'name': 'str | None',
    'organisation': 'str | None',
    'password': 'str | None',
    'confirmPassword': 'str | None',
    'language': 'str | None',
}, total=False)

ManagerTabChangeRequest = TypedDict('ManagerTabChangeRequest', {
    'enabled': 'bool | None',
    'expectedRevision': Required['str | None'],
}, total=False)

ManagerTabChangeResponse = TypedDict('ManagerTabChangeResponse', {
    'tabs': 'list[ManagerTabResponse] | None',
    'tabsRevision': 'str | None',
    'canEditTabs': 'bool',
    'canEditPermissions': 'bool',
}, total=False)

ManagerTabResponse = TypedDict('ManagerTabResponse', {
    'id': 'int',
    'name': 'str | None',
    'iconKid': 'str | None',
}, total=False)

ManagerThemeRequest = TypedDict('ManagerThemeRequest', {
    'themeMode': Required['EThemeMode'],
}, total=False)

ManagerThemeResponse = TypedDict('ManagerThemeResponse', {
    'themeMode': 'EThemeMode',
}, total=False)

MoveCameraCaptureRequest = TypedDict('MoveCameraCaptureRequest', {
    'id': 'str | None',
    'fromResourceKid': 'str | None',
    'toResourceKid': 'str | None',
}, total=False)

MovePublicWallboardPageRequest = TypedDict('MovePublicWallboardPageRequest', {
    'revision': 'str | None',
    'publicRevision': 'str | None',
    'pageIndex': Required['int'],
    'targetPageIndex': Required['int'],
    'targetDisplayId': 'str | None',
    'portrait': 'bool',
    'toPublic': 'bool',
    'sourceDisplayId': 'str | None',
}, total=False)

MovePublicWallboardPageResponse = TypedDict('MovePublicWallboardPageResponse', {
    'personal': 'PersonalWallboardsResponse',
    'public': 'PublicWallboardEditorResponse',
}, total=False)

NearestLocationItem = TypedDict('NearestLocationItem', {
    'kid': 'str | None',
    'name': 'str | None',
    'bankName': 'str | None',
    'iconKid': 'str | None',
    'distanceMeters': 'float',
}, total=False)

ObjectAddressResponse = TypedDict('ObjectAddressResponse', {
    'kid': 'str | None',
    'address': 'str | None',
    'zip': 'str | None',
    'latitude': 'int | None',
    'longitude': 'int | None',
    'autoLatitudeLongitude': 'int | None',
    'revision': 'str | None',
    'outcome': 'str | None',
    'canWrite': 'bool',
}, total=False)

ObjectAddressRevisionRequest = TypedDict('ObjectAddressRevisionRequest', {
    'expectedRevision': Required['str | None'],
}, total=False)

OpeningHoursGroup = TypedDict('OpeningHoursGroup', {
    'units': 'list[OpeningHoursUnit] | None',
    'weekly': 'list[OpeningHoursLine] | None',
    'exceptions': 'list[OpeningHoursLine] | None',
    'isOpenNow': 'bool | None',
    'nextChange': 'str | None',
}, total=False)

OpeningHoursLine = TypedDict('OpeningHoursLine', {
    'label': 'str | None',
    'status': 'str | None',
    'opens': 'str | None',
    'closes': 'str | None',
    'closesNextDay': 'bool',
    'daysOfWeek': 'list[int] | None',
    'date': 'str | None',
}, total=False)

OpeningHoursUnit = TypedDict('OpeningHoursUnit', {
    'kid': 'str | None',
    'name': 'str | None',
}, total=False)

OutOfOrderItem = TypedDict('OutOfOrderItem', {
    'kid': 'str | None',
    'bankKid': 'str | None',
    'locationKid': 'str | None',
    'bankName': 'str | None',
    'locationName': 'str | None',
    'unitName': 'str | None',
    'unitType': 'int',
    'outOfOrder': 'int',
    'status': 'str | None',
    'statusLabel': 'str | None',
    'timestampUtc': 'str',
    'changedBy': 'UnitSettingEditorResponse',
    'revision': 'str | None',
    'canRestore': 'bool',
}, total=False)

OutOfOrderPage = TypedDict('OutOfOrderPage', {
    'items': 'list[OutOfOrderItem] | None',
    'nextCursor': 'str | None',
    'refreshAfterSeconds': 'int',
}, total=False)

OutOfOrderRestoreRequest = TypedDict('OutOfOrderRestoreRequest', {
    'expectedRevision': Required['str | None'],
}, total=False)

OutOfOrderRestoreResponse = TypedDict('OutOfOrderRestoreResponse', {
    'kid': 'str | None',
    'outOfOrder': 'int',
    'status': 'str | None',
    'timestampUtc': 'str',
    'revision': 'str | None',
    'sync': 'int | None',
}, total=False)

PeopleDirectoryCount = TypedDict('PeopleDirectoryCount', {
    'count': 'int',
    'iconKid': 'str | None',
}, total=False)

PersonalAccountResult = TypedDict('PersonalAccountResult', {
    'code': 'str | None',
}, total=False)

PersonalApiKeyRequest = TypedDict('PersonalApiKeyRequest', {
    'revision': Required['str | None'],
}, total=False)

PersonalApiKeyResponse = TypedDict('PersonalApiKeyResponse', {
    'apiKey': 'str | None',
    'details': 'PersonalManagerApiKey',
}, total=False)

PersonalEmailConfirmation = TypedDict('PersonalEmailConfirmation', {
    'token': Required['str | None'],
}, total=False)

PersonalEmailRequest = TypedDict('PersonalEmailRequest', {
    'email': Required['str | None'],
    'currentPassword': Required['str | None'],
    'language': 'str | None',
}, total=False)

PersonalManagerApiKey = TypedDict('PersonalManagerApiKey', {
    'hasApiKey': 'bool',
    'revision': 'str | None',
}, total=False)

PersonalManagerProfile = TypedDict('PersonalManagerProfile', {
    'kid': 'str | None',
    'name': 'str | None',
    'organisation': 'str | None',
    'iconKid': 'str | None',
    'email': 'str | None',
    'emailVerified': 'bool',
    'themeMode': 'EThemeMode',
    'revision': 'str | None',
    'availableIcons': 'list[str] | None',
    'retentionDays': 'int',
    'iconSet': 'str | None',
    'language': 'int | None',
    'dateFormat': 'str | None',
    'numberFormat': 'str | None',
    'lineSpacing': 'float',
    'portalMaxOpenBanks': 'int | None',
    'activationCodePdfTemplate': 'str | None',
}, total=False)

PersonalManagerTab = TypedDict('PersonalManagerTab', {
    'id': 'int',
    'name': 'str | None',
}, total=False)

PersonalManagerTabs = TypedDict('PersonalManagerTabs', {
    'kid': 'str | None',
    'tabs': 'list[PersonalManagerTab] | None',
    'availableTabs': 'list[PersonalManagerTab] | None',
    'revision': 'str | None',
    'canEdit': 'bool',
}, total=False)

PersonalPasswordRequest = TypedDict('PersonalPasswordRequest', {
    'currentPassword': Required['str | None'],
    'password': Required['str | None'],
    'confirmPassword': Required['str | None'],
    'language': 'str | None',
}, total=False)

PersonalProfileRequest = TypedDict('PersonalProfileRequest', {
    'revision': Required['str | None'],
    'value': Required['Any'],
}, total=False)

PersonalTabRequest = TypedDict('PersonalTabRequest', {
    'revision': Required['str | None'],
    'enabled': Required['bool'],
}, total=False)

PersonalWallboardRequest = TypedDict('PersonalWallboardRequest', {
    'displayId': Required['str | None'],
    'targetDisplayId': 'str | None',
}, total=False)

PersonalWallboardsResponse = TypedDict('PersonalWallboardsResponse', {
    'wallboards': 'list[Wallboard] | None',
    'revision': 'str | None',
    'storageUsedCharacters': 'int',
    'storageLimitCharacters': 'int',
    'portalWallboard': 'Wallboard',
    'portalStorageUsedCharacters': 'int',
    'portalStorageLimitCharacters': 'int',
    'dateFormat': 'str | None',
}, total=False)

PlexQueueResponse = TypedDict('PlexQueueResponse', {
    'reference': 'str | None',
    'title': 'str | None',
    'count': 'int',
}, total=False)

PlexSearchItem = TypedDict('PlexSearchItem', {
    'reference': 'str | None',
    'title': 'str | None',
    'kind': 'str | None',
}, total=False)

PlexSearchResponse = TypedDict('PlexSearchResponse', {
    'items': 'list[PlexSearchItem] | None',
}, total=False)

PlexStartResponse = TypedDict('PlexStartResponse', {
    'ticket': 'str | None',
}, total=False)

PortalWallboardViewResponse = TypedDict('PortalWallboardViewResponse', {
    'portalWallboard': 'Wallboard',
    'revision': 'str | None',
    'dateFormat': 'str | None',
}, total=False)

ProblemDetails = TypedDict('ProblemDetails', {
    'type': 'str | None',
    'title': 'str | None',
    'status': 'int | None',
    'detail': 'str | None',
    'instance': 'str | None',
}, total=False)

PublicWallboardEditorResponse = TypedDict('PublicWallboardEditorResponse', {
    'wallboard': 'Wallboard',
    'revision': 'str | None',
    'storageUsedCharacters': 'int',
    'storageLimitCharacters': 'int',
}, total=False)

RedeemWallboardPairing = TypedDict('RedeemWallboardPairing', {
    'deviceCode': 'str | None',
}, total=False)

ResidentImportArchiveDraft = TypedDict('ResidentImportArchiveDraft', {
    'savedAt': 'str',
    'source': 'ResidentImportArchiveSource',
}, total=False)

ResidentImportArchiveSource = TypedDict('ResidentImportArchiveSource', {
    'text': 'str | None',
    'mapping': 'list[str] | None',
    'hasHeader': 'bool | None',
}, total=False)

ResidentImportChange = TypedDict('ResidentImportChange', {
    'field': 'str | None',
    'before': 'str | None',
    'after': 'str | None',
}, total=False)

ResidentImportHistoryPage = TypedDict('ResidentImportHistoryPage', {
    'items': 'list[ArchiveEntry] | None',
    'nextBefore': 'str | None',
}, total=False)

ResidentImportHistorySource = TypedDict('ResidentImportHistorySource', {
    'id': 'str | None',
    'committedAt': 'str',
    'createCount': 'int',
    'updateCount': 'int',
    'unchangedCount': 'int',
    'source': 'ResidentImportArchiveSource',
}, total=False)

ResidentImportLocationIcon = TypedDict('ResidentImportLocationIcon', {
    'name': 'str | None',
    'iconKid': 'str | None',
    'darkIconKid': 'str | None',
    'state': 'str | None',
}, total=False)

ResidentImportPreviewRow = TypedDict('ResidentImportPreviewRow', {
    'line': 'int',
    'number': 'str | None',
    'action': 'str | None',
    'code': 'str | None',
    'changes': 'list[ResidentImportChange] | None',
    'locationIcons': 'list[ResidentImportLocationIcon] | None',
    'removedLocationIcons': 'list[ResidentImportLocationIcon] | None',
}, total=False)

ResidentImportRequest = TypedDict('ResidentImportRequest', {
    'rows': 'list[ResidentImportRow] | None',
    'previewToken': 'str | None',
    'source': 'ResidentImportArchiveSource',
}, total=False)

ResidentImportResult = TypedDict('ResidentImportResult', {
    'rows': 'list[ResidentImportPreviewRow] | None',
    'createCount': 'int',
    'updateCount': 'int',
    'unchangedCount': 'int',
    'errorCount': 'int',
    'previewToken': 'str | None',
    'archiveStatus': 'str | None',
}, total=False)

ResidentImportRow = TypedDict('ResidentImportRow', {
    'line': 'int',
    'number': 'str | None',
    'fields': 'dict[str, str] | None',
}, total=False)

ResidentNumberFormatPart = TypedDict('ResidentNumberFormatPart', {
    'length': 'int',
    'minimum': 'str | None',
    'maximum': 'str | None',
    'step': 'int',
}, total=False)

ResidentNumberMismatch = TypedDict('ResidentNumberMismatch', {
    'kid': 'str | None',
    'number': 'str | None',
    'name': 'str | None',
}, total=False)

ResidentNumberMismatchPage = TypedDict('ResidentNumberMismatchPage', {
    'revision': 'str | None',
    'total': 'int',
    'items': 'list[ResidentNumberMismatch] | None',
}, total=False)

ResourceNote = TypedDict('ResourceNote', {
    'ms2000': 'int',
    'author': 'str | None',
    'text': 'str | None',
    'authorIconKid': 'str | None',
    'media': 'str | None',
    'noteId': 'int | None',
    'canEdit': 'bool',
    'files': 'list[str] | None',
    'scopeName': 'str | None',
    'scopeKid': 'str | None',
}, total=False)

ResourceNotesPage = TypedDict('ResourceNotesPage', {
    'items': 'list[ResourceNote] | None',
    'nextBefore': 'int | None',
    'canWrite': 'bool',
    'canAttach': 'bool',
    'nextLocation': 'int | None',
    'nextUnit': 'int | None',
}, total=False)

ResourceSettingsResponse = TypedDict('ResourceSettingsResponse', {
    'kid': 'str | None',
    'location': 'BankLocationResponse',
    'groups': 'list[str] | None',
    'group': 'str | None',
    'items': 'list[UnitGroupFieldResponse] | None',
}, total=False)

ResumeWallboardSession = TypedDict('ResumeWallboardSession', {
    'challenge': 'str | None',
    'signature': 'str | None',
}, total=False)

SavePersonalWallboardsRequest = TypedDict('SavePersonalWallboardsRequest', {
    'revision': 'str | None',
    'wallboards': Required['Any'],
    'portalWallboard': 'Any',
}, total=False)

SavePublicWallboardRequest = TypedDict('SavePublicWallboardRequest', {
    'revision': 'str | None',
    'wallboard': Required['Any'],
}, total=False)

SearchResult = TypedDict('SearchResult', {
    'kid': 'str | None',
    'kind': 'str | None',
    'name': 'str | None',
    'zip': 'str | None',
    'matchedSetting': 'str | None',
    'matchedValue': 'str | None',
    'isContext': 'bool',
    'number': 'str | None',
    'bankKid': 'str | None',
    'iconKid': 'str | None',
}, total=False)

SearchResults = TypedDict('SearchResults', {
    'items': 'list[SearchResult] | None',
    'hasMore': 'bool',
}, total=False)

ServiceApiKeyRequest = TypedDict('ServiceApiKeyRequest', {
    'expectedRevision': Required['str | None'],
}, total=False)

ServiceApiKeyResponse = TypedDict('ServiceApiKeyResponse', {
    'apiKey': 'str | None',
    'details': 'ServiceDetailsResponse',
}, total=False)

ServiceDetailsResponse = TypedDict('ServiceDetailsResponse', {
    'service': 'ServiceDirectoryItem',
    'hasApiKeyHash': 'bool',
    'apiKeyHash': 'str | None',
    'canEdit': 'bool',
    'profileRevision': 'str | None',
    'availableIcons': 'list[str] | None',
}, total=False)

ServiceDirectoryItem = TypedDict('ServiceDirectoryItem', {
    'kid': 'str | None',
    'identity': 'str | None',
    'name': 'str | None',
    'iconName': 'str | None',
    'iconKid': 'str | None',
}, total=False)

ServiceDirectoryResponse = TypedDict('ServiceDirectoryResponse', {
    'items': 'list[ServiceDirectoryItem] | None',
    'nextCursor': 'str | None',
}, total=False)

ServiceProfileRequest = TypedDict('ServiceProfileRequest', {
    'value': Required['str | None'],
    'expectedRevision': Required['str | None'],
}, total=False)

SetObjectCoordinateProvenanceRequest = TypedDict('SetObjectCoordinateProvenanceRequest', {
    'value': Required['int'],
    'expectedRevision': Required['str | None'],
}, total=False)

SetObjectCoordinatesRequest = TypedDict('SetObjectCoordinatesRequest', {
    'latitude': Required['int'],
    'longitude': Required['int'],
    'expectedRevision': Required['str | None'],
}, total=False)

SettingNavigationResponse = TypedDict('SettingNavigationResponse', {
    'bank': 'list[str] | None',
    'location': 'list[str] | None',
    'units': 'dict[str, list[str]] | None',
    'unitStates': 'dict[str, list[str]] | None',
    'controller': 'list[str] | None',
    'controllerStates': 'list[str] | None',
}, total=False)

SettlementDetailResponse = TypedDict('SettlementDetailResponse', {
    'kid': 'str | None',
    'period': 'int',
    'sourceEntries': 'int',
    'includedEntries': 'int',
    'groups': 'list[SettlementGroupResponse] | None',
    'formats': 'list[str] | None',
}, total=False)

SettlementGroupResponse = TypedDict('SettlementGroupResponse', {
    'group': 'str | None',
    'currency': 'str | None',
    'entries': 'int',
    'amountMinor': 'int',
}, total=False)

SettlementHistoryResponse = TypedDict('SettlementHistoryResponse', {
    'kid': 'str | None',
    'nextSettlement': 'str | None',
    'periods': 'list[SettlementPeriodResponse] | None',
    'nextBeforePeriod': 'int | None',
}, total=False)

SettlementPeriodResponse = TypedDict('SettlementPeriodResponse', {
    'period': 'int',
    'settlementDate': 'str | None',
    'settlementRun': 'str | None',
    'firstTransaction': 'str | None',
    'lastTransaction': 'str | None',
    'amountMinor': 'int | None',
    'transactionCount': 'int | None',
}, total=False)

StartWallboardPairing = TypedDict('StartWallboardPairing', {
    'displayId': 'str | None',
    'publicKey': 'str | None',
}, total=False)

StreetViewRequest = TypedDict('StreetViewRequest', {
    'fields': Required['dict[str, UnitSettingRequest] | None'],
}, total=False)

StreetViewResponse = TypedDict('StreetViewResponse', {
    'items': 'list[BankSettingResponse] | None',
}, total=False)

TenantStatusItem = TypedDict('TenantStatusItem', {
    'kind': 'str | None',
    'kid': 'str | None',
    'bankKid': 'str | None',
    'locationKid': 'str | None',
    'bankName': 'str | None',
    'locationName': 'str | None',
    'unitName': 'str | None',
    'computerName': 'str | None',
    'bankType': 'str | None',
    'unitType': 'int | None',
    'errorId': 'int | None',
    'timestampUtc': 'str',
    'iconKid': 'str | None',
    'bankIconKid': 'str | None',
    'locationIconKid': 'str | None',
}, total=False)

TenantStatusPageResponse = TypedDict('TenantStatusPageResponse', {
    'status': 'TenantStatusResponse',
    'offset': 'int',
    'totalCount': 'int',
    'previousCursor': 'str | None',
    'nextCursor': 'str | None',
}, total=False)

TenantStatusResponse = TypedDict('TenantStatusResponse', {
    'measuredAtUtc': 'str',
    'refreshAfterSeconds': 'int',
    'sources': 'list[TenantStatusSourceResult] | None',
    'items': 'list[TenantStatusItem] | None',
}, total=False)

TenantStatusSourceResult = TypedDict('TenantStatusSourceResult', {
    'kind': 'str | None',
    'count': 'int',
    'hasMore': 'bool',
    'errorCode': 'str | None',
}, total=False)

ToolKidField = TypedDict('ToolKidField', {
    'name': 'str | None',
    'value': 'str | None',
    'enumName': 'str | None',
    'enumNumber': 'str | None',
    'index': 'int | None',
}, total=False)

ToolKidInspectionRequest = TypedDict('ToolKidInspectionRequest', {
    'kid': 'str | None',
}, total=False)

ToolKidInspectionResponse = TypedDict('ToolKidInspectionResponse', {
    'canonicalKid': 'str | None',
    'fields': 'list[ToolKidField] | None',
    'normalized': 'bool',
}, total=False)

ToolTestMailRequest = TypedDict('ToolTestMailRequest', {
}, total=False)

ToolTestMailResponse = TypedDict('ToolTestMailResponse', {
    'recipient': 'str | None',
}, total=False)

ToolTimeOffsetChoice = TypedDict('ToolTimeOffsetChoice', {
    'offset': 'str | None',
    'utc': 'str | None',
}, total=False)

ToolTimeRequest = TypedDict('ToolTimeRequest', {
    'format': 'str | None',
    'value': 'str | None',
    'timeZone': 'str | None',
    'offset': 'str | None',
}, total=False)

ToolTimeResponse = TypedDict('ToolTimeResponse', {
    'success': 'bool',
    'error': 'str | None',
    'result': 'ToolTimeResult',
    'offsetChoices': 'list[ToolTimeOffsetChoice] | None',
}, total=False)

ToolTimeResult = TypedDict('ToolTimeResult', {
    'ms2000': 'str | None',
    'mi2000': 'str | None',
    'ss2000': 'str | None',
    'utc': 'str | None',
    'local': 'str | None',
    'timeZone': 'str | None',
    'offset': 'str | None',
    'dateInputRounded': 'bool',
    'millisecondRemainder': 'str | None',
    'secondRemainder': 'str | None',
}, total=False)

UnitCycleInfoEntry = TypedDict('UnitCycleInfoEntry', {
    'ms2000': 'int',
    'unitType': 'Any | None',
    'machineType': 'Any | None',
    'machineProgramSet': 'Any | None',
    'version': 'Any | None',
    'values': 'dict[str, str] | None',
    'errors': 'dict[str, str] | None',
}, total=False)

UnitCycleInfoResponse = TypedDict('UnitCycleInfoResponse', {
    'cycleKid': 'str | None',
    'unitKid': 'str | None',
    'entries': 'list[UnitCycleInfoEntry] | None',
}, total=False)

UnitDetailsResponse = TypedDict('UnitDetailsResponse', {
    'location': 'BankLocationResponse',
    'unit': 'UnitOverviewResponse',
    'descriptorAvailable': 'bool',
    'settingGroups': 'list[str] | None',
    'stateGroups': 'list[str] | None',
}, total=False)

UnitDirectoryItem = TypedDict('UnitDirectoryItem', {
    'kid': 'str | None',
    'bankKid': 'str | None',
    'locationKid': 'str | None',
    'name': 'str | None',
    'iconKid': 'str | None',
    'bankName': 'str | None',
    'bankIconKid': 'str | None',
    'locationName': 'str | None',
    'locationIconKid': 'str | None',
    'enabled': 'bool',
    'deleted': 'bool | None',
    'deletedAt': 'str | None',
    'unitType': 'str | None',
    'washDocId': 'str | None',
    'outOfOrder': 'str | None',
    'latitude': 'float | None',
    'longitude': 'float | None',
    'machineType': 'str | None',
    'machineProgramSet': 'str | None',
    'currentVersion': 'str | None',
    'errorUnit': 'str | None',
    'autoOutOfOrder': 'str | None',
    'versionMinor': 'str | None',
    'bootReason': 'str | None',
    'booted': 'str | None',
    'firmware': 'str | None',
    'storageCardSerialNumber': 'str | None',
    'page': 'str | None',
    'backLight': 'str | None',
    'lastContactAt': 'str | None',
    'terminal': 'UnitTerminalResponse',
    'progress': 'UnitProgressResponse',
}, total=False)

UnitDirectoryResponse = TypedDict('UnitDirectoryResponse', {
    'items': 'list[UnitDirectoryItem] | None',
    'nextCursor': 'str | None',
    'hasAllBanksAccess': 'bool',
    'fields': 'list[str] | None',
}, total=False)

UnitDocumentCount = TypedDict('UnitDocumentCount', {
    'count': 'int',
    'from': 'str',
    'through': 'str',
}, total=False)

UnitDocumentPage = TypedDict('UnitDocumentPage', {
    'items': 'list[BankDocumentItem] | None',
    'from': 'str',
    'through': 'str',
    'sort': 'str | None',
    'direction': 'str | None',
    'offset': 'int',
    'limit': 'int',
    'hasMore': 'bool',
}, total=False)

UnitErrorItem = TypedDict('UnitErrorItem', {
    'kid': 'str | None',
    'bankKid': 'str | None',
    'locationKid': 'str | None',
    'unitKid': 'str | None',
    'bankName': 'str | None',
    'locationName': 'str | None',
    'unitName': 'str | None',
    'unitType': 'int | None',
    'timestampUtc': 'str',
    'severity': 'str | None',
    'level': 'str | None',
    'code': 'int | None',
    'count': 'int | None',
    'description': 'str | None',
    'payloadFormat': 'str | None',
    'acknowledged': 'bool',
    'revision': 'str | None',
    'canAcknowledge': 'bool',
}, total=False)

UnitErrorPage = TypedDict('UnitErrorPage', {
    'items': 'list[UnitErrorItem] | None',
    'nextCursor': 'str | None',
    'fromUtc': 'str',
    'untilUtc': 'str',
}, total=False)

UnitGroupFieldResponse = TypedDict('UnitGroupFieldResponse', {
    'name': 'str | None',
    'valueType': 'str | None',
    'scope': 'str | None',
    'valueStatus': 'str | None',
    'value': 'str | None',
    'ms2000': 'int | None',
    'canEdit': 'bool',
    'revision': 'str | None',
    'required': 'bool',
    'minimum': 'int | None',
    'maximum': 'int | None',
    'options': 'list[UnitSettingOption] | None',
    'sync': 'int | None',
    'changedBy': 'UnitSettingEditorResponse',
    'canReadHistory': 'bool',
    'hasHistory': 'bool',
    'valueFormat': 'str | None',
    'pattern': 'str | None',
    'createOnly': 'bool',
}, total=False)

UnitGroupResponse = TypedDict('UnitGroupResponse', {
    'location': 'BankLocationResponse',
    'unit': 'UnitOverviewResponse',
    'kind': 'str | None',
    'group': 'str | None',
    'items': 'list[UnitGroupFieldResponse] | None',
}, total=False)

UnitIconResponse = TypedDict('UnitIconResponse', {
    'kid': 'str | None',
    'iconKid': 'str | None',
    'offline': 'bool | None',
    'status': 'int',
}, total=False)

UnitIconsResponse = TypedDict('UnitIconsResponse', {
    'items': 'list[UnitIconResponse] | None',
}, total=False)

UnitOverviewResponse = TypedDict('UnitOverviewResponse', {
    'kid': 'str | None',
    'name': 'str | None',
    'cycle': 'str | None',
    'cycleText': 'str | None',
    'unitType': 'int | None',
    'unitTypeName': 'str | None',
    'unitTypeSource': 'str | None',
    'iconKid': 'str | None',
    'progress': 'UnitProgressResponse',
    'terminal': 'UnitTerminalResponse',
}, total=False)

UnitProgressResponse = TypedDict('UnitProgressResponse', {
    'status': 'str | None',
    'percent': 'int | None',
    'remainingSeconds': 'int | None',
    'calculatedAtUtc': 'str',
}, total=False)

UnitSettingEditorResponse = TypedDict('UnitSettingEditorResponse', {
    'kid': 'str | None',
    'kind': 'str | None',
    'name': 'str | None',
    'iconKid': 'str | None',
}, total=False)

UnitSettingHistoryItem = TypedDict('UnitSettingHistoryItem', {
    'value': 'str | None',
    'ms2000': 'int',
    'sync': 'int | None',
    'changedBy': 'UnitSettingEditorResponse',
}, total=False)

UnitSettingHistoryResponse = TypedDict('UnitSettingHistoryResponse', {
    'unitKid': 'str | None',
    'group': 'str | None',
    'setting': 'str | None',
    'items': 'list[UnitSettingHistoryItem] | None',
    'nextBeforeMs2000': 'int | None',
    'valueFormat': 'str | None',
}, total=False)

UnitSettingOption = TypedDict('UnitSettingOption', {
    'value': 'str | None',
    'label': 'str | None',
}, total=False)

UnitSettingRequest = TypedDict('UnitSettingRequest', {
    'value': Required['str | None'],
    'expectedRevision': Required['str | None'],
}, total=False)

UnitSettingResponse = TypedDict('UnitSettingResponse', {
    'unitKid': 'str | None',
    'group': 'str | None',
    'setting': 'str | None',
    'value': 'str | None',
    'ms2000': 'int',
    'revision': 'str | None',
    'sync': 'int | None',
    'changedBy': 'UnitSettingEditorResponse',
}, total=False)

UnitStateHistoryItem = TypedDict('UnitStateHistoryItem', {
    'value': 'str | None',
    'ms2000': 'int',
}, total=False)

UnitStateHistoryResponse = TypedDict('UnitStateHistoryResponse', {
    'unitKid': 'str | None',
    'group': 'str | None',
    'state': 'str | None',
    'items': 'list[UnitStateHistoryItem] | None',
    'nextBeforeMs2000': 'int | None',
}, total=False)

UnitTerminalResponse = TypedDict('UnitTerminalResponse', {
    'kid': 'str | None',
    'name': 'str | None',
    'iconKid': 'str | None',
}, total=False)

UnitTimelineField = TypedDict('UnitTimelineField', {
    'kind': 'str | None',
    'id': 'int',
    'name': 'str | None',
}, total=False)

UnitTimelineFields = TypedDict('UnitTimelineFields', {
    'unitKid': 'str | None',
    'bankName': 'str | None',
    'locationName': 'str | None',
    'unitName': 'str | None',
    'unitType': 'int | None',
    'sources': 'list[str] | None',
    'fields': 'list[UnitTimelineField] | None',
    'canReadTextDiagnostics': 'bool',
    'canReadDocuments': 'bool',
}, total=False)

UnitTimelineItem = TypedDict('UnitTimelineItem', {
    'eventKey': 'str | None',
    'source': 'str | None',
    'ms2000': 'str | None',
    'timestampUtc': 'str',
    'sync': 'int | None',
    'field': 'str | None',
    'amount': 'str | None',
    'currency': 'str | None',
    'text': 'str | None',
    'contentStatus': 'str | None',
    'period': 'int',
    'userKid': 'str | None',
    'documentKid': 'str | None',
    'auxiliaryValue': 'str | None',
}, total=False)

UnitTimelinePage = TypedDict('UnitTimelinePage', {
    'context': 'UnitTimelineFields',
    'fromUtc': 'str',
    'untilUtc': 'str',
    'items': 'list[UnitTimelineItem] | None',
    'nextCursor': 'str | None',
}, total=False)

UpdateObjectAddressRequest = TypedDict('UpdateObjectAddressRequest', {
    'address': Required['str | None'],
    'zip': Required['str | None'],
    'expectedRevision': Required['str | None'],
}, total=False)

UserActivationResponse = TypedDict('UserActivationResponse', {
    'kid': 'str | None',
    'name': 'str | None',
    'number': 'str | None',
    'activationCode': 'str | None',
    'qrCodeDataV1': 'str | None',
    'qrCodeDataV2': 'str | None',
}, total=False)

UserAttributeInput = TypedDict('UserAttributeInput', {
    'attribute': 'str | None',
    'value': 'int',
}, total=False)

UserAttributeResponse = TypedDict('UserAttributeResponse', {
    'attribute': 'str | None',
    'value': 'int',
}, total=False)

UserBalanceItem = TypedDict('UserBalanceItem', {
    'kid': 'str | None',
    'status': 'str | None',
    'currentBalanceMinor': 'int | None',
    'previousBalanceMinor': 'int | None',
    'previousPeriod': 'int | None',
    'previousPeriodIsProvisional': 'bool',
    'latestPostingMs2000': 'int | None',
    'hasActiveSubscription': 'bool | None',
    'balances': 'list[UserCurrencyBalanceItem] | None',
}, total=False)

UserBalancesRequest = TypedDict('UserBalancesRequest', {
    'userKids': Required['list[str]'],
}, total=False)

UserBalancesResponse = TypedDict('UserBalancesResponse', {
    'items': 'list[UserBalanceItem] | None',
}, total=False)

UserCommandRequest = TypedDict('UserCommandRequest', {
    'action': 'str | None',
    'revision': 'str | None',
    'name': 'str | None',
    'number': 'str | None',
    'deleteAtUtc': 'str | None',
    'tagKid': 'str | None',
    'state': 'str | None',
    'locationKid': 'str | None',
    'attributes': 'list[UserAttributeInput] | None',
    'icon': 'str | None',
    'expectedState': 'str | None',
    'transferTag': 'bool',
}, total=False)

UserCurrencyBalanceItem = TypedDict('UserCurrencyBalanceItem', {
    'currency': 'str | None',
    'currentBalanceMinor': 'int',
    'previousBalanceMinor': 'int | None',
    'previousPeriod': 'int | None',
    'previousPeriodIsProvisional': 'bool',
}, total=False)

UserDirectoryItem = TypedDict('UserDirectoryItem', {
    'kid': 'str | None',
    'bankKid': 'str | None',
    'name': 'str | None',
    'number': 'str | None',
    'iconKid': 'str | None',
    'deletedAt': 'str | None',
}, total=False)

UserDirectoryResponse = TypedDict('UserDirectoryResponse', {
    'items': 'list[UserDirectoryItem] | None',
    'nextCursor': 'str | None',
    'scanLimitReached': 'bool',
}, total=False)

UserEvaskeriSession = TypedDict('UserEvaskeriSession', {
    'kid': 'str | None',
    'url': 'str | None',
    'expiresAtUtc': 'str',
}, total=False)

UserLocationAccessLastChangeResponse = TypedDict('UserLocationAccessLastChangeResponse', {
    'state': 'str | None',
    'changedAtUtc': 'str | None',
    'changedBy': 'str | None',
    'changedByIconKid': 'str | None',
    'terminalDelivery': 'str | None',
}, total=False)

UserLocationResponse = TypedDict('UserLocationResponse', {
    'kid': 'str | None',
    'state': 'str | None',
    'name': 'str | None',
    'iconKid': 'str | None',
}, total=False)

UserNumberSuggestionResponse = TypedDict('UserNumberSuggestionResponse', {
    'bankKid': 'str | None',
    'number': 'str | None',
}, total=False)

UserReceipt = TypedDict('UserReceipt', {
    'key': 'str | None',
    'date': 'str',
    'locationKid': 'str | None',
    'locationName': 'str | None',
    'period': 'int',
    'provisional': 'bool',
    'kind': 'str | None',
    'currency': 'str | None',
    'totalMinor': 'int',
    'vatMinor': 'int | None',
    'balanceAfterMinor': 'int',
    'lines': 'list[UserReceiptLine] | None',
}, total=False)

UserReceiptLine = TypedDict('UserReceiptLine', {
    'kid': 'str | None',
    'occurredAt': 'str',
    'unitKid': 'str | None',
    'unitName': 'str | None',
    'texts': 'list[str] | None',
    'amountMinor': 'int',
    'calculated': 'bool',
}, total=False)

UserReceiptsResponse = TypedDict('UserReceiptsResponse', {
    'userKid': 'str | None',
    'revision': 'str | None',
    'items': 'list[UserReceipt] | None',
    'nextOffset': 'int | None',
    'periodCount': 'int',
}, total=False)

UserScopeState = TypedDict('UserScopeState', {
    'kid': 'str | None',
    'state': 'str | None',
}, total=False)

UserTagLastChangeResponse = TypedDict('UserTagLastChangeResponse', {
    'changedAtUtc': 'str | None',
    'changedBy': 'str | None',
    'addedAtUtc': 'str | None',
    'addedBy': 'str | None',
    'latestPurchase': 'UserTagPurchaseResponse',
    'state': 'str | None',
    'changedByIconKid': 'str | None',
    'previousOwners': 'list[UserTagPreviousOwnerResponse] | None',
    'terminalDelivery': 'str | None',
}, total=False)

UserTagPreviousOwnerResponse = TypedDict('UserTagPreviousOwnerResponse', {
    'number': 'str | None',
    'name': 'str | None',
    'iconKid': 'str | None',
}, total=False)

UserTagPurchaseResponse = TypedDict('UserTagPurchaseResponse', {
    'entryKid': 'str | None',
    'recordedAtUtc': 'str',
    'amountMinor': 'int',
    'currency': 'str | None',
    'period': 'int | None',
    'locationName': 'str | None',
    'locationIconKid': 'str | None',
    'unitName': 'str | None',
    'unitIconKid': 'str | None',
}, total=False)

UserTagResponse = TypedDict('UserTagResponse', {
    'kid': 'str | None',
    'state': 'str | None',
}, total=False)

UserWorkspaceResponse = TypedDict('UserWorkspaceResponse', {
    'kid': 'str | None',
    'revision': 'str | None',
    'name': 'str | None',
    'number': 'str | None',
    'deletedAtUtc': 'str | None',
    'deleteAtUtc': 'str | None',
    'locations': 'list[UserScopeState] | None',
    'tags': 'list[UserScopeState] | None',
    'attributes': 'list[UserAttributeInput] | None',
    'canWrite': 'bool',
    'canCreate': 'bool',
    'synchronization': 'str | None',
    'canDelete': 'bool',
    'canRenameExternalId': 'bool',
    'canRename': 'bool',
    'iconKid': 'str | None',
    'availableIcons': 'list[str] | None',
    'canEditIcon': 'bool',
}, total=False)

ValidationProblemDetails = TypedDict('ValidationProblemDetails', {
    'type': 'str | None',
    'title': 'str | None',
    'status': 'int | None',
    'detail': 'str | None',
    'instance': 'str | None',
    'errors': 'dict[str, list[str]] | None',
}, total=False)

VideoSearchItem = TypedDict('VideoSearchItem', {
    'id': 'str | None',
    'name': 'str | None',
    'sourceUrl': 'str | None',
}, total=False)

VideoSearchResponse = TypedDict('VideoSearchResponse', {
    'items': 'list[VideoSearchItem] | None',
    'source': 'str | None',
}, total=False)

Wallboard = TypedDict('Wallboard', {
    'i': 'list[str] | None',
    'n': 'str | None',
    'a': 'float',
    'c': 'list[list[int]] | None',
    's': 'list[WallboardPage] | None',
}, total=False)

WallboardAnonymousReservation = TypedDict('WallboardAnonymousReservation', {
    'unitKid': 'str | None',
    'startMinute': 'int',
    'durationMinutes': 'int',
}, total=False)

WallboardBankStorageItem = TypedDict('WallboardBankStorageItem', {
    'kid': 'str | None',
    'name': 'str | None',
    'dataBytes': 'str | None',
    'indexBytes': 'str | None',
    'freeBytes': 'str | None',
    'dataRecordedAtUtc': 'str | None',
    'indexRecordedAtUtc': 'str | None',
    'freeRecordedAtUtc': 'str | None',
}, total=False)

WallboardBankStorageResponse = TypedDict('WallboardBankStorageResponse', {
    'fetchedAtUtc': 'str',
    'refreshAfterSeconds': 'int',
    'items': 'list[WallboardBankStorageItem] | None',
}, total=False)

WallboardDeviceChallenge = TypedDict('WallboardDeviceChallenge', {
    'challenge': 'str | None',
    'message': 'str | None',
    'expiresIn': 'int',
}, total=False)

WallboardDeviceInfo = TypedDict('WallboardDeviceInfo', {
    'deviceId': 'str | None',
    'displayId': 'str | None',
    'createdAt': 'str',
    'location': 'WallboardScanLocation',
}, total=False)

WallboardDisplayResponse = TypedDict('WallboardDisplayResponse', {
    'layout': 'Wallboard',
    'revision': 'str | None',
    'dateFormat': 'str | None',
}, total=False)

WallboardLocationInfoResponse = TypedDict('WallboardLocationInfoResponse', {
    'locationKid': 'str | None',
    'name': 'str | None',
}, total=False)

WallboardLocationMapItem = TypedDict('WallboardLocationMapItem', {
    'kid': 'str | None',
    'name': 'str | None',
    'latitude': 'float',
    'longitude': 'float',
}, total=False)

WallboardLocationMapResponse = TypedDict('WallboardLocationMapResponse', {
    'fetchedAtUtc': 'str',
    'refreshAfterSeconds': 'int',
    'items': 'list[WallboardLocationMapItem] | None',
}, total=False)

WallboardPage = TypedDict('WallboardPage', {
    'n': 'str | None',
    'd': 'int',
    's': 'list[WallboardWidget] | None',
}, total=False)

WallboardPairingInfo = TypedDict('WallboardPairingInfo', {
    'pairingId': 'str | None',
    'displayId': 'str | None',
    'expiresAt': 'str',
    'approved': 'bool',
}, total=False)

WallboardPairingStarted = TypedDict('WallboardPairingStarted', {
    'pairingId': 'str | None',
    'deviceCode': 'str | None',
    'displayId': 'str | None',
    'expiresAt': 'str',
    'intervalSeconds': 'int',
}, total=False)

WallboardPairingToken = TypedDict('WallboardPairingToken', {
    'status': 'str | None',
    'accessToken': 'str | None',
    'expiresIn': 'int | None',
    'displayId': 'str | None',
}, total=False)

WallboardReservationCalendarResponse = TypedDict('WallboardReservationCalendarResponse', {
    'locationKid': 'str | None',
    'groups': 'list[LocationBookingCalendarGroup] | None',
    'timeZone': 'str | None',
    'from': 'str',
    'days': 'int',
    'reservations': 'list[WallboardAnonymousReservation] | None',
}, total=False)

WallboardScanLocation = TypedDict('WallboardScanLocation', {
    'latitude': 'float',
    'longitude': 'float',
    'accuracyMeters': 'float',
    'capturedAt': 'str',
}, total=False)

WallboardWidget = TypedDict('WallboardWidget', {
    't': 'EWidgetType',
    'k': 'str | None',
    'r': 'list[int] | None',
}, total=False)

WashDocChartDosing = TypedDict('WashDocChartDosing', {
    'ms2000': 'int',
    'name': 'str | None',
    'durationMs': 'int | None',
    'volumeMl': 'float | None',
    'massGrams': 'float | None',
    'process': 'str | None',
    'step': 'str | None',
}, total=False)

WashDocChartEvent = TypedDict('WashDocChartEvent', {
    'ms2000': 'int',
    'kind': 'str | None',
    'name': 'str | None',
    'value': 'float | None',
    'label': 'str | None',
    'localization': 'str | None',
    'isCalculated': 'bool',
    'isMachineError': 'bool',
}, total=False)

WashDocChartPoint = TypedDict('WashDocChartPoint', {
    'ms2000': 'int',
    'value': 'float | None',
    'isCalculated': 'bool',
    'isEdge': 'bool',
    'unit': 'str | None',
}, total=False)

WashDocChartResponse = TypedDict('WashDocChartResponse', {
    'cycleKid': 'str | None',
    'unitKid': 'str | None',
    'unitName': 'str | None',
    'finished': 'bool',
    'fromMs2000': 'int',
    'toMs2000': 'int',
    'startedMs2000': 'int | None',
    'endedMs2000': 'int | None',
    'series': 'list[WashDocChartSeries] | None',
    'events': 'list[WashDocChartEvent] | None',
    'signals': 'list[WashDocChartSignal] | None',
    'dosing': 'list[WashDocChartDosing] | None',
    'presentation': 'WashDocPresentation',
}, total=False)

WashDocChartSeries = TypedDict('WashDocChartSeries', {
    'kind': 'str | None',
    'name': 'str | None',
    'label': 'str | None',
    'localization': 'str | None',
    'group': 'str | None',
    'role': 'str | None',
    'unit': 'str | None',
    'step': 'bool',
    'points': 'list[WashDocChartPoint] | None',
}, total=False)

WashDocChartSignal = TypedDict('WashDocChartSignal', {
    'ms2000': 'int',
    'flags': 'int | None',
    'heat': 'bool | None',
    'inlet': 'bool | None',
    'outlet': 'bool | None',
    'isCalculated': 'bool',
    'airflow': 'bool | None',
}, total=False)

WashDocPresentation = TypedDict('WashDocPresentation', {
    'unitType': 'int | None',
    'kind': 'str | None',
    'groupOrder': 'list[str] | None',
}, total=False)

EThemeMode = int

EWidgetType = int

ActiveUsersResponse = TypedDict('ActiveUsersResponse', {
    'tenantKid': 'str | None',
    'count': 'int',
    'lookbackDays': 'int',
    'sinceUtc': 'str',
    'measuredAtUtc': 'str',
}, total=False)

ApiStatusResponse = TypedDict('ApiStatusResponse', {
    'service': 'str | None',
    'status': 'str | None',
    'apiVersion': 'str | None',
}, total=False)

CycleChartPresentationResponse = TypedDict('CycleChartPresentationResponse', {
    'language': 'str | None',
    'messages': 'dict[str, str] | None',
    'stateNames': 'dict[str, str] | None',
}, total=False)

IconPresentationResponse = TypedDict('IconPresentationResponse', {
    'iconKid': 'str | None',
}, total=False)

LiveMachineResponse = TypedDict('LiveMachineResponse', {
    'unitKid': 'str | None',
    'unitName': 'str | None',
    'locationName': 'str | None',
    'startedAtUtc': 'str',
    'doneAtUtc': 'str | None',
    'temperature': 'float | None',
}, total=False)

PublicCameraPhoto = TypedDict('PublicCameraPhoto', {
    'thumbnailUrl': 'str | None',
    'workspacePath': 'str | None',
}, total=False)

PublicCycleWidgetResponse = TypedDict('PublicCycleWidgetResponse', {
    'cycleKid': 'str | None',
    'unitKid': 'str | None',
    'unitName': 'str | None',
    'locationName': 'str | None',
    'startedAtUtc': 'str',
    'endedAtUtc': 'str | None',
    'finished': 'bool',
    'graphSvg': 'str | None',
    'refreshAfterSeconds': 'int',
    'cycleKidText': 'str | None',
}, total=False)

PublicMachineError = TypedDict('PublicMachineError', {
    'kid': 'str | None',
    'name': 'str | None',
    'bankName': 'str | None',
    'locationName': 'str | None',
    'errorId': 'str | None',
}, total=False)

PublicMachineErrorsPage = TypedDict('PublicMachineErrorsPage', {
    'items': 'list[PublicMachineError] | None',
    'nextCursor': 'str | None',
    'refreshAfterSeconds': 'int',
}, total=False)

PublicScopedProgressItem = TypedDict('PublicScopedProgressItem', {
    'unitKid': 'str | None',
    'unitName': 'str | None',
    'locationName': 'str | None',
    'startedAtUtc': 'str | None',
    'doneAtUtc': 'str | None',
    'progress': 'UnitProgressResponse',
}, total=False)

PublicScopedProgressResponse = TypedDict('PublicScopedProgressResponse', {
    'scopeKid': 'str | None',
    'scopeKind': 'str | None',
    'calculatedAtUtc': 'str',
    'refreshAfterSeconds': 'int',
    'items': 'list[PublicScopedProgressItem] | None',
    'nextCursor': 'str | None',
}, total=False)

PublicWidgetPresentationResponse = TypedDict('PublicWidgetPresentationResponse', {
    'language': 'str | None',
    'colors': 'str | None',
    'background': 'str | None',
    'webBase': 'str | None',
    'labels': 'dict[str, str] | None',
    'googleMapsBrowserKey': 'str | None',
    'mapProvider': 'str | None',
    'mapTilerBrowserKey': 'str | None',
    'brandIconUrl': 'str | None',
    'brandName': 'str | None',
    'brandLogoUrl': 'str | None',
    'brandDarkLogoUrl': 'str | None',
    'brandLogoMarkUrl': 'str | None',
    'brandDarkLogoMarkUrl': 'str | None',
    'brandLogoWordmarkUrl': 'str | None',
    'brandDarkLogoWordmarkUrl': 'str | None',
    'brandLightTokens': 'dict[str, str] | None',
    'brandDarkTokens': 'dict[str, str] | None',
}, total=False)

PurchaseCurrencySnapshot = TypedDict('PurchaseCurrencySnapshot', {
    'currency': 'str | None',
    'count': 'int',
    'amount': 'float',
}, total=False)

PurchaseHeatmapPoint = TypedDict('PurchaseHeatmapPoint', {
    'latitude': 'float',
    'longitude': 'float',
    'amount': 'float',
}, total=False)

PurchaseMapPoint = TypedDict('PurchaseMapPoint', {
    'kid': 'str | None',
    'latitude': 'float',
    'longitude': 'float',
    'timestampUtc': 'str',
    'amount': 'float',
}, total=False)

PurchaseMapSnapshot = TypedDict('PurchaseMapSnapshot', {
    'measuredAtUtc': 'str',
    'refreshAfterSeconds': 'int',
    'items': 'list[PurchaseMapPoint] | None',
    'heatmap': 'list[PurchaseHeatmapPoint] | None',
}, total=False)

PurchasesResponse = TypedDict('PurchasesResponse', {
    'tenantKid': 'str | None',
    'count': 'int',
    'lookbackHours': 'int',
    'sinceUtc': 'str',
    'measuredAtUtc': 'str',
    'currencies': 'list[PurchaseCurrencySnapshot] | None',
}, total=False)

ReservationsStatisticsResponse = TypedDict('ReservationsStatisticsResponse', {
    'tenantKid': 'str | None',
    'count': 'int',
    'measuredAtUtc': 'str',
    'refreshAfterSeconds': 'int',
}, total=False)

ReservedMachinesStatisticsResponse = TypedDict('ReservedMachinesStatisticsResponse', {
    'tenantKid': 'str | None',
    'count': 'int',
    'measuredAtUtc': 'str',
    'refreshAfterSeconds': 'int',
}, total=False)

RunningMachineResponse = TypedDict('RunningMachineResponse', {
    'unitKid': 'str | None',
    'startedAtUtc': 'str',
    'doneAtUtc': 'str | None',
    'unitType': 'int | None',
    'cycle': 'int | None',
}, total=False)

RunningMachinesResponse = TypedDict('RunningMachinesResponse', {
    'tenantKid': 'str | None',
    'count': 'int',
    'measuredAtUtc': 'str',
    'refreshAfterSeconds': 'int',
}, total=False)


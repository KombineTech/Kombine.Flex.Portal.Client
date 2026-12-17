// Generated contract coverage.
import 'package:http/http.dart' as http;
import 'package:http/testing.dart';
import 'package:test/test.dart';
import 'package:kombine_flex_portal_client/kombine_flex_portal_client.dart';
void main() {
  test("wire GetBankAccountIcon", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/banks/fixture%20%2F%C3%A6%3F%26/account/icon");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<String, Object?>{"currency": null, "iconKid": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getBankAccountIcon(bankKid: "fixture /\u00e6?&");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"currency": null, "iconKid": null}));
    expect(sends, 1);
  });

  test("wire GetBankAccountLatestPurchase", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/banks/fixture%20%2F%C3%A6%3F%26/account/latest-purchase");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["userKid"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["includeDetails"], <Object?>["false"]);
      return http.Response(encodeApiJson(<String, Object?>{"date": null, "timeZone": null, "purchase": <String, Object?>{"recordedAtUtc": "2026-10-20T10:00:00Z", "locationName": null, "locationIconKid": null, "unitName": null, "unitIconKid": null, "entryKid": null, "period": null}}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getBankAccountLatestPurchase(bankKid: "fixture /\u00e6?&", userKid: "fixture", includeDetails: false);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"date": null, "timeZone": null, "purchase": <String, Object?>{"recordedAtUtc": "2026-10-20T10:00:00Z", "locationName": null, "locationIconKid": null, "unitName": null, "unitIconKid": null, "entryKid": null, "period": null}}));
    expect(sends, 1);
  });

  test("wire GetBankAccount", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/banks/fixture%20%2F%C3%A6%3F%26/account");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["From"], <Object?>["2026-10-20"]);
      expect(request.url.queryParametersAll["Through"], <Object?>["2026-10-20"]);
      expect(request.url.queryParametersAll["TimeZone"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["Period"], <Object?>["7"]);
      expect(request.url.queryParametersAll["LocationKid"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["LocationKids"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["UnitKid"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["UnitKids"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["UserKid"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["Kind"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["IncludeZero"], <Object?>["false"]);
      expect(request.url.queryParametersAll["IncludeBookings"], <Object?>["false"]);
      expect(request.url.queryParametersAll["IncludeMonthly"], <Object?>["false"]);
      expect(request.url.queryParametersAll["Offset"], <Object?>["7"]);
      expect(request.url.queryParametersAll["Limit"], <Object?>["7"]);
      expect(request.url.queryParametersAll["deferReversals"], <Object?>["false"]);
      expect(request.url.queryParametersAll["findLatestDayWhenEmpty"], <Object?>["false"]);
      expect(request.url.queryParametersAll["deferSelectionMetadata"], <Object?>["false"]);
      return http.Response(encodeApiJson(<String, Object?>{"items": null, "units": null, "periods": null, "totals": null, "from": "2026-10-20", "through": null, "timeZone": null, "period": null, "offset": 7, "limit": 7, "hasMore": false, "revision": null, "dayCount": <String, Object?>{"through": null, "entries": BigInt.parse('9007199254740993')}, "selectionMetadataDeferred": false, "previousPostingKid": null, "previousPostingPeriod": null, "reversalsPending": false, "documents": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getBankAccount(bankKid: "fixture /\u00e6?&", from: "2026-10-20", through: "2026-10-20", timeZone: "fixture", period: 7, locationKid: "fixture", locationKids: <String>["fixture"], unitKid: "fixture", unitKids: <String>["fixture"], userKid: "fixture", kind: "fixture", includeZero: false, includeBookings: false, includeMonthly: false, offset: 7, limit: 7, deferReversals: false, findLatestDayWhenEmpty: false, deferSelectionMetadata: false);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"items": null, "units": null, "periods": null, "totals": null, "from": "2026-10-20", "through": null, "timeZone": null, "period": null, "offset": 7, "limit": 7, "hasMore": false, "revision": null, "dayCount": <String, Object?>{"through": null, "entries": BigInt.parse('9007199254740993')}, "selectionMetadataDeferred": false, "previousPostingKid": null, "previousPostingPeriod": null, "reversalsPending": false, "documents": null}));
    expect(sends, 1);
  });

  test("wire GetBankAccountEntry", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/banks/fixture%20%2F%C3%A6%3F%26/account/entries/fixture%20%2F%C3%A6%3F%26");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["period"], <Object?>["7"]);
      return http.Response(encodeApiJson(<String, Object?>{"kid": null, "locationKid": null, "unitKid": null, "userKid": null, "recordedAtUtc": "2026-10-20T10:00:00Z", "amountMinor": BigInt.parse('9007199254740993'), "currency": null, "description": null, "transactionType": null, "period": 7, "reversed": false, "reversalOfKid": null, "userName": null, "userNumber": null, "locationName": null, "unitName": null, "canReverse": false, "locationIconKid": null, "unitIconKid": null, "documentKey": null, "documentId": null, "hasTag": false, "isAnonymized": false, "paymentKind": null, "reversalCandidate": false}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getBankAccountEntry(bankKid: "fixture /\u00e6?&", entryKid: "fixture /\u00e6?&", period: 7);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"kid": null, "locationKid": null, "unitKid": null, "userKid": null, "recordedAtUtc": "2026-10-20T10:00:00Z", "amountMinor": BigInt.parse('9007199254740993'), "currency": null, "description": null, "transactionType": null, "period": 7, "reversed": false, "reversalOfKid": null, "userName": null, "userNumber": null, "locationName": null, "unitName": null, "canReverse": false, "locationIconKid": null, "unitIconKid": null, "documentKey": null, "documentId": null, "hasTag": false, "isAnonymized": false, "paymentKind": null, "reversalCandidate": false}));
    expect(sends, 1);
  });

  test("wire GetBankAccountEntryTag", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/banks/fixture%20%2F%C3%A6%3F%26/account/entries/fixture%20%2F%C3%A6%3F%26/tag");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["period"], <Object?>["7"]);
      return http.Response(encodeApiJson(<String, Object?>{"userKid": null, "tagKid": null, "number": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getBankAccountEntryTag(bankKid: "fixture /\u00e6?&", entryKid: "fixture /\u00e6?&", period: 7);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"userKid": null, "tagKid": null, "number": null}));
    expect(sends, 1);
  });

  test("wire GetBankAccountTagStates", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/banks/fixture%20%2F%C3%A6%3F%26/account/tag-states");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["entryKid"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["period"], <Object?>["7"]);
      return http.Response(encodeApiJson(<Object?>[<String, Object?>{"kid": null, "period": 7, "state": null}]), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getBankAccountTagStates(bankKid: "fixture /\u00e6?&", entryKid: <String>["fixture"], period: <int>[7]);
    expect(encodeApiJson(result), encodeApiJson(<Object?>[<String, Object?>{"kid": null, "period": 7, "state": null}]));
    expect(sends, 1);
  });

  test("wire GetBankAccountReversalStatus", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/banks/fixture%20%2F%C3%A6%3F%26/account/reversal-status");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["entryKid"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<Object?>[<String, Object?>{"kid": null, "reversed": false, "canReverse": false}]), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getBankAccountReversalStatus(bankKid: "fixture /\u00e6?&", entryKid: <String>["fixture"]);
    expect(encodeApiJson(result), encodeApiJson(<Object?>[<String, Object?>{"kid": null, "reversed": false, "canReverse": false}]));
    expect(sends, 1);
  });

  test("wire GetBankAccountRevision", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/banks/fixture%20%2F%C3%A6%3F%26/account/revision");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["From"], <Object?>["2026-10-20"]);
      expect(request.url.queryParametersAll["Through"], <Object?>["2026-10-20"]);
      expect(request.url.queryParametersAll["TimeZone"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["Period"], <Object?>["7"]);
      expect(request.url.queryParametersAll["LocationKid"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["LocationKids"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["UnitKid"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["UnitKids"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["UserKid"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["Kind"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["IncludeZero"], <Object?>["false"]);
      expect(request.url.queryParametersAll["IncludeBookings"], <Object?>["false"]);
      expect(request.url.queryParametersAll["IncludeMonthly"], <Object?>["false"]);
      expect(request.url.queryParametersAll["Offset"], <Object?>["7"]);
      expect(request.url.queryParametersAll["Limit"], <Object?>["7"]);
      return http.Response(encodeApiJson(<String, Object?>{"revision": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getBankAccountRevision(bankKid: "fixture /\u00e6?&", from: "2026-10-20", through: "2026-10-20", timeZone: "fixture", period: 7, locationKid: "fixture", locationKids: <String>["fixture"], unitKid: "fixture", unitKids: <String>["fixture"], userKid: "fixture", kind: "fixture", includeZero: false, includeBookings: false, includeMonthly: false, offset: 7, limit: 7);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"revision": null}));
    expect(sends, 1);
  });

  test("wire ReverseBankAccountEntry", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/banks/fixture%20%2F%C3%A6%3F%26/account/fixture%20%2F%C3%A6%3F%26/reversal");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<String, Object?>{"kid": null, "locationKid": null, "unitKid": null, "userKid": null, "recordedAtUtc": "2026-10-20T10:00:00Z", "amountMinor": BigInt.parse('9007199254740993'), "currency": null, "description": null, "transactionType": null, "period": 7, "reversed": false, "reversalOfKid": null, "userName": null, "userNumber": null, "locationName": null, "unitName": null, "canReverse": false, "locationIconKid": null, "unitIconKid": null, "documentKey": null, "documentId": null, "hasTag": false, "isAnonymized": false, "paymentKind": null, "reversalCandidate": false}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.reverseBankAccountEntry(bankKid: "fixture /\u00e6?&", transactionKid: "fixture /\u00e6?&");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"kid": null, "locationKid": null, "unitKid": null, "userKid": null, "recordedAtUtc": "2026-10-20T10:00:00Z", "amountMinor": BigInt.parse('9007199254740993'), "currency": null, "description": null, "transactionType": null, "period": 7, "reversed": false, "reversalOfKid": null, "userName": null, "userNumber": null, "locationName": null, "unitName": null, "canReverse": false, "locationIconKid": null, "unitIconKid": null, "documentKey": null, "documentId": null, "hasTag": false, "isAnonymized": false, "paymentKind": null, "reversalCandidate": false}));
    expect(sends, 1);
  });

  test("wire GetObjectAddress", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/addresses/fixture%20%2F%C3%A6%3F%26");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<String, Object?>{"kid": null, "address": null, "zip": null, "latitude": null, "longitude": null, "autoLatitudeLongitude": null, "revision": null, "outcome": null, "canWrite": false}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getObjectAddress(kid: "fixture /\u00e6?&");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"kid": null, "address": null, "zip": null, "latitude": null, "longitude": null, "autoLatitudeLongitude": null, "revision": null, "outcome": null, "canWrite": false}));
    expect(sends, 1);
  });

  test("wire UpdateObjectAddress", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "PUT");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/addresses/fixture%20%2F%C3%A6%3F%26");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"address": null, "zip": null, "expectedRevision": null}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"kid": null, "address": null, "zip": null, "latitude": null, "longitude": null, "autoLatitudeLongitude": null, "revision": null, "outcome": null, "canWrite": false}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.updateObjectAddress(kid: "fixture /\u00e6?&", body: <String, Object?>{"address": null, "zip": null, "expectedRevision": null});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"kid": null, "address": null, "zip": null, "latitude": null, "longitude": null, "autoLatitudeLongitude": null, "revision": null, "outcome": null, "canWrite": false}));
    expect(sends, 1);
  });

  test("wire LookupObjectCoordinates", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/addresses/fixture%20%2F%C3%A6%3F%26/lookup");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"expectedRevision": null}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"kid": null, "address": null, "zip": null, "latitude": null, "longitude": null, "autoLatitudeLongitude": null, "revision": null, "outcome": null, "canWrite": false}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.lookupObjectCoordinates(kid: "fixture /\u00e6?&", body: <String, Object?>{"expectedRevision": null});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"kid": null, "address": null, "zip": null, "latitude": null, "longitude": null, "autoLatitudeLongitude": null, "revision": null, "outcome": null, "canWrite": false}));
    expect(sends, 1);
  });

  test("wire SetObjectCoordinates", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "PUT");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/addresses/fixture%20%2F%C3%A6%3F%26/coordinates");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"latitude": BigInt.parse('9007199254740993'), "longitude": BigInt.parse('9007199254740993'), "expectedRevision": null}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"kid": null, "address": null, "zip": null, "latitude": null, "longitude": null, "autoLatitudeLongitude": null, "revision": null, "outcome": null, "canWrite": false}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.setObjectCoordinates(kid: "fixture /\u00e6?&", body: <String, Object?>{"latitude": BigInt.parse('9007199254740993'), "longitude": BigInt.parse('9007199254740993'), "expectedRevision": null});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"kid": null, "address": null, "zip": null, "latitude": null, "longitude": null, "autoLatitudeLongitude": null, "revision": null, "outcome": null, "canWrite": false}));
    expect(sends, 1);
  });

  test("wire SetObjectCoordinateProvenance", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "PUT");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/addresses/fixture%20%2F%C3%A6%3F%26/provenance");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"value": 7, "expectedRevision": null}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"kid": null, "address": null, "zip": null, "latitude": null, "longitude": null, "autoLatitudeLongitude": null, "revision": null, "outcome": null, "canWrite": false}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.setObjectCoordinateProvenance(kid: "fixture /\u00e6?&", body: <String, Object?>{"value": 7, "expectedRevision": null});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"kid": null, "address": null, "zip": null, "latitude": null, "longitude": null, "autoLatitudeLongitude": null, "revision": null, "outcome": null, "canWrite": false}));
    expect(sends, 1);
  });

  test("wire AskPortalAssistant", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/assistant/query");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"question": "fixture", "history": null}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"answer": null, "operations": null, "links": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.askPortalAssistant(body: <String, Object?>{"question": "fixture", "history": null});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"answer": null, "operations": null, "links": null}));
    expect(sends, 1);
  });

  test("wire GetBankExportCount", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/banks/export-count");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["filter"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["sort"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["direction"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["enabledOnly"], <Object?>["false"]);
      expect(request.url.queryParametersAll["fields"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["bankType"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<String, Object?>{"count": BigInt.parse('9007199254740993')}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getBankExportCount(filter: "fixture", sort: "fixture", direction: "fixture", enabledOnly: false, fields: "fixture", bankType: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"count": BigInt.parse('9007199254740993')}));
    expect(sends, 1);
  });

  test("wire GetBanks", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/banks");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["pageSize"], <Object?>["7"]);
      expect(request.url.queryParametersAll["cursor"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["filter"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["sort"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["direction"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["enabledOnly"], <Object?>["false"]);
      expect(request.url.queryParametersAll["fields"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["bankType"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<String, Object?>{"items": null, "nextCursor": null, "fields": null, "canReadBankActivationCode": false}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getBanks(pageSize: 7, cursor: "fixture", filter: "fixture", sort: "fixture", direction: "fixture", enabledOnly: false, fields: "fixture", bankType: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"items": null, "nextCursor": null, "fields": null, "canReadBankActivationCode": false}));
    expect(sends, 1);
  });

  test("wire GetActiveBankCount", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/banks/active-count");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<String, Object?>{"count": BigInt.parse('9007199254740993'), "iconKid": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getActiveBankCount();
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"count": BigInt.parse('9007199254740993'), "iconKid": null}));
    expect(sends, 1);
  });

  test("wire GetBankDocuments", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/banks/fixture%20%2F%C3%A6%3F%26/documents");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["LocationKid"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["LocationKids"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["Date"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["Search"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["UnitKids"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["Sort"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["Direction"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["UnitKid"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["From"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["Through"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["Offset"], <Object?>["7"]);
      expect(request.url.queryParametersAll["Limit"], <Object?>["7"]);
      return http.Response(encodeApiJson(<String, Object?>{"items": null, "locations": null, "units": null, "from": "2026-10-20T10:00:00Z", "through": "2026-10-20T10:00:00Z", "offset": 7, "limit": 7, "hasMore": false}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getBankDocuments(bankKid: "fixture /\u00e6?&", locationKid: "fixture", locationKids: <String>["fixture"], date: "fixture", search: "fixture", unitKids: <String>["fixture"], sort: "fixture", direction: "fixture", unitKid: "fixture", from: "fixture", through: "fixture", offset: 7, limit: 7);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"items": null, "locations": null, "units": null, "from": "2026-10-20T10:00:00Z", "through": "2026-10-20T10:00:00Z", "offset": 7, "limit": 7, "hasMore": false}));
    expect(sends, 1);
  });

  test("wire GetBankDocumentsCount", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/banks/fixture%20%2F%C3%A6%3F%26/documents/count");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["LocationKid"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["LocationKids"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["Date"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["Search"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["UnitKids"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["Sort"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["Direction"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["UnitKid"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["From"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["Through"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["Offset"], <Object?>["7"]);
      expect(request.url.queryParametersAll["Limit"], <Object?>["7"]);
      return http.Response(encodeApiJson(<String, Object?>{"count": BigInt.parse('9007199254740993'), "from": "2026-10-20T10:00:00Z", "through": "2026-10-20T10:00:00Z"}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getBankDocumentsCount(bankKid: "fixture /\u00e6?&", locationKid: "fixture", locationKids: <String>["fixture"], date: "fixture", search: "fixture", unitKids: <String>["fixture"], sort: "fixture", direction: "fixture", unitKid: "fixture", from: "fixture", through: "fixture", offset: 7, limit: 7);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"count": BigInt.parse('9007199254740993'), "from": "2026-10-20T10:00:00Z", "through": "2026-10-20T10:00:00Z"}));
    expect(sends, 1);
  });

  test("wire GetLocationDocuments", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/locations/fixture%20%2F%C3%A6%3F%26/documents");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["Date"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["Search"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["UnitKids"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["Sort"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["Direction"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["UnitKid"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["From"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["Through"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["Offset"], <Object?>["7"]);
      expect(request.url.queryParametersAll["Limit"], <Object?>["7"]);
      return http.Response(encodeApiJson(<String, Object?>{"items": null, "locations": null, "units": null, "from": "2026-10-20T10:00:00Z", "through": "2026-10-20T10:00:00Z", "offset": 7, "limit": 7, "hasMore": false}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getLocationDocuments(locationKid: "fixture /\u00e6?&", date: "fixture", search: "fixture", unitKids: <String>["fixture"], sort: "fixture", direction: "fixture", unitKid: "fixture", from: "fixture", through: "fixture", offset: 7, limit: 7);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"items": null, "locations": null, "units": null, "from": "2026-10-20T10:00:00Z", "through": "2026-10-20T10:00:00Z", "offset": 7, "limit": 7, "hasMore": false}));
    expect(sends, 1);
  });

  test("wire GetLocationDocumentsCount", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/locations/fixture%20%2F%C3%A6%3F%26/documents/count");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["Date"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["Search"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["UnitKids"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["Sort"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["Direction"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["UnitKid"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["From"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["Through"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["Offset"], <Object?>["7"]);
      expect(request.url.queryParametersAll["Limit"], <Object?>["7"]);
      return http.Response(encodeApiJson(<String, Object?>{"count": BigInt.parse('9007199254740993'), "from": "2026-10-20T10:00:00Z", "through": "2026-10-20T10:00:00Z"}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getLocationDocumentsCount(locationKid: "fixture /\u00e6?&", date: "fixture", search: "fixture", unitKids: <String>["fixture"], sort: "fixture", direction: "fixture", unitKid: "fixture", from: "fixture", through: "fixture", offset: 7, limit: 7);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"count": BigInt.parse('9007199254740993'), "from": "2026-10-20T10:00:00Z", "through": "2026-10-20T10:00:00Z"}));
    expect(sends, 1);
  });

  test("wire GetBankIcons", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/banks/icons");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["kid"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<String, Object?>{"items": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getBankIcons(kid: <String>["fixture"]);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"items": null}));
    expect(sends, 1);
  });

  test("wire GetBankLocations", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/banks/fixture%20%2F%C3%A6%3F%26/locations");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["includeAccessMasks"], <Object?>["false"]);
      return http.Response(encodeApiJson(<Object?>[<String, Object?>{"kid": null, "name": null, "enabled": false, "deleted": null, "deletedAt": null, "accessMask": null, "iconKid": null}]), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getBankLocations(bankKid: "fixture /\u00e6?&", includeAccessMasks: false);
    expect(encodeApiJson(result), encodeApiJson(<Object?>[<String, Object?>{"kid": null, "name": null, "enabled": false, "deleted": null, "deletedAt": null, "accessMask": null, "iconKid": null}]));
    expect(sends, 1);
  });

  test("wire GetBankResidentNumberFormats", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/banks/fixture%20%2F%C3%A6%3F%26/resident-number-formats");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<String, Object?>{"bankKid": null, "formats": null, "revision": null, "canWrite": false}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getBankResidentNumberFormats(bankKid: "fixture /\u00e6?&");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"bankKid": null, "formats": null, "revision": null, "canWrite": false}));
    expect(sends, 1);
  });

  test("wire SetBankResidentNumberFormats", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "PUT");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/banks/fixture%20%2F%C3%A6%3F%26/resident-number-formats");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"formats": null, "expectedRevision": null}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"bankKid": null, "formats": null, "revision": null, "canWrite": false}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.setBankResidentNumberFormats(bankKid: "fixture /\u00e6?&", body: <String, Object?>{"formats": null, "expectedRevision": null});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"bankKid": null, "formats": null, "revision": null, "canWrite": false}));
    expect(sends, 1);
  });

  test("wire GetBankResidentNumberMismatches", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/banks/fixture%20%2F%C3%A6%3F%26/resident-number-formats/mismatches");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["offset"], <Object?>["7"]);
      return http.Response(encodeApiJson(<String, Object?>{"revision": null, "total": 7, "items": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getBankResidentNumberMismatches(bankKid: "fixture /\u00e6?&", offset: 7);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"revision": null, "total": 7, "items": null}));
    expect(sends, 1);
  });

  test("wire SearchBanks", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/search/banks");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["q"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<String, Object?>{"items": null, "hasMore": false}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.searchBanks(q: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"items": null, "hasMore": false}));
    expect(sends, 1);
  });

  test("wire SearchBankActivation", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/search/bank-activation");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["q"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<String, Object?>{"items": null, "hasMore": false}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.searchBankActivation(q: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"items": null, "hasMore": false}));
    expect(sends, 1);
  });

  test("wire GetSearchBank", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/search/banks/fixture%20%2F%C3%A6%3F%26");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<String, Object?>{"items": null, "hasMore": false}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getSearchBank(bankKid: "fixture /\u00e6?&");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"items": null, "hasMore": false}));
    expect(sends, 1);
  });

  test("wire GetResidentLocationAccessLastChange", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/banks/fixture%20%2F%C3%A6%3F%26/users/fixture%20%2F%C3%A6%3F%26/locations/fixture%20%2F%C3%A6%3F%26/last-change");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<String, Object?>{"state": null, "changedAtUtc": null, "changedBy": null, "changedByIconKid": null, "terminalDelivery": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getResidentLocationAccessLastChange(bankKid: "fixture /\u00e6?&", userKid: "fixture /\u00e6?&", locationKid: "fixture /\u00e6?&");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"state": null, "changedAtUtc": null, "changedBy": null, "changedByIconKid": null, "terminalDelivery": null}));
    expect(sends, 1);
  });

  test("wire GetResidentTagLastChange", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/banks/fixture%20%2F%C3%A6%3F%26/users/fixture%20%2F%C3%A6%3F%26/tags/fixture%20%2F%C3%A6%3F%26/last-change");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["includePreviousOwners"], <Object?>["false"]);
      return http.Response(encodeApiJson(<String, Object?>{"changedAtUtc": null, "changedBy": null, "addedAtUtc": null, "addedBy": null, "latestPurchase": <String, Object?>{"entryKid": null, "recordedAtUtc": "2026-10-20T10:00:00Z", "amountMinor": BigInt.parse('9007199254740993'), "currency": null, "period": null, "locationName": null, "locationIconKid": null, "unitName": null, "unitIconKid": null}, "state": null, "changedByIconKid": null, "previousOwners": null, "terminalDelivery": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getResidentTagLastChange(bankKid: "fixture /\u00e6?&", userKid: "fixture /\u00e6?&", tagKid: "fixture /\u00e6?&", includePreviousOwners: false);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"changedAtUtc": null, "changedBy": null, "addedAtUtc": null, "addedBy": null, "latestPurchase": <String, Object?>{"entryKid": null, "recordedAtUtc": "2026-10-20T10:00:00Z", "amountMinor": BigInt.parse('9007199254740993'), "currency": null, "period": null, "locationName": null, "locationIconKid": null, "unitName": null, "unitIconKid": null}, "state": null, "changedByIconKid": null, "previousOwners": null, "terminalDelivery": null}));
    expect(sends, 1);
  });

  test("wire GetBankUserExportCount", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/banks/fixture%20%2F%C3%A6%3F%26/users/export-count");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["filter"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["sort"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["direction"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["locationKid"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["deleted"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["locationKids"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<String, Object?>{"count": BigInt.parse('9007199254740993')}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getBankUserExportCount(bankKid: "fixture /\u00e6?&", filter: "fixture", sort: "fixture", direction: "fixture", locationKid: "fixture", deleted: "fixture", locationKids: <String>["fixture"]);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"count": BigInt.parse('9007199254740993')}));
    expect(sends, 1);
  });

  test("wire GetBankUsers", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/banks/fixture%20%2F%C3%A6%3F%26/users");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["pageSize"], <Object?>["7"]);
      expect(request.url.queryParametersAll["cursor"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["sort"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["direction"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["filter"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["userKid"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["locationKid"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["deleted"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["locationKids"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["includeActivationCode"], <Object?>["false"]);
      expect(request.url.queryParametersAll["enabledLocationsOnly"], <Object?>["false"]);
      return http.Response(encodeApiJson(<String, Object?>{"items": null, "previousCursor": null, "nextCursor": null, "scanLimitReached": false, "canReadActivationCodes": false}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getBankUsers(bankKid: "fixture /\u00e6?&", pageSize: 7, cursor: "fixture", sort: "fixture", direction: "fixture", filter: "fixture", userKid: "fixture", locationKid: "fixture", deleted: "fixture", locationKids: <String>["fixture"], includeActivationCode: false, enabledLocationsOnly: false);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"items": null, "previousCursor": null, "nextCursor": null, "scanLimitReached": false, "canReadActivationCodes": false}));
    expect(sends, 1);
  });

  test("wire CreateBankUser", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/banks/fixture%20%2F%C3%A6%3F%26/users");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"action": null, "revision": null, "name": null, "number": null, "deleteAtUtc": null, "tagKid": null, "state": null, "locationKid": null, "attributes": null, "icon": null, "expectedState": null, "transferTag": false}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"kid": null, "revision": null, "name": null, "number": null, "deletedAtUtc": null, "deleteAtUtc": null, "locations": null, "tags": null, "attributes": null, "canWrite": false, "canCreate": false, "synchronization": null, "canDelete": false, "canRenameExternalId": false, "canRename": false, "iconKid": null, "availableIcons": null, "canEditIcon": false}), 201);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.createBankUser(bankKid: "fixture /\u00e6?&", body: <String, Object?>{"action": null, "revision": null, "name": null, "number": null, "deleteAtUtc": null, "tagKid": null, "state": null, "locationKid": null, "attributes": null, "icon": null, "expectedState": null, "transferTag": false});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"kid": null, "revision": null, "name": null, "number": null, "deletedAtUtc": null, "deleteAtUtc": null, "locations": null, "tags": null, "attributes": null, "canWrite": false, "canCreate": false, "synchronization": null, "canDelete": false, "canRenameExternalId": false, "canRename": false, "iconKid": null, "availableIcons": null, "canEditIcon": false}));
    expect(sends, 1);
  });

  test("wire GetBankBookings", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/banks/fixture%20%2F%C3%A6%3F%26/bookings");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["from"], <Object?>["2026-10-20"]);
      expect(request.url.queryParametersAll["through"], <Object?>["2026-10-20"]);
      expect(request.url.queryParametersAll["locationKid"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["unitKid"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["userKid"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["status"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["search"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["offset"], <Object?>["7"]);
      expect(request.url.queryParametersAll["limit"], <Object?>["7"]);
      expect(request.url.queryParametersAll["locationKids"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<String, Object?>{"items": null, "units": null, "from": "2026-10-20", "through": "2026-10-20", "offset": 7, "limit": 7, "hasMore": false}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getBankBookings(bankKid: "fixture /\u00e6?&", from: "2026-10-20", through: "2026-10-20", locationKid: "fixture", unitKid: "fixture", userKid: "fixture", status: "fixture", search: "fixture", offset: 7, limit: 7, locationKids: <String>["fixture"]);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"items": null, "units": null, "from": "2026-10-20", "through": "2026-10-20", "offset": 7, "limit": 7, "hasMore": false}));
    expect(sends, 1);
  });

  test("wire ExecuteBankBookingCommand", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/banks/fixture%20%2F%C3%A6%3F%26/bookings/fixture%20%2F%C3%A6%3F%26/commands");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"action": null}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"kid": null, "locationKid": null, "unitKid": null, "userKid": null, "startLocal": null, "endLocal": null, "weeklyMinute": null, "durationMinutes": 7, "recordedAtUtc": "2026-10-20T10:00:00Z", "cancelled": false, "synced": false, "source": null, "userName": null, "userNumber": null, "locationName": null, "unitName": null, "canCancel": false, "canRestore": false, "unitIconKid": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.executeBankBookingCommand(bankKid: "fixture /\u00e6?&", bookingKid: "fixture /\u00e6?&", body: <String, Object?>{"action": null});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"kid": null, "locationKid": null, "unitKid": null, "userKid": null, "startLocal": null, "endLocal": null, "weeklyMinute": null, "durationMinutes": 7, "recordedAtUtc": "2026-10-20T10:00:00Z", "cancelled": false, "synced": false, "source": null, "userName": null, "userNumber": null, "locationName": null, "unitName": null, "canCancel": false, "canRestore": false, "unitIconKid": null}));
    expect(sends, 1);
  });

  test("wire GetCameraNearestLocation", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/camera/nearest-location");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["latitude"], <Object?>["1.25"]);
      expect(request.url.queryParametersAll["longitude"], <Object?>["1.25"]);
      expect(request.url.queryParametersAll["accuracyMeters"], <Object?>["1.25"]);
      return http.Response(encodeApiJson(<String, Object?>{"resourceKid": null, "name": null, "iconKid": null, "requiresProximityCheck": false, "latitude": null, "longitude": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getCameraNearestLocation(latitude: 1.25, longitude: 1.25, accuracyMeters: 1.25);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"resourceKid": null, "name": null, "iconKid": null, "requiresProximityCheck": false, "latitude": null, "longitude": null}));
    expect(sends, 1);
  });

  test("wire GetCameraResource", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/camera/resource");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["resourceKid"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<String, Object?>{"resourceKid": null, "name": null, "iconKid": null, "requiresProximityCheck": false, "latitude": null, "longitude": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getCameraResource(resourceKid: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"resourceKid": null, "name": null, "iconKid": null, "requiresProximityCheck": false, "latitude": null, "longitude": null}));
    expect(sends, 1);
  });

  test("wire GetCameraAvailability", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/camera/availability");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["resourceKid"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<String, Object?>{"hasCaptures": false, "isDegraded": false, "canCapture": false}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getCameraAvailability(resourceKid: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"hasCaptures": false, "isDegraded": false, "canCapture": false}));
    expect(sends, 1);
  });

  test("wire PrepareCameraCapture", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/camera/prepare");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"resourceKid": null, "kind": null, "originalFileName": null, "originalNameAvailable": false, "capturedAtUtc": "2026-10-20T10:00:00Z", "mediaLength": BigInt.parse('9007199254740993'), "mediaSha256": null, "sensorData": <String, Object?>{}, "motionLength": null, "motionSha256": null, "text": null, "noteAttachment": false}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"uploadToken": null, "textBound": false, "attachmentBound": false}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.prepareCameraCapture(body: <String, Object?>{"resourceKid": null, "kind": null, "originalFileName": null, "originalNameAvailable": false, "capturedAtUtc": "2026-10-20T10:00:00Z", "mediaLength": BigInt.parse('9007199254740993'), "mediaSha256": null, "sensorData": <String, Object?>{}, "motionLength": null, "motionSha256": null, "text": null, "noteAttachment": false});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"uploadToken": null, "textBound": false, "attachmentBound": false}));
    expect(sends, 1);
  });

  test("wire SaveCameraCapture", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/camera");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["background"], <Object?>["false"]);
      return http.Response(encodeApiJson(<String, Object?>{"captureId": null, "resourceKid": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.saveCameraCapture(background: false, body: <String, Object?>{"uploadToken": "fixture", "original": ApiUploadFile(() => Stream.value([1, 2, 3]), 3, 'fixture.bin'), "motion": ApiUploadFile(() => Stream.value([1, 2, 3]), 3, 'fixture.bin')});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"captureId": null, "resourceKid": null}));
    expect(sends, 1);
  });

  test("wire GetCameraCaptures", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/camera");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["resourceKid"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["cursor"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<String, Object?>{"items": null, "nextCursor": null, "isDegraded": false}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getCameraCaptures(resourceKid: "fixture", cursor: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"items": null, "nextCursor": null, "isDegraded": false}));
    expect(sends, 1);
  });

  test("wire ConfirmCameraCapture", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/camera/confirmation");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"uploadToken": null}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"confirmed": false, "errorCode": null, "processingPercent": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.confirmCameraCapture(body: <String, Object?>{"uploadToken": null});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"confirmed": false, "errorCode": null, "processingPercent": null}));
    expect(sends, 1);
  });

  test("wire GetCameraCaptureContent", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/camera/fixture%20%2F%C3%A6%3F%26/content");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["part"], <Object?>["fixture"]);
      expect(request.headers["Range"], "fixture");
      return http.Response.bytes([1, 2, 3], 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getCameraCaptureContent(id: "fixture /\u00e6?&", partValue: "fixture", range: "fixture");
    expect(await result.chunks.expand((chunk) => chunk).toList(), [1, 2, 3]);
    expect(sends, 1);
  });

  test("wire GetRecentCameraPhotoMetadata", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/camera/recent/fixture%20%2F%C3%A6%3F%26/metadata");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response.bytes([1, 2, 3], 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getRecentCameraPhotoMetadata(id: "fixture /\u00e6?&");
    expect(await result.chunks.expand((chunk) => chunk).toList(), [1, 2, 3]);
    expect(sends, 1);
  });

  test("wire GetCameraNote", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/camera/notes/fixture%20%2F%C3%A6%3F%26");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["resourceKid"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<String, Object?>{"id": null, "captureId": null, "resourceKid": null, "ownerKid": null, "fileName": null, "kind": null, "capturedAtUtc": "2026-10-20T10:00:00Z", "hasPreview": false, "hasMotion": false, "hasPlayback": false, "bankName": null, "locationName": null, "unitName": null, "canMove": false}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getCameraNote(media: "fixture /\u00e6?&", resourceKid: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"id": null, "captureId": null, "resourceKid": null, "ownerKid": null, "fileName": null, "kind": null, "capturedAtUtc": "2026-10-20T10:00:00Z", "hasPreview": false, "hasMotion": false, "hasPlayback": false, "bankName": null, "locationName": null, "unitName": null, "canMove": false}));
    expect(sends, 1);
  });

  test("wire MoveCameraCapture", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/camera/move");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"id": null, "fromResourceKid": null, "toResourceKid": null}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"captureId": null, "resourceKid": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.moveCameraCapture(body: <String, Object?>{"id": null, "fromResourceKid": null, "toResourceKid": null});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"captureId": null, "resourceKid": null}));
    expect(sends, 1);
  });

  test("wire MigrateCameraCapture", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/camera/migration");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"cursor": null, "expectedCaptureId": null}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"captureId": null, "complete": false, "nextCursor": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.migrateCameraCapture(body: <String, Object?>{"cursor": null, "expectedCaptureId": null});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"captureId": null, "complete": false, "nextCursor": null}));
    expect(sends, 1);
  });

  test("wire GetChecklist", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/settlement-checklist");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["scopeKid"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["includeResolved"], <Object?>["false"]);
      expect(request.url.queryParametersAll["pageSize"], <Object?>["7"]);
      expect(request.url.queryParametersAll["cursor"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<String, Object?>{"items": null, "nextCursor": null, "readAtUtc": "2026-10-20T10:00:00Z"}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getChecklist(scopeKid: "fixture", includeResolved: false, pageSize: 7, cursor: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"items": null, "nextCursor": null, "readAtUtc": "2026-10-20T10:00:00Z"}));
    expect(sends, 1);
  });

  test("wire GetChecklistPeriod", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/settlement-checklist/fixture%20%2F%C3%A6%3F%26");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<String, Object?>{"kid": null, "bankKid": null, "locationKid": null, "period": 7, "isLatest": false, "bankName": null, "locationName": null, "hardware": null, "periodDateUtc": null, "nextSettlementUtc": null, "lastRunUtc": null, "updatedAtUtc": null, "hidden": false, "onChecklist": false, "scheduleStatus": null, "processing": <String, Object?>{"invoice": <String, Object?>{}, "soapInvoice": <String, Object?>{}, "soapCredit": <String, Object?>{}, "easyPay": <String, Object?>{}}}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getChecklistPeriod(periodKid: "fixture /\u00e6?&");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"kid": null, "bankKid": null, "locationKid": null, "period": 7, "isLatest": false, "bankName": null, "locationName": null, "hardware": null, "periodDateUtc": null, "nextSettlementUtc": null, "lastRunUtc": null, "updatedAtUtc": null, "hidden": false, "onChecklist": false, "scheduleStatus": null, "processing": <String, Object?>{"invoice": <String, Object?>{}, "soapInvoice": <String, Object?>{}, "soapCredit": <String, Object?>{}, "easyPay": <String, Object?>{}}}));
    expect(sends, 1);
  });

  test("wire GetMyWallboardDatabaseLoadHistory", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/session/me/wallboards/database-load-history");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<String, Object?>{"fromUtc": "2026-10-20T10:00:00Z", "toUtc": "2026-10-20T10:00:00Z", "fetchedAtUtc": "2026-10-20T10:00:00Z", "refreshAfterSeconds": 7, "series": null, "cpuSeries": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getMyWallboardDatabaseLoadHistory();
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"fromUtc": "2026-10-20T10:00:00Z", "toUtc": "2026-10-20T10:00:00Z", "fetchedAtUtc": "2026-10-20T10:00:00Z", "refreshAfterSeconds": 7, "series": null, "cpuSeries": null}));
    expect(sends, 1);
  });

  test("wire GetWallboardDisplayDatabaseLoadHistory", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/session/me/wallboards/display/fixture%20%2F%C3%A6%3F%26/database-load-history");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["portrait"], <Object?>["false"]);
      return http.Response(encodeApiJson(<String, Object?>{"fromUtc": "2026-10-20T10:00:00Z", "toUtc": "2026-10-20T10:00:00Z", "fetchedAtUtc": "2026-10-20T10:00:00Z", "refreshAfterSeconds": 7, "series": null, "cpuSeries": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getWallboardDisplayDatabaseLoadHistory(displayId: "fixture /\u00e6?&", portrait: false);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"fromUtc": "2026-10-20T10:00:00Z", "toUtc": "2026-10-20T10:00:00Z", "fetchedAtUtc": "2026-10-20T10:00:00Z", "refreshAfterSeconds": 7, "series": null, "cpuSeries": null}));
    expect(sends, 1);
  });

  test("wire ExportBankAccount", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/banks/fixture%20%2F%C3%A6%3F%26/account/export");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["From"], <Object?>["2026-10-20"]);
      expect(request.url.queryParametersAll["Through"], <Object?>["2026-10-20"]);
      expect(request.url.queryParametersAll["TimeZone"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["Period"], <Object?>["7"]);
      expect(request.url.queryParametersAll["LocationKid"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["LocationKids"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["UnitKid"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["UnitKids"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["UserKid"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["Kind"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["IncludeZero"], <Object?>["false"]);
      expect(request.url.queryParametersAll["IncludeBookings"], <Object?>["false"]);
      expect(request.url.queryParametersAll["IncludeMonthly"], <Object?>["false"]);
      expect(request.url.queryParametersAll["Offset"], <Object?>["7"]);
      expect(request.url.queryParametersAll["Limit"], <Object?>["7"]);
      expect(request.url.queryParametersAll["format"], <Object?>["fixture"]);
      return http.Response.bytes([1, 2, 3], 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.exportBankAccount(bankKid: "fixture /\u00e6?&", from: "2026-10-20", through: "2026-10-20", timeZone: "fixture", period: 7, locationKid: "fixture", locationKids: <String>["fixture"], unitKid: "fixture", unitKids: <String>["fixture"], userKid: "fixture", kind: "fixture", includeZero: false, includeBookings: false, includeMonthly: false, offset: 7, limit: 7, format: "fixture");
    expect(await result.chunks.expand((chunk) => chunk).toList(), [1, 2, 3]);
    expect(sends, 1);
  });

  test("wire ExportBankUsers", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/banks/fixture%20%2F%C3%A6%3F%26/users/export");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["filter"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["locationKid"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["deleted"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["sort"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["direction"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["locationKids"], <Object?>["fixture"]);
      return http.Response.bytes([1, 2, 3], 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.exportBankUsers(bankKid: "fixture /\u00e6?&", filter: "fixture", locationKid: "fixture", deleted: "fixture", sort: "fixture", direction: "fixture", locationKids: <String>["fixture"]);
    expect(await result.chunks.expand((chunk) => chunk).toList(), [1, 2, 3]);
    expect(sends, 1);
  });

  test("wire DownloadBankSettlement", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/banks/fixture%20%2F%C3%A6%3F%26/settlements/7/download");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["format"], <Object?>["fixture"]);
      return http.Response.bytes([1, 2, 3], 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.downloadBankSettlement(bankKid: "fixture /\u00e6?&", period: 7, format: "fixture");
    expect(await result.chunks.expand((chunk) => chunk).toList(), [1, 2, 3]);
    expect(sends, 1);
  });

  test("wire DownloadUnitDocumentCsv", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/documents/fixture%20%2F%C3%A6%3F%26/table.csv");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["States"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["Settings"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["HistoricalMeasurements"], <Object?>["false"]);
      return http.Response.bytes([1, 2, 3], 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.downloadUnitDocumentCsv(cycleKid: "fixture /\u00e6?&", states: "fixture", settings: "fixture", historicalMeasurements: false);
    expect(await result.chunks.expand((chunk) => chunk).toList(), [1, 2, 3]);
    expect(sends, 1);
  });

  test("wire DownloadUnitDocumentXls", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/documents/fixture%20%2F%C3%A6%3F%26/table.xls");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["States"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["Settings"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["HistoricalMeasurements"], <Object?>["false"]);
      return http.Response.bytes([1, 2, 3], 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.downloadUnitDocumentXls(cycleKid: "fixture /\u00e6?&", states: "fixture", settings: "fixture", historicalMeasurements: false);
    expect(await result.chunks.expand((chunk) => chunk).toList(), [1, 2, 3]);
    expect(sends, 1);
  });

  test("wire GetBankErrors", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/banks/fixture%20%2F%C3%A6%3F%26/errors");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["days"], <Object?>["7"]);
      expect(request.url.queryParametersAll["level"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["includeAcknowledged"], <Object?>["false"]);
      expect(request.url.queryParametersAll["pageSize"], <Object?>["7"]);
      expect(request.url.queryParametersAll["cursor"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<String, Object?>{"items": null, "nextCursor": null, "fromUtc": "2026-10-20T10:00:00Z", "untilUtc": "2026-10-20T10:00:00Z"}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getBankErrors(bankKid: "fixture /\u00e6?&", days: 7, level: "fixture", includeAcknowledged: false, pageSize: 7, cursor: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"items": null, "nextCursor": null, "fromUtc": "2026-10-20T10:00:00Z", "untilUtc": "2026-10-20T10:00:00Z"}));
    expect(sends, 1);
  });

  test("wire GetError", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/errors/fixture%20%2F%C3%A6%3F%26");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<String, Object?>{"kid": null, "bankKid": null, "locationKid": null, "unitKid": null, "bankName": null, "locationName": null, "unitName": null, "unitType": null, "timestampUtc": "2026-10-20T10:00:00Z", "severity": null, "level": null, "code": null, "count": null, "description": null, "payloadFormat": null, "acknowledged": false, "revision": null, "canAcknowledge": false}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getError(errorKid: "fixture /\u00e6?&");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"kid": null, "bankKid": null, "locationKid": null, "unitKid": null, "bankName": null, "locationName": null, "unitName": null, "unitType": null, "timestampUtc": "2026-10-20T10:00:00Z", "severity": null, "level": null, "code": null, "count": null, "description": null, "payloadFormat": null, "acknowledged": false, "revision": null, "canAcknowledge": false}));
    expect(sends, 1);
  });

  test("wire AcknowledgeError", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/errors/fixture%20%2F%C3%A6%3F%26/acknowledge");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"expectedRevision": null}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"kid": null, "bankKid": null, "locationKid": null, "unitKid": null, "bankName": null, "locationName": null, "unitName": null, "unitType": null, "timestampUtc": "2026-10-20T10:00:00Z", "severity": null, "level": null, "code": null, "count": null, "description": null, "payloadFormat": null, "acknowledged": false, "revision": null, "canAcknowledge": false}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.acknowledgeError(errorKid: "fixture /\u00e6?&", body: <String, Object?>{"expectedRevision": null});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"kid": null, "bankKid": null, "locationKid": null, "unitKid": null, "bankName": null, "locationName": null, "unitName": null, "unitType": null, "timestampUtc": "2026-10-20T10:00:00Z", "severity": null, "level": null, "code": null, "count": null, "description": null, "payloadFormat": null, "acknowledged": false, "revision": null, "canAcknowledge": false}));
    expect(sends, 1);
  });

  test("wire GetHostingLogs", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/hosting/logs");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["environment"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["application"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<String, Object?>{"environment": null, "application": null, "fetchedAtUtc": "2026-10-20T10:00:00Z", "lines": null, "truncated": false}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getHostingLogs(environment: "fixture", application: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"environment": null, "application": null, "fetchedAtUtc": "2026-10-20T10:00:00Z", "lines": null, "truncated": false}));
    expect(sends, 1);
  });

  test("wire GetHostingMetrics", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/hosting/metrics");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["environment"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["application"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["hours"], <Object?>["7"]);
      return http.Response(encodeApiJson(<String, Object?>{"environment": null, "application": null, "fromUtc": "2026-10-20T10:00:00Z", "toUtc": "2026-10-20T10:00:00Z", "fetchedAtUtc": "2026-10-20T10:00:00Z", "refreshAfterSeconds": 7, "metrics": null, "bandwidth": <String, Object?>{"dateUtc": "2026-10-20", "bytes": null, "errorCode": null}}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getHostingMetrics(environment: "fixture", application: "fixture", hours: 7);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"environment": null, "application": null, "fromUtc": "2026-10-20T10:00:00Z", "toUtc": "2026-10-20T10:00:00Z", "fetchedAtUtc": "2026-10-20T10:00:00Z", "refreshAfterSeconds": 7, "metrics": null, "bandwidth": <String, Object?>{"dateUtc": "2026-10-20", "bytes": null, "errorCode": null}}));
    expect(sends, 1);
  });

  test("wire SetInstallerIcon", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/installers/fixture%20%2F%C3%A6%3F%26/icon");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"icon": null, "expectedRevision": null}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"kid": null, "iconRevision": null, "availableIcons": null, "iconKid": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.setInstallerIcon(installerKid: "fixture /\u00e6?&", body: <String, Object?>{"icon": null, "expectedRevision": null});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"kid": null, "iconRevision": null, "availableIcons": null, "iconKid": null}));
    expect(sends, 1);
  });

  test("wire ChangeInstallerMarker", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/installers/fixture%20%2F%C3%A6%3F%26/markers");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"action": null, "expectedRevision": null, "tagId": null, "name": null}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"installerKid": null, "markerRevision": null, "nameRevision": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.changeInstallerMarker(installerKid: "fixture /\u00e6?&", body: <String, Object?>{"action": null, "expectedRevision": null, "tagId": null, "name": null});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"installerKid": null, "markerRevision": null, "nameRevision": null}));
    expect(sends, 1);
  });

  test("wire GetInstallerExportCount", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/installers/export-count");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["filter"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["sort"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["direction"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["includeActivationCode"], <Object?>["false"]);
      return http.Response(encodeApiJson(<String, Object?>{"count": BigInt.parse('9007199254740993')}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getInstallerExportCount(filter: "fixture", sort: "fixture", direction: "fixture", includeActivationCode: false);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"count": BigInt.parse('9007199254740993')}));
    expect(sends, 1);
  });

  test("wire GetInstallers", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/installers");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["pageSize"], <Object?>["7"]);
      expect(request.url.queryParametersAll["cursor"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["filter"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["sort"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["direction"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["includeActivationCode"], <Object?>["false"]);
      return http.Response(encodeApiJson(<String, Object?>{"items": null, "nextCursor": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getInstallers(pageSize: 7, cursor: "fixture", filter: "fixture", sort: "fixture", direction: "fixture", includeActivationCode: false);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"items": null, "nextCursor": null}));
    expect(sends, 1);
  });

  test("wire GetInstallerTagReview", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/installers/tag-review");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<Object?>[<String, Object?>{"installerKid": null, "name": null, "iconKid": null, "tagKid": null, "lastUsedAt": null}]), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getInstallerTagReview();
    expect(encodeApiJson(result), encodeApiJson(<Object?>[<String, Object?>{"installerKid": null, "name": null, "iconKid": null, "tagKid": null, "lastUsedAt": null}]));
    expect(sends, 1);
  });

  test("wire GetInstallerActivity", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/installers/fixture%20%2F%C3%A6%3F%26/activity");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<Object?>[<String, Object?>{"placeKid": null, "activeAtUtc": "2026-10-20T10:00:00Z"}]), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getInstallerActivity(installerKid: "fixture /\u00e6?&");
    expect(encodeApiJson(result), encodeApiJson(<Object?>[<String, Object?>{"placeKid": null, "activeAtUtc": "2026-10-20T10:00:00Z"}]));
    expect(sends, 1);
  });

  test("wire GetInstallerChanges", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/installers/fixture%20%2F%C3%A6%3F%26/changes/fixture%20%2F%C3%A6%3F%26");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["after"], <Object?>["9007199254740993"]);
      return http.Response(encodeApiJson(<String, Object?>{"items": null, "nextAfter": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getInstallerChanges(installerKid: "fixture /\u00e6?&", locationKid: "fixture /\u00e6?&", after: BigInt.parse('9007199254740993'));
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"items": null, "nextAfter": null}));
    expect(sends, 1);
  });

  test("wire GetInstallerChangeHistory", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/installers/fixture%20%2F%C3%A6%3F%26/changes/fixture%20%2F%C3%A6%3F%26/history");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["beforeMs2000"], <Object?>["9007199254740993"]);
      expect(request.url.queryParametersAll["beforeUnit"], <Object?>["7"]);
      return http.Response(encodeApiJson(<String, Object?>{"items": null, "nextBeforeMs2000": null, "nextBeforeUnit": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getInstallerChangeHistory(installerKid: "fixture /\u00e6?&", locationKid: "fixture /\u00e6?&", beforeMs2000: BigInt.parse('9007199254740993'), beforeUnit: 7);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"items": null, "nextBeforeMs2000": null, "nextBeforeUnit": null}));
    expect(sends, 1);
  });

  test("wire GetInstaller", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/installers/fixture%20%2F%C3%A6%3F%26");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<String, Object?>{"installer": <String, Object?>{"kid": null, "name": null, "email": null, "locations": null, "tags": null, "deleted": false, "deletedAt": null, "enabled": null, "lastActiveAt": null, "lastActivePlaceKid": null, "markerRevision": null, "canEditMarkers": false, "canAddTag": false, "canRename": false, "nameRevision": null, "activationCode": null, "iconKid": null}, "canEditIcon": false, "iconRevision": null, "availableIcons": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getInstaller(installerKid: "fixture /\u00e6?&");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"installer": <String, Object?>{"kid": null, "name": null, "email": null, "locations": null, "tags": null, "deleted": false, "deletedAt": null, "enabled": null, "lastActiveAt": null, "lastActivePlaceKid": null, "markerRevision": null, "canEditMarkers": false, "canAddTag": false, "canRename": false, "nameRevision": null, "activationCode": null, "iconKid": null}, "canEditIcon": false, "iconRevision": null, "availableIcons": null}));
    expect(sends, 1);
  });

  test("wire GetLiveLogs", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/diagnostics/live-logs");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<String, Object?>{"tenantKid": null, "fetchedAtUtc": "2026-10-20T10:00:00Z", "refreshAfterSeconds": 7, "servers": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getLiveLogs();
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"tenantKid": null, "fetchedAtUtc": "2026-10-20T10:00:00Z", "refreshAfterSeconds": 7, "servers": null}));
    expect(sends, 1);
  });

  test("wire CreateBankLocation", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/banks/fixture%20%2F%C3%A6%3F%26/location-creation");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"requestId": "fixture"}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"requestId": "fixture", "state": null, "locationKid": null, "name": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.createBankLocation(bankKid: "fixture /\u00e6?&", body: <String, Object?>{"requestId": "fixture"});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"requestId": "fixture", "state": null, "locationKid": null, "name": null}));
    expect(sends, 1);
  });

  test("wire GetBankLocationCreation", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/banks/fixture%20%2F%C3%A6%3F%26/location-creation");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["requestId"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<String, Object?>{"requestId": "fixture", "state": null, "locationKid": null, "name": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getBankLocationCreation(bankKid: "fixture /\u00e6?&", requestId: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"requestId": "fixture", "state": null, "locationKid": null, "name": null}));
    expect(sends, 1);
  });

  test("wire GetLocationResidentNumberMask", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/locations/fixture%20%2F%C3%A6%3F%26/resident-number-mask");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<String, Object?>{"locationKid": null, "mask": null, "revision": null, "canWrite": false}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getLocationResidentNumberMask(locationKid: "fixture /\u00e6?&");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"locationKid": null, "mask": null, "revision": null, "canWrite": false}));
    expect(sends, 1);
  });

  test("wire SetLocationResidentNumberMask", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "PUT");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/locations/fixture%20%2F%C3%A6%3F%26/resident-number-mask");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"mask": null, "expectedRevision": null}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"locationKid": null, "mask": null, "revision": null, "canWrite": false}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.setLocationResidentNumberMask(locationKid: "fixture /\u00e6?&", body: <String, Object?>{"mask": null, "expectedRevision": null});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"locationKid": null, "mask": null, "revision": null, "canWrite": false}));
    expect(sends, 1);
  });

  test("wire GetLocationName", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/locations/fixture%20%2F%C3%A6%3F%26/name");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<String, Object?>{"name": null, "revision": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getLocationName(locationKid: "fixture /\u00e6?&");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"name": null, "revision": null}));
    expect(sends, 1);
  });

  test("wire SetLocationName", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "PUT");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/locations/fixture%20%2F%C3%A6%3F%26/name");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"name": null, "expectedRevision": null}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"name": null, "revision": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.setLocationName(locationKid: "fixture /\u00e6?&", body: <String, Object?>{"name": null, "expectedRevision": null});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"name": null, "revision": null}));
    expect(sends, 1);
  });

  test("wire GetActiveLocationCount", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/locations/active-count");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["bankKid"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<String, Object?>{"count": BigInt.parse('9007199254740993'), "iconKid": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getActiveLocationCount(bankKid: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"count": BigInt.parse('9007199254740993'), "iconKid": null}));
    expect(sends, 1);
  });

  test("wire GetLocations", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/locations");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["pageSize"], <Object?>["7"]);
      expect(request.url.queryParametersAll["cursor"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["filter"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["sort"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["direction"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["enabledOnly"], <Object?>["false"]);
      expect(request.url.queryParametersAll["fields"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["includeCoordinates"], <Object?>["false"]);
      expect(request.url.queryParametersAll["bankKid"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["includeBankStatus"], <Object?>["false"]);
      expect(request.url.queryParametersAll["includeInstallerLetter"], <Object?>["false"]);
      return http.Response(encodeApiJson(<String, Object?>{"items": null, "nextCursor": null, "hasAllBanksAccess": false, "fields": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getLocations(pageSize: 7, cursor: "fixture", filter: "fixture", sort: "fixture", direction: "fixture", enabledOnly: false, fields: "fixture", includeCoordinates: false, bankKid: "fixture", includeBankStatus: false, includeInstallerLetter: false);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"items": null, "nextCursor": null, "hasAllBanksAccess": false, "fields": null}));
    expect(sends, 1);
  });

  test("wire GetLocationCount", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/locations/count");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["filter"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["sort"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["direction"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["enabledOnly"], <Object?>["false"]);
      expect(request.url.queryParametersAll["fields"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["bankKid"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<String, Object?>{"count": BigInt.parse('9007199254740993')}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getLocationCount(filter: "fixture", sort: "fixture", direction: "fixture", enabledOnly: false, fields: "fixture", bankKid: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"count": BigInt.parse('9007199254740993')}));
    expect(sends, 1);
  });

  test("wire SearchLocations", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/search/locations");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["q"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<String, Object?>{"items": null, "hasMore": false}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.searchLocations(q: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"items": null, "hasMore": false}));
    expect(sends, 1);
  });

  test("wire SearchLocationActivation", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/search/location-activation");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["q"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<String, Object?>{"items": null, "hasMore": false}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.searchLocationActivation(q: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"items": null, "hasMore": false}));
    expect(sends, 1);
  });

  test("wire GetLocationBookingCalendars", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/locations/fixture%20%2F%C3%A6%3F%26/booking-calendars");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.headers["Accept-Language"], "fixture");
      expect(request.url.queryParametersAll["from"], <Object?>["2026-10-20"]);
      expect(request.url.queryParametersAll["days"], <Object?>["7"]);
      return http.Response(encodeApiJson(<String, Object?>{"locationKid": null, "groups": null, "timeZone": null, "from": "2026-10-20", "days": 7}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getLocationBookingCalendars(locationKid: "fixture /\u00e6?&", acceptLanguage: "fixture", from: "2026-10-20", days: 7);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"locationKid": null, "groups": null, "timeZone": null, "from": "2026-10-20", "days": 7}));
    expect(sends, 1);
  });

  test("wire GetLocationBookingRules", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/locations/fixture%20%2F%C3%A6%3F%26/booking-rules");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.headers["Accept-Language"], "fixture");
      return http.Response(encodeApiJson(<String, Object?>{"locationKid": null, "calculatedAt": "2026-10-20T10:00:00Z", "groups": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getLocationBookingRules(locationKid: "fixture /\u00e6?&", acceptLanguage: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"locationKid": null, "calculatedAt": "2026-10-20T10:00:00Z", "groups": null}));
    expect(sends, 1);
  });

  test("wire GetControllerOverview", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/controllers/fixture%20%2F%C3%A6%3F%26");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.headers["Accept-Language"], "fixture");
      return http.Response(encodeApiJson(<String, Object?>{"location": <String, Object?>{"kid": null, "name": null, "iconKid": null}, "unit": <String, Object?>{"kid": null, "name": null, "cycle": null, "cycleText": null, "unitType": null, "unitTypeName": null, "unitTypeSource": null, "iconKid": null, "progress": <String, Object?>{}, "terminal": <String, Object?>{}}, "descriptorAvailable": false, "settingGroups": null, "stateGroups": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getControllerOverview(controllerKid: "fixture /\u00e6?&", acceptLanguage: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"location": <String, Object?>{"kid": null, "name": null, "iconKid": null}, "unit": <String, Object?>{"kid": null, "name": null, "cycle": null, "cycleText": null, "unitType": null, "unitTypeName": null, "unitTypeSource": null, "iconKid": null, "progress": <String, Object?>{}, "terminal": <String, Object?>{}}, "descriptorAvailable": false, "settingGroups": null, "stateGroups": null}));
    expect(sends, 1);
  });

  test("wire GetControllerGroup", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/controllers/fixture%20%2F%C3%A6%3F%26/groups/fixture%20%2F%C3%A6%3F%26/fixture%20%2F%C3%A6%3F%26");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.headers["Accept-Language"], "fixture");
      return http.Response(encodeApiJson(<String, Object?>{"location": <String, Object?>{"kid": null, "name": null, "iconKid": null}, "unit": <String, Object?>{"kid": null, "name": null, "cycle": null, "cycleText": null, "unitType": null, "unitTypeName": null, "unitTypeSource": null, "iconKid": null, "progress": <String, Object?>{}, "terminal": <String, Object?>{}}, "kind": null, "group": null, "items": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getControllerGroup(controllerKid: "fixture /\u00e6?&", kind: "fixture /\u00e6?&", group: "fixture /\u00e6?&", acceptLanguage: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"location": <String, Object?>{"kid": null, "name": null, "iconKid": null}, "unit": <String, Object?>{"kid": null, "name": null, "cycle": null, "cycleText": null, "unitType": null, "unitTypeName": null, "unitTypeSource": null, "iconKid": null, "progress": <String, Object?>{}, "terminal": <String, Object?>{}}, "kind": null, "group": null, "items": null}));
    expect(sends, 1);
  });

  test("wire GetLocationUnits", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/locations/fixture%20%2F%C3%A6%3F%26/units");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.headers["Accept-Language"], "fixture");
      return http.Response(encodeApiJson(<String, Object?>{"location": <String, Object?>{"kid": null, "name": null, "iconKid": null}, "items": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getLocationUnits(locationKid: "fixture /\u00e6?&", acceptLanguage: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"location": <String, Object?>{"kid": null, "name": null, "iconKid": null}, "items": null}));
    expect(sends, 1);
  });

  test("wire GetUnitOverview", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/units/fixture%20%2F%C3%A6%3F%26");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.headers["Accept-Language"], "fixture");
      return http.Response(encodeApiJson(<String, Object?>{"location": <String, Object?>{"kid": null, "name": null, "iconKid": null}, "unit": <String, Object?>{"kid": null, "name": null, "cycle": null, "cycleText": null, "unitType": null, "unitTypeName": null, "unitTypeSource": null, "iconKid": null, "progress": <String, Object?>{}, "terminal": <String, Object?>{}}, "descriptorAvailable": false, "settingGroups": null, "stateGroups": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getUnitOverview(unitKid: "fixture /\u00e6?&", acceptLanguage: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"location": <String, Object?>{"kid": null, "name": null, "iconKid": null}, "unit": <String, Object?>{"kid": null, "name": null, "cycle": null, "cycleText": null, "unitType": null, "unitTypeName": null, "unitTypeSource": null, "iconKid": null, "progress": <String, Object?>{}, "terminal": <String, Object?>{}}, "descriptorAvailable": false, "settingGroups": null, "stateGroups": null}));
    expect(sends, 1);
  });

  test("wire GetUnitGroup", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/units/fixture%20%2F%C3%A6%3F%26/groups/fixture%20%2F%C3%A6%3F%26/fixture%20%2F%C3%A6%3F%26");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.headers["Accept-Language"], "fixture");
      return http.Response(encodeApiJson(<String, Object?>{"location": <String, Object?>{"kid": null, "name": null, "iconKid": null}, "unit": <String, Object?>{"kid": null, "name": null, "cycle": null, "cycleText": null, "unitType": null, "unitTypeName": null, "unitTypeSource": null, "iconKid": null, "progress": <String, Object?>{}, "terminal": <String, Object?>{}}, "kind": null, "group": null, "items": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getUnitGroup(unitKid: "fixture /\u00e6?&", kind: "fixture /\u00e6?&", group: "fixture /\u00e6?&", acceptLanguage: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"location": <String, Object?>{"kid": null, "name": null, "iconKid": null}, "unit": <String, Object?>{"kid": null, "name": null, "cycle": null, "cycleText": null, "unitType": null, "unitTypeName": null, "unitTypeSource": null, "iconKid": null, "progress": <String, Object?>{}, "terminal": <String, Object?>{}}, "kind": null, "group": null, "items": null}));
    expect(sends, 1);
  });

  test("wire GetUnitSettingHistory", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/units/fixture%20%2F%C3%A6%3F%26/groups/settings/fixture%20%2F%C3%A6%3F%26/fixture%20%2F%C3%A6%3F%26/history");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["beforeMs2000"], <Object?>["9007199254740993"]);
      expect(request.url.queryParametersAll["limit"], <Object?>["7"]);
      return http.Response(encodeApiJson(<String, Object?>{"unitKid": null, "group": null, "setting": null, "items": null, "nextBeforeMs2000": null, "valueFormat": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getUnitSettingHistory(unitKid: "fixture /\u00e6?&", group: "fixture /\u00e6?&", setting: "fixture /\u00e6?&", beforeMs2000: BigInt.parse('9007199254740993'), limit: 7);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"unitKid": null, "group": null, "setting": null, "items": null, "nextBeforeMs2000": null, "valueFormat": null}));
    expect(sends, 1);
  });

  test("wire GetUnitStateHistory", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/units/fixture%20%2F%C3%A6%3F%26/groups/states/fixture%20%2F%C3%A6%3F%26/fixture%20%2F%C3%A6%3F%26/history");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["beforeMs2000"], <Object?>["9007199254740993"]);
      expect(request.url.queryParametersAll["limit"], <Object?>["7"]);
      return http.Response(encodeApiJson(<String, Object?>{"unitKid": null, "group": null, "state": null, "items": null, "nextBeforeMs2000": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getUnitStateHistory(unitKid: "fixture /\u00e6?&", group: "fixture /\u00e6?&", state: "fixture /\u00e6?&", beforeMs2000: BigInt.parse('9007199254740993'), limit: 7);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"unitKid": null, "group": null, "state": null, "items": null, "nextBeforeMs2000": null}));
    expect(sends, 1);
  });

  test("wire GetUnitIcons", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/units/icons");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["kid"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<String, Object?>{"items": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getUnitIcons(kid: <String>["fixture"]);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"items": null}));
    expect(sends, 1);
  });

  test("wire GetLocationIcons", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/locations/icons");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["kid"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<String, Object?>{"items": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getLocationIcons(kid: <String>["fixture"]);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"items": null}));
    expect(sends, 1);
  });

  test("wire GetLocationOpeningHours", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/locations/fixture%20%2F%C3%A6%3F%26/opening-hours");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.headers["Accept-Language"], "fixture");
      return http.Response(encodeApiJson(<String, Object?>{"locationKid": null, "timeZone": null, "calculatedAt": "2026-10-20T10:00:00Z", "groups": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getLocationOpeningHours(locationKid: "fixture /\u00e6?&", acceptLanguage: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"locationKid": null, "timeZone": null, "calculatedAt": "2026-10-20T10:00:00Z", "groups": null}));
    expect(sends, 1);
  });

  test("wire GetLocationReservationHistory", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/locations/fixture%20%2F%C3%A6%3F%26/reservation-history");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["from"], <Object?>["2026-10-20"]);
      expect(request.url.queryParametersAll["days"], <Object?>["7"]);
      expect(request.headers["Accept-Language"], "fixture");
      return http.Response(encodeApiJson(<String, Object?>{"locationKid": null, "from": "2026-10-20", "days": 7, "items": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getLocationReservationHistory(locationKid: "fixture /\u00e6?&", from: "2026-10-20", days: 7, acceptLanguage: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"locationKid": null, "from": "2026-10-20", "days": 7, "items": null}));
    expect(sends, 1);
  });

  test("wire GetLocationReservations", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/locations/fixture%20%2F%C3%A6%3F%26/reservations");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["from"], <Object?>["2026-10-20"]);
      expect(request.url.queryParametersAll["days"], <Object?>["7"]);
      expect(request.headers["Accept-Language"], "fixture");
      return http.Response(encodeApiJson(<String, Object?>{"locationKid": null, "from": "2026-10-20", "days": 7, "items": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getLocationReservations(locationKid: "fixture /\u00e6?&", from: "2026-10-20", days: 7, acceptLanguage: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"locationKid": null, "from": "2026-10-20", "days": 7, "items": null}));
    expect(sends, 1);
  });

  test("wire GetLocationWeather", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/locations/fixture%20%2F%C3%A6%3F%26/weather");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<String, Object?>{"locationKid": null, "status": null, "address": null, "zip": null, "positionSource": null, "current": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getLocationWeather(locationKid: "fixture /\u00e6?&");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"locationKid": null, "status": null, "address": null, "zip": null, "positionSource": null, "current": null}));
    expect(sends, 1);
  });

  test("wire CreateManager", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/managers");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<String, Object?>{"kid": null}), 201);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.createManager();
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"kid": null}));
    expect(sends, 1);
  });

  test("wire GetManagers", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/managers");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["pageSize"], <Object?>["7"]);
      expect(request.url.queryParametersAll["cursor"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["filter"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["sort"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["direction"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<String, Object?>{"items": null, "nextCursor": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getManagers(pageSize: 7, cursor: "fixture", filter: "fixture", sort: "fixture", direction: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"items": null, "nextCursor": null}));
    expect(sends, 1);
  });

  test("wire InviteManager", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/managers/fixture%20%2F%C3%A6%3F%26/invitation");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"expectedRevision": "fixture", "language": null}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"code": null}), 202);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.inviteManager(managerKid: "fixture /\u00e6?&", body: <String, Object?>{"expectedRevision": "fixture", "language": null});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"code": null}));
    expect(sends, 1);
  });

  test("wire SetManagerKid", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/managers/fixture%20%2F%C3%A6%3F%26/kids");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"resourceKid": null, "enabled": null, "expectedRevision": null}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"resourceGrants": null, "kidsRevision": null, "canEditKids": false}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.setManagerKid(managerKid: "fixture /\u00e6?&", body: <String, Object?>{"resourceKid": null, "enabled": null, "expectedRevision": null});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"resourceGrants": null, "kidsRevision": null, "canEditKids": false}));
    expect(sends, 1);
  });

  test("wire RequestManagerPasswordReset", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/session/forgot-password");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);
      expect(request.body, encodeApiJson(<String, Object?>{"email": "fixture", "language": null}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"code": null}), 202);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.requestManagerPasswordReset(body: <String, Object?>{"email": "fixture", "language": null});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"code": null}));
    expect(sends, 1);
  });

  test("wire ResetManagerPassword", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/session/reset-password");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);
      expect(request.body, encodeApiJson(<String, Object?>{"token": "fixture", "password": "fixture", "confirmPassword": "fixture"}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"code": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.resetManagerPassword(body: <String, Object?>{"token": "fixture", "password": "fixture", "confirmPassword": "fixture"});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"code": null}));
    expect(sends, 1);
  });

  test("wire SetManagerPermissionRole", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/managers/fixture%20%2F%C3%A6%3F%26/permission-role");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"role": null, "expectedFlags": null, "expectedTabsRevision": null, "expectedKidsRevision": null}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"role": null, "operationPermissions": null, "canEditPermissions": false, "tabs": null, "tabsRevision": null, "canEditTabs": false, "resourceGrants": null, "kidsRevision": null, "canEditKids": false}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.setManagerPermissionRole(managerKid: "fixture /\u00e6?&", body: <String, Object?>{"role": null, "expectedFlags": null, "expectedTabsRevision": null, "expectedKidsRevision": null});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"role": null, "operationPermissions": null, "canEditPermissions": false, "tabs": null, "tabsRevision": null, "canEditTabs": false, "resourceGrants": null, "kidsRevision": null, "canEditKids": false}));
    expect(sends, 1);
  });

  test("wire SetManagerPermission", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/managers/fixture%20%2F%C3%A6%3F%26/permissions/fixture%20%2F%C3%A6%3F%26");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"flag": null, "enabled": null, "expectedFlags": null}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"resource": null, "level": null, "canRead": false, "canWrite": false, "canCreate": false, "flags": null, "canDelete": false, "canRenameExternalId": false, "canRename": false}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.setManagerPermission(managerKid: "fixture /\u00e6?&", resource: "fixture /\u00e6?&", body: <String, Object?>{"flag": null, "enabled": null, "expectedFlags": null});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"resource": null, "level": null, "canRead": false, "canWrite": false, "canCreate": false, "flags": null, "canDelete": false, "canRenameExternalId": false, "canRename": false}));
    expect(sends, 1);
  });

  test("wire SetManagerProfileField", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/managers/fixture%20%2F%C3%A6%3F%26/profile/fixture%20%2F%C3%A6%3F%26");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"value": null, "expectedRevision": null}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"field": null, "name": null, "organisation": null, "email": null, "iconKid": null, "gravatarUrl": null, "availableIcons": null, "enabled": null, "deleted": false, "deletedMs2000": BigInt.parse('9007199254740993'), "deletedAt": null, "retentionDays": 7, "activationCodePdfTemplate": null, "profileRevision": null, "canEditProfile": false}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.setManagerProfileField(managerKid: "fixture /\u00e6?&", field: "fixture /\u00e6?&", body: <String, Object?>{"value": null, "expectedRevision": null});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"field": null, "name": null, "organisation": null, "email": null, "iconKid": null, "gravatarUrl": null, "availableIcons": null, "enabled": null, "deleted": false, "deletedMs2000": BigInt.parse('9007199254740993'), "deletedAt": null, "retentionDays": 7, "activationCodePdfTemplate": null, "profileRevision": null, "canEditProfile": false}));
    expect(sends, 1);
  });

  test("wire GetManagerExportCount", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/managers/export-count");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["filter"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["sort"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["direction"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<String, Object?>{"count": BigInt.parse('9007199254740993')}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getManagerExportCount(filter: "fixture", sort: "fixture", direction: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"count": BigInt.parse('9007199254740993')}));
    expect(sends, 1);
  });

  test("wire GetManager", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/managers/fixture%20%2F%C3%A6%3F%26");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<String, Object?>{"kid": null, "name": null, "email": null, "resourceGrants": null, "tabs": null, "iconKid": null, "gravatarUrl": null, "organisation": null, "enabled": null, "deleted": false, "deletedAt": null, "lastActiveAt": null, "operationPermissions": null, "retentionDays": 7, "activationCodePdfTemplate": null, "isCurrentManager": false, "canEditPermissions": false, "canEditTabs": false, "canEditProfile": false, "profileRevision": null, "tabsRevision": null, "kidsRevision": null, "canEditKids": false, "availableTabs": null, "availableIcons": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getManager(managerKid: "fixture /\u00e6?&");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"kid": null, "name": null, "email": null, "resourceGrants": null, "tabs": null, "iconKid": null, "gravatarUrl": null, "organisation": null, "enabled": null, "deleted": false, "deletedAt": null, "lastActiveAt": null, "operationPermissions": null, "retentionDays": 7, "activationCodePdfTemplate": null, "isCurrentManager": false, "canEditPermissions": false, "canEditTabs": false, "canEditProfile": false, "profileRevision": null, "tabsRevision": null, "kidsRevision": null, "canEditKids": false, "availableTabs": null, "availableIcons": null}));
    expect(sends, 1);
  });

  test("wire GetManagersWithSameEmail", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/managers/fixture%20%2F%C3%A6%3F%26/same-email");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<Object?>[<String, Object?>{"kid": null, "name": null, "iconKid": null, "gravatarUrl": null}]), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getManagersWithSameEmail(managerKid: "fixture /\u00e6?&");
    expect(encodeApiJson(result), encodeApiJson(<Object?>[<String, Object?>{"kid": null, "name": null, "iconKid": null, "gravatarUrl": null}]));
    expect(sends, 1);
  });

  test("wire LoginManager", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/session/login");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);
      expect(request.headers["X-Portal-Login-Client-IP"], "fixture");
      expect(request.body, encodeApiJson(<String, Object?>{"email": null, "password": null, "kid": null, "apiKey": null}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"accessToken": null, "expiresIn": BigInt.parse('9007199254740993'), "tokenType": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.loginManager(xPortalLoginClientIP: "fixture", body: <String, Object?>{"email": null, "password": null, "kid": null, "apiKey": null});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"accessToken": null, "expiresIn": BigInt.parse('9007199254740993'), "tokenType": null}));
    expect(sends, 1);
  });

  test("wire RenewManagerSession", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/session/renew");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<String, Object?>{"accessToken": null, "expiresIn": BigInt.parse('9007199254740993'), "tokenType": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.renewManagerSession();
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"accessToken": null, "expiresIn": BigInt.parse('9007199254740993'), "tokenType": null}));
    expect(sends, 1);
  });

  test("wire GetCurrentManager", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/session/me");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["refresh"], <Object?>["false"]);
      return http.Response(encodeApiJson(<String, Object?>{"kid": null, "name": null, "tabs": null, "hasBankAccess": false, "wallboardDisplayId": null, "iconKid": null, "databaseAccess": <String, Object?>{"canWrite": null, "checkedAtUtc": "2026-10-20T10:00:00Z"}, "navigationBanks": null, "organisation": null, "gravatarUrl": null, "retentionDays": 7, "themeMode": 7, "iconSet": null, "language": null, "dateFormat": null, "numberFormat": null, "lineSpacing": 1.25, "portalMaxOpenBanks": null, "tabDetails": null, "resourceGrants": null, "operationPermissions": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getCurrentManager(refresh: false);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"kid": null, "name": null, "tabs": null, "hasBankAccess": false, "wallboardDisplayId": null, "iconKid": null, "databaseAccess": <String, Object?>{"canWrite": null, "checkedAtUtc": "2026-10-20T10:00:00Z"}, "navigationBanks": null, "organisation": null, "gravatarUrl": null, "retentionDays": 7, "themeMode": 7, "iconSet": null, "language": null, "dateFormat": null, "numberFormat": null, "lineSpacing": 1.25, "portalMaxOpenBanks": null, "tabDetails": null, "resourceGrants": null, "operationPermissions": null}));
    expect(sends, 1);
  });

  test("wire RequestManagerSignUp", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/session/signup");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);
      expect(request.body, encodeApiJson(<String, Object?>{"email": null, "name": null, "organisation": null, "password": null, "confirmPassword": null, "language": null}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"code": null}), 202);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.requestManagerSignUp(body: <String, Object?>{"email": null, "name": null, "organisation": null, "password": null, "confirmPassword": null, "language": null});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"code": null}));
    expect(sends, 1);
  });

  test("wire ConfirmManagerSignUp", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/session/signup-confirmation");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);
      expect(request.body, encodeApiJson(<String, Object?>{"token": null}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"code": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.confirmManagerSignUp(body: <String, Object?>{"token": null});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"code": null}));
    expect(sends, 1);
  });

  test("wire SetManagerTab", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/managers/fixture%20%2F%C3%A6%3F%26/tabs/7");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"enabled": null, "expectedRevision": null}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"tabs": null, "tabsRevision": null, "canEditTabs": false, "canEditPermissions": false}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.setManagerTab(managerKid: "fixture /\u00e6?&", tabId: 7, body: <String, Object?>{"enabled": null, "expectedRevision": null});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"tabs": null, "tabsRevision": null, "canEditTabs": false, "canEditPermissions": false}));
    expect(sends, 1);
  });

  test("wire SetCurrentManagerTheme", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/session/me/theme");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"themeMode": 7}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"themeMode": 7}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.setCurrentManagerTheme(body: <String, Object?>{"themeMode": 7});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"themeMode": 7}));
    expect(sends, 1);
  });

  test("wire GetNearestLocations", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/locations/nearest");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["latitude"], <Object?>["1.25"]);
      expect(request.url.queryParametersAll["longitude"], <Object?>["1.25"]);
      return http.Response(encodeApiJson(<Object?>[<String, Object?>{"kid": null, "name": null, "bankName": null, "iconKid": null, "distanceMeters": 1.25}]), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getNearestLocations(latitude: 1.25, longitude: 1.25);
    expect(encodeApiJson(result), encodeApiJson(<Object?>[<String, Object?>{"kid": null, "name": null, "bankName": null, "iconKid": null, "distanceMeters": 1.25}]));
    expect(sends, 1);
  });

  test("wire GetManagerCount", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/managers/count");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<String, Object?>{"count": BigInt.parse('9007199254740993'), "iconKid": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getManagerCount();
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"count": BigInt.parse('9007199254740993'), "iconKid": null}));
    expect(sends, 1);
  });

  test("wire GetInstallerCount", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/installers/count");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<String, Object?>{"count": BigInt.parse('9007199254740993'), "iconKid": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getInstallerCount();
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"count": BigInt.parse('9007199254740993'), "iconKid": null}));
    expect(sends, 1);
  });

  test("wire GetMyManagerProfile", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/session/me/profile");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<String, Object?>{"kid": null, "name": null, "organisation": null, "iconKid": null, "email": null, "emailVerified": false, "themeMode": 7, "revision": null, "availableIcons": null, "retentionDays": 7, "iconSet": null, "language": null, "dateFormat": null, "numberFormat": null, "lineSpacing": 1.25, "portalMaxOpenBanks": null, "activationCodePdfTemplate": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getMyManagerProfile();
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"kid": null, "name": null, "organisation": null, "iconKid": null, "email": null, "emailVerified": false, "themeMode": 7, "revision": null, "availableIcons": null, "retentionDays": 7, "iconSet": null, "language": null, "dateFormat": null, "numberFormat": null, "lineSpacing": 1.25, "portalMaxOpenBanks": null, "activationCodePdfTemplate": null}));
    expect(sends, 1);
  });

  test("wire GetMyActivationLetterTemplateOptions", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/session/me/activation-letter-templates");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["after"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<String, Object?>{"items": null, "nextCursor": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getMyActivationLetterTemplateOptions(after: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"items": null, "nextCursor": null}));
    expect(sends, 1);
  });

  test("wire AddMyManagerWallboard", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/session/me/wallboards");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"displayId": null, "targetDisplayId": null}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"code": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.addMyManagerWallboard(body: <String, Object?>{"displayId": null, "targetDisplayId": null});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"code": null}));
    expect(sends, 1);
  });

  test("wire GetMyManagerWallboards", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/session/me/wallboards");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["after"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<String, Object?>{"wallboards": null, "revision": null, "storageUsedCharacters": 7, "storageLimitCharacters": 7, "portalWallboard": <String, Object?>{"i": null, "n": null, "a": 1.25, "c": null, "s": null}, "portalStorageUsedCharacters": 7, "portalStorageLimitCharacters": 7, "dateFormat": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getMyManagerWallboards(after: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"wallboards": null, "revision": null, "storageUsedCharacters": 7, "storageLimitCharacters": 7, "portalWallboard": <String, Object?>{"i": null, "n": null, "a": 1.25, "c": null, "s": null}, "portalStorageUsedCharacters": 7, "portalStorageLimitCharacters": 7, "dateFormat": null}));
    expect(sends, 1);
  });

  test("wire SaveMyManagerWallboards", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "PUT");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/session/me/wallboards");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"revision": null, "wallboards": null, "portalWallboard": null}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"wallboards": null, "revision": null, "storageUsedCharacters": 7, "storageLimitCharacters": 7, "portalWallboard": <String, Object?>{"i": null, "n": null, "a": 1.25, "c": null, "s": null}, "portalStorageUsedCharacters": 7, "portalStorageLimitCharacters": 7, "dateFormat": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.saveMyManagerWallboards(body: <String, Object?>{"revision": null, "wallboards": null, "portalWallboard": null});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"wallboards": null, "revision": null, "storageUsedCharacters": 7, "storageLimitCharacters": 7, "portalWallboard": <String, Object?>{"i": null, "n": null, "a": 1.25, "c": null, "s": null}, "portalStorageUsedCharacters": 7, "portalStorageLimitCharacters": 7, "dateFormat": null}));
    expect(sends, 1);
  });

  test("wire GetMyPortalWallboardView", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/session/me/wallboards/portal");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["after"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<String, Object?>{"portalWallboard": <String, Object?>{"i": null, "n": null, "a": 1.25, "c": null, "s": null}, "revision": null, "dateFormat": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getMyPortalWallboardView(after: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"portalWallboard": <String, Object?>{"i": null, "n": null, "a": 1.25, "c": null, "s": null}, "revision": null, "dateFormat": null}));
    expect(sends, 1);
  });

  test("wire GetPublicWallboardEditor", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/session/me/wallboards/public");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<String, Object?>{"wallboard": <String, Object?>{"i": null, "n": null, "a": 1.25, "c": null, "s": null}, "revision": null, "storageUsedCharacters": 7, "storageLimitCharacters": 7}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getPublicWallboardEditor();
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"wallboard": <String, Object?>{"i": null, "n": null, "a": 1.25, "c": null, "s": null}, "revision": null, "storageUsedCharacters": 7, "storageLimitCharacters": 7}));
    expect(sends, 1);
  });

  test("wire SavePublicWallboardEditor", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "PUT");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/session/me/wallboards/public");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"revision": null, "wallboard": null}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"wallboard": <String, Object?>{"i": null, "n": null, "a": 1.25, "c": null, "s": null}, "revision": null, "storageUsedCharacters": 7, "storageLimitCharacters": 7}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.savePublicWallboardEditor(body: <String, Object?>{"revision": null, "wallboard": null});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"wallboard": <String, Object?>{"i": null, "n": null, "a": 1.25, "c": null, "s": null}, "revision": null, "storageUsedCharacters": 7, "storageLimitCharacters": 7}));
    expect(sends, 1);
  });

  test("wire MovePublicWallboardPage", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/session/me/wallboards/public/move-page");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"revision": null, "publicRevision": null, "pageIndex": 7, "targetPageIndex": 7, "targetDisplayId": null, "portrait": false, "toPublic": false, "sourceDisplayId": null}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"personal": <String, Object?>{"wallboards": null, "revision": null, "storageUsedCharacters": 7, "storageLimitCharacters": 7, "portalWallboard": <String, Object?>{}, "portalStorageUsedCharacters": 7, "portalStorageLimitCharacters": 7, "dateFormat": null}, "public": <String, Object?>{"wallboard": <String, Object?>{}, "revision": null, "storageUsedCharacters": 7, "storageLimitCharacters": 7}}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.movePublicWallboardPage(body: <String, Object?>{"revision": null, "publicRevision": null, "pageIndex": 7, "targetPageIndex": 7, "targetDisplayId": null, "portrait": false, "toPublic": false, "sourceDisplayId": null});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"personal": <String, Object?>{"wallboards": null, "revision": null, "storageUsedCharacters": 7, "storageLimitCharacters": 7, "portalWallboard": <String, Object?>{}, "portalStorageUsedCharacters": 7, "portalStorageLimitCharacters": 7, "dateFormat": null}, "public": <String, Object?>{"wallboard": <String, Object?>{}, "revision": null, "storageUsedCharacters": 7, "storageLimitCharacters": 7}}));
    expect(sends, 1);
  });

  test("wire GetMyManagerWallboardDisplay", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/session/me/wallboards/display/fixture%20%2F%C3%A6%3F%26");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["portrait"], <Object?>["false"]);
      expect(request.url.queryParametersAll["after"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<String, Object?>{"layout": <String, Object?>{"i": null, "n": null, "a": 1.25, "c": null, "s": null}, "revision": null, "dateFormat": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getMyManagerWallboardDisplay(displayId: "fixture /\u00e6?&", portrait: false, after: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"layout": <String, Object?>{"i": null, "n": null, "a": 1.25, "c": null, "s": null}, "revision": null, "dateFormat": null}));
    expect(sends, 1);
  });

  test("wire GetMyManagerApiKey", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/session/me/api-key");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<String, Object?>{"hasApiKey": false, "revision": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getMyManagerApiKey();
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"hasApiKey": false, "revision": null}));
    expect(sends, 1);
  });

  test("wire GenerateMyManagerApiKey", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/session/me/api-key");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"revision": null}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"apiKey": null, "details": <String, Object?>{"hasApiKey": false, "revision": null}}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.generateMyManagerApiKey(body: <String, Object?>{"revision": null});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"apiKey": null, "details": <String, Object?>{"hasApiKey": false, "revision": null}}));
    expect(sends, 1);
  });

  test("wire GetMyManagerTabs", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/session/me/tabs");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<String, Object?>{"kid": null, "tabs": null, "availableTabs": null, "revision": null, "canEdit": false}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getMyManagerTabs();
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"kid": null, "tabs": null, "availableTabs": null, "revision": null, "canEdit": false}));
    expect(sends, 1);
  });

  test("wire SetMyManagerTab", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/session/me/tabs/7");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"revision": null, "enabled": false}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"kid": null, "tabs": null, "availableTabs": null, "revision": null, "canEdit": false}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.setMyManagerTab(tabId: 7, body: <String, Object?>{"revision": null, "enabled": false});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"kid": null, "tabs": null, "availableTabs": null, "revision": null, "canEdit": false}));
    expect(sends, 1);
  });

  test("wire SetMyManagerProfileField", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/session/me/profile/fixture%20%2F%C3%A6%3F%26");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"revision": null, "value": null}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"kid": null, "name": null, "organisation": null, "iconKid": null, "email": null, "emailVerified": false, "themeMode": 7, "revision": null, "availableIcons": null, "retentionDays": 7, "iconSet": null, "language": null, "dateFormat": null, "numberFormat": null, "lineSpacing": 1.25, "portalMaxOpenBanks": null, "activationCodePdfTemplate": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.setMyManagerProfileField(field: "fixture /\u00e6?&", body: <String, Object?>{"revision": null, "value": null});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"kid": null, "name": null, "organisation": null, "iconKid": null, "email": null, "emailVerified": false, "themeMode": 7, "revision": null, "availableIcons": null, "retentionDays": 7, "iconSet": null, "language": null, "dateFormat": null, "numberFormat": null, "lineSpacing": 1.25, "portalMaxOpenBanks": null, "activationCodePdfTemplate": null}));
    expect(sends, 1);
  });

  test("wire RequestMyManagerEmailVerification", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/session/me/email-verification");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"email": null, "currentPassword": null, "language": null}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"code": null}), 202);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.requestMyManagerEmailVerification(body: <String, Object?>{"email": null, "currentPassword": null, "language": null});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"code": null}));
    expect(sends, 1);
  });

  test("wire ConfirmMyManagerEmail", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/session/me/email-confirmation");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);
      expect(request.body, encodeApiJson(<String, Object?>{"token": null}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"code": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.confirmMyManagerEmail(body: <String, Object?>{"token": null});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"code": null}));
    expect(sends, 1);
  });

  test("wire ChangeMyManagerPassword", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/session/me/password");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"currentPassword": null, "password": null, "confirmPassword": null, "language": null}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"code": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.changeMyManagerPassword(body: <String, Object?>{"currentPassword": null, "password": null, "confirmPassword": null, "language": null});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"code": null}));
    expect(sends, 1);
  });

  test("wire GetPublicWallboard", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/public/wallboard");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);
      expect(request.url.queryParametersAll["after"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<String, Object?>{"layout": <String, Object?>{"i": null, "n": null, "a": 1.25, "c": null, "s": null}, "revision": null, "dateFormat": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getPublicWallboard(after: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"layout": <String, Object?>{"i": null, "n": null, "a": 1.25, "c": null, "s": null}, "revision": null, "dateFormat": null}));
    expect(sends, 1);
  });

  test("wire GetResourceNotePresence", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/notes/presence");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["kid"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["textOnly"], <Object?>["false"]);
      return http.Response(encodeApiJson(<Object?>["fixture"]), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getResourceNotePresence(kid: <String>["fixture"], textOnly: false);
    expect(encodeApiJson(result), encodeApiJson(<Object?>["fixture"]));
    expect(sends, 1);
  });

  test("wire GetResourceNotes", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/notes/fixture%20%2F%C3%A6%3F%26");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["before"], <Object?>["9007199254740993"]);
      expect(request.url.queryParametersAll["limit"], <Object?>["7"]);
      expect(request.url.queryParametersAll["textOnly"], <Object?>["false"]);
      expect(request.url.queryParametersAll["includeChildren"], <Object?>["false"]);
      expect(request.url.queryParametersAll["beforeLocation"], <Object?>["7"]);
      expect(request.url.queryParametersAll["beforeUnit"], <Object?>["7"]);
      return http.Response(encodeApiJson(<String, Object?>{"items": null, "nextBefore": null, "canWrite": false, "canAttach": false, "nextLocation": null, "nextUnit": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getResourceNotes(kid: "fixture /\u00e6?&", before: BigInt.parse('9007199254740993'), limit: 7, textOnly: false, includeChildren: false, beforeLocation: 7, beforeUnit: 7);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"items": null, "nextBefore": null, "canWrite": false, "canAttach": false, "nextLocation": null, "nextUnit": null}));
    expect(sends, 1);
  });

  test("wire AddResourceNote", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/notes/fixture%20%2F%C3%A6%3F%26");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"text": null, "files": null}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"ms2000": BigInt.parse('9007199254740993'), "author": null, "text": null, "authorIconKid": null, "media": null, "noteId": null, "canEdit": false, "files": null, "scopeName": null, "scopeKid": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.addResourceNote(kid: "fixture /\u00e6?&", body: <String, Object?>{"text": null, "files": null});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"ms2000": BigInt.parse('9007199254740993'), "author": null, "text": null, "authorIconKid": null, "media": null, "noteId": null, "canEdit": false, "files": null, "scopeName": null, "scopeKid": null}));
    expect(sends, 1);
  });

  test("wire EditResourceNote", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/notes/fixture%20%2F%C3%A6%3F%26/edit");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"text": null, "expectedMs2000": BigInt.parse('9007199254740993'), "files": null}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"ms2000": BigInt.parse('9007199254740993'), "author": null, "text": null, "authorIconKid": null, "media": null, "noteId": null, "canEdit": false, "files": null, "scopeName": null, "scopeKid": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.editResourceNote(kid: "fixture /\u00e6?&", body: <String, Object?>{"text": null, "expectedMs2000": BigInt.parse('9007199254740993'), "files": null});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"ms2000": BigInt.parse('9007199254740993'), "author": null, "text": null, "authorIconKid": null, "media": null, "noteId": null, "canEdit": false, "files": null, "scopeName": null, "scopeKid": null}));
    expect(sends, 1);
  });

  test("wire GetSettingNavigation", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/settings/navigation");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<String, Object?>{"bank": null, "location": null, "units": null, "unitStates": null, "controller": null, "controllerStates": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getSettingNavigation();
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"bank": null, "location": null, "units": null, "unitStates": null, "controller": null, "controllerStates": null}));
    expect(sends, 1);
  });

  test("wire GetResourceSettings", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/settings/fixture%20%2F%C3%A6%3F%26/fixture%20%2F%C3%A6%3F%26");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<String, Object?>{"kid": null, "location": <String, Object?>{"kid": null, "name": null, "iconKid": null}, "groups": null, "group": null, "items": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getResourceSettings(resourceKid: "fixture /\u00e6?&", group: "fixture /\u00e6?&");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"kid": null, "location": <String, Object?>{"kid": null, "name": null, "iconKid": null}, "groups": null, "group": null, "items": null}));
    expect(sends, 1);
  });

  test("wire GetResourceSettingHistory", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/settings/fixture%20%2F%C3%A6%3F%26/fixture%20%2F%C3%A6%3F%26/fixture%20%2F%C3%A6%3F%26/history");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["beforeMs2000"], <Object?>["9007199254740993"]);
      expect(request.url.queryParametersAll["limit"], <Object?>["7"]);
      return http.Response(encodeApiJson(<String, Object?>{"unitKid": null, "group": null, "setting": null, "items": null, "nextBeforeMs2000": null, "valueFormat": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getResourceSettingHistory(resourceKid: "fixture /\u00e6?&", group: "fixture /\u00e6?&", setting: "fixture /\u00e6?&", beforeMs2000: BigInt.parse('9007199254740993'), limit: 7);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"unitKid": null, "group": null, "setting": null, "items": null, "nextBeforeMs2000": null, "valueFormat": null}));
    expect(sends, 1);
  });

  test("wire SetBankSetting", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/settings/fixture%20%2F%C3%A6%3F%26/fixture%20%2F%C3%A6%3F%26/fixture%20%2F%C3%A6%3F%26");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"value": null, "expectedRevision": null}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"kid": null, "group": null, "setting": null, "value": null, "ms2000": BigInt.parse('9007199254740993'), "revision": null, "sync": null, "changedBy": <String, Object?>{"kid": null, "kind": null, "name": null, "iconKid": null}}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.setBankSetting(resourceKid: "fixture /\u00e6?&", group: "fixture /\u00e6?&", setting: "fixture /\u00e6?&", body: <String, Object?>{"value": null, "expectedRevision": null});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"kid": null, "group": null, "setting": null, "value": null, "ms2000": BigInt.parse('9007199254740993'), "revision": null, "sync": null, "changedBy": <String, Object?>{"kid": null, "kind": null, "name": null, "iconKid": null}}));
    expect(sends, 1);
  });

  test("wire SetStreetView", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/settings/fixture%20%2F%C3%A6%3F%26/fixture%20%2F%C3%A6%3F%26/StreetView");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"fields": null}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"items": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.setStreetView(resourceKid: "fixture /\u00e6?&", group: "fixture /\u00e6?&", body: <String, Object?>{"fields": null});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"items": null}));
    expect(sends, 1);
  });

  test("wire GetServiceExportCount", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/services/export-count");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["filter"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["sort"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["direction"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<String, Object?>{"count": BigInt.parse('9007199254740993')}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getServiceExportCount(filter: "fixture", sort: "fixture", direction: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"count": BigInt.parse('9007199254740993')}));
    expect(sends, 1);
  });

  test("wire GetServices", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/services");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["filter"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["sort"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["direction"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<String, Object?>{"items": null, "nextCursor": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getServices(filter: "fixture", sort: "fixture", direction: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"items": null, "nextCursor": null}));
    expect(sends, 1);
  });

  test("wire GetServiceCount", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/services/count");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<String, Object?>{"count": BigInt.parse('9007199254740993'), "iconKid": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getServiceCount();
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"count": BigInt.parse('9007199254740993'), "iconKid": null}));
    expect(sends, 1);
  });

  test("wire GetService", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/services/fixture%20%2F%C3%A6%3F%26");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<String, Object?>{"service": <String, Object?>{"kid": null, "identity": null, "name": null, "iconName": null, "iconKid": null}, "hasApiKeyHash": false, "apiKeyHash": null, "canEdit": false, "profileRevision": null, "availableIcons": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getService(serviceKid: "fixture /\u00e6?&");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"service": <String, Object?>{"kid": null, "identity": null, "name": null, "iconName": null, "iconKid": null}, "hasApiKeyHash": false, "apiKeyHash": null, "canEdit": false, "profileRevision": null, "availableIcons": null}));
    expect(sends, 1);
  });

  test("wire SetServiceProfileField", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/services/fixture%20%2F%C3%A6%3F%26/profile/fixture%20%2F%C3%A6%3F%26");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"value": null, "expectedRevision": null}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"service": <String, Object?>{"kid": null, "identity": null, "name": null, "iconName": null, "iconKid": null}, "hasApiKeyHash": false, "apiKeyHash": null, "canEdit": false, "profileRevision": null, "availableIcons": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.setServiceProfileField(serviceKid: "fixture /\u00e6?&", field: "fixture /\u00e6?&", body: <String, Object?>{"value": null, "expectedRevision": null});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"service": <String, Object?>{"kid": null, "identity": null, "name": null, "iconName": null, "iconKid": null}, "hasApiKeyHash": false, "apiKeyHash": null, "canEdit": false, "profileRevision": null, "availableIcons": null}));
    expect(sends, 1);
  });

  test("wire GenerateServiceApiKey", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/services/fixture%20%2F%C3%A6%3F%26/api-key");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"expectedRevision": null}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"apiKey": null, "details": <String, Object?>{"service": <String, Object?>{}, "hasApiKeyHash": false, "apiKeyHash": null, "canEdit": false, "profileRevision": null, "availableIcons": null}}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.generateServiceApiKey(serviceKid: "fixture /\u00e6?&", body: <String, Object?>{"expectedRevision": null});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"apiKey": null, "details": <String, Object?>{"service": <String, Object?>{}, "hasApiKeyHash": false, "apiKeyHash": null, "canEdit": false, "profileRevision": null, "availableIcons": null}}));
    expect(sends, 1);
  });

  test("wire GetBankSettlements", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/banks/fixture%20%2F%C3%A6%3F%26/settlements");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["beforePeriod"], <Object?>["7"]);
      return http.Response(encodeApiJson(<String, Object?>{"kid": null, "nextSettlement": null, "periods": null, "nextBeforePeriod": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getBankSettlements(bankKid: "fixture /\u00e6?&", beforePeriod: 7);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"kid": null, "nextSettlement": null, "periods": null, "nextBeforePeriod": null}));
    expect(sends, 1);
  });

  test("wire GetBankSettlementPeriod", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/banks/fixture%20%2F%C3%A6%3F%26/settlements/7");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<String, Object?>{"kid": null, "period": 7, "sourceEntries": 7, "includedEntries": 7, "groups": null, "formats": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getBankSettlementPeriod(bankKid: "fixture /\u00e6?&", period: 7);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"kid": null, "period": 7, "sourceEntries": 7, "includedEntries": 7, "groups": null, "formats": null}));
    expect(sends, 1);
  });

  test("wire GetTenantStatus", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/tenant/status");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["limit"], <Object?>["7"]);
      return http.Response(encodeApiJson(<String, Object?>{"measuredAtUtc": "2026-10-20T10:00:00Z", "refreshAfterSeconds": 7, "sources": null, "items": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getTenantStatus(limit: 7);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"measuredAtUtc": "2026-10-20T10:00:00Z", "refreshAfterSeconds": 7, "sources": null, "items": null}));
    expect(sends, 1);
  });

  test("wire GetTenantStatusPage", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/tenant/status/page");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["pageSize"], <Object?>["7"]);
      expect(request.url.queryParametersAll["cursor"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["offset"], <Object?>["7"]);
      expect(request.url.queryParametersAll["anchor"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<String, Object?>{"status": <String, Object?>{"measuredAtUtc": "2026-10-20T10:00:00Z", "refreshAfterSeconds": 7, "sources": null, "items": null}, "offset": 7, "totalCount": 7, "previousCursor": null, "nextCursor": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getTenantStatusPage(pageSize: 7, cursor: "fixture", offset: 7, anchor: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"status": <String, Object?>{"measuredAtUtc": "2026-10-20T10:00:00Z", "refreshAfterSeconds": 7, "sources": null, "items": null}, "offset": 7, "totalCount": 7, "previousCursor": null, "nextCursor": null}));
    expect(sends, 1);
  });

  test("wire ConvertToolTime", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/tenant/tools/time");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"format": null, "value": null, "timeZone": null, "offset": null}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"success": false, "error": null, "result": <String, Object?>{"ms2000": null, "mi2000": null, "ss2000": null, "utc": null, "local": null, "timeZone": null, "offset": null, "dateInputRounded": false, "millisecondRemainder": null, "secondRemainder": null}, "offsetChoices": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.convertToolTime(body: <String, Object?>{"format": null, "value": null, "timeZone": null, "offset": null});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"success": false, "error": null, "result": <String, Object?>{"ms2000": null, "mi2000": null, "ss2000": null, "utc": null, "local": null, "timeZone": null, "offset": null, "dateInputRounded": false, "millisecondRemainder": null, "secondRemainder": null}, "offsetChoices": null}));
    expect(sends, 1);
  });

  test("wire InspectToolKid", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/tenant/tools/kid");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"kid": null}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"canonicalKid": null, "fields": null, "normalized": false}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.inspectToolKid(body: <String, Object?>{"kid": null});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"canonicalKid": null, "fields": null, "normalized": false}));
    expect(sends, 1);
  });

  test("wire QueueMyTestMail", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/tenant/tools/test-mail");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"recipient": null}), 202);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.queueMyTestMail(body: <String, Object?>{});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"recipient": null}));
    expect(sends, 1);
  });

  test("wire GetUnitTimelineFields", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/units/fixture%20%2F%C3%A6%3F%26/timeline/fields");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<String, Object?>{"unitKid": null, "bankName": null, "locationName": null, "unitName": null, "unitType": null, "sources": null, "fields": null, "canReadTextDiagnostics": false, "canReadDocuments": false}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getUnitTimelineFields(unitKid: "fixture /\u00e6?&");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"unitKid": null, "bankName": null, "locationName": null, "unitName": null, "unitType": null, "sources": null, "fields": null, "canReadTextDiagnostics": false, "canReadDocuments": false}));
    expect(sends, 1);
  });

  test("wire GetUnitTimeline", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/units/fixture%20%2F%C3%A6%3F%26/timeline");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["fromUtc"], <Object?>["2026-10-20T10:00:00Z"]);
      expect(request.url.queryParametersAll["untilUtc"], <Object?>["2026-10-20T10:00:00Z"]);
      expect(request.url.queryParametersAll["sources"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["field"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["pageSize"], <Object?>["7"]);
      expect(request.url.queryParametersAll["cursor"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<String, Object?>{"context": <String, Object?>{"unitKid": null, "bankName": null, "locationName": null, "unitName": null, "unitType": null, "sources": null, "fields": null, "canReadTextDiagnostics": false, "canReadDocuments": false}, "fromUtc": "2026-10-20T10:00:00Z", "untilUtc": "2026-10-20T10:00:00Z", "items": null, "nextCursor": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getUnitTimeline(unitKid: "fixture /\u00e6?&", fromUtc: "2026-10-20T10:00:00Z", untilUtc: "2026-10-20T10:00:00Z", sources: "fixture", field: "fixture", pageSize: 7, cursor: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"context": <String, Object?>{"unitKid": null, "bankName": null, "locationName": null, "unitName": null, "unitType": null, "sources": null, "fields": null, "canReadTextDiagnostics": false, "canReadDocuments": false}, "fromUtc": "2026-10-20T10:00:00Z", "untilUtc": "2026-10-20T10:00:00Z", "items": null, "nextCursor": null}));
    expect(sends, 1);
  });

  test("wire GetUnitDocuments", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/units/fixture%20%2F%C3%A6%3F%26/documents");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["Sort"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["Direction"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["Offset"], <Object?>["7"]);
      expect(request.url.queryParametersAll["Limit"], <Object?>["7"]);
      expect(request.url.queryParametersAll["Search"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["Date"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<String, Object?>{"items": null, "from": "2026-10-20T10:00:00Z", "through": "2026-10-20T10:00:00Z", "sort": null, "direction": null, "offset": 7, "limit": 7, "hasMore": false}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getUnitDocuments(unitKid: "fixture /\u00e6?&", sort: "fixture", direction: "fixture", offset: 7, limit: 7, search: "fixture", date: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"items": null, "from": "2026-10-20T10:00:00Z", "through": "2026-10-20T10:00:00Z", "sort": null, "direction": null, "offset": 7, "limit": 7, "hasMore": false}));
    expect(sends, 1);
  });

  test("wire GetUnitDocumentsCount", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/units/fixture%20%2F%C3%A6%3F%26/documents/count");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["Search"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["Date"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<String, Object?>{"count": BigInt.parse('9007199254740993'), "from": "2026-10-20T10:00:00Z", "through": "2026-10-20T10:00:00Z"}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getUnitDocumentsCount(unitKid: "fixture /\u00e6?&", search: "fixture", date: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"count": BigInt.parse('9007199254740993'), "from": "2026-10-20T10:00:00Z", "through": "2026-10-20T10:00:00Z"}));
    expect(sends, 1);
  });

  test("wire GetUnitDocumentNeighbors", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/documents/fixture%20%2F%C3%A6%3F%26/neighbors");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<String, Object?>{"previous": <String, Object?>{"kid": null, "lastActivityUtc": "2026-10-20T10:00:00Z"}, "next": <String, Object?>{"kid": null, "lastActivityUtc": "2026-10-20T10:00:00Z"}}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getUnitDocumentNeighbors(cycleKid: "fixture /\u00e6?&");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"previous": <String, Object?>{"kid": null, "lastActivityUtc": "2026-10-20T10:00:00Z"}, "next": <String, Object?>{"kid": null, "lastActivityUtc": "2026-10-20T10:00:00Z"}}));
    expect(sends, 1);
  });

  test("wire GetUnitDocumentCycleInfo", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/documents/fixture%20%2F%C3%A6%3F%26/cycle-info");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<String, Object?>{"cycleKid": null, "unitKid": null, "entries": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getUnitDocumentCycleInfo(cycleKid: "fixture /\u00e6?&");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"cycleKid": null, "unitKid": null, "entries": null}));
    expect(sends, 1);
  });

  test("wire GetUnitDocumentTable", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/documents/fixture%20%2F%C3%A6%3F%26/table");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["States"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["Settings"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["HistoricalMeasurements"], <Object?>["false"]);
      return http.Response(encodeApiJson(<String, Object?>{"cycleKid": null, "unitKid": null, "unitName": null, "finished": false, "fromMs2000": BigInt.parse('9007199254740993'), "toMs2000": BigInt.parse('9007199254740993'), "columns": null, "rows": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getUnitDocumentTable(cycleKid: "fixture /\u00e6?&", states: "fixture", settings: "fixture", historicalMeasurements: false);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"cycleKid": null, "unitKid": null, "unitName": null, "finished": false, "fromMs2000": BigInt.parse('9007199254740993'), "toMs2000": BigInt.parse('9007199254740993'), "columns": null, "rows": null}));
    expect(sends, 1);
  });

  test("wire GetUnitDocumentHtml", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/documents/fixture%20%2F%C3%A6%3F%26/table.html");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["States"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["Settings"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["HistoricalMeasurements"], <Object?>["false"]);
      return http.Response.bytes([1, 2, 3], 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getUnitDocumentHtml(cycleKid: "fixture /\u00e6?&", states: "fixture", settings: "fixture", historicalMeasurements: false);
    expect(await result.chunks.expand((chunk) => chunk).toList(), [1, 2, 3]);
    expect(sends, 1);
  });

  test("wire GetUnitDocumentMeasurements", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/documents/fixture%20%2F%C3%A6%3F%26/measurements");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["States"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["Settings"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["HistoricalMeasurements"], <Object?>["false"]);
      return http.Response(encodeApiJson(<String, Object?>{"cycleKid": null, "unitKid": null, "finished": false, "rows": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getUnitDocumentMeasurements(cycleKid: "fixture /\u00e6?&", states: "fixture", settings: "fixture", historicalMeasurements: false);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"cycleKid": null, "unitKid": null, "finished": false, "rows": null}));
    expect(sends, 1);
  });

  test("wire GetUnitDocumentSvg", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/documents/fixture%20%2F%C3%A6%3F%26/graph.svg");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["States"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["Settings"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["HistoricalMeasurements"], <Object?>["false"]);
      expect(request.url.queryParametersAll["width"], <Object?>["7"]);
      return http.Response.bytes([1, 2, 3], 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getUnitDocumentSvg(cycleKid: "fixture /\u00e6?&", states: "fixture", settings: "fixture", historicalMeasurements: false, width: 7);
    expect(await result.chunks.expand((chunk) => chunk).toList(), [1, 2, 3]);
    expect(sends, 1);
  });

  test("wire GetUnitDocumentSvg2", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/documents/fixture%20%2F%C3%A6%3F%26/graph2.svg");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["States"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["Settings"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["HistoricalMeasurements"], <Object?>["false"]);
      return http.Response.bytes([1, 2, 3], 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getUnitDocumentSvg2(cycleKid: "fixture /\u00e6?&", states: "fixture", settings: "fixture", historicalMeasurements: false);
    expect(await result.chunks.expand((chunk) => chunk).toList(), [1, 2, 3]);
    expect(sends, 1);
  });

  test("wire GetUnitDocumentGraph", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/documents/fixture%20%2F%C3%A6%3F%26/graph");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["States"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["Settings"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["HistoricalMeasurements"], <Object?>["false"]);
      return http.Response(encodeApiJson(<String, Object?>{"cycleKid": null, "unitKid": null, "unitName": null, "finished": false, "fromMs2000": BigInt.parse('9007199254740993'), "toMs2000": BigInt.parse('9007199254740993'), "startedMs2000": null, "endedMs2000": null, "series": null, "events": null, "signals": null, "dosing": null, "presentation": <String, Object?>{"unitType": null, "kind": null, "groupOrder": null}}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getUnitDocumentGraph(cycleKid: "fixture /\u00e6?&", states: "fixture", settings: "fixture", historicalMeasurements: false);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"cycleKid": null, "unitKid": null, "unitName": null, "finished": false, "fromMs2000": BigInt.parse('9007199254740993'), "toMs2000": BigInt.parse('9007199254740993'), "startedMs2000": null, "endedMs2000": null, "series": null, "events": null, "signals": null, "dosing": null, "presentation": <String, Object?>{"unitType": null, "kind": null, "groupOrder": null}}));
    expect(sends, 1);
  });

  test("wire GetUnitDocumentPng", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/documents/fixture%20%2F%C3%A6%3F%26/graph.png");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["States"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["Settings"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["HistoricalMeasurements"], <Object?>["false"]);
      return http.Response.bytes([1, 2, 3], 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getUnitDocumentPng(cycleKid: "fixture /\u00e6?&", states: "fixture", settings: "fixture", historicalMeasurements: false);
    expect(await result.chunks.expand((chunk) => chunk).toList(), [1, 2, 3]);
    expect(sends, 1);
  });

  test("wire GetUnitDocumentIcon", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/documents/fixture%20%2F%C3%A6%3F%26/icon.svg");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["States"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["Settings"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["HistoricalMeasurements"], <Object?>["false"]);
      return http.Response.bytes([1, 2, 3], 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getUnitDocumentIcon(cycleKid: "fixture /\u00e6?&", states: "fixture", settings: "fixture", historicalMeasurements: false);
    expect(await result.chunks.expand((chunk) => chunk).toList(), [1, 2, 3]);
    expect(sends, 1);
  });

  test("wire GetUnitDocumentPreview", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/documents/fixture%20%2F%C3%A6%3F%26/preview.svg");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["States"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["Settings"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["HistoricalMeasurements"], <Object?>["false"]);
      return http.Response.bytes([1, 2, 3], 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getUnitDocumentPreview(cycleKid: "fixture /\u00e6?&", states: "fixture", settings: "fixture", historicalMeasurements: false);
    expect(await result.chunks.expand((chunk) => chunk).toList(), [1, 2, 3]);
    expect(sends, 1);
  });

  test("wire GetOutOfOrderUnits", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/units/out-of-service");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["pageSize"], <Object?>["7"]);
      expect(request.url.queryParametersAll["cursor"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<String, Object?>{"items": null, "nextCursor": null, "refreshAfterSeconds": 7}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getOutOfOrderUnits(pageSize: 7, cursor: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"items": null, "nextCursor": null, "refreshAfterSeconds": 7}));
    expect(sends, 1);
  });

  test("wire RestoreOutOfOrderUnit", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/units/fixture%20%2F%C3%A6%3F%26/out-of-service/restore");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"expectedRevision": null}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"kid": null, "outOfOrder": 7, "status": null, "timestampUtc": "2026-10-20T10:00:00Z", "revision": null, "sync": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.restoreOutOfOrderUnit(unitKid: "fixture /\u00e6?&", body: <String, Object?>{"expectedRevision": null});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"kid": null, "outOfOrder": 7, "status": null, "timestampUtc": "2026-10-20T10:00:00Z", "revision": null, "sync": null}));
    expect(sends, 1);
  });

  test("wire GetUnitExportCount", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/units/export-count");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["filter"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["sort"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["direction"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["enabledOnly"], <Object?>["false"]);
      expect(request.url.queryParametersAll["fields"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["locationKid"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["terminalKid"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["runningOnly"], <Object?>["false"]);
      expect(request.url.queryParametersAll["autoOutOfOrderOnly"], <Object?>["false"]);
      return http.Response(encodeApiJson(<String, Object?>{"count": BigInt.parse('9007199254740993')}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getUnitExportCount(filter: "fixture", sort: "fixture", direction: "fixture", enabledOnly: false, fields: "fixture", locationKid: "fixture", terminalKid: "fixture", runningOnly: false, autoOutOfOrderOnly: false);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"count": BigInt.parse('9007199254740993')}));
    expect(sends, 1);
  });

  test("wire GetTerminalExportCount", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/terminals/export-count");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["filter"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["sort"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["direction"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["enabledOnly"], <Object?>["false"]);
      expect(request.url.queryParametersAll["fields"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["locationKid"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["terminalKid"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["runningOnly"], <Object?>["false"]);
      return http.Response(encodeApiJson(<String, Object?>{"count": BigInt.parse('9007199254740993')}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getTerminalExportCount(filter: "fixture", sort: "fixture", direction: "fixture", enabledOnly: false, fields: "fixture", locationKid: "fixture", terminalKid: "fixture", runningOnly: false);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"count": BigInt.parse('9007199254740993')}));
    expect(sends, 1);
  });

  test("wire GetActiveUnitCount", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/units/active-count");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<String, Object?>{"count": BigInt.parse('9007199254740993'), "iconKid": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getActiveUnitCount();
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"count": BigInt.parse('9007199254740993'), "iconKid": null}));
    expect(sends, 1);
  });

  test("wire GetActiveTerminalCount", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/terminals/active-count");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<String, Object?>{"count": BigInt.parse('9007199254740993'), "iconKid": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getActiveTerminalCount();
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"count": BigInt.parse('9007199254740993'), "iconKid": null}));
    expect(sends, 1);
  });

  test("wire GetUnits", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/units");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["pageSize"], <Object?>["7"]);
      expect(request.url.queryParametersAll["cursor"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["filter"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["sort"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["direction"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["enabledOnly"], <Object?>["false"]);
      expect(request.url.queryParametersAll["fields"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["includeCoordinates"], <Object?>["false"]);
      expect(request.url.queryParametersAll["locationKid"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["terminalKid"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["runningOnly"], <Object?>["false"]);
      expect(request.url.queryParametersAll["autoOutOfOrderOnly"], <Object?>["false"]);
      return http.Response(encodeApiJson(<String, Object?>{"items": null, "nextCursor": null, "hasAllBanksAccess": false, "fields": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getUnits(pageSize: 7, cursor: "fixture", filter: "fixture", sort: "fixture", direction: "fixture", enabledOnly: false, fields: "fixture", includeCoordinates: false, locationKid: "fixture", terminalKid: "fixture", runningOnly: false, autoOutOfOrderOnly: false);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"items": null, "nextCursor": null, "hasAllBanksAccess": false, "fields": null}));
    expect(sends, 1);
  });

  test("wire GetTerminals", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/terminals");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["pageSize"], <Object?>["7"]);
      expect(request.url.queryParametersAll["cursor"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["filter"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["sort"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["direction"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["enabledOnly"], <Object?>["false"]);
      expect(request.url.queryParametersAll["fields"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["includeCoordinates"], <Object?>["false"]);
      expect(request.url.queryParametersAll["locationKid"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["terminalKid"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["runningOnly"], <Object?>["false"]);
      return http.Response(encodeApiJson(<String, Object?>{"items": null, "nextCursor": null, "hasAllBanksAccess": false, "fields": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getTerminals(pageSize: 7, cursor: "fixture", filter: "fixture", sort: "fixture", direction: "fixture", enabledOnly: false, fields: "fixture", includeCoordinates: false, locationKid: "fixture", terminalKid: "fixture", runningOnly: false);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"items": null, "nextCursor": null, "hasAllBanksAccess": false, "fields": null}));
    expect(sends, 1);
  });

  test("wire SetUnitSetting", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/units/fixture%20%2F%C3%A6%3F%26/groups/settings/fixture%20%2F%C3%A6%3F%26/fixture%20%2F%C3%A6%3F%26");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"value": null, "expectedRevision": null}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"unitKid": null, "group": null, "setting": null, "value": null, "ms2000": BigInt.parse('9007199254740993'), "revision": null, "sync": null, "changedBy": <String, Object?>{"kid": null, "kind": null, "name": null, "iconKid": null}}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.setUnitSetting(unitKid: "fixture /\u00e6?&", group: "fixture /\u00e6?&", setting: "fixture /\u00e6?&", body: <String, Object?>{"value": null, "expectedRevision": null});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"unitKid": null, "group": null, "setting": null, "value": null, "ms2000": BigInt.parse('9007199254740993'), "revision": null, "sync": null, "changedBy": <String, Object?>{"kid": null, "kind": null, "name": null, "iconKid": null}}));
    expect(sends, 1);
  });

  test("wire SetControllerOpeningHours", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/controllers/fixture%20%2F%C3%A6%3F%26/opening-hours");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<ControllerHoursValue>[<String, Object?>{"setting": null, "value": 7, "expectedRevision": null}]));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response("", 204);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    await client.setControllerOpeningHours(controllerKid: "fixture /\u00e6?&", body: <ControllerHoursValue>[<String, Object?>{"setting": null, "value": 7, "expectedRevision": null}]);

    expect(sends, 1);
  });

  test("wire GetBankUserBalances", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/banks/fixture%20%2F%C3%A6%3F%26/users/balances");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"userKids": <Object?>["fixture"]}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"items": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getBankUserBalances(bankKid: "fixture /\u00e6?&", body: <String, Object?>{"userKids": <Object?>["fixture"]});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"items": null}));
    expect(sends, 1);
  });

  test("wire GetBankUserNumberForNewUser", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/banks/fixture%20%2F%C3%A6%3F%26/users/next-number");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<String, Object?>{"bankKid": null, "number": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getBankUserNumberForNewUser(bankKid: "fixture /\u00e6?&");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"bankKid": null, "number": null}));
    expect(sends, 1);
  });

  test("wire GetBankNextUserNumber", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/banks/fixture%20%2F%C3%A6%3F%26/users/next-number-after");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["userNumber"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<String, Object?>{"bankKid": null, "number": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getBankNextUserNumber(bankKid: "fixture /\u00e6?&", userNumber: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"bankKid": null, "number": null}));
    expect(sends, 1);
  });

  test("wire GetBankUserWorkspace", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/banks/fixture%20%2F%C3%A6%3F%26/users/fixture%20%2F%C3%A6%3F%26/workspace");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<String, Object?>{"kid": null, "revision": null, "name": null, "number": null, "deletedAtUtc": null, "deleteAtUtc": null, "locations": null, "tags": null, "attributes": null, "canWrite": false, "canCreate": false, "synchronization": null, "canDelete": false, "canRenameExternalId": false, "canRename": false, "iconKid": null, "availableIcons": null, "canEditIcon": false}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getBankUserWorkspace(bankKid: "fixture /\u00e6?&", userKid: "fixture /\u00e6?&");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"kid": null, "revision": null, "name": null, "number": null, "deletedAtUtc": null, "deleteAtUtc": null, "locations": null, "tags": null, "attributes": null, "canWrite": false, "canCreate": false, "synchronization": null, "canDelete": false, "canRenameExternalId": false, "canRename": false, "iconKid": null, "availableIcons": null, "canEditIcon": false}));
    expect(sends, 1);
  });

  test("wire GetBankUserActivation", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/banks/fixture%20%2F%C3%A6%3F%26/users/fixture%20%2F%C3%A6%3F%26/activation");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<String, Object?>{"kid": null, "name": null, "number": null, "activationCode": null, "qrCodeDataV1": null, "qrCodeDataV2": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getBankUserActivation(bankKid: "fixture /\u00e6?&", userKid: "fixture /\u00e6?&");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"kid": null, "name": null, "number": null, "activationCode": null, "qrCodeDataV1": null, "qrCodeDataV2": null}));
    expect(sends, 1);
  });

  test("wire ExecuteBankUserCommand", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/banks/fixture%20%2F%C3%A6%3F%26/users/fixture%20%2F%C3%A6%3F%26/commands");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"action": null, "revision": null, "name": null, "number": null, "deleteAtUtc": null, "tagKid": null, "state": null, "locationKid": null, "attributes": null, "icon": null, "expectedState": null, "transferTag": false}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"kid": null, "revision": null, "name": null, "number": null, "deletedAtUtc": null, "deleteAtUtc": null, "locations": null, "tags": null, "attributes": null, "canWrite": false, "canCreate": false, "synchronization": null, "canDelete": false, "canRenameExternalId": false, "canRename": false, "iconKid": null, "availableIcons": null, "canEditIcon": false}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.executeBankUserCommand(bankKid: "fixture /\u00e6?&", userKid: "fixture /\u00e6?&", body: <String, Object?>{"action": null, "revision": null, "name": null, "number": null, "deleteAtUtc": null, "tagKid": null, "state": null, "locationKid": null, "attributes": null, "icon": null, "expectedState": null, "transferTag": false});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"kid": null, "revision": null, "name": null, "number": null, "deletedAtUtc": null, "deleteAtUtc": null, "locations": null, "tags": null, "attributes": null, "canWrite": false, "canCreate": false, "synchronization": null, "canDelete": false, "canRenameExternalId": false, "canRename": false, "iconKid": null, "availableIcons": null, "canEditIcon": false}));
    expect(sends, 1);
  });

  test("wire PreviewBankResidentImport", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/banks/fixture%20%2F%C3%A6%3F%26/users/import/preview");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"rows": null, "previewToken": null, "source": <String, Object?>{"text": null, "mapping": null, "hasHeader": null}}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"rows": null, "createCount": 7, "updateCount": 7, "unchangedCount": 7, "errorCount": 7, "previewToken": null, "archiveStatus": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.previewBankResidentImport(bankKid: "fixture /\u00e6?&", body: <String, Object?>{"rows": null, "previewToken": null, "source": <String, Object?>{"text": null, "mapping": null, "hasHeader": null}});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"rows": null, "createCount": 7, "updateCount": 7, "unchangedCount": 7, "errorCount": 7, "previewToken": null, "archiveStatus": null}));
    expect(sends, 1);
  });

  test("wire CommitBankResidentImport", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/banks/fixture%20%2F%C3%A6%3F%26/users/import/commit");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"rows": null, "previewToken": null, "source": <String, Object?>{"text": null, "mapping": null, "hasHeader": null}}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"rows": null, "createCount": 7, "updateCount": 7, "unchangedCount": 7, "errorCount": 7, "previewToken": null, "archiveStatus": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.commitBankResidentImport(bankKid: "fixture /\u00e6?&", body: <String, Object?>{"rows": null, "previewToken": null, "source": <String, Object?>{"text": null, "mapping": null, "hasHeader": null}});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"rows": null, "createCount": 7, "updateCount": 7, "unchangedCount": 7, "errorCount": 7, "previewToken": null, "archiveStatus": null}));
    expect(sends, 1);
  });

  test("wire ReadBankResidentImportDraft", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/banks/fixture%20%2F%C3%A6%3F%26/users/import/draft");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<String, Object?>{"savedAt": "2026-10-20T10:00:00Z", "source": <String, Object?>{"text": null, "mapping": null, "hasHeader": null}}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.readBankResidentImportDraft(bankKid: "fixture /\u00e6?&");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"savedAt": "2026-10-20T10:00:00Z", "source": <String, Object?>{"text": null, "mapping": null, "hasHeader": null}}));
    expect(sends, 1);
  });

  test("wire ListBankResidentImports", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/banks/fixture%20%2F%C3%A6%3F%26/users/import/history");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["before"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<String, Object?>{"items": null, "nextBefore": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.listBankResidentImports(bankKid: "fixture /\u00e6?&", before: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"items": null, "nextBefore": null}));
    expect(sends, 1);
  });

  test("wire ReadBankResidentImportSource", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/banks/fixture%20%2F%C3%A6%3F%26/users/import/history/fixture%20%2F%C3%A6%3F%26");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<String, Object?>{"id": null, "committedAt": "2026-10-20T10:00:00Z", "createCount": 7, "updateCount": 7, "unchangedCount": 7, "source": <String, Object?>{"text": null, "mapping": null, "hasHeader": null}}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.readBankResidentImportSource(bankKid: "fixture /\u00e6?&", id: "fixture /\u00e6?&");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"id": null, "committedAt": "2026-10-20T10:00:00Z", "createCount": 7, "updateCount": 7, "unchangedCount": 7, "source": <String, Object?>{"text": null, "mapping": null, "hasHeader": null}}));
    expect(sends, 1);
  });

  test("wire GetUserExportCount", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/users/export-count");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["filter"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["sort"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["direction"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["enabledOnly"], <Object?>["false"]);
      return http.Response(encodeApiJson(<String, Object?>{"count": BigInt.parse('9007199254740993')}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getUserExportCount(filter: "fixture", sort: "fixture", direction: "fixture", enabledOnly: false);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"count": BigInt.parse('9007199254740993')}));
    expect(sends, 1);
  });

  test("wire GetUsers", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/users");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["pageSize"], <Object?>["7"]);
      expect(request.url.queryParametersAll["cursor"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["filter"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["sort"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["direction"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["enabledOnly"], <Object?>["false"]);
      return http.Response(encodeApiJson(<String, Object?>{"items": null, "nextCursor": null, "scanLimitReached": false}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getUsers(pageSize: 7, cursor: "fixture", filter: "fixture", sort: "fixture", direction: "fixture", enabledOnly: false);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"items": null, "nextCursor": null, "scanLimitReached": false}));
    expect(sends, 1);
  });

  test("wire GetUserCount", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/users/count");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<String, Object?>{"count": BigInt.parse('9007199254740993'), "iconKid": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getUserCount();
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"count": BigInt.parse('9007199254740993'), "iconKid": null}));
    expect(sends, 1);
  });

  test("wire CreateUserEvaskeriSession", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/users/fixture%20%2F%C3%A6%3F%26/evaskeri-session");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<String, Object?>{"kid": null, "url": null, "expiresAtUtc": "2026-10-20T10:00:00Z"}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.createUserEvaskeriSession(userKid: "fixture /\u00e6?&");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"kid": null, "url": null, "expiresAtUtc": "2026-10-20T10:00:00Z"}));
    expect(sends, 1);
  });

  test("wire GetUserReceipts", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/users/fixture%20%2F%C3%A6%3F%26/receipts");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["offset"], <Object?>["7"]);
      expect(request.url.queryParametersAll["revision"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<String, Object?>{"userKid": null, "revision": null, "items": null, "nextOffset": null, "periodCount": 7}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getUserReceipts(userKid: "fixture /\u00e6?&", offset: 7, revision: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"userKid": null, "revision": null, "items": null, "nextOffset": null, "periodCount": 7}));
    expect(sends, 1);
  });

  test("wire SearchUsers", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/search/users");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["q"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["kidOnly"], <Object?>["false"]);
      return http.Response(encodeApiJson(<String, Object?>{"items": null, "hasMore": false}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.searchUsers(q: "fixture", kidOnly: false);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"items": null, "hasMore": false}));
    expect(sends, 1);
  });

  test("wire SearchUserSms", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/search/user-sms");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["q"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<String, Object?>{"items": null, "hasMore": false}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.searchUserSms(q: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"items": null, "hasMore": false}));
    expect(sends, 1);
  });

  test("wire SearchUserActivation", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/search/user-activation");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["q"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<String, Object?>{"items": null, "hasMore": false}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.searchUserActivation(q: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"items": null, "hasMore": false}));
    expect(sends, 1);
  });

  test("wire GetMyWallboardBankStorage", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/session/me/wallboards/bank-storage");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<String, Object?>{"fetchedAtUtc": "2026-10-20T10:00:00Z", "refreshAfterSeconds": 7, "items": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getMyWallboardBankStorage();
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"fetchedAtUtc": "2026-10-20T10:00:00Z", "refreshAfterSeconds": 7, "items": null}));
    expect(sends, 1);
  });

  test("wire GetWallboardDisplayBankStorage", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/session/me/wallboards/display/fixture%20%2F%C3%A6%3F%26/bank-storage");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["portrait"], <Object?>["false"]);
      return http.Response(encodeApiJson(<String, Object?>{"fetchedAtUtc": "2026-10-20T10:00:00Z", "refreshAfterSeconds": 7, "items": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getWallboardDisplayBankStorage(displayId: "fixture /\u00e6?&", portrait: false);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"fetchedAtUtc": "2026-10-20T10:00:00Z", "refreshAfterSeconds": 7, "items": null}));
    expect(sends, 1);
  });

  test("wire GetMyWallboardLocationInfo", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/session/me/wallboards/location-info");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["locationKid"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<String, Object?>{"locationKid": null, "name": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getMyWallboardLocationInfo(locationKid: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"locationKid": null, "name": null}));
    expect(sends, 1);
  });

  test("wire GetWallboardDisplayLocationInfo", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/session/me/wallboards/display/fixture%20%2F%C3%A6%3F%26/location-info");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["locationKid"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["portrait"], <Object?>["false"]);
      return http.Response(encodeApiJson(<String, Object?>{"locationKid": null, "name": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getWallboardDisplayLocationInfo(displayId: "fixture /\u00e6?&", locationKid: "fixture", portrait: false);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"locationKid": null, "name": null}));
    expect(sends, 1);
  });

  test("wire GetMyWallboardLocationMap", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/session/me/wallboards/location-map");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<String, Object?>{"fetchedAtUtc": "2026-10-20T10:00:00Z", "refreshAfterSeconds": 7, "items": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getMyWallboardLocationMap();
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"fetchedAtUtc": "2026-10-20T10:00:00Z", "refreshAfterSeconds": 7, "items": null}));
    expect(sends, 1);
  });

  test("wire GetWallboardDisplayLocationMap", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/session/me/wallboards/display/fixture%20%2F%C3%A6%3F%26/location-map");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["portrait"], <Object?>["false"]);
      return http.Response(encodeApiJson(<String, Object?>{"fetchedAtUtc": "2026-10-20T10:00:00Z", "refreshAfterSeconds": 7, "items": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getWallboardDisplayLocationMap(displayId: "fixture /\u00e6?&", portrait: false);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"fetchedAtUtc": "2026-10-20T10:00:00Z", "refreshAfterSeconds": 7, "items": null}));
    expect(sends, 1);
  });

  test("wire GetMyWallboardActiveManagers", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/session/me/wallboards/active-managers");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<String, Object?>{"count": BigInt.parse('9007199254740993'), "measuredAtUtc": "2026-10-20T10:00:00Z", "refreshAfterSeconds": 7, "activeWithinMinutes": 7}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getMyWallboardActiveManagers();
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"count": BigInt.parse('9007199254740993'), "measuredAtUtc": "2026-10-20T10:00:00Z", "refreshAfterSeconds": 7, "activeWithinMinutes": 7}));
    expect(sends, 1);
  });

  test("wire GetWallboardDisplayActiveManagers", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/session/me/wallboards/display/fixture%20%2F%C3%A6%3F%26/active-managers");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["portrait"], <Object?>["false"]);
      return http.Response(encodeApiJson(<String, Object?>{"count": BigInt.parse('9007199254740993'), "measuredAtUtc": "2026-10-20T10:00:00Z", "refreshAfterSeconds": 7, "activeWithinMinutes": 7}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getWallboardDisplayActiveManagers(displayId: "fixture /\u00e6?&", portrait: false);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"count": BigInt.parse('9007199254740993'), "measuredAtUtc": "2026-10-20T10:00:00Z", "refreshAfterSeconds": 7, "activeWithinMinutes": 7}));
    expect(sends, 1);
  });

  test("wire GetMyWallboardApplicationLoadHistory", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/session/me/wallboards/application-load-history/7");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<String, Object?>{"fromUtc": "2026-10-20T10:00:00Z", "toUtc": "2026-10-20T10:00:00Z", "fetchedAtUtc": "2026-10-20T10:00:00Z", "refreshAfterSeconds": 7, "cpuSeries": null, "memorySeries": null, "scope": null, "unavailableRegions": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getMyWallboardApplicationLoadHistory(widgetType: 7);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"fromUtc": "2026-10-20T10:00:00Z", "toUtc": "2026-10-20T10:00:00Z", "fetchedAtUtc": "2026-10-20T10:00:00Z", "refreshAfterSeconds": 7, "cpuSeries": null, "memorySeries": null, "scope": null, "unavailableRegions": null}));
    expect(sends, 1);
  });

  test("wire GetWallboardDisplayApplicationLoadHistory", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/session/me/wallboards/display/fixture%20%2F%C3%A6%3F%26/application-load-history/7");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["portrait"], <Object?>["false"]);
      return http.Response(encodeApiJson(<String, Object?>{"fromUtc": "2026-10-20T10:00:00Z", "toUtc": "2026-10-20T10:00:00Z", "fetchedAtUtc": "2026-10-20T10:00:00Z", "refreshAfterSeconds": 7, "cpuSeries": null, "memorySeries": null, "scope": null, "unavailableRegions": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getWallboardDisplayApplicationLoadHistory(widgetType: 7, displayId: "fixture /\u00e6?&", portrait: false);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"fromUtc": "2026-10-20T10:00:00Z", "toUtc": "2026-10-20T10:00:00Z", "fetchedAtUtc": "2026-10-20T10:00:00Z", "refreshAfterSeconds": 7, "cpuSeries": null, "memorySeries": null, "scope": null, "unavailableRegions": null}));
    expect(sends, 1);
  });

  test("wire StartWallboardPairing", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/wallboard/pairings");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);
      expect(request.body, encodeApiJson(<String, Object?>{"displayId": null, "publicKey": null}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"pairingId": null, "deviceCode": null, "displayId": null, "expiresAt": "2026-10-20T10:00:00Z", "intervalSeconds": 7}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.startWallboardPairing(body: <String, Object?>{"displayId": null, "publicKey": null});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"pairingId": null, "deviceCode": null, "displayId": null, "expiresAt": "2026-10-20T10:00:00Z", "intervalSeconds": 7}));
    expect(sends, 1);
  });

  test("wire FindWallboardPairings", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/wallboard/pairings");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["displayId"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<Object?>[<String, Object?>{"pairingId": null, "displayId": null, "expiresAt": "2026-10-20T10:00:00Z", "approved": false}]), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.findWallboardPairings(displayId: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<Object?>[<String, Object?>{"pairingId": null, "displayId": null, "expiresAt": "2026-10-20T10:00:00Z", "approved": false}]));
    expect(sends, 1);
  });

  test("wire GetWallboardPairing", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/wallboard/pairings/fixture%20%2F%C3%A6%3F%26");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<String, Object?>{"pairingId": null, "displayId": null, "expiresAt": "2026-10-20T10:00:00Z", "approved": false}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getWallboardPairing(pairingId: "fixture /\u00e6?&");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"pairingId": null, "displayId": null, "expiresAt": "2026-10-20T10:00:00Z", "approved": false}));
    expect(sends, 1);
  });

  test("wire ApproveWallboardPairing", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/wallboard/pairings/fixture%20%2F%C3%A6%3F%26/approve");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.body, encodeApiJson(<String, Object?>{"location": <String, Object?>{"latitude": 1.25, "longitude": 1.25, "accuracyMeters": 1.25, "capturedAt": "2026-10-20T10:00:00Z"}}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response("", 204);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    await client.approveWallboardPairing(pairingId: "fixture /\u00e6?&", body: <String, Object?>{"location": <String, Object?>{"latitude": 1.25, "longitude": 1.25, "accuracyMeters": 1.25, "capturedAt": "2026-10-20T10:00:00Z"}});

    expect(sends, 1);
  });

  test("wire RedeemWallboardPairing", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/wallboard/pairings/fixture%20%2F%C3%A6%3F%26/token");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);
      expect(request.body, encodeApiJson(<String, Object?>{"deviceCode": null}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"status": null, "accessToken": null, "expiresIn": null, "displayId": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.redeemWallboardPairing(pairingId: "fixture /\u00e6?&", body: <String, Object?>{"deviceCode": null});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"status": null, "accessToken": null, "expiresIn": null, "displayId": null}));
    expect(sends, 1);
  });

  test("wire ChallengeWallboardDevice", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/wallboard/devices/fixture%20%2F%C3%A6%3F%26/challenge");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);

      return http.Response(encodeApiJson(<String, Object?>{"challenge": null, "message": null, "expiresIn": 7}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.challengeWallboardDevice(deviceId: "fixture /\u00e6?&");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"challenge": null, "message": null, "expiresIn": 7}));
    expect(sends, 1);
  });

  test("wire ResumeWallboardSession", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "POST");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/wallboard/devices/fixture%20%2F%C3%A6%3F%26/session");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);
      expect(request.body, encodeApiJson(<String, Object?>{"challenge": null, "signature": null}));
      expect(request.headers['content-type'], contains('application/json'));
      return http.Response(encodeApiJson(<String, Object?>{"status": null, "accessToken": null, "expiresIn": null, "displayId": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.resumeWallboardSession(deviceId: "fixture /\u00e6?&", body: <String, Object?>{"challenge": null, "signature": null});
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"status": null, "accessToken": null, "expiresIn": null, "displayId": null}));
    expect(sends, 1);
  });

  test("wire GetWallboardDevice", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/wallboard/devices/fixture%20%2F%C3%A6%3F%26");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response(encodeApiJson(<String, Object?>{"deviceId": null, "displayId": null, "createdAt": "2026-10-20T10:00:00Z", "location": <String, Object?>{"latitude": 1.25, "longitude": 1.25, "accuracyMeters": 1.25, "capturedAt": "2026-10-20T10:00:00Z"}}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getWallboardDevice(deviceId: "fixture /\u00e6?&");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"deviceId": null, "displayId": null, "createdAt": "2026-10-20T10:00:00Z", "location": <String, Object?>{"latitude": 1.25, "longitude": 1.25, "accuracyMeters": 1.25, "capturedAt": "2026-10-20T10:00:00Z"}}));
    expect(sends, 1);
  });

  test("wire RevokeWallboardDevice", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "DELETE");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/wallboard/devices/fixture%20%2F%C3%A6%3F%26");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response("", 204);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    await client.revokeWallboardDevice(deviceId: "fixture /\u00e6?&");

    expect(sends, 1);
  });

  test("wire SearchMyWallboardPlex", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/session/me/wallboards/plex/search");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["query"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<String, Object?>{"items": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.searchMyWallboardPlex(query: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"items": null}));
    expect(sends, 1);
  });

  test("wire GetMyWallboardPlexQueue", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/session/me/wallboards/plex/queue");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["reference"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["displayId"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["portrait"], <Object?>["false"]);
      return http.Response(encodeApiJson(<String, Object?>{"reference": null, "title": null, "count": 7}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getMyWallboardPlexQueue(reference: "fixture", displayId: "fixture", portrait: false);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"reference": null, "title": null, "count": 7}));
    expect(sends, 1);
  });

  test("wire StartMyWallboardPlexPlayback", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/session/me/wallboards/plex/start");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["reference"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["index"], <Object?>["7"]);
      expect(request.url.queryParametersAll["displayId"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["portrait"], <Object?>["false"]);
      return http.Response(encodeApiJson(<String, Object?>{"ticket": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.startMyWallboardPlexPlayback(reference: "fixture", index: 7, displayId: "fixture", portrait: false);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"ticket": null}));
    expect(sends, 1);
  });

  test("wire ReadMyWallboardPlexStream", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/session/me/wallboards/plex/stream/fixture%20%2F%C3%A6%3F%26");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response.bytes([1, 2, 3], 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.readMyWallboardPlexStream(ticket: "fixture /\u00e6?&");
    expect(await result.chunks.expand((chunk) => chunk).toList(), [1, 2, 3]);
    expect(sends, 1);
  });

  test("wire StopMyWallboardPlexPlayback", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/session/me/wallboards/plex/stop/fixture%20%2F%C3%A6%3F%26");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");

      return http.Response("", 204);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    await client.stopMyWallboardPlexPlayback(ticket: "fixture /\u00e6?&");

    expect(sends, 1);
  });

  test("wire GetMyWallboardReservationCalendar", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/session/me/wallboards/reservation-calendar");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["locationKid"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<String, Object?>{"locationKid": null, "groups": null, "timeZone": null, "from": "2026-10-20", "days": 7, "reservations": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getMyWallboardReservationCalendar(locationKid: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"locationKid": null, "groups": null, "timeZone": null, "from": "2026-10-20", "days": 7, "reservations": null}));
    expect(sends, 1);
  });

  test("wire GetWallboardDisplayReservationCalendar", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/session/me/wallboards/display/fixture%20%2F%C3%A6%3F%26/reservation-calendar");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["locationKid"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["portrait"], <Object?>["false"]);
      return http.Response(encodeApiJson(<String, Object?>{"locationKid": null, "groups": null, "timeZone": null, "from": "2026-10-20", "days": 7, "reservations": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getWallboardDisplayReservationCalendar(displayId: "fixture /\u00e6?&", locationKid: "fixture", portrait: false);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"locationKid": null, "groups": null, "timeZone": null, "from": "2026-10-20", "days": 7, "reservations": null}));
    expect(sends, 1);
  });

  test("wire SearchMyWallboardVideos", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/session/me/wallboards/videos/search");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], "Bearer fixture-token");
      expect(request.url.queryParametersAll["widgetType"], <Object?>["7"]);
      expect(request.url.queryParametersAll["query"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<String, Object?>{"items": null, "source": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.searchMyWallboardVideos(widgetType: 7, query: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"items": null, "source": null}));
    expect(sends, 1);
  });

  test("wire GetPortalAppDownloadPage", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/download");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);

      return http.Response.bytes([1, 2, 3], 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getPortalAppDownloadPage();
    expect(await result.chunks.expand((chunk) => chunk).toList(), [1, 2, 3]);
    expect(sends, 1);
  });

  test("wire DownloadPortalWindowsAppInstaller", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/download/windows/fixture%20%2F%C3%A6%3F%26/portal.appinstaller");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);

      return http.Response.bytes([1, 2, 3], 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.downloadPortalWindowsAppInstaller(architecture: "fixture /\u00e6?&");
    expect(await result.chunks.expand((chunk) => chunk).toList(), [1, 2, 3]);
    expect(sends, 1);
  });

  test("wire DownloadPortalWindowsPackage", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/download/windows/fixture%20%2F%C3%A6%3F%26/fixture%20%2F%C3%A6%3F%26");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);

      return http.Response.bytes([1, 2, 3], 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.downloadPortalWindowsPackage(architecture: "fixture /\u00e6?&", fileName: "fixture /\u00e6?&");
    expect(await result.chunks.expand((chunk) => chunk).toList(), [1, 2, 3]);
    expect(sends, 1);
  });

  test("wire GetCircleGradient", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/circles/gradient/fixture%20%2F%C3%A6%3F%26.svg");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);

      return http.Response.bytes([1, 2, 3], 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getCircleGradient(colors: "fixture /\u00e6?&");
    expect(await result.chunks.expand((chunk) => chunk).toList(), [1, 2, 3]);
    expect(sends, 1);
  });

  test("wire GetCircleGradientSized", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/circles/gradient/fixture%20%2F%C3%A6%3F%26/7x7.svg");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);

      return http.Response.bytes([1, 2, 3], 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getCircleGradientSized(colors: "fixture /\u00e6?&", width: 7, height: 7);
    expect(await result.chunks.expand((chunk) => chunk).toList(), [1, 2, 3]);
    expect(sends, 1);
  });

  test("wire GetCircleGradientPositioned", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/circles/gradient/fixture%20%2F%C3%A6%3F%26/7x7/7-7/.svg");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);

      return http.Response.bytes([1, 2, 3], 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getCircleGradientPositioned(colors: "fixture /\u00e6?&", width: 7, height: 7, centerX: 7, centerY: 7);
    expect(await result.chunks.expand((chunk) => chunk).toList(), [1, 2, 3]);
    expect(sends, 1);
  });

  test("wire GetCircleProgress", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/circles/progress/fixture%20%2F%C3%A6%3F%26/fixture%20%2F%C3%A6%3F%26/7.svg");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);

      return http.Response.bytes([1, 2, 3], 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getCircleProgress(background: "fixture /\u00e6?&", colors: "fixture /\u00e6?&", percent: 7);
    expect(await result.chunks.expand((chunk) => chunk).toList(), [1, 2, 3]);
    expect(sends, 1);
  });

  test("wire GetCircleProgressSized", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/circles/progress/fixture%20%2F%C3%A6%3F%26/fixture%20%2F%C3%A6%3F%26/7/7x7.svg");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);

      return http.Response.bytes([1, 2, 3], 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getCircleProgressSized(background: "fixture /\u00e6?&", colors: "fixture /\u00e6?&", percent: 7, width: 7, height: 7);
    expect(await result.chunks.expand((chunk) => chunk).toList(), [1, 2, 3]);
    expect(sends, 1);
  });

  test("wire GetCircleRunning", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/circles/running/fixture%20%2F%C3%A6%3F%26.svg");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);

      return http.Response.bytes([1, 2, 3], 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getCircleRunning(color: "fixture /\u00e6?&");
    expect(await result.chunks.expand((chunk) => chunk).toList(), [1, 2, 3]);
    expect(sends, 1);
  });

  test("wire GetCircleRunningSized", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/circles/running/fixture%20%2F%C3%A6%3F%26/7x7.svg");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);

      return http.Response.bytes([1, 2, 3], 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getCircleRunningSized(color: "fixture /\u00e6?&", width: 7, height: 7);
    expect(await result.chunks.expand((chunk) => chunk).toList(), [1, 2, 3]);
    expect(sends, 1);
  });

  test("wire GetLinearGradient", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/gradients/linear/fixture%20%2F%C3%A6%3F%26/1.25.svg");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);

      return http.Response.bytes([1, 2, 3], 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getLinearGradient(colors: "fixture /\u00e6?&", angle: 1.25);
    expect(await result.chunks.expand((chunk) => chunk).toList(), [1, 2, 3]);
    expect(sends, 1);
  });

  test("wire GetLinearGradientSized", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/gradients/linear/fixture%20%2F%C3%A6%3F%26/1.25/7x7.svg");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);

      return http.Response.bytes([1, 2, 3], 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getLinearGradientSized(colors: "fixture /\u00e6?&", angle: 1.25, width: 7, height: 7);
    expect(await result.chunks.expand((chunk) => chunk).toList(), [1, 2, 3]);
    expect(sends, 1);
  });

  test("wire GetIconPresentation", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/icon/presentation");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);
      expect(request.url.queryParametersAll["iconKid"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["text"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["count"], <Object?>["9007199254740993"]);
      expect(request.url.queryParametersAll["color"], <Object?>["7"]);
      expect(request.url.queryParametersAll["useCalendarText"], <Object?>["false"]);
      return http.Response(encodeApiJson(<String, Object?>{"iconKid": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getIconPresentation(iconKid: "fixture", text: "fixture", count: BigInt.parse('9007199254740993'), color: 7, useCalendarText: false);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"iconKid": null}));
    expect(sends, 1);
  });

  test("wire GetIconAssetCatalog", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/icon/catalog/fixture%20%2F%C3%A6%3F%26");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);

      return http.Response(encodeApiJson(<Object?>["fixture"]), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getIconAssetCatalog(iconSet: "fixture /\u00e6?&");
    expect(encodeApiJson(result), encodeApiJson(<Object?>["fixture"]));
    expect(sends, 1);
  });

  test("wire GetIconFromSet", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/icon/fixture%20%2F%C3%A6%3F%26/fixture%20%2F%C3%A6%3F%26.fixture%20%2F%C3%A6%3F%26");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);

      return http.Response.bytes([1, 2, 3], 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getIconFromSet(iconSet: "fixture /\u00e6?&", kid: "fixture /\u00e6?&", format: "fixture /\u00e6?&");
    expect(await result.chunks.expand((chunk) => chunk).toList(), [1, 2, 3]);
    expect(sends, 1);
  });

  test("wire GetIconImageFromSet", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/icon/fixture%20%2F%C3%A6%3F%26/fixture%20%2F%C3%A6%3F%26/7.fixture%20%2F%C3%A6%3F%26");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);

      return http.Response.bytes([1, 2, 3], 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getIconImageFromSet(iconSet: "fixture /\u00e6?&", kid: "fixture /\u00e6?&", size: 7, format: "fixture /\u00e6?&");
    expect(await result.chunks.expand((chunk) => chunk).toList(), [1, 2, 3]);
    expect(sends, 1);
  });

  test("wire GetIconImageWithBackgroundFromSet", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/icon/fixture%20%2F%C3%A6%3F%26/fixture%20%2F%C3%A6%3F%26/fixture%20%2F%C3%A6%3F%26/7.fixture%20%2F%C3%A6%3F%26");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);

      return http.Response.bytes([1, 2, 3], 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getIconImageWithBackgroundFromSet(iconSet: "fixture /\u00e6?&", kid: "fixture /\u00e6?&", backColor: "fixture /\u00e6?&", size: 7, format: "fixture /\u00e6?&");
    expect(await result.chunks.expand((chunk) => chunk).toList(), [1, 2, 3]);
    expect(sends, 1);
  });

  test("wire GetKombineLogo", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/logos/kombine/fixture%20%2F%C3%A6%3F%26.svg");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);

      return http.Response.bytes([1, 2, 3], 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getKombineLogo(color: "fixture /\u00e6?&");
    expect(await result.chunks.expand((chunk) => chunk).toList(), [1, 2, 3]);
    expect(sends, 1);
  });

  test("wire GetKombineLogoSized", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/logos/kombine/fixture%20%2F%C3%A6%3F%26/7.svg");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);

      return http.Response.bytes([1, 2, 3], 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getKombineLogoSized(color: "fixture /\u00e6?&", width: 7);
    expect(await result.chunks.expand((chunk) => chunk).toList(), [1, 2, 3]);
    expect(sends, 1);
  });

  test("wire GetKombineLogoWithBackground", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/logos/kombine/fixture%20%2F%C3%A6%3F%26/fixture%20%2F%C3%A6%3F%26/7.svg");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);

      return http.Response.bytes([1, 2, 3], 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getKombineLogoWithBackground(color: "fixture /\u00e6?&", background: "fixture /\u00e6?&", width: 7);
    expect(await result.chunks.expand((chunk) => chunk).toList(), [1, 2, 3]);
    expect(sends, 1);
  });

  test("wire GetKombineLogoParts", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/logos/kombine/fixture%20%2F%C3%A6%3F%26/fixture%20%2F%C3%A6%3F%26.svg");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);

      return http.Response.bytes([1, 2, 3], 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getKombineLogoParts(parts: "fixture /\u00e6?&", color: "fixture /\u00e6?&");
    expect(await result.chunks.expand((chunk) => chunk).toList(), [1, 2, 3]);
    expect(sends, 1);
  });

  test("wire GetKombineLogoPartsSized", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/logos/kombine/fixture%20%2F%C3%A6%3F%26/fixture%20%2F%C3%A6%3F%26/7.svg");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);

      return http.Response.bytes([1, 2, 3], 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getKombineLogoPartsSized(parts: "fixture /\u00e6?&", color: "fixture /\u00e6?&", width: 7);
    expect(await result.chunks.expand((chunk) => chunk).toList(), [1, 2, 3]);
    expect(sends, 1);
  });

  test("wire GetKombineLogoPartsWithBackground", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/logos/kombine/fixture%20%2F%C3%A6%3F%26/fixture%20%2F%C3%A6%3F%26/fixture%20%2F%C3%A6%3F%26/7.svg");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);

      return http.Response.bytes([1, 2, 3], 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getKombineLogoPartsWithBackground(parts: "fixture /\u00e6?&", color: "fixture /\u00e6?&", background: "fixture /\u00e6?&", width: 7);
    expect(await result.chunks.expand((chunk) => chunk).toList(), [1, 2, 3]);
    expect(sends, 1);
  });

  test("wire GetKombineText", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/logos/kombine-text/fixture%20%2F%C3%A6%3F%26.svg");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);

      return http.Response.bytes([1, 2, 3], 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getKombineText(color: "fixture /\u00e6?&");
    expect(await result.chunks.expand((chunk) => chunk).toList(), [1, 2, 3]);
    expect(sends, 1);
  });

  test("wire GetKombineTextSized", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/logos/kombine-text/fixture%20%2F%C3%A6%3F%26/7.svg");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);

      return http.Response.bytes([1, 2, 3], 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getKombineTextSized(color: "fixture /\u00e6?&", width: 7);
    expect(await result.chunks.expand((chunk) => chunk).toList(), [1, 2, 3]);
    expect(sends, 1);
  });

  test("wire GetKombineTextWithBackground", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/logos/kombine-text/fixture%20%2F%C3%A6%3F%26/fixture%20%2F%C3%A6%3F%26/7.svg");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);

      return http.Response.bytes([1, 2, 3], 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getKombineTextWithBackground(color: "fixture /\u00e6?&", background: "fixture /\u00e6?&", width: 7);
    expect(await result.chunks.expand((chunk) => chunk).toList(), [1, 2, 3]);
    expect(sends, 1);
  });

  test("wire GetKombineLogoText", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/logos/kombine-logo-text/fixture%20%2F%C3%A6%3F%26.svg");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);

      return http.Response.bytes([1, 2, 3], 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getKombineLogoText(color: "fixture /\u00e6?&");
    expect(await result.chunks.expand((chunk) => chunk).toList(), [1, 2, 3]);
    expect(sends, 1);
  });

  test("wire GetKombineLogoTextSized", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/logos/kombine-logo-text/fixture%20%2F%C3%A6%3F%26/7.svg");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);

      return http.Response.bytes([1, 2, 3], 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getKombineLogoTextSized(color: "fixture /\u00e6?&", width: 7);
    expect(await result.chunks.expand((chunk) => chunk).toList(), [1, 2, 3]);
    expect(sends, 1);
  });

  test("wire GetKombineLogoTextWithBackground", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/logos/kombine-logo-text/fixture%20%2F%C3%A6%3F%26/fixture%20%2F%C3%A6%3F%26/7.svg");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);

      return http.Response.bytes([1, 2, 3], 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getKombineLogoTextWithBackground(color: "fixture /\u00e6?&", background: "fixture /\u00e6?&", width: 7);
    expect(await result.chunks.expand((chunk) => chunk).toList(), [1, 2, 3]);
    expect(sends, 1);
  });

  test("wire GetCycleChartPresentation", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/public/cycle-chart/presentation");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);

      return http.Response(encodeApiJson(<String, Object?>{"language": null, "messages": null, "stateNames": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getCycleChartPresentation();
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"language": null, "messages": null, "stateNames": null}));
    expect(sends, 1);
  });

  test("wire GetPublicLiveMachines", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/public/statistics/live-machines");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);

      return http.Response(encodeApiJson(<Object?>[<String, Object?>{"unitKid": null, "unitName": null, "locationName": null, "startedAtUtc": "2026-10-20T10:00:00Z", "doneAtUtc": null, "temperature": null}]), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getPublicLiveMachines();
    expect(encodeApiJson(result), encodeApiJson(<Object?>[<String, Object?>{"unitKid": null, "unitName": null, "locationName": null, "startedAtUtc": "2026-10-20T10:00:00Z", "doneAtUtc": null, "temperature": null}]));
    expect(sends, 1);
  });

  test("wire GetPublicMachineErrors", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/public/widgets/machine-errors");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);
      expect(request.url.queryParametersAll["pageSize"], <Object?>["7"]);
      expect(request.url.queryParametersAll["cursor"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<String, Object?>{"items": null, "nextCursor": null, "refreshAfterSeconds": 7}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getPublicMachineErrors(pageSize: 7, cursor: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"items": null, "nextCursor": null, "refreshAfterSeconds": 7}));
    expect(sends, 1);
  });

  test("wire GetPublicRecentCameraPhotos", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/public/camera/photos");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);

      return http.Response(encodeApiJson(<Object?>[<String, Object?>{"thumbnailUrl": null, "workspacePath": null}]), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getPublicRecentCameraPhotos();
    expect(encodeApiJson(result), encodeApiJson(<Object?>[<String, Object?>{"thumbnailUrl": null, "workspacePath": null}]));
    expect(sends, 1);
  });

  test("wire GetPublicCameraThumbnail", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/public/camera/photos/fixture%20%2F%C3%A6%3F%26/thumbnail");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);

      return http.Response.bytes([1, 2, 3], 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getPublicCameraThumbnail(id: "fixture /\u00e6?&");
    expect(await result.chunks.expand((chunk) => chunk).toList(), [1, 2, 3]);
    expect(sends, 1);
  });

  test("wire GetPublicCycleWidget", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/public/widgets/cycle");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);
      expect(request.url.queryParametersAll["cycleKid"], <Object?>["fixture"]);
      expect(request.url.queryParametersAll["unitKid"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<String, Object?>{"cycleKid": null, "unitKid": null, "unitName": null, "locationName": null, "startedAtUtc": "2026-10-20T10:00:00Z", "endedAtUtc": null, "finished": false, "graphSvg": null, "refreshAfterSeconds": 7, "cycleKidText": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getPublicCycleWidget(cycleKid: "fixture", unitKid: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"cycleKid": null, "unitKid": null, "unitName": null, "locationName": null, "startedAtUtc": "2026-10-20T10:00:00Z", "endedAtUtc": null, "finished": false, "graphSvg": null, "refreshAfterSeconds": 7, "cycleKidText": null}));
    expect(sends, 1);
  });

  test("wire GetPublicPurchasesChart", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/public/statistics/purchases/chart/fixture%20%2F%C3%A6%3F%26.svg");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);

      return http.Response.bytes([1, 2, 3], 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getPublicPurchasesChart(color: "fixture /\u00e6?&");
    expect(await result.chunks.expand((chunk) => chunk).toList(), [1, 2, 3]);
    expect(sends, 1);
  });

  test("wire GetPublicDisp73", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/public/displays/Map1");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);
      expect(request.url.queryParametersAll["limit"], <Object?>["7"]);
      return http.Response(encodeApiJson(<String, Object?>{"measuredAtUtc": "2026-10-20T10:00:00Z", "refreshAfterSeconds": 7, "items": null, "heatmap": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getPublicDisp73(limit: 7);
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"measuredAtUtc": "2026-10-20T10:00:00Z", "refreshAfterSeconds": 7, "items": null, "heatmap": null}));
    expect(sends, 1);
  });

  test("wire GetPublicScopedUnitProgress", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/public/widgets/progress/fixture%20%2F%C3%A6%3F%26");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);
      expect(request.url.queryParametersAll["pageSize"], <Object?>["7"]);
      expect(request.url.queryParametersAll["cursor"], <Object?>["fixture"]);
      return http.Response(encodeApiJson(<String, Object?>{"scopeKid": null, "scopeKind": null, "calculatedAtUtc": "2026-10-20T10:00:00Z", "refreshAfterSeconds": 7, "items": null, "nextCursor": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getPublicScopedUnitProgress(kid: "fixture /\u00e6?&", pageSize: 7, cursor: "fixture");
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"scopeKid": null, "scopeKind": null, "calculatedAtUtc": "2026-10-20T10:00:00Z", "refreshAfterSeconds": 7, "items": null, "nextCursor": null}));
    expect(sends, 1);
  });

  test("wire GetPublicPurchases", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/public/statistics/purchases");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);

      return http.Response(encodeApiJson(<String, Object?>{"tenantKid": null, "count": BigInt.parse('9007199254740993'), "lookbackHours": 7, "sinceUtc": "2026-10-20T10:00:00Z", "measuredAtUtc": "2026-10-20T10:00:00Z", "currencies": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getPublicPurchases();
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"tenantKid": null, "count": BigInt.parse('9007199254740993'), "lookbackHours": 7, "sinceUtc": "2026-10-20T10:00:00Z", "measuredAtUtc": "2026-10-20T10:00:00Z", "currencies": null}));
    expect(sends, 1);
  });

  test("wire GetPublicActiveUsers", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/public/statistics/active-users");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);

      return http.Response(encodeApiJson(<String, Object?>{"tenantKid": null, "count": BigInt.parse('9007199254740993'), "lookbackDays": 7, "sinceUtc": "2026-10-20T10:00:00Z", "measuredAtUtc": "2026-10-20T10:00:00Z"}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getPublicActiveUsers();
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"tenantKid": null, "count": BigInt.parse('9007199254740993'), "lookbackDays": 7, "sinceUtc": "2026-10-20T10:00:00Z", "measuredAtUtc": "2026-10-20T10:00:00Z"}));
    expect(sends, 1);
  });

  test("wire GetPublicWidgetPresentation", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/public/widgets");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);

      return http.Response(encodeApiJson(<String, Object?>{"language": null, "colors": null, "background": null, "webBase": null, "labels": null, "googleMapsBrowserKey": null, "mapProvider": null, "mapTilerBrowserKey": null, "brandIconUrl": null, "brandName": null, "brandLogoUrl": null, "brandDarkLogoUrl": null, "brandLogoMarkUrl": null, "brandDarkLogoMarkUrl": null, "brandLogoWordmarkUrl": null, "brandDarkLogoWordmarkUrl": null, "brandLightTokens": null, "brandDarkTokens": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getPublicWidgetPresentation();
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"language": null, "colors": null, "background": null, "webBase": null, "labels": null, "googleMapsBrowserKey": null, "mapProvider": null, "mapTilerBrowserKey": null, "brandIconUrl": null, "brandName": null, "brandLogoUrl": null, "brandDarkLogoUrl": null, "brandLogoMarkUrl": null, "brandDarkLogoMarkUrl": null, "brandLogoWordmarkUrl": null, "brandDarkLogoWordmarkUrl": null, "brandLightTokens": null, "brandDarkTokens": null}));
    expect(sends, 1);
  });

  test("wire GetPublicReservations", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/public/statistics/reservations");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);

      return http.Response(encodeApiJson(<String, Object?>{"tenantKid": null, "count": BigInt.parse('9007199254740993'), "measuredAtUtc": "2026-10-20T10:00:00Z", "refreshAfterSeconds": 7}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getPublicReservations();
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"tenantKid": null, "count": BigInt.parse('9007199254740993'), "measuredAtUtc": "2026-10-20T10:00:00Z", "refreshAfterSeconds": 7}));
    expect(sends, 1);
  });

  test("wire GetPublicReservedMachines", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/public/statistics/reserved-machines");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);

      return http.Response(encodeApiJson(<String, Object?>{"tenantKid": null, "count": BigInt.parse('9007199254740993'), "measuredAtUtc": "2026-10-20T10:00:00Z", "refreshAfterSeconds": 7}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getPublicReservedMachines();
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"tenantKid": null, "count": BigInt.parse('9007199254740993'), "measuredAtUtc": "2026-10-20T10:00:00Z", "refreshAfterSeconds": 7}));
    expect(sends, 1);
  });

  test("wire GetPublicRunningMachineList", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/public/statistics/running-units");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);

      return http.Response(encodeApiJson(<Object?>[<String, Object?>{"unitKid": null, "startedAtUtc": "2026-10-20T10:00:00Z", "doneAtUtc": null, "unitType": null, "cycle": null}]), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getPublicRunningMachineList();
    expect(encodeApiJson(result), encodeApiJson(<Object?>[<String, Object?>{"unitKid": null, "startedAtUtc": "2026-10-20T10:00:00Z", "doneAtUtc": null, "unitType": null, "cycle": null}]));
    expect(sends, 1);
  });

  test("wire GetPublicRunningMachines", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/public/statistics/running-machines");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);

      return http.Response(encodeApiJson(<String, Object?>{"tenantKid": null, "count": BigInt.parse('9007199254740993'), "measuredAtUtc": "2026-10-20T10:00:00Z", "refreshAfterSeconds": 7}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getPublicRunningMachines();
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"tenantKid": null, "count": BigInt.parse('9007199254740993'), "measuredAtUtc": "2026-10-20T10:00:00Z", "refreshAfterSeconds": 7}));
    expect(sends, 1);
  });

  test("wire GetPortalStatus", () async {
    var sends = 0;
    final client = PortalClient('https://example.invalid/', httpClient: MockClient((request) async {
      sends++;
      expect(request.method, "GET");
      expect(request.url.origin, 'https://example.invalid');
      expect(request.url.toString().split('?').first, "https://example.invalid/api/v1/status");
      expect(request.followRedirects, isFalse);
      expect(request.headers['authorization'], isNull);

      return http.Response(encodeApiJson(<String, Object?>{"service": null, "status": null, "apiVersion": null}), 200);
    }));
    addTearDown(client.close); client.accessToken = 'fixture-token';
    final result = await client.getPortalStatus();
    expect(encodeApiJson(result), encodeApiJson(<String, Object?>{"service": null, "status": null, "apiVersion": null}));
    expect(sends, 1);
  });
}

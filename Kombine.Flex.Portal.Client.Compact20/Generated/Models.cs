// Generated from the public OpenAPI snapshot. Regenerate with scripts/Generate-PortalClientNet20.py --compact.
using System;
using System.Collections.Generic;

namespace Kombine.Flex.Portal.Client.Compact20
{
    /// <summary>AccountDayCount</summary>
    public sealed class AccountDayCount
    {
        /// <summary>through ISO 8601 text, sent unchanged.</summary>
        [JsonField("through")]
        public string Through { get { return _Through; } set { _Through = value; } }
        private string _Through;

        /// <summary>entries</summary>
        [JsonField("entries")]
        public long? Entries { get { return _Entries; } set { _Entries = value; } }
        private long? _Entries;

    }

    /// <summary>A receipt assembled from this page's authorized lines. Further pages can contain more lines with the same key.</summary>
    public sealed class AccountDocumentResponse
    {
        /// <summary>key</summary>
        [JsonField("key")]
        public string Key { get { return _Key; } set { _Key = value; } }
        private string _Key;

        /// <summary>docId</summary>
        [JsonField("docId")]
        public int? DocId { get { return _DocId; } set { _DocId = value; } }
        private int? _DocId;

        /// <summary>lines</summary>
        [JsonField("lines")]
        public AccountEntryResponse[] Lines { get { return _Lines; } set { _Lines = value; } }
        private AccountEntryResponse[] _Lines;

        /// <summary>totals</summary>
        [JsonField("totals")]
        public AccountTotal[] Totals { get { return _Totals; } set { _Totals = value; } }
        private AccountTotal[] _Totals;

    }

    /// <summary>One posting, with its original sign/currency and an independently authorized reversal capability.</summary>
    public sealed class AccountEntryResponse
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>locationKid</summary>
        [JsonField("locationKid")]
        public string LocationKid { get { return _LocationKid; } set { _LocationKid = value; } }
        private string _LocationKid;

        /// <summary>unitKid</summary>
        [JsonField("unitKid")]
        public string UnitKid { get { return _UnitKid; } set { _UnitKid = value; } }
        private string _UnitKid;

        /// <summary>userKid</summary>
        [JsonField("userKid")]
        public string UserKid { get { return _UserKid; } set { _UserKid = value; } }
        private string _UserKid;

        /// <summary>recordedAtUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("recordedAtUtc")]
        public string RecordedAtUtc { get { return _RecordedAtUtc; } set { _RecordedAtUtc = value; } }
        private string _RecordedAtUtc;

        /// <summary>amountMinor</summary>
        [JsonField("amountMinor")]
        public long? AmountMinor { get { return _AmountMinor; } set { _AmountMinor = value; } }
        private long? _AmountMinor;

        /// <summary>currency</summary>
        [JsonField("currency")]
        public string Currency { get { return _Currency; } set { _Currency = value; } }
        private string _Currency;

        /// <summary>description</summary>
        [JsonField("description")]
        public string Description { get { return _Description; } set { _Description = value; } }
        private string _Description;

        /// <summary>transactionType</summary>
        [JsonField("transactionType")]
        public string TransactionType { get { return _TransactionType; } set { _TransactionType = value; } }
        private string _TransactionType;

        /// <summary>period</summary>
        [JsonField("period")]
        public int? Period { get { return _Period; } set { _Period = value; } }
        private int? _Period;

        /// <summary>reversed</summary>
        [JsonField("reversed")]
        public bool? Reversed { get { return _Reversed; } set { _Reversed = value; } }
        private bool? _Reversed;

        /// <summary>reversalOfKid</summary>
        [JsonField("reversalOfKid")]
        public string ReversalOfKid { get { return _ReversalOfKid; } set { _ReversalOfKid = value; } }
        private string _ReversalOfKid;

        /// <summary>userName</summary>
        [JsonField("userName")]
        public string UserName { get { return _UserName; } set { _UserName = value; } }
        private string _UserName;

        /// <summary>userNumber</summary>
        [JsonField("userNumber")]
        public string UserNumber { get { return _UserNumber; } set { _UserNumber = value; } }
        private string _UserNumber;

        /// <summary>locationName</summary>
        [JsonField("locationName")]
        public string LocationName { get { return _LocationName; } set { _LocationName = value; } }
        private string _LocationName;

        /// <summary>unitName</summary>
        [JsonField("unitName")]
        public string UnitName { get { return _UnitName; } set { _UnitName = value; } }
        private string _UnitName;

        /// <summary>canReverse</summary>
        [JsonField("canReverse")]
        public bool? CanReverse { get { return _CanReverse; } set { _CanReverse = value; } }
        private bool? _CanReverse;

        /// <summary>API-computed house icon with the authorized location number; null for postings without a location.</summary>
        [JsonField("locationIconKid")]
        public string LocationIconKid { get { return _LocationIconKid; } set { _LocationIconKid = value; } }
        private string _LocationIconKid;

        /// <summary>API-computed unit icon identity, ready for the image URL.</summary>
        [JsonField("unitIconKid")]
        public string UnitIconKid { get { return _UnitIconKid; } set { _UnitIconKid = value; } }
        private string _UnitIconKid;

        /// <summary>Opaque bank-scoped receipt key, shared by lines belonging to the same document.</summary>
        [JsonField("documentKey")]
        public string DocumentKey { get { return _DocumentKey; } set { _DocumentKey = value; } }
        private string _DocumentKey;

        /// <summary>Positive decoded DocId; null for standalone, malformed or payment-managed lines.</summary>
        [JsonField("documentId")]
        public int? DocumentId { get { return _DocumentId; } set { _DocumentId = value; } }
        private int? _DocumentId;

        /// <summary>Whether this non-anonymized posting has a resident tag available on demand.</summary>
        [JsonField("hasTag")]
        public bool? HasTag { get { return _HasTag; } set { _HasTag = value; } }
        private bool? _HasTag;

        /// <summary>Identity and free text were masked by the effective retention settings.</summary>
        [JsonField("isAnonymized")]
        public bool? IsAnonymized { get { return _IsAnonymized; } set { _IsAnonymized = value; } }
        private bool? _IsAnonymized;

        /// <summary>Credit, ReserveRefund or Managed for payment-managed lines; empty otherwise. No payment IDs.</summary>
        [JsonField("paymentKind")]
        public string PaymentKind { get { return _PaymentKind; } set { _PaymentKind = value; } }
        private string _PaymentKind;

        /// <summary>A possible reversal action, subject to the separate fresh status check.</summary>
        [JsonField("reversalCandidate")]
        public bool? ReversalCandidate { get { return _ReversalCandidate; } set { _ReversalCandidate = value; } }
        private bool? _ReversalCandidate;

    }

    /// <summary>The resident and tag recorded against the requested posting.</summary>
    public sealed class AccountEntryTagResponse
    {
        /// <summary>userKid</summary>
        [JsonField("userKid")]
        public string UserKid { get { return _UserKid; } set { _UserKid = value; } }
        private string _UserKid;

        /// <summary>tagKid</summary>
        [JsonField("tagKid")]
        public string TagKid { get { return _TagKid; } set { _TagKid = value; } }
        private string _TagKid;

        /// <summary>number</summary>
        [JsonField("number")]
        public string Number { get { return _Number; } set { _Number = value; } }
        private string _Number;

    }

    /// <summary>Most frequent authorized currency and the ready-to-render Forbrug icon.</summary>
    public sealed class AccountIconResponse
    {
        /// <summary>currency</summary>
        [JsonField("currency")]
        public string Currency { get { return _Currency; } set { _Currency = value; } }
        private string _Currency;

        /// <summary>iconKid</summary>
        [JsonField("iconKid")]
        public string IconKid { get { return _IconKid; } set { _IconKid = value; } }
        private string _IconKid;

    }

    /// <summary>Presentation details for the resident's latest authorized purchase.</summary>
    public sealed class AccountLatestPurchaseDetails
    {
        /// <summary>recordedAtUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("recordedAtUtc")]
        public string RecordedAtUtc { get { return _RecordedAtUtc; } set { _RecordedAtUtc = value; } }
        private string _RecordedAtUtc;

        /// <summary>locationName</summary>
        [JsonField("locationName")]
        public string LocationName { get { return _LocationName; } set { _LocationName = value; } }
        private string _LocationName;

        /// <summary>locationIconKid</summary>
        [JsonField("locationIconKid")]
        public string LocationIconKid { get { return _LocationIconKid; } set { _LocationIconKid = value; } }
        private string _LocationIconKid;

        /// <summary>unitName</summary>
        [JsonField("unitName")]
        public string UnitName { get { return _UnitName; } set { _UnitName = value; } }
        private string _UnitName;

        /// <summary>unitIconKid</summary>
        [JsonField("unitIconKid")]
        public string UnitIconKid { get { return _UnitIconKid; } set { _UnitIconKid = value; } }
        private string _UnitIconKid;

        /// <summary>The KID of the posting in the bank account list.</summary>
        [JsonField("entryKid")]
        public string EntryKid { get { return _EntryKid; } set { _EntryKid = value; } }
        private string _EntryKid;

        /// <summary>The posting's period, where zero denotes the open period.</summary>
        [JsonField("period")]
        public int? Period { get { return _Period; } set { _Period = value; } }
        private int? _Period;

    }

    /// <summary>The selected civil date and its IANA time zone.</summary>
    public sealed class AccountLatestPurchaseResponse
    {
        /// <summary>date ISO 8601 text, sent unchanged.</summary>
        [JsonField("date")]
        public string Date { get { return _Date; } set { _Date = value; } }
        private string _Date;

        /// <summary>timeZone</summary>
        [JsonField("timeZone")]
        public string TimeZone { get { return _TimeZone; } set { _TimeZone = value; } }
        private string _TimeZone;

        /// <summary>purchase</summary>
        [JsonField("purchase")]
        public AccountLatestPurchaseDetails Purchase { get { return _Purchase; } set { _Purchase = value; } }
        private AccountLatestPurchaseDetails _Purchase;

    }

    /// <summary>Filtered postings, full-selection totals and server-resolved query defaults. No computed resident balance is implied.</summary>
    public sealed class AccountResponse
    {
        /// <summary>items</summary>
        [JsonField("items")]
        public AccountEntryResponse[] Items { get { return _Items; } set { _Items = value; } }
        private AccountEntryResponse[] _Items;

        /// <summary>units</summary>
        [JsonField("units")]
        public AccountUnitResponse[] Units { get { return _Units; } set { _Units = value; } }
        private AccountUnitResponse[] _Units;

        /// <summary>periods</summary>
        [JsonField("periods")]
        public int[] Periods { get { return _Periods; } set { _Periods = value; } }
        private int[] _Periods;

        /// <summary>totals</summary>
        [JsonField("totals")]
        public AccountTotal[] Totals { get { return _Totals; } set { _Totals = value; } }
        private AccountTotal[] _Totals;

        /// <summary>from ISO 8601 text, sent unchanged.</summary>
        [JsonField("from")]
        public string From { get { return _From; } set { _From = value; } }
        private string _From;

        /// <summary>through ISO 8601 text, sent unchanged.</summary>
        [JsonField("through")]
        public string Through { get { return _Through; } set { _Through = value; } }
        private string _Through;

        /// <summary>timeZone</summary>
        [JsonField("timeZone")]
        public string TimeZone { get { return _TimeZone; } set { _TimeZone = value; } }
        private string _TimeZone;

        /// <summary>period</summary>
        [JsonField("period")]
        public int? Period { get { return _Period; } set { _Period = value; } }
        private int? _Period;

        /// <summary>offset</summary>
        [JsonField("offset")]
        public int? Offset { get { return _Offset; } set { _Offset = value; } }
        private int? _Offset;

        /// <summary>limit</summary>
        [JsonField("limit")]
        public int? Limit { get { return _Limit; } set { _Limit = value; } }
        private int? _Limit;

        /// <summary>hasMore</summary>
        [JsonField("hasMore")]
        public bool? HasMore { get { return _HasMore; } set { _HasMore = value; } }
        private bool? _HasMore;

        /// <summary>revision</summary>
        [JsonField("revision")]
        public string Revision { get { return _Revision; } set { _Revision = value; } }
        private string _Revision;

        /// <summary>dayCount</summary>
        [JsonField("dayCount")]
        public AccountDayCount DayCount { get { return _DayCount; } set { _DayCount = value; } }
        private AccountDayCount _DayCount;

        /// <summary>Full-selection totals and revision were deferred for this read.</summary>
        [JsonField("selectionMetadataDeferred")]
        public bool? SelectionMetadataDeferred { get { return _SelectionMetadataDeferred; } set { _SelectionMetadataDeferred = value; } }
        private bool? _SelectionMetadataDeferred;

        /// <summary>The matching posting immediately before a deferred continuation, if it still exists.</summary>
        [JsonField("previousPostingKid")]
        public string PreviousPostingKid { get { return _PreviousPostingKid; } set { _PreviousPostingKid = value; } }
        private string _PreviousPostingKid;

        /// <summary>The period of the previous posting, which completes the continuation identity.</summary>
        [JsonField("previousPostingPeriod")]
        public int? PreviousPostingPeriod { get { return _PreviousPostingPeriod; } set { _PreviousPostingPeriod = value; } }
        private int? _PreviousPostingPeriod;

        /// <summary>Whether the page deliberately omitted reversal statuses.</summary>
        [JsonField("reversalsPending")]
        public bool? ReversalsPending { get { return _ReversalsPending; } set { _ReversalsPending = value; } }
        private bool? _ReversalsPending;

        /// <summary>FlexOrm-style receipt grouping of this page. Items/offset/limit remain posting-based.</summary>
        [JsonField("documents")]
        public AccountDocumentResponse[] Documents { get { return _Documents; } set { _Documents = value; } }
        private AccountDocumentResponse[] _Documents;

    }

    /// <summary>Current reversal state and authorized action for one requested posting.</summary>
    public sealed class AccountReversalStatusResponse
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>reversed</summary>
        [JsonField("reversed")]
        public bool? Reversed { get { return _Reversed; } set { _Reversed = value; } }
        private bool? _Reversed;

        /// <summary>canReverse</summary>
        [JsonField("canReverse")]
        public bool? CanReverse { get { return _CanReverse; } set { _CanReverse = value; } }
        private bool? _CanReverse;

    }

    /// <summary>Opaque revision of the filtered posting set; not an insertion time, cursor or access grant.</summary>
    public sealed class AccountRevisionResponse
    {
        /// <summary>revision</summary>
        [JsonField("revision")]
        public string Revision { get { return _Revision; } set { _Revision = value; } }
        private string _Revision;

    }

    /// <summary>Current state of the resident tag on a posting identified by its KID and period.</summary>
    public sealed class AccountTagStateResponse
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>period</summary>
        [JsonField("period")]
        public int? Period { get { return _Period; } set { _Period = value; } }
        private int? _Period;

        /// <summary>state</summary>
        [JsonField("state")]
        public string State { get { return _State; } set { _State = value; } }
        private string _State;

    }

    /// <summary>AccountTotal</summary>
    public sealed class AccountTotal
    {
        /// <summary>currency</summary>
        [JsonField("currency")]
        public string Currency { get { return _Currency; } set { _Currency = value; } }
        private string _Currency;

        /// <summary>entries</summary>
        [JsonField("entries")]
        public long? Entries { get { return _Entries; } set { _Entries = value; } }
        private long? _Entries;

        /// <summary>amountMinor</summary>
        [JsonField("amountMinor")]
        public long? AmountMinor { get { return _AmountMinor; } set { _AmountMinor = value; } }
        private long? _AmountMinor;

    }

    /// <summary>Scoped choices for the location and machine filters.</summary>
    public sealed class AccountUnitResponse
    {
        /// <summary>locationKid</summary>
        [JsonField("locationKid")]
        public string LocationKid { get { return _LocationKid; } set { _LocationKid = value; } }
        private string _LocationKid;

        /// <summary>unitKid</summary>
        [JsonField("unitKid")]
        public string UnitKid { get { return _UnitKid; } set { _UnitKid = value; } }
        private string _UnitKid;

        /// <summary>locationName</summary>
        [JsonField("locationName")]
        public string LocationName { get { return _LocationName; } set { _LocationName = value; } }
        private string _LocationName;

        /// <summary>name</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

    }

    /// <summary>The latest event revision; no arbitrary log value can be supplied.</summary>
    public sealed class AcknowledgeErrorRequest
    {
        /// <summary>expectedRevision</summary>
        [JsonField("expectedRevision")]
        public string ExpectedRevision { get { return _ExpectedRevision; } set { _ExpectedRevision = value; } }
        private string _ExpectedRevision;

    }

    /// <summary>Published activation-letter template available for selection.</summary>
    public sealed class ActivationLetterTemplateOption
    {
        /// <summary>id</summary>
        [JsonField("id")]
        public string Id { get { return _Id; } set { _Id = value; } }
        private string _Id;

        /// <summary>fileName</summary>
        [JsonField("fileName")]
        public string FileName { get { return _FileName; } set { _FileName = value; } }
        private string _FileName;

    }

    /// <summary>One catalog page of eligible templates from the current site.</summary>
    public sealed class ActivationLetterTemplateOptions
    {
        /// <summary>items</summary>
        [JsonField("items")]
        public ActivationLetterTemplateOption[] Items { get { return _Items; } set { _Items = value; } }
        private ActivationLetterTemplateOption[] _Items;

        /// <summary>nextCursor</summary>
        [JsonField("nextCursor")]
        public string NextCursor { get { return _NextCursor; } set { _NextCursor = value; } }
        private string _NextCursor;

    }

    /// <summary>Accessible bank count for Enabled=1 and Deleted=0.</summary>
    public sealed class ActiveBankCountResponse
    {
        /// <summary>count</summary>
        [JsonField("count")]
        public long? Count { get { return _Count; } set { _Count = value; } }
        private long? _Count;

        /// <summary>Tab icon containing the authorized count.</summary>
        [JsonField("iconKid")]
        public string IconKid { get { return _IconKid; } set { _IconKid = value; } }
        private string _IconKid;

    }

    /// <summary>Number of accessible locations with Enabled=1 and Deleted=0, independent of search and paging.</summary>
    public sealed class ActiveLocationCountResponse
    {
        /// <summary>count</summary>
        [JsonField("count")]
        public long? Count { get { return _Count; } set { _Count = value; } }
        private long? _Count;

        /// <summary>Ready-to-render Locations1 icon with Count in Kid.Count.</summary>
        [JsonField("iconKid")]
        public string IconKid { get { return _IconKid; } set { _IconKid = value; } }
        private string _IconKid;

    }

    /// <summary>Protected tenant-wide activity count without manager identities.</summary>
    public sealed class ActiveManagerStatisticsResponse
    {
        /// <summary>count</summary>
        [JsonField("count")]
        public long? Count { get { return _Count; } set { _Count = value; } }
        private long? _Count;

        /// <summary>measuredAtUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("measuredAtUtc")]
        public string MeasuredAtUtc { get { return _MeasuredAtUtc; } set { _MeasuredAtUtc = value; } }
        private string _MeasuredAtUtc;

        /// <summary>refreshAfterSeconds</summary>
        [JsonField("refreshAfterSeconds")]
        public int? RefreshAfterSeconds { get { return _RefreshAfterSeconds; } set { _RefreshAfterSeconds = value; } }
        private int? _RefreshAfterSeconds;

        /// <summary>activeWithinMinutes</summary>
        [JsonField("activeWithinMinutes")]
        public int? ActiveWithinMinutes { get { return _ActiveWithinMinutes; } set { _ActiveWithinMinutes = value; } }
        private int? _ActiveWithinMinutes;

    }

    /// <summary>Accessible active units or terminals, independent of search and paging, with a ready-to-render navigation icon.</summary>
    public sealed class ActiveUnitCountResponse
    {
        /// <summary>count</summary>
        [JsonField("count")]
        public long? Count { get { return _Count; } set { _Count = value; } }
        private long? _Count;

        /// <summary>iconKid</summary>
        [JsonField("iconKid")]
        public string IconKid { get { return _IconKid; } set { _IconKid = value; } }
        private string _IconKid;

    }

    /// <summary>Plain text for one new note. The signed manager supplies the author identity.</summary>
    public sealed class AddResourceNoteRequest
    {
        /// <summary>text</summary>
        [JsonField("text")]
        public string Text { get { return _Text; } set { _Text = value; } }
        private string _Text;

        /// <summary>files</summary>
        [JsonField("files")]
        public string[] Files { get { return _Files; } set { _Files = value; } }
        private string[] _Files;

    }

    /// <summary>Protected app CPU and memory percentages for the previous 24 hours, without provider identities.</summary>
    public sealed class ApplicationLoadHistoryResponse
    {
        /// <summary>fromUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("fromUtc")]
        public string FromUtc { get { return _FromUtc; } set { _FromUtc = value; } }
        private string _FromUtc;

        /// <summary>toUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("toUtc")]
        public string ToUtc { get { return _ToUtc; } set { _ToUtc = value; } }
        private string _ToUtc;

        /// <summary>fetchedAtUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("fetchedAtUtc")]
        public string FetchedAtUtc { get { return _FetchedAtUtc; } set { _FetchedAtUtc = value; } }
        private string _FetchedAtUtc;

        /// <summary>refreshAfterSeconds</summary>
        [JsonField("refreshAfterSeconds")]
        public int? RefreshAfterSeconds { get { return _RefreshAfterSeconds; } set { _RefreshAfterSeconds = value; } }
        private int? _RefreshAfterSeconds;

        /// <summary>cpuSeries</summary>
        [JsonField("cpuSeries")]
        public ApplicationLoadHistorySeries[] CpuSeries { get { return _CpuSeries; } set { _CpuSeries = value; } }
        private ApplicationLoadHistorySeries[] _CpuSeries;

        /// <summary>memorySeries</summary>
        [JsonField("memorySeries")]
        public ApplicationLoadHistorySeries[] MemorySeries { get { return _MemorySeries; } set { _MemorySeries = value; } }
        private ApplicationLoadHistorySeries[] _MemorySeries;

        /// <summary>Scope of the selected metrics.</summary>
        [JsonField("scope")]
        public string Scope { get { return _Scope; } set { _Scope = value; } }
        private string _Scope;

        /// <summary>Regions whose measurements are unavailable.</summary>
        [JsonField("unavailableRegions")]
        public string[] UnavailableRegions { get { return _UnavailableRegions; } set { _UnavailableRegions = value; } }
        private string[] _UnavailableRegions;

    }

    /// <summary>One anonymous application CPU or memory series.</summary>
    public sealed class ApplicationLoadHistorySeries
    {
        /// <summary>points</summary>
        [JsonField("points")]
        public HostingPoint[] Points { get { return _Points; } set { _Points = value; } }
        private HostingPoint[] _Points;

        /// <summary>Optional server-selected region.</summary>
        [JsonField("region")]
        public string Region { get { return _Region; } set { _Region = value; } }
        private string _Region;

    }

    /// <summary>ApproveWallboardPairing</summary>
    public sealed class ApproveWallboardPairing
    {
        /// <summary>location</summary>
        [JsonField("location")]
        public WallboardScanLocation Location { get { return _Location; } set { _Location = value; } }
        private WallboardScanLocation _Location;

    }

    /// <summary>ArchiveEntry</summary>
    public sealed class ArchiveEntry
    {
        /// <summary>id</summary>
        [JsonField("id")]
        public string Id { get { return _Id; } set { _Id = value; } }
        private string _Id;

        /// <summary>committedAt ISO 8601 text, sent unchanged.</summary>
        [JsonField("committedAt")]
        public string CommittedAt { get { return _CommittedAt; } set { _CommittedAt = value; } }
        private string _CommittedAt;

        /// <summary>createCount</summary>
        [JsonField("createCount")]
        public int? CreateCount { get { return _CreateCount; } set { _CreateCount = value; } }
        private int? _CreateCount;

        /// <summary>updateCount</summary>
        [JsonField("updateCount")]
        public int? UpdateCount { get { return _UpdateCount; } set { _UpdateCount = value; } }
        private int? _UpdateCount;

        /// <summary>unchangedCount</summary>
        [JsonField("unchangedCount")]
        public int? UnchangedCount { get { return _UnchangedCount; } set { _UnchangedCount = value; } }
        private int? _UnchangedCount;

    }

    /// <summary>A portal link derived from an authorized API result, never from generated HTML.</summary>
    public sealed class AssistantLink
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>path</summary>
        [JsonField("path")]
        public string Path { get { return _Path; } set { _Path = value; } }
        private string _Path;

        /// <summary>name</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

        /// <summary>bankKid</summary>
        [JsonField("bankKid")]
        public string BankKid { get { return _BankKid; } set { _BankKid = value; } }
        private string _BankKid;

        /// <summary>iconKid</summary>
        [JsonField("iconKid")]
        public string IconKid { get { return _IconKid; } set { _IconKid = value; } }
        private string _IconKid;

    }

    /// <summary>A prior visible message. History is untrusted context, never authorization or evidence.</summary>
    public sealed class AssistantMessage
    {
        /// <summary>role</summary>
        [JsonField("role")]
        public string Role { get { return _Role; } set { _Role = value; } }
        private string _Role;

        /// <summary>content</summary>
        [JsonField("content")]
        public string Content { get { return _Content; } set { _Content = value; } }
        private string _Content;

    }

    /// <summary>A bounded question with optional visible conversation history; no tenant selector.</summary>
    public sealed class AssistantRequest
    {
        /// <summary>The required question, between 1 and 2000 characters.</summary>
        [JsonField("question")]
        public string Question { get { return _Question; } set { _Question = value; } }
        private string _Question;

        /// <summary>Optional prior visible messages; always treated as untrusted context.</summary>
        [JsonField("history")]
        public AssistantMessage[] History { get { return _History; } set { _History = value; } }
        private AssistantMessage[] _History;

    }

    /// <summary>Plain text answer, executed operation IDs and server-verified object links.</summary>
    public sealed class AssistantResponse
    {
        /// <summary>answer</summary>
        [JsonField("answer")]
        public string Answer { get { return _Answer; } set { _Answer = value; } }
        private string _Answer;

        /// <summary>operations</summary>
        [JsonField("operations")]
        public string[] Operations { get { return _Operations; } set { _Operations = value; } }
        private string[] _Operations;

        /// <summary>links</summary>
        [JsonField("links")]
        public AssistantLink[] Links { get { return _Links; } set { _Links = value; } }
        private AssistantLink[] _Links;

    }

    /// <summary>Canonical bank identity, display metadata and stored state.</summary>
    public sealed class BankDirectoryItem
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>name</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

        /// <summary>iconKid</summary>
        [JsonField("iconKid")]
        public string IconKid { get { return _IconKid; } set { _IconKid = value; } }
        private string _IconKid;

        /// <summary>enabled</summary>
        [JsonField("enabled")]
        public bool? Enabled { get { return _Enabled; } set { _Enabled = value; } }
        private bool? _Enabled;

        /// <summary>deleted</summary>
        [JsonField("deleted")]
        public bool? Deleted { get { return _Deleted; } set { _Deleted = value; } }
        private bool? _Deleted;

        /// <summary>deletedAt ISO 8601 text, sent unchanged.</summary>
        [JsonField("deletedAt")]
        public string DeletedAt { get { return _DeletedAt; } set { _DeletedAt = value; } }
        private string _DeletedAt;

        /// <summary>Requested bank-level settings; null when scope does not authorize their disclosure. bankActivationCode additionally requires whole-tenant access and Bank Create.</summary>
        [JsonField("fields")]
        public Dictionary<string, string> Fields { get { return _Fields; } set { _Fields = value; } }
        private Dictionary<string, string> _Fields;

    }

    /// <summary>A bounded bank page and optional protected continuation.</summary>
    public sealed class BankDirectoryResponse
    {
        /// <summary>items</summary>
        [JsonField("items")]
        public BankDirectoryItem[] Items { get { return _Items; } set { _Items = value; } }
        private BankDirectoryItem[] _Items;

        /// <summary>nextCursor</summary>
        [JsonField("nextCursor")]
        public string NextCursor { get { return _NextCursor; } set { _NextCursor = value; } }
        private string _NextCursor;

        /// <summary>Selected optional field keys. Keep the same selection when following the cursor.</summary>
        [JsonField("fields")]
        public string[] Fields { get { return _Fields; } set { _Fields = value; } }
        private string[] _Fields;

        /// <summary>Whether this caller may display, search and sort organisation codes.</summary>
        [JsonField("canReadBankActivationCode")]
        public bool? CanReadBankActivationCode { get { return _CanReadBankActivationCode; } set { _CanReadBankActivationCode = value; } }
        private bool? _CanReadBankActivationCode;

    }

    /// <summary>One document identity with authorized display metadata and the latest matching Cycle time.</summary>
    public sealed class BankDocumentItem
    {
        /// <summary>Canonical document KID.</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>Canonical location KID.</summary>
        [JsonField("locationKid")]
        public string LocationKid { get { return _LocationKid; } set { _LocationKid = value; } }
        private string _LocationKid;

        /// <summary>Canonical unit KID.</summary>
        [JsonField("unitKid")]
        public string UnitKid { get { return _UnitKid; } set { _UnitKid = value; } }
        private string _UnitKid;

        /// <summary>Current location name.</summary>
        [JsonField("locationName")]
        public string LocationName { get { return _LocationName; } set { _LocationName = value; } }
        private string _LocationName;

        /// <summary>Current unit name.</summary>
        [JsonField("unitName")]
        public string UnitName { get { return _UnitName; } set { _UnitName = value; } }
        private string _UnitName;

        /// <summary>Decoded unit type, when known.</summary>
        [JsonField("unitType")]
        public int? UnitType { get { return _UnitType; } set { _UnitType = value; } }
        private int? _UnitType;

        /// <summary>Latest Cycle timestamp within the requested interval, in UTC. ISO 8601 text, sent unchanged.</summary>
        [JsonField("lastActivityUtc")]
        public string LastActivityUtc { get { return _LastActivityUtc; } set { _LastActivityUtc = value; } }
        private string _LastActivityUtc;

        /// <summary>API-computed icon identity; use unchanged in the icon image URL.</summary>
        [JsonField("unitIconKid")]
        public string UnitIconKid { get { return _UnitIconKid; } set { _UnitIconKid = value; } }
        private string _UnitIconKid;

    }

    /// <summary>One bounded result page and authorized filter choices.</summary>
    public sealed class BankDocumentPage
    {
        /// <summary>Documents in descending activity order.</summary>
        [JsonField("items")]
        public BankDocumentItem[] Items { get { return _Items; } set { _Items = value; } }
        private BankDocumentItem[] _Items;

        /// <summary>Visible, authorized locations in the bank.</summary>
        [JsonField("locations")]
        public BankLocationResponse[] Locations { get { return _Locations; } set { _Locations = value; } }
        private BankLocationResponse[] _Locations;

        /// <summary>Visible units within the selected location scope.</summary>
        [JsonField("units")]
        public DocumentUnitOption[] Units { get { return _Units; } set { _Units = value; } }
        private DocumentUnitOption[] _Units;

        /// <summary>Effective inclusive search start. ISO 8601 text, sent unchanged.</summary>
        [JsonField("from")]
        public string From { get { return _From; } set { _From = value; } }
        private string _From;

        /// <summary>Effective inclusive search end. ISO 8601 text, sent unchanged.</summary>
        [JsonField("through")]
        public string Through { get { return _Through; } set { _Through = value; } }
        private string _Through;

        /// <summary>Effective offset.</summary>
        [JsonField("offset")]
        public int? Offset { get { return _Offset; } set { _Offset = value; } }
        private int? _Offset;

        /// <summary>Effective page size.</summary>
        [JsonField("limit")]
        public int? Limit { get { return _Limit; } set { _Limit = value; } }
        private int? _Limit;

        /// <summary>Another page existed when this query ran.</summary>
        [JsonField("hasMore")]
        public bool? HasMore { get { return _HasMore; } set { _HasMore = value; } }
        private bool? _HasMore;

    }

    /// <summary>Null offline means empty/incomplete status, never confirmed online.</summary>
    public sealed class BankIconResponse
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>iconKid</summary>
        [JsonField("iconKid")]
        public string IconKid { get { return _IconKid; } set { _IconKid = value; } }
        private string _IconKid;

        /// <summary>offline</summary>
        [JsonField("offline")]
        public bool? Offline { get { return _Offline; } set { _Offline = value; } }
        private bool? _Offline;

        /// <summary>status</summary>
        [JsonField("status")]
        public int? Status { get { return _Status; } set { _Status = value; } }
        private int? _Status;

    }

    /// <summary>Bounded, independently authorized bank icon results.</summary>
    public sealed class BankIconsResponse
    {
        /// <summary>items</summary>
        [JsonField("items")]
        public BankIconResponse[] Items { get { return _Items; } set { _Items = value; } }
        private BankIconResponse[] _Items;

    }

    /// <summary>Location display metadata; KID is its sole object identifier.</summary>
    public sealed class BankLocationResponse
    {
        /// <summary>Canonical site-bound location KID.</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>Location name, possibly empty.</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

        /// <summary>API-computed icon identity; use unchanged in the icon image URL.</summary>
        [JsonField("iconKid")]
        public string IconKid { get { return _IconKid; } set { _IconKid = value; } }
        private string _IconKid;

    }

    /// <summary>Bank overview location metadata with the same status fields as GetLocations.</summary>
    public sealed class BankLocationStatusResponse
    {
        /// <summary>Canonical site-bound location KID.</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>Location name, possibly empty.</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

        /// <summary>True only when the stored Enabled value is exactly 1.</summary>
        [JsonField("enabled")]
        public bool? Enabled { get { return _Enabled; } set { _Enabled = value; } }
        private bool? _Enabled;

        /// <summary>True for a positive Deleted MS2000 value; null for malformed values (visible only with a site-wide grant).</summary>
        [JsonField("deleted")]
        public bool? Deleted { get { return _Deleted; } set { _Deleted = value; } }
        private bool? _Deleted;

        /// <summary>UTC deletion timestamp, or null for zero or an unrepresentable value. ISO 8601 text, sent unchanged.</summary>
        [JsonField("deletedAt")]
        public string DeletedAt { get { return _DeletedAt; } set { _DeletedAt = value; } }
        private string _DeletedAt;

        /// <summary>Legacy resident number mask, returned when explicitly requested.</summary>
        [JsonField("accessMask")]
        public string AccessMask { get { return _AccessMask; } set { _AccessMask = value; } }
        private string _AccessMask;

        /// <summary>API-computed icon identity; use unchanged in the icon image URL.</summary>
        [JsonField("iconKid")]
        public string IconKid { get { return _IconKid; } set { _IconKid = value; } }
        private string _IconKid;

    }

    /// <summary>Online, synchronized after settlement, or offline. A location with no visible units uses the green variant.</summary>
    public sealed class BankLocationUnitStatus
    {
        /// <summary>state</summary>
        [JsonField("state")]
        public string State { get { return _State; } set { _State = value; } }
        private string _State;

        /// <summary>iconKid</summary>
        [JsonField("iconKid")]
        public string IconKid { get { return _IconKid; } set { _IconKid = value; } }
        private string _IconKid;

    }

    /// <summary>Display metadata only, not a bank detail record or permission.</summary>
    public sealed class BankNavigationResponse
    {
        /// <summary>Canonical bank KID in this site's tenant.</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>Bank eSetting.Name, empty when absent.</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

        /// <summary>API-computed icon identity; use unchanged in the icon image URL.</summary>
        [JsonField("iconKid")]
        public string IconKid { get { return _IconKid; } set { _IconKid = value; } }
        private string _IconKid;

    }

    /// <summary>One revision-checked replacement of the primary and secondary formats.</summary>
    public sealed class BankNumberFormatsRequest
    {
        /// <summary>Zero, one or two ordered formats, each with at most five parts; decimal bounds remain strings.</summary>
        [JsonField("formats")]
        public ResidentNumberFormatPart[][] Formats { get { return _Formats; } set { _Formats = value; } }
        private ResidentNumberFormatPart[][] _Formats;

        /// <summary>The revision returned by the latest authorized read.</summary>
        [JsonField("expectedRevision")]
        public string ExpectedRevision { get { return _ExpectedRevision; } set { _ExpectedRevision = value; } }
        private string _ExpectedRevision;

    }

    /// <summary>Bank-bound formats and the revision needed to save a replacement.</summary>
    public sealed class BankNumberFormatsResponse
    {
        /// <summary>Canonical same-tenant bank KID.</summary>
        [JsonField("bankKid")]
        public string BankKid { get { return _BankKid; } set { _BankKid = value; } }
        private string _BankKid;

        /// <summary>Primary first, then optional secondary.</summary>
        [JsonField("formats")]
        public ResidentNumberFormatPart[][] Formats { get { return _Formats; } set { _Formats = value; } }
        private ResidentNumberFormatPart[][] _Formats;

        /// <summary>Opaque revision binding the bank and current stored value.</summary>
        [JsonField("revision")]
        public string Revision { get { return _Revision; } set { _Revision = value; } }
        private string _Revision;

        /// <summary>Whether the current manager also has Bank Write.</summary>
        [JsonField("canWrite")]
        public bool? CanWrite { get { return _CanWrite; } set { _CanWrite = value; } }
        private bool? _CanWrite;

    }

    /// <summary>Confirmed organization or location value and its new revision.</summary>
    public sealed class BankSettingResponse
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>group</summary>
        [JsonField("group")]
        public string Group { get { return _Group; } set { _Group = value; } }
        private string _Group;

        /// <summary>setting</summary>
        [JsonField("setting")]
        public string Setting { get { return _Setting; } set { _Setting = value; } }
        private string _Setting;

        /// <summary>value</summary>
        [JsonField("value")]
        public string Value { get { return _Value; } set { _Value = value; } }
        private string _Value;

        /// <summary>ms2000</summary>
        [JsonField("ms2000")]
        public long? Ms2000 { get { return _Ms2000; } set { _Ms2000 = value; } }
        private long? _Ms2000;

        /// <summary>revision</summary>
        [JsonField("revision")]
        public string Revision { get { return _Revision; } set { _Revision = value; } }
        private string _Revision;

        /// <summary>sync</summary>
        [JsonField("sync")]
        public int? Sync { get { return _Sync; } set { _Sync = value; } }
        private int? _Sync;

        /// <summary>changedBy</summary>
        [JsonField("changedBy")]
        public UnitSettingEditorResponse ChangedBy { get { return _ChangedBy; } set { _ChangedBy = value; } }
        private UnitSettingEditorResponse _ChangedBy;

    }

    /// <summary>Current user settings. Missing Deleted means not deleted; Icon is an eIcon name, default user. Email and Sms are decoded from Log7 eSetting.Email and eSetting.SMS, empty when absent. Sms is the stored phone number, not a delivery operation.</summary>
    public sealed class BankUserResponse
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>name</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

        /// <summary>number</summary>
        [JsonField("number")]
        public string Number { get { return _Number; } set { _Number = value; } }
        private string _Number;

        /// <summary>deletedAt ISO 8601 text, sent unchanged.</summary>
        [JsonField("deletedAt")]
        public string DeletedAt { get { return _DeletedAt; } set { _DeletedAt = value; } }
        private string _DeletedAt;

        /// <summary>locations</summary>
        [JsonField("locations")]
        public UserLocationResponse[] Locations { get { return _Locations; } set { _Locations = value; } }
        private UserLocationResponse[] _Locations;

        /// <summary>tags</summary>
        [JsonField("tags")]
        public UserTagResponse[] Tags { get { return _Tags; } set { _Tags = value; } }
        private UserTagResponse[] _Tags;

        /// <summary>attributes</summary>
        [JsonField("attributes")]
        public UserAttributeResponse[] Attributes { get { return _Attributes; } set { _Attributes = value; } }
        private UserAttributeResponse[] _Attributes;

        /// <summary>email</summary>
        [JsonField("email")]
        public string Email { get { return _Email; } set { _Email = value; } }
        private string _Email;

        /// <summary>sms</summary>
        [JsonField("sms")]
        public string Sms { get { return _Sms; } set { _Sms = value; } }
        private string _Sms;

        /// <summary>Street address from eSetting.Address, empty when absent.</summary>
        [JsonField("address")]
        public string Address { get { return _Address; } set { _Address = value; } }
        private string _Address;

        /// <summary>Postal code and city from eSetting.Zip, empty when absent.</summary>
        [JsonField("zip")]
        public string Zip { get { return _Zip; } set { _Zip = value; } }
        private string _Zip;

        /// <summary>Credential for an active resident, present only on authorized opt-in requests.</summary>
        [JsonField("activationCode")]
        public string ActivationCode { get { return _ActivationCode; } set { _ActivationCode = value; } }
        private string _ActivationCode;

        /// <summary>API-computed icon identity; use unchanged in the icon image URL.</summary>
        [JsonField("iconKid")]
        public string IconKid { get { return _IconKid; } set { _IconKid = value; } }
        private string _IconKid;

    }

    /// <summary>A bounded ascending user page. Cursors are opaque positions, never access grants.</summary>
    public sealed class BankUsersResponse
    {
        /// <summary>items</summary>
        [JsonField("items")]
        public BankUserResponse[] Items { get { return _Items; } set { _Items = value; } }
        private BankUserResponse[] _Items;

        /// <summary>previousCursor</summary>
        [JsonField("previousCursor")]
        public string PreviousCursor { get { return _PreviousCursor; } set { _PreviousCursor = value; } }
        private string _PreviousCursor;

        /// <summary>nextCursor</summary>
        [JsonField("nextCursor")]
        public string NextCursor { get { return _NextCursor; } set { _NextCursor = value; } }
        private string _NextCursor;

        /// <summary>scanLimitReached</summary>
        [JsonField("scanLimitReached")]
        public bool? ScanLimitReached { get { return _ScanLimitReached; } set { _ScanLimitReached = value; } }
        private bool? _ScanLimitReached;

        /// <summary>Whether the requested activation data is authorized for this bank.</summary>
        [JsonField("canReadActivationCodes")]
        public bool? CanReadActivationCodes { get { return _CanReadActivationCodes; } set { _CanReadActivationCodes = value; } }
        private bool? _CanReadActivationCodes;

    }

    /// <summary>Explicit desired operation, never a toggle that could reverse itself on retry.</summary>
    public sealed class BookingCommand
    {
        /// <summary>action</summary>
        [JsonField("action")]
        public string Action { get { return _Action; } set { _Action = value; } }
        private string _Action;

    }

    /// <summary>Current Log5 event. Local timestamps have no UTC offset; weekly positions have no absolute date.</summary>
    public sealed class BookingResponse
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>locationKid</summary>
        [JsonField("locationKid")]
        public string LocationKid { get { return _LocationKid; } set { _LocationKid = value; } }
        private string _LocationKid;

        /// <summary>unitKid</summary>
        [JsonField("unitKid")]
        public string UnitKid { get { return _UnitKid; } set { _UnitKid = value; } }
        private string _UnitKid;

        /// <summary>userKid</summary>
        [JsonField("userKid")]
        public string UserKid { get { return _UserKid; } set { _UserKid = value; } }
        private string _UserKid;

        /// <summary>startLocal</summary>
        [JsonField("startLocal")]
        public string StartLocal { get { return _StartLocal; } set { _StartLocal = value; } }
        private string _StartLocal;

        /// <summary>endLocal</summary>
        [JsonField("endLocal")]
        public string EndLocal { get { return _EndLocal; } set { _EndLocal = value; } }
        private string _EndLocal;

        /// <summary>weeklyMinute</summary>
        [JsonField("weeklyMinute")]
        public int? WeeklyMinute { get { return _WeeklyMinute; } set { _WeeklyMinute = value; } }
        private int? _WeeklyMinute;

        /// <summary>durationMinutes</summary>
        [JsonField("durationMinutes")]
        public int? DurationMinutes { get { return _DurationMinutes; } set { _DurationMinutes = value; } }
        private int? _DurationMinutes;

        /// <summary>recordedAtUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("recordedAtUtc")]
        public string RecordedAtUtc { get { return _RecordedAtUtc; } set { _RecordedAtUtc = value; } }
        private string _RecordedAtUtc;

        /// <summary>cancelled</summary>
        [JsonField("cancelled")]
        public bool? Cancelled { get { return _Cancelled; } set { _Cancelled = value; } }
        private bool? _Cancelled;

        /// <summary>synced</summary>
        [JsonField("synced")]
        public bool? Synced { get { return _Synced; } set { _Synced = value; } }
        private bool? _Synced;

        /// <summary>source</summary>
        [JsonField("source")]
        public string Source { get { return _Source; } set { _Source = value; } }
        private string _Source;

        /// <summary>userName</summary>
        [JsonField("userName")]
        public string UserName { get { return _UserName; } set { _UserName = value; } }
        private string _UserName;

        /// <summary>userNumber</summary>
        [JsonField("userNumber")]
        public string UserNumber { get { return _UserNumber; } set { _UserNumber = value; } }
        private string _UserNumber;

        /// <summary>locationName</summary>
        [JsonField("locationName")]
        public string LocationName { get { return _LocationName; } set { _LocationName = value; } }
        private string _LocationName;

        /// <summary>unitName</summary>
        [JsonField("unitName")]
        public string UnitName { get { return _UnitName; } set { _UnitName = value; } }
        private string _UnitName;

        /// <summary>canCancel</summary>
        [JsonField("canCancel")]
        public bool? CanCancel { get { return _CanCancel; } set { _CanCancel = value; } }
        private bool? _CanCancel;

        /// <summary>canRestore</summary>
        [JsonField("canRestore")]
        public bool? CanRestore { get { return _CanRestore; } set { _CanRestore = value; } }
        private bool? _CanRestore;

        /// <summary>API-computed unit icon identity, ready for the image URL.</summary>
        [JsonField("unitIconKid")]
        public string UnitIconKid { get { return _UnitIconKid; } set { _UnitIconKid = value; } }
        private string _UnitIconKid;

    }

    /// <summary>A canonical authorized unit identity with its localized name.</summary>
    public sealed class BookingRuleUnit
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>name</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

    }

    /// <summary>Canonical scope identifiers and localized labels for a unit filter.</summary>
    public sealed class BookingUnitResponse
    {
        /// <summary>locationKid</summary>
        [JsonField("locationKid")]
        public string LocationKid { get { return _LocationKid; } set { _LocationKid = value; } }
        private string _LocationKid;

        /// <summary>unitKid</summary>
        [JsonField("unitKid")]
        public string UnitKid { get { return _UnitKid; } set { _UnitKid = value; } }
        private string _UnitKid;

        /// <summary>locationName</summary>
        [JsonField("locationName")]
        public string LocationName { get { return _LocationName; } set { _LocationName = value; } }
        private string _LocationName;

        /// <summary>name</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

    }

    /// <summary>A bounded page; dates apply to ordinary reservation starts, while weekly entries are always included.</summary>
    public sealed class BookingsResponse
    {
        /// <summary>items</summary>
        [JsonField("items")]
        public BookingResponse[] Items { get { return _Items; } set { _Items = value; } }
        private BookingResponse[] _Items;

        /// <summary>units</summary>
        [JsonField("units")]
        public BookingUnitResponse[] Units { get { return _Units; } set { _Units = value; } }
        private BookingUnitResponse[] _Units;

        /// <summary>from ISO 8601 text, sent unchanged.</summary>
        [JsonField("from")]
        public string From { get { return _From; } set { _From = value; } }
        private string _From;

        /// <summary>through ISO 8601 text, sent unchanged.</summary>
        [JsonField("through")]
        public string Through { get { return _Through; } set { _Through = value; } }
        private string _Through;

        /// <summary>offset</summary>
        [JsonField("offset")]
        public int? Offset { get { return _Offset; } set { _Offset = value; } }
        private int? _Offset;

        /// <summary>limit</summary>
        [JsonField("limit")]
        public int? Limit { get { return _Limit; } set { _Limit = value; } }
        private int? _Limit;

        /// <summary>hasMore</summary>
        [JsonField("hasMore")]
        public bool? HasMore { get { return _HasMore; } set { _HasMore = value; } }
        private bool? _HasMore;

    }

    /// <summary>Availability and effective capture permission for one exact authorized resource.</summary>
    public sealed class CameraAvailabilityResponse
    {
        /// <summary>hasCaptures</summary>
        [JsonField("hasCaptures")]
        public bool? HasCaptures { get { return _HasCaptures; } set { _HasCaptures = value; } }
        private bool? _HasCaptures;

        /// <summary>isDegraded</summary>
        [JsonField("isDegraded")]
        public bool? IsDegraded { get { return _IsDegraded; } set { _IsDegraded = value; } }
        private bool? _IsDegraded;

        /// <summary>canCapture</summary>
        [JsonField("canCapture")]
        public bool? CanCapture { get { return _CanCapture; } set { _CanCapture = value; } }
        private bool? _CanCapture;

    }

    /// <summary>Current resource KID, stable captureId and opaque id for authorized content requests. CanMove indicates permission at the source. The API checks both resources on every move.</summary>
    public sealed class CameraCaptureItem
    {
        /// <summary>id</summary>
        [JsonField("id")]
        public string Id { get { return _Id; } set { _Id = value; } }
        private string _Id;

        /// <summary>captureId</summary>
        [JsonField("captureId")]
        public string CaptureId { get { return _CaptureId; } set { _CaptureId = value; } }
        private string _CaptureId;

        /// <summary>resourceKid</summary>
        [JsonField("resourceKid")]
        public string ResourceKid { get { return _ResourceKid; } set { _ResourceKid = value; } }
        private string _ResourceKid;

        /// <summary>ownerKid</summary>
        [JsonField("ownerKid")]
        public string OwnerKid { get { return _OwnerKid; } set { _OwnerKid = value; } }
        private string _OwnerKid;

        /// <summary>fileName</summary>
        [JsonField("fileName")]
        public string FileName { get { return _FileName; } set { _FileName = value; } }
        private string _FileName;

        /// <summary>kind</summary>
        [JsonField("kind")]
        public string Kind { get { return _Kind; } set { _Kind = value; } }
        private string _Kind;

        /// <summary>capturedAtUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("capturedAtUtc")]
        public string CapturedAtUtc { get { return _CapturedAtUtc; } set { _CapturedAtUtc = value; } }
        private string _CapturedAtUtc;

        /// <summary>hasPreview</summary>
        [JsonField("hasPreview")]
        public bool? HasPreview { get { return _HasPreview; } set { _HasPreview = value; } }
        private bool? _HasPreview;

        /// <summary>hasMotion</summary>
        [JsonField("hasMotion")]
        public bool? HasMotion { get { return _HasMotion; } set { _HasMotion = value; } }
        private bool? _HasMotion;

        /// <summary>hasPlayback</summary>
        [JsonField("hasPlayback")]
        public bool? HasPlayback { get { return _HasPlayback; } set { _HasPlayback = value; } }
        private bool? _HasPlayback;

        /// <summary>bankName</summary>
        [JsonField("bankName")]
        public string BankName { get { return _BankName; } set { _BankName = value; } }
        private string _BankName;

        /// <summary>locationName</summary>
        [JsonField("locationName")]
        public string LocationName { get { return _LocationName; } set { _LocationName = value; } }
        private string _LocationName;

        /// <summary>unitName</summary>
        [JsonField("unitName")]
        public string UnitName { get { return _UnitName; } set { _UnitName = value; } }
        private string _UnitName;

        /// <summary>canMove</summary>
        [JsonField("canMove")]
        public bool? CanMove { get { return _CanMove; } set { _CanMove = value; } }
        private bool? _CanMove;

    }

    /// <summary>One bounded page. A degraded page may omit captures from an unavailable region; refresh from the beginning after recovery.</summary>
    public sealed class CameraCapturePage
    {
        /// <summary>items</summary>
        [JsonField("items")]
        public CameraCaptureItem[] Items { get { return _Items; } set { _Items = value; } }
        private CameraCaptureItem[] _Items;

        /// <summary>nextCursor</summary>
        [JsonField("nextCursor")]
        public string NextCursor { get { return _NextCursor; } set { _NextCursor = value; } }
        private string _NextCursor;

        /// <summary>isDegraded</summary>
        [JsonField("isDegraded")]
        public bool? IsDegraded { get { return _IsDegraded; } set { _IsDegraded = value; } }
        private bool? _IsDegraded;

    }

    /// <summary>The unchanged signed ticket returned by PrepareCameraCapture.</summary>
    public sealed class CameraConfirmationRequest
    {
        /// <summary>uploadToken</summary>
        [JsonField("uploadToken")]
        public string UploadToken { get { return _UploadToken; } set { _UploadToken = value; } }
        private string _UploadToken;

    }

    /// <summary>Only Confirmed=true acknowledges durable publication. ProcessingPercent is a weighted completed-stage estimate, not elapsed time; null means unknown and 100 requires confirmation. ErrorCode may report a transient processing failure.</summary>
    public sealed class CameraConfirmationResponse
    {
        /// <summary>confirmed</summary>
        [JsonField("confirmed")]
        public bool? Confirmed { get { return _Confirmed; } set { _Confirmed = value; } }
        private bool? _Confirmed;

        /// <summary>errorCode</summary>
        [JsonField("errorCode")]
        public string ErrorCode { get { return _ErrorCode; } set { _ErrorCode = value; } }
        private string _ErrorCode;

        /// <summary>processingPercent</summary>
        [JsonField("processingPercent")]
        public int? ProcessingPercent { get { return _ProcessingPercent; } set { _ProcessingPercent = value; } }
        private int? _ProcessingPercent;

    }

    /// <summary>Leave expectedCaptureId null to preview the next immutable legacy item without writing.</summary>
    public sealed class CameraMigrationRequest
    {
        /// <summary>cursor</summary>
        [JsonField("cursor")]
        public string Cursor { get { return _Cursor; } set { _Cursor = value; } }
        private string _Cursor;

        /// <summary>expectedCaptureId</summary>
        [JsonField("expectedCaptureId")]
        public string ExpectedCaptureId { get { return _ExpectedCaptureId; } set { _ExpectedCaptureId = value; } }
        private string _ExpectedCaptureId;

    }

    /// <summary>Complete indicates a verified copy with a Log8 binding. A null nextCursor ends the inventory.</summary>
    public sealed class CameraMigrationResult
    {
        /// <summary>captureId</summary>
        [JsonField("captureId")]
        public string CaptureId { get { return _CaptureId; } set { _CaptureId = value; } }
        private string _CaptureId;

        /// <summary>complete</summary>
        [JsonField("complete")]
        public bool? Complete { get { return _Complete; } set { _Complete = value; } }
        private bool? _Complete;

        /// <summary>nextCursor</summary>
        [JsonField("nextCursor")]
        public string NextCursor { get { return _NextCursor; } set { _NextCursor = value; } }
        private string _NextCursor;

    }

    /// <summary>Immutable input for a photo, video or paired Live Photo. Optional text adds a note of 1–1000 characters to the capture. For an image attached to a text note, set noteAttachment and omit text. Tenant and owner come from the authenticated manager session.</summary>
    public sealed class CameraPrepareRequest
    {
        /// <summary>resourceKid</summary>
        [JsonField("resourceKid")]
        public string ResourceKid { get { return _ResourceKid; } set { _ResourceKid = value; } }
        private string _ResourceKid;

        /// <summary>kind</summary>
        [JsonField("kind")]
        public string Kind { get { return _Kind; } set { _Kind = value; } }
        private string _Kind;

        /// <summary>originalFileName</summary>
        [JsonField("originalFileName")]
        public string OriginalFileName { get { return _OriginalFileName; } set { _OriginalFileName = value; } }
        private string _OriginalFileName;

        /// <summary>originalNameAvailable</summary>
        [JsonField("originalNameAvailable")]
        public bool? OriginalNameAvailable { get { return _OriginalNameAvailable; } set { _OriginalNameAvailable = value; } }
        private bool? _OriginalNameAvailable;

        /// <summary>capturedAtUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("capturedAtUtc")]
        public string CapturedAtUtc { get { return _CapturedAtUtc; } set { _CapturedAtUtc = value; } }
        private string _CapturedAtUtc;

        /// <summary>mediaLength</summary>
        [JsonField("mediaLength")]
        public long? MediaLength { get { return _MediaLength; } set { _MediaLength = value; } }
        private long? _MediaLength;

        /// <summary>mediaSha256</summary>
        [JsonField("mediaSha256")]
        public string MediaSha256 { get { return _MediaSha256; } set { _MediaSha256 = value; } }
        private string _MediaSha256;

        /// <summary>Available device observations with source, time and units; use an empty object when unavailable. Never include API credentials.</summary>
        [JsonField("sensorData")]
        public object SensorData { get { return _SensorData; } set { _SensorData = value; } }
        private object _SensorData;

        /// <summary>motionLength</summary>
        [JsonField("motionLength")]
        public long? MotionLength { get { return _MotionLength; } set { _MotionLength = value; } }
        private long? _MotionLength;

        /// <summary>motionSha256</summary>
        [JsonField("motionSha256")]
        public string MotionSha256 { get { return _MotionSha256; } set { _MotionSha256 = value; } }
        private string _MotionSha256;

        /// <summary>text</summary>
        [JsonField("text")]
        public string Text { get { return _Text; } set { _Text = value; } }
        private string _Text;

        /// <summary>noteAttachment</summary>
        [JsonField("noteAttachment")]
        public bool? NoteAttachment { get { return _NoteAttachment; } set { _NoteAttachment = value; } }
        private bool? _NoteAttachment;

    }

    /// <summary>Opaque signed ticket. Check textBound for captions or attachmentBound for note attachments before uploading. Retry with this exact token and unchanged original bytes.</summary>
    public sealed class CameraPrepareResponse
    {
        /// <summary>uploadToken</summary>
        [JsonField("uploadToken")]
        public string UploadToken { get { return _UploadToken; } set { _UploadToken = value; } }
        private string _UploadToken;

        /// <summary>textBound</summary>
        [JsonField("textBound")]
        public bool? TextBound { get { return _TextBound; } set { _TextBound = value; } }
        private bool? _TextBound;

        /// <summary>attachmentBound</summary>
        [JsonField("attachmentBound")]
        public bool? AttachmentBound { get { return _AttachmentBound; } set { _AttachmentBound = value; } }
        private bool? _AttachmentBound;

    }

    /// <summary>Display metadata for the exact authorized camera resource, without parent or child data.</summary>
    public sealed class CameraResourceResponse
    {
        /// <summary>Canonical, site-bound bank, location or unit identity.</summary>
        [JsonField("resourceKid")]
        public string ResourceKid { get { return _ResourceKid; } set { _ResourceKid = value; } }
        private string _ResourceKid;

        /// <summary>Resource display name; unit localization placeholders are resolved.</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

        /// <summary>API-computed icon identity including the resource number; use unchanged in icon URLs.</summary>
        [JsonField("iconKid")]
        public string IconKid { get { return _IconKid; } set { _IconKid = value; } }
        private string _IconKid;

        /// <summary>True for locations and units; false for banks. Advisory only.</summary>
        [JsonField("requiresProximityCheck")]
        public bool? RequiresProximityCheck { get { return _RequiresProximityCheck; } set { _RequiresProximityCheck = value; } }
        private bool? _RequiresProximityCheck;

        /// <summary>Nullable location latitude in decimal degrees, inherited by units.</summary>
        [JsonField("latitude")]
        public double? Latitude { get { return _Latitude; } set { _Latitude = value; } }
        private double? _Latitude;

        /// <summary>Nullable location longitude in decimal degrees, inherited by units.</summary>
        [JsonField("longitude")]
        public double? Longitude { get { return _Longitude; } set { _Longitude = value; } }
        private double? _Longitude;

    }

    /// <summary>Stable capture GUID (32 hex digits) and resource KID. A 200 response confirms a save or move. A 202 upload response acknowledges staging only. Poll ConfirmCameraCapture with the same ticket.</summary>
    public sealed class CameraSaveResponse
    {
        /// <summary>captureId</summary>
        [JsonField("captureId")]
        public string CaptureId { get { return _CaptureId; } set { _CaptureId = value; } }
        private string _CaptureId;

        /// <summary>resourceKid</summary>
        [JsonField("resourceKid")]
        public string ResourceKid { get { return _ResourceKid; } set { _ResourceKid = value; } }
        private string _ResourceKid;

    }

    /// <summary>One bank schedule or location processing row. Processing is null for a bank-wide row.</summary>
    public sealed class ChecklistItem
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>bankKid</summary>
        [JsonField("bankKid")]
        public string BankKid { get { return _BankKid; } set { _BankKid = value; } }
        private string _BankKid;

        /// <summary>locationKid</summary>
        [JsonField("locationKid")]
        public string LocationKid { get { return _LocationKid; } set { _LocationKid = value; } }
        private string _LocationKid;

        /// <summary>period</summary>
        [JsonField("period")]
        public int? Period { get { return _Period; } set { _Period = value; } }
        private int? _Period;

        /// <summary>isLatest</summary>
        [JsonField("isLatest")]
        public bool? IsLatest { get { return _IsLatest; } set { _IsLatest = value; } }
        private bool? _IsLatest;

        /// <summary>bankName</summary>
        [JsonField("bankName")]
        public string BankName { get { return _BankName; } set { _BankName = value; } }
        private string _BankName;

        /// <summary>locationName</summary>
        [JsonField("locationName")]
        public string LocationName { get { return _LocationName; } set { _LocationName = value; } }
        private string _LocationName;

        /// <summary>hardware</summary>
        [JsonField("hardware")]
        public string Hardware { get { return _Hardware; } set { _Hardware = value; } }
        private string _Hardware;

        /// <summary>periodDateUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("periodDateUtc")]
        public string PeriodDateUtc { get { return _PeriodDateUtc; } set { _PeriodDateUtc = value; } }
        private string _PeriodDateUtc;

        /// <summary>nextSettlementUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("nextSettlementUtc")]
        public string NextSettlementUtc { get { return _NextSettlementUtc; } set { _NextSettlementUtc = value; } }
        private string _NextSettlementUtc;

        /// <summary>lastRunUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("lastRunUtc")]
        public string LastRunUtc { get { return _LastRunUtc; } set { _LastRunUtc = value; } }
        private string _LastRunUtc;

        /// <summary>updatedAtUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("updatedAtUtc")]
        public string UpdatedAtUtc { get { return _UpdatedAtUtc; } set { _UpdatedAtUtc = value; } }
        private string _UpdatedAtUtc;

        /// <summary>hidden</summary>
        [JsonField("hidden")]
        public bool? Hidden { get { return _Hidden; } set { _Hidden = value; } }
        private bool? _Hidden;

        /// <summary>onChecklist</summary>
        [JsonField("onChecklist")]
        public bool? OnChecklist { get { return _OnChecklist; } set { _OnChecklist = value; } }
        private bool? _OnChecklist;

        /// <summary>scheduleStatus</summary>
        [JsonField("scheduleStatus")]
        public string ScheduleStatus { get { return _ScheduleStatus; } set { _ScheduleStatus = value; } }
        private string _ScheduleStatus;

        /// <summary>processing</summary>
        [JsonField("processing")]
        public ChecklistProcessing Processing { get { return _Processing; } set { _Processing = value; } }
        private ChecklistProcessing _Processing;

    }

    /// <summary>A bounded checklist page; only read operations are supported.</summary>
    public sealed class ChecklistPage
    {
        /// <summary>items</summary>
        [JsonField("items")]
        public ChecklistItem[] Items { get { return _Items; } set { _Items = value; } }
        private ChecklistItem[] _Items;

        /// <summary>nextCursor</summary>
        [JsonField("nextCursor")]
        public string NextCursor { get { return _NextCursor; } set { _NextCursor = value; } }
        private string _NextCursor;

        /// <summary>readAtUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("readAtUtc")]
        public string ReadAtUtc { get { return _ReadAtUtc; } set { _ReadAtUtc = value; } }
        private string _ReadAtUtc;

    }

    /// <summary>The four independently stored processing states; no financial amounts.</summary>
    public sealed class ChecklistProcessing
    {
        /// <summary>invoice</summary>
        [JsonField("invoice")]
        public ChecklistStatus Invoice { get { return _Invoice; } set { _Invoice = value; } }
        private ChecklistStatus _Invoice;

        /// <summary>soapInvoice</summary>
        [JsonField("soapInvoice")]
        public ChecklistStatus SoapInvoice { get { return _SoapInvoice; } set { _SoapInvoice = value; } }
        private ChecklistStatus _SoapInvoice;

        /// <summary>soapCredit</summary>
        [JsonField("soapCredit")]
        public ChecklistStatus SoapCredit { get { return _SoapCredit; } set { _SoapCredit = value; } }
        private ChecklistStatus _SoapCredit;

        /// <summary>easyPay</summary>
        [JsonField("easyPay")]
        public ChecklistStatus EasyPay { get { return _EasyPay; } set { _EasyPay = value; } }
        private ChecklistStatus _EasyPay;

    }

    /// <summary>Stored code and enum-derived state; null state means unknown, never success.</summary>
    public sealed class ChecklistStatus
    {
        /// <summary>code</summary>
        [JsonField("code")]
        public int? Code { get { return _Code; } set { _Code = value; } }
        private int? _Code;

        /// <summary>state</summary>
        [JsonField("state")]
        public string State { get { return _State; } set { _State = value; } }
        private string _State;

    }

    /// <summary>A single setting in a complete terminal opening-hours pair, with its current revision.</summary>
    public sealed class ControllerHoursValue
    {
        /// <summary>setting</summary>
        [JsonField("setting")]
        public string Setting { get { return _Setting; } set { _Setting = value; } }
        private string _Setting;

        /// <summary>value</summary>
        [JsonField("value")]
        public int? Value { get { return _Value; } set { _Value = value; } }
        private int? _Value;

        /// <summary>expectedRevision</summary>
        [JsonField("expectedRevision")]
        public string ExpectedRevision { get { return _ExpectedRevision; } set { _ExpectedRevision = value; } }
        private string _ExpectedRevision;

    }

    /// <summary>Site database access indicator, never a manager permission or a guarantee for a business operation.</summary>
    public sealed class DatabaseAccessResponse
    {
        /// <summary>True: Log7 read/append privilege check succeeded. False: read succeeds but the write connection is absent, denies access or is read-only. Null: status could not be determined. Checks shared Log7 and bank-zero Log7 history only; bank grants, triggers and transactions may differ.</summary>
        [JsonField("canWrite")]
        public bool? CanWrite { get { return _CanWrite; } set { _CanWrite = value; } }
        private bool? _CanWrite;

        /// <summary>When this cached check was started. Known results are cached for ten minutes; unknown results for one minute. ISO 8601 text, sent unchanged.</summary>
        [JsonField("checkedAtUtc")]
        public string CheckedAtUtc { get { return _CheckedAtUtc; } set { _CheckedAtUtc = value; } }
        private string _CheckedAtUtc;

    }

    /// <summary>Bounded 24-hour MySQL load and CPU histories, without provider identifiers or labels.</summary>
    public sealed class DatabaseLoadHistoryResponse
    {
        /// <summary>fromUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("fromUtc")]
        public string FromUtc { get { return _FromUtc; } set { _FromUtc = value; } }
        private string _FromUtc;

        /// <summary>toUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("toUtc")]
        public string ToUtc { get { return _ToUtc; } set { _ToUtc = value; } }
        private string _ToUtc;

        /// <summary>fetchedAtUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("fetchedAtUtc")]
        public string FetchedAtUtc { get { return _FetchedAtUtc; } set { _FetchedAtUtc = value; } }
        private string _FetchedAtUtc;

        /// <summary>refreshAfterSeconds</summary>
        [JsonField("refreshAfterSeconds")]
        public int? RefreshAfterSeconds { get { return _RefreshAfterSeconds; } set { _RefreshAfterSeconds = value; } }
        private int? _RefreshAfterSeconds;

        /// <summary>series</summary>
        [JsonField("series")]
        public DatabaseLoadHistorySeries[] Series { get { return _Series; } set { _Series = value; } }
        private DatabaseLoadHistorySeries[] _Series;

        /// <summary>cpuSeries</summary>
        [JsonField("cpuSeries")]
        public DatabaseLoadHistorySeries[] CpuSeries { get { return _CpuSeries; } set { _CpuSeries = value; } }
        private DatabaseLoadHistorySeries[] _CpuSeries;

    }

    /// <summary>One anonymous load series; null values represent missing samples.</summary>
    public sealed class DatabaseLoadHistorySeries
    {
        /// <summary>points</summary>
        [JsonField("points")]
        public HostingPoint[] Points { get { return _Points; } set { _Points = value; } }
        private HostingPoint[] _Points;

        /// <summary>Optional server-selected region (FRA/AMS), never a provider instance identifier.</summary>
        [JsonField("region")]
        public string Region { get { return _Region; } set { _Region = value; } }
        private string _Region;

    }

    /// <summary>The complete number of rows matching the authorized export selection.</summary>
    public sealed class DirectoryExportCountResponse
    {
        /// <summary>count</summary>
        [JsonField("count")]
        public long? Count { get { return _Count; } set { _Count = value; } }
        private long? _Count;

    }

    /// <summary>Finite numeric interpretation alongside original text; calculated values have no original text.</summary>
    public sealed class DocumentCell
    {
        /// <summary>value</summary>
        [JsonField("value")]
        public double? Value { get { return _Value; } set { _Value = value; } }
        private double? _Value;

        /// <summary>text</summary>
        [JsonField("text")]
        public string Text { get { return _Text; } set { _Text = value; } }
        private string _Text;

        /// <summary>isCalculated</summary>
        [JsonField("isCalculated")]
        public bool? IsCalculated { get { return _IsCalculated; } set { _IsCalculated = value; } }
        private bool? _IsCalculated;

    }

    /// <summary>Stable enum column metadata; kind is state or setting.</summary>
    public sealed class DocumentColumn
    {
        /// <summary>kind</summary>
        [JsonField("kind")]
        public string Kind { get { return _Kind; } set { _Kind = value; } }
        private string _Kind;

        /// <summary>name</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

        /// <summary>localization</summary>
        [JsonField("localization")]
        public string Localization { get { return _Localization; } set { _Localization = value; } }
        private string _Localization;

        /// <summary>color</summary>
        [JsonField("color")]
        public string Color { get { return _Color; } set { _Color = value; } }
        private string _Color;

        /// <summary>onlyNumericValues</summary>
        [JsonField("onlyNumericValues")]
        public bool? OnlyNumericValues { get { return _OnlyNumericValues; } set { _OnlyNumericValues = value; } }
        private bool? _OnlyNumericValues;

        /// <summary>API-computed icon identity; use unchanged in the icon image URL.</summary>
        [JsonField("iconKid")]
        public string IconKid { get { return _IconKid; } set { _IconKid = value; } }
        private string _IconKid;

    }

    /// <summary>One authorized, sanitized source measurement; storage identifiers are not exposed.</summary>
    public sealed class DocumentMeasurement
    {
        /// <summary>ms2000</summary>
        [JsonField("ms2000")]
        public long? Ms2000 { get { return _Ms2000; } set { _Ms2000 = value; } }
        private long? _Ms2000;

        /// <summary>source</summary>
        [JsonField("source")]
        public string Source { get { return _Source; } set { _Source = value; } }
        private string _Source;

        /// <summary>fieldId</summary>
        [JsonField("fieldId")]
        public int? FieldId { get { return _FieldId; } set { _FieldId = value; } }
        private int? _FieldId;

        /// <summary>field</summary>
        [JsonField("field")]
        public string Field { get { return _Field; } set { _Field = value; } }
        private string _Field;

        /// <summary>text</summary>
        [JsonField("text")]
        public string Text { get { return _Text; } set { _Text = value; } }
        private string _Text;

    }

    /// <summary>Source measurements for a single authorized cycle.</summary>
    public sealed class DocumentMeasurements
    {
        /// <summary>cycleKid</summary>
        [JsonField("cycleKid")]
        public string CycleKid { get { return _CycleKid; } set { _CycleKid = value; } }
        private string _CycleKid;

        /// <summary>unitKid</summary>
        [JsonField("unitKid")]
        public string UnitKid { get { return _UnitKid; } set { _UnitKid = value; } }
        private string _UnitKid;

        /// <summary>finished</summary>
        [JsonField("finished")]
        public bool? Finished { get { return _Finished; } set { _Finished = value; } }
        private bool? _Finished;

        /// <summary>rows</summary>
        [JsonField("rows")]
        public DocumentMeasurement[] Rows { get { return _Rows; } set { _Rows = value; } }
        private DocumentMeasurement[] _Rows;

    }

    /// <summary>An existing same-unit document identified by its canonical KID and latest tagged Cycle timestamp.</summary>
    public sealed class DocumentNeighbor
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>lastActivityUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("lastActivityUtc")]
        public string LastActivityUtc { get { return _LastActivityUtc; } set { _LastActivityUtc = value; } }
        private string _LastActivityUtc;

    }

    /// <summary>Previous (higher numeric Doc ID) and next (lower numeric Doc ID) documents. Null means no document exists in that direction.</summary>
    public sealed class DocumentNeighbors
    {
        /// <summary>previous</summary>
        [JsonField("previous")]
        public DocumentNeighbor Previous { get { return _Previous; } set { _Previous = value; } }
        private DocumentNeighbor _Previous;

        /// <summary>next</summary>
        [JsonField("next")]
        public DocumentNeighbor Next { get { return _Next; } set { _Next = value; } }
        private DocumentNeighbor _Next;

    }

    /// <summary>Only columns with data are returned, with values indexed by column position. A missing cell is null; a stored null is a cell with null text/value.</summary>
    public sealed class DocumentTable
    {
        /// <summary>cycleKid</summary>
        [JsonField("cycleKid")]
        public string CycleKid { get { return _CycleKid; } set { _CycleKid = value; } }
        private string _CycleKid;

        /// <summary>unitKid</summary>
        [JsonField("unitKid")]
        public string UnitKid { get { return _UnitKid; } set { _UnitKid = value; } }
        private string _UnitKid;

        /// <summary>unitName</summary>
        [JsonField("unitName")]
        public string UnitName { get { return _UnitName; } set { _UnitName = value; } }
        private string _UnitName;

        /// <summary>finished</summary>
        [JsonField("finished")]
        public bool? Finished { get { return _Finished; } set { _Finished = value; } }
        private bool? _Finished;

        /// <summary>fromMs2000</summary>
        [JsonField("fromMs2000")]
        public long? FromMs2000 { get { return _FromMs2000; } set { _FromMs2000 = value; } }
        private long? _FromMs2000;

        /// <summary>toMs2000</summary>
        [JsonField("toMs2000")]
        public long? ToMs2000 { get { return _ToMs2000; } set { _ToMs2000 = value; } }
        private long? _ToMs2000;

        /// <summary>columns</summary>
        [JsonField("columns")]
        public DocumentColumn[] Columns { get { return _Columns; } set { _Columns = value; } }
        private DocumentColumn[] _Columns;

        /// <summary>rows</summary>
        [JsonField("rows")]
        public DocumentTableRow[] Rows { get { return _Rows; } set { _Rows = value; } }
        private DocumentTableRow[] _Rows;

    }

    /// <summary>One exact MS2000 timestamp with cells in column order.</summary>
    public sealed class DocumentTableRow
    {
        /// <summary>ms2000</summary>
        [JsonField("ms2000")]
        public long? Ms2000 { get { return _Ms2000; } set { _Ms2000 = value; } }
        private long? _Ms2000;

        /// <summary>cells</summary>
        [JsonField("cells")]
        public DocumentCell[] Cells { get { return _Cells; } set { _Cells = value; } }
        private DocumentCell[] _Cells;

    }

    /// <summary>Visible unit filter choice.</summary>
    public sealed class DocumentUnitOption
    {
        /// <summary>Canonical unit KID.</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>Canonical location KID.</summary>
        [JsonField("locationKid")]
        public string LocationKid { get { return _LocationKid; } set { _LocationKid = value; } }
        private string _LocationKid;

        /// <summary>Current unit name.</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

        /// <summary>Decoded unit type, when known.</summary>
        [JsonField("unitType")]
        public int? UnitType { get { return _UnitType; } set { _UnitType = value; } }
        private int? _UnitType;

    }

    /// <summary>Replacement text and the ms2000 of the note version the manager read.</summary>
    public sealed class EditResourceNoteRequest
    {
        /// <summary>text</summary>
        [JsonField("text")]
        public string Text { get { return _Text; } set { _Text = value; } }
        private string _Text;

        /// <summary>expectedMs2000</summary>
        [JsonField("expectedMs2000")]
        public long? ExpectedMs2000 { get { return _ExpectedMs2000; } set { _ExpectedMs2000 = value; } }
        private long? _ExpectedMs2000;

        /// <summary>files</summary>
        [JsonField("files")]
        public string[] Files { get { return _Files; } set { _Files = value; } }
        private string[] _Files;

    }

    /// <summary>Previous UTC day's total; Bytes is an unsigned decimal string to preserve uint64 precision.</summary>
    public sealed class HostingBandwidth
    {
        /// <summary>dateUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("dateUtc")]
        public string DateUtc { get { return _DateUtc; } set { _DateUtc = value; } }
        private string _DateUtc;

        /// <summary>bytes</summary>
        [JsonField("bytes")]
        public string Bytes { get { return _Bytes; } set { _Bytes = value; } }
        private string _Bytes;

        /// <summary>errorCode</summary>
        [JsonField("errorCode")]
        public string ErrorCode { get { return _ErrorCode; } set { _ErrorCode = value; } }
        private string _ErrorCode;

    }

    /// <summary>A bounded snapshot of shared application runtime output, for designated operators only.</summary>
    public sealed class HostingLogsResponse
    {
        /// <summary>beta or production.</summary>
        [JsonField("environment")]
        public string Environment { get { return _Environment; } set { _Environment = value; } }
        private string _Environment;

        /// <summary>portal-api, equipment-api or portal-web.</summary>
        [JsonField("application")]
        public string Application { get { return _Application; } set { _Application = value; } }
        private string _Application;

        /// <summary>Time of the provider snapshot, not the event timestamp. ISO 8601 text, sent unchanged.</summary>
        [JsonField("fetchedAtUtc")]
        public string FetchedAtUtc { get { return _FetchedAtUtc; } set { _FetchedAtUtc = value; } }
        private string _FetchedAtUtc;

        /// <summary>At most 100 plain-text lines; untrusted output, never HTML.</summary>
        [JsonField("lines")]
        public string[] Lines { get { return _Lines; } set { _Lines = value; } }
        private string[] _Lines;

        /// <summary>True when the local byte/line bound removed content.</summary>
        [JsonField("truncated")]
        public bool? Truncated { get { return _Truncated; } set { _Truncated = value; } }
        private bool? _Truncated;

    }

    /// <summary>A metric in percent or count, kept separate by component and instance; failures have no series.</summary>
    public sealed class HostingMetric
    {
        /// <summary>name</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

        /// <summary>unit</summary>
        [JsonField("unit")]
        public string Unit { get { return _Unit; } set { _Unit = value; } }
        private string _Unit;

        /// <summary>series</summary>
        [JsonField("series")]
        public HostingSeries[] Series { get { return _Series; } set { _Series = value; } }
        private HostingSeries[] _Series;

        /// <summary>errorCode</summary>
        [JsonField("errorCode")]
        public string ErrorCode { get { return _ErrorCode; } set { _ErrorCode = value; } }
        private string _ErrorCode;

    }

    /// <summary>One authorized app/cluster hosting snapshot; never a customer's individual consumption.</summary>
    public sealed class HostingMetricsResponse
    {
        /// <summary>environment</summary>
        [JsonField("environment")]
        public string Environment { get { return _Environment; } set { _Environment = value; } }
        private string _Environment;

        /// <summary>application</summary>
        [JsonField("application")]
        public string Application { get { return _Application; } set { _Application = value; } }
        private string _Application;

        /// <summary>fromUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("fromUtc")]
        public string FromUtc { get { return _FromUtc; } set { _FromUtc = value; } }
        private string _FromUtc;

        /// <summary>toUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("toUtc")]
        public string ToUtc { get { return _ToUtc; } set { _ToUtc = value; } }
        private string _ToUtc;

        /// <summary>fetchedAtUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("fetchedAtUtc")]
        public string FetchedAtUtc { get { return _FetchedAtUtc; } set { _FetchedAtUtc = value; } }
        private string _FetchedAtUtc;

        /// <summary>refreshAfterSeconds</summary>
        [JsonField("refreshAfterSeconds")]
        public int? RefreshAfterSeconds { get { return _RefreshAfterSeconds; } set { _RefreshAfterSeconds = value; } }
        private int? _RefreshAfterSeconds;

        /// <summary>metrics</summary>
        [JsonField("metrics")]
        public HostingMetric[] Metrics { get { return _Metrics; } set { _Metrics = value; } }
        private HostingMetric[] _Metrics;

        /// <summary>bandwidth</summary>
        [JsonField("bandwidth")]
        public HostingBandwidth Bandwidth { get { return _Bandwidth; } set { _Bandwidth = value; } }
        private HostingBandwidth _Bandwidth;

    }

    /// <summary>A UTC measurement; null means a gap or a non-finite provider sample, never zero.</summary>
    public sealed class HostingPoint
    {
        /// <summary>timestampUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("timestampUtc")]
        public string TimestampUtc { get { return _TimestampUtc; } set { _TimestampUtc = value; } }
        private string _TimestampUtc;

        /// <summary>value</summary>
        [JsonField("value")]
        public double? Value { get { return _Value; } set { _Value = value; } }
        private double? _Value;

    }

    /// <summary>Provider component and instance labels are display text, never resource grants.</summary>
    public sealed class HostingSeries
    {
        /// <summary>component</summary>
        [JsonField("component")]
        public string Component { get { return _Component; } set { _Component = value; } }
        private string _Component;

        /// <summary>instance</summary>
        [JsonField("instance")]
        public string Instance { get { return _Instance; } set { _Instance = value; } }
        private string _Instance;

        /// <summary>points</summary>
        [JsonField("points")]
        public HostingPoint[] Points { get { return _Points; } set { _Points = value; } }
        private HostingPoint[] _Points;

    }

    /// <summary>InstallerActivity</summary>
    public sealed class InstallerActivity
    {
        /// <summary>placeKid</summary>
        [JsonField("placeKid")]
        public string PlaceKid { get { return _PlaceKid; } set { _PlaceKid = value; } }
        private string _PlaceKid;

        /// <summary>activeAtUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("activeAtUtc")]
        public string ActiveAtUtc { get { return _ActiveAtUtc; } set { _ActiveAtUtc = value; } }
        private string _ActiveAtUtc;

    }

    /// <summary>Newest first. Pass both continuation values to request the next page.</summary>
    public sealed class InstallerChangeHistoryResponse
    {
        /// <summary>items</summary>
        [JsonField("items")]
        public InstallerChangeItem[] Items { get { return _Items; } set { _Items = value; } }
        private InstallerChangeItem[] _Items;

        /// <summary>nextBeforeMs2000</summary>
        [JsonField("nextBeforeMs2000")]
        public long? NextBeforeMs2000 { get { return _NextBeforeMs2000; } set { _NextBeforeMs2000 = value; } }
        private long? _NextBeforeMs2000;

        /// <summary>nextBeforeUnit</summary>
        [JsonField("nextBeforeUnit")]
        public int? NextBeforeUnit { get { return _NextBeforeUnit; } set { _NextBeforeUnit = value; } }
        private int? _NextBeforeUnit;

    }

    /// <summary>One installer write. A null Previous means no previous value is available within the permitted history.</summary>
    public sealed class InstallerChangeItem
    {
        /// <summary>unitId</summary>
        [JsonField("unitId")]
        public int? UnitId { get { return _UnitId; } set { _UnitId = value; } }
        private int? _UnitId;

        /// <summary>setting</summary>
        [JsonField("setting")]
        public string Setting { get { return _Setting; } set { _Setting = value; } }
        private string _Setting;

        /// <summary>changedUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("changedUtc")]
        public string ChangedUtc { get { return _ChangedUtc; } set { _ChangedUtc = value; } }
        private string _ChangedUtc;

        /// <summary>previous</summary>
        [JsonField("previous")]
        public string Previous { get { return _Previous; } set { _Previous = value; } }
        private string _Previous;

        /// <summary>current</summary>
        [JsonField("current")]
        public string Current { get { return _Current; } set { _Current = value; } }
        private string _Current;

        /// <summary>targetKid</summary>
        [JsonField("targetKid")]
        public string TargetKid { get { return _TargetKid; } set { _TargetKid = value; } }
        private string _TargetKid;

        /// <summary>settingGroup</summary>
        [JsonField("settingGroup")]
        public string SettingGroup { get { return _SettingGroup; } set { _SettingGroup = value; } }
        private string _SettingGroup;

    }

    /// <summary>Continue with NextAfter even if this page contained only hidden fields.</summary>
    public sealed class InstallerChangesResponse
    {
        /// <summary>items</summary>
        [JsonField("items")]
        public InstallerFieldChange[] Items { get { return _Items; } set { _Items = value; } }
        private InstallerFieldChange[] _Items;

        /// <summary>nextAfter</summary>
        [JsonField("nextAfter")]
        public long? NextAfter { get { return _NextAfter; } set { _NextAfter = value; } }
        private long? _NextAfter;

    }

    /// <summary>Authorized installer details and display hints for icon editing. Hints never authorize writes.</summary>
    public sealed class InstallerDetailsResponse
    {
        /// <summary>installer</summary>
        [JsonField("installer")]
        public InstallerDirectoryItem Installer { get { return _Installer; } set { _Installer = value; } }
        private InstallerDirectoryItem _Installer;

        /// <summary>canEditIcon</summary>
        [JsonField("canEditIcon")]
        public bool? CanEditIcon { get { return _CanEditIcon; } set { _CanEditIcon = value; } }
        private bool? _CanEditIcon;

        /// <summary>iconRevision</summary>
        [JsonField("iconRevision")]
        public string IconRevision { get { return _IconRevision; } set { _IconRevision = value; } }
        private string _IconRevision;

        /// <summary>availableIcons</summary>
        [JsonField("availableIcons")]
        public string[] AvailableIcons { get { return _AvailableIcons; } set { _AvailableIcons = value; } }
        private string[] _AvailableIcons;

    }

    /// <summary>Installer metadata from the site's Log7 with BankId=TenantId. Kid is canonical with type Installer; clients can derive the display UserId from it. Missing Enabled is null. DeletedAt and LastActiveAt are UTC; LastActiveAt is the Alive krumb's MS2000. Passwords are never returned.</summary>
    public sealed class InstallerDirectoryItem
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>name</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

        /// <summary>email</summary>
        [JsonField("email")]
        public string Email { get { return _Email; } set { _Email = value; } }
        private string _Email;

        /// <summary>locations</summary>
        [JsonField("locations")]
        public InstallerLocationResponse[] Locations { get { return _Locations; } set { _Locations = value; } }
        private InstallerLocationResponse[] _Locations;

        /// <summary>tags</summary>
        [JsonField("tags")]
        public InstallerTagResponse[] Tags { get { return _Tags; } set { _Tags = value; } }
        private InstallerTagResponse[] _Tags;

        /// <summary>deleted</summary>
        [JsonField("deleted")]
        public bool? Deleted { get { return _Deleted; } set { _Deleted = value; } }
        private bool? _Deleted;

        /// <summary>deletedAt ISO 8601 text, sent unchanged.</summary>
        [JsonField("deletedAt")]
        public string DeletedAt { get { return _DeletedAt; } set { _DeletedAt = value; } }
        private string _DeletedAt;

        /// <summary>enabled</summary>
        [JsonField("enabled")]
        public bool? Enabled { get { return _Enabled; } set { _Enabled = value; } }
        private bool? _Enabled;

        /// <summary>lastActiveAt ISO 8601 text, sent unchanged.</summary>
        [JsonField("lastActiveAt")]
        public string LastActiveAt { get { return _LastActiveAt; } set { _LastActiveAt = value; } }
        private string _LastActiveAt;

        /// <summary>Canonical same-tenant location, controller or unit KID from Alive text. Null when the activity has no valid place.</summary>
        [JsonField("lastActivePlaceKid")]
        public string LastActivePlaceKid { get { return _LastActivePlaceKid; } set { _LastActivePlaceKid = value; } }
        private string _LastActivePlaceKid;

        /// <summary>Revision of the recorded tag, location and deletion settings for conditional marker edits.</summary>
        [JsonField("markerRevision")]
        public string MarkerRevision { get { return _MarkerRevision; } set { _MarkerRevision = value; } }
        private string _MarkerRevision;

        /// <summary>Presentation hint for Installer Write on this active record; never authorizes a mutation.</summary>
        [JsonField("canEditMarkers")]
        public bool? CanEditMarkers { get { return _CanEditMarkers; } set { _CanEditMarkers = value; } }
        private bool? _CanEditMarkers;

        /// <summary>Additionally requires Installer Create to assign a new tag.</summary>
        [JsonField("canAddTag")]
        public bool? CanAddTag { get { return _CanAddTag; } set { _CanAddTag = value; } }
        private bool? _CanAddTag;

        /// <summary>Whether the current manager can rename this installer.</summary>
        [JsonField("canRename")]
        public bool? CanRename { get { return _CanRename; } set { _CanRename = value; } }
        private bool? _CanRename;

        /// <summary>Opaque revision of the installer name and deletion state.</summary>
        [JsonField("nameRevision")]
        public string NameRevision { get { return _NameRevision; } set { _NameRevision = value; } }
        private string _NameRevision;

        /// <summary>User activation code, only when explicitly requested with Installer Create permission.</summary>
        [JsonField("activationCode")]
        public string ActivationCode { get { return _ActivationCode; } set { _ActivationCode = value; } }
        private string _ActivationCode;

        /// <summary>API-computed icon identity; use unchanged in the icon image URL.</summary>
        [JsonField("iconKid")]
        public string IconKid { get { return _IconKid; } set { _IconKid = value; } }
        private string _IconKid;

    }

    /// <summary>One installer page. Continue until NextCursor is null, even if Items is empty.</summary>
    public sealed class InstallerDirectoryResponse
    {
        /// <summary>items</summary>
        [JsonField("items")]
        public InstallerDirectoryItem[] Items { get { return _Items; } set { _Items = value; } }
        private InstallerDirectoryItem[] _Items;

        /// <summary>nextCursor</summary>
        [JsonField("nextCursor")]
        public string NextCursor { get { return _NextCursor; } set { _NextCursor = value; } }
        private string _NextCursor;

    }

    /// <summary>One visible field, grouped by unit (zero for location) within the surveillance window.</summary>
    public sealed class InstallerFieldChange
    {
        /// <summary>unitId</summary>
        [JsonField("unitId")]
        public int? UnitId { get { return _UnitId; } set { _UnitId = value; } }
        private int? _UnitId;

        /// <summary>setting</summary>
        [JsonField("setting")]
        public string Setting { get { return _Setting; } set { _Setting = value; } }
        private string _Setting;

        /// <summary>count</summary>
        [JsonField("count")]
        public long? Count { get { return _Count; } set { _Count = value; } }
        private long? _Count;

        /// <summary>latestUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("latestUtc")]
        public string LatestUtc { get { return _LatestUtc; } set { _LatestUtc = value; } }
        private string _LatestUtc;

    }

    /// <summary>Desired exact Person icon and the opaque revision from GetInstaller.</summary>
    public sealed class InstallerIconRequest
    {
        /// <summary>icon</summary>
        [JsonField("icon")]
        public string Icon { get { return _Icon; } set { _Icon = value; } }
        private string _Icon;

        /// <summary>expectedRevision</summary>
        [JsonField("expectedRevision")]
        public string ExpectedRevision { get { return _ExpectedRevision; } set { _ExpectedRevision = value; } }
        private string _ExpectedRevision;

    }

    /// <summary>Authoritative committed icon; update UI only after a complete successful response.</summary>
    public sealed class InstallerIconResponse
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>iconRevision</summary>
        [JsonField("iconRevision")]
        public string IconRevision { get { return _IconRevision; } set { _IconRevision = value; } }
        private string _IconRevision;

        /// <summary>availableIcons</summary>
        [JsonField("availableIcons")]
        public string[] AvailableIcons { get { return _AvailableIcons; } set { _AvailableIcons = value; } }
        private string[] _AvailableIcons;

        /// <summary>API-computed icon identity; use unchanged in the icon image URL.</summary>
        [JsonField("iconKid")]
        public string IconKid { get { return _IconKid; } set { _IconKid = value; } }
        private string _IconKid;

    }

    /// <summary>Stored location association in the installer's tenant bank, with Access/NoAccess state. Metadata only, never an authorization grant for the caller. Names are not looked up.</summary>
    public sealed class InstallerLocationResponse
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>state</summary>
        [JsonField("state")]
        public string State { get { return _State; } set { _State = value; } }
        private string _State;

    }

    /// <summary>One revision-checked installer edit.</summary>
    public sealed class InstallerMarkerRequest
    {
        /// <summary>location toggles location 1; tag toggles one existing tag; add-tag assigns or transfers an unlocked tag and rename changes the name.</summary>
        [JsonField("action")]
        public string Action { get { return _Action; } set { _Action = value; } }
        private string _Action;

        /// <summary>NameRevision for rename or MarkerRevision for tag and location changes.</summary>
        [JsonField("expectedRevision")]
        public string ExpectedRevision { get { return _ExpectedRevision; } set { _ExpectedRevision = value; } }
        private string _ExpectedRevision;

        /// <summary>Positive decimal tag number for tag and add-tag. TagId 9 is reserved for Keyboard.</summary>
        [JsonField("tagId")]
        public string TagId { get { return _TagId; } set { _TagId = value; } }
        private string _TagId;

        /// <summary>New display name for rename.</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

    }

    /// <summary>Committed revision; re-read GetInstaller for the latest display.</summary>
    public sealed class InstallerMarkerResponse
    {
        /// <summary>Canonical same-tenant installer KID.</summary>
        [JsonField("installerKid")]
        public string InstallerKid { get { return _InstallerKid; } set { _InstallerKid = value; } }
        private string _InstallerKid;

        /// <summary>Revision after the committed action.</summary>
        [JsonField("markerRevision")]
        public string MarkerRevision { get { return _MarkerRevision; } set { _MarkerRevision = value; } }
        private string _MarkerRevision;

        /// <summary>Committed name revision, returned only for a rename.</summary>
        [JsonField("nameRevision")]
        public string NameRevision { get { return _NameRevision; } set { _NameRevision = value; } }
        private string _NameRevision;

    }

    /// <summary>Stored tag association, including locked/deleted/history states; state is the eTagState name.</summary>
    public sealed class InstallerTagResponse
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>state</summary>
        [JsonField("state")]
        public string State { get { return _State; } set { _State = value; } }
        private string _State;

    }

    /// <summary>Unlocked installer tag and current owner. Null means no recorded scan in the permitted history.</summary>
    public sealed class InstallerTagReviewResponse
    {
        /// <summary>installerKid</summary>
        [JsonField("installerKid")]
        public string InstallerKid { get { return _InstallerKid; } set { _InstallerKid = value; } }
        private string _InstallerKid;

        /// <summary>name</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

        /// <summary>iconKid</summary>
        [JsonField("iconKid")]
        public string IconKid { get { return _IconKid; } set { _IconKid = value; } }
        private string _IconKid;

        /// <summary>tagKid</summary>
        [JsonField("tagKid")]
        public string TagKid { get { return _TagKid; } set { _TagKid = value; } }
        private string _TagKid;

        /// <summary>lastUsedAt ISO 8601 text, sent unchanged.</summary>
        [JsonField("lastUsedAt")]
        public string LastUsedAt { get { return _LastUsedAt; } set { _LastUsedAt = value; } }
        private string _LastUsedAt;

    }

    /// <summary>One server card; errors contain no transport details.</summary>
    public sealed class LiveLogCard
    {
        /// <summary>Fixed server selector.</summary>
        [JsonField("server")]
        public string Server { get { return _Server; } set { _Server = value; } }
        private string _Server;

        /// <summary>Null on success; otherwise live-logs-not-configured or live-logs-unavailable.</summary>
        [JsonField("errorCode")]
        public string ErrorCode { get { return _ErrorCode; } set { _ErrorCode = value; } }
        private string _ErrorCode;

        /// <summary>Newest events first; at most 100.</summary>
        [JsonField("events")]
        public LiveLogEvent[] Events { get { return _Events; } set { _Events = value; } }
        private LiveLogEvent[] _Events;

    }

    /// <summary>One sanitized event from the bounded process-local buffer.</summary>
    public sealed class LiveLogEvent
    {
        /// <summary>UTC event time. ISO 8601 text, sent unchanged.</summary>
        [JsonField("timestamp")]
        public string Timestamp { get { return _Timestamp; } set { _Timestamp = value; } }
        private string _Timestamp;

        /// <summary>Logging severity.</summary>
        [JsonField("level")]
        public string Level { get { return _Level; } set { _Level = value; } }
        private string _Level;

        /// <summary>Static message template, not arbitrary state.</summary>
        [JsonField("message")]
        public string Message { get { return _Message; } set { _Message = value; } }
        private string _Message;

        /// <summary>Logger category.</summary>
        [JsonField("category")]
        public string Category { get { return _Category; } set { _Category = value; } }
        private string _Category;

        /// <summary>Optional HTTP result.</summary>
        [JsonField("statusCode")]
        public int? StatusCode { get { return _StatusCode; } set { _StatusCode = value; } }
        private int? _StatusCode;

        /// <summary>Optional server processing time.</summary>
        [JsonField("elapsedMilliseconds")]
        public long? ElapsedMilliseconds { get { return _ElapsedMilliseconds; } set { _ElapsedMilliseconds = value; } }
        private long? _ElapsedMilliseconds;

        /// <summary>Authorized diagnostic bank identifier.</summary>
        [JsonField("bankId")]
        public int? BankId { get { return _BankId; } set { _BankId = value; } }
        private int? _BankId;

        /// <summary>Authorized requested resident identifiers.</summary>
        [JsonField("userIds")]
        public int[] UserIds { get { return _UserIds; } set { _UserIds = value; } }
        private int[] _UserIds;

        /// <summary>Correlation identifier.</summary>
        [JsonField("traceId")]
        public string TraceId { get { return _TraceId; } set { _TraceId = value; } }
        private string _TraceId;

        /// <summary>Optional approved chat question text, at most 2000 characters.</summary>
        [JsonField("question")]
        public string Question { get { return _Question; } set { _Question = value; } }
        private string _Question;

        /// <summary>Sanitized structured values for message-template placeholders.</summary>
        [JsonField("fields")]
        public Dictionary<string, object> Fields { get { return _Fields; } set { _Fields = value; } }
        private Dictionary<string, object> _Fields;

    }

    /// <summary>Authorized current-tenant snapshot for three server cards.</summary>
    public sealed class LiveLogsResponse
    {
        /// <summary>Canonical tenant KID.</summary>
        [JsonField("tenantKid")]
        public string TenantKid { get { return _TenantKid; } set { _TenantKid = value; } }
        private string _TenantKid;

        /// <summary>UTC snapshot time. ISO 8601 text, sent unchanged.</summary>
        [JsonField("fetchedAtUtc")]
        public string FetchedAtUtc { get { return _FetchedAtUtc; } set { _FetchedAtUtc = value; } }
        private string _FetchedAtUtc;

        /// <summary>Minimum polling interval.</summary>
        [JsonField("refreshAfterSeconds")]
        public int? RefreshAfterSeconds { get { return _RefreshAfterSeconds; } set { _RefreshAfterSeconds = value; } }
        private int? _RefreshAfterSeconds;

        /// <summary>Portal API, Equipment API and Portal Web.</summary>
        [JsonField("servers")]
        public LiveLogCard[] Servers { get { return _Servers; } set { _Servers = value; } }
        private LiveLogCard[] _Servers;

    }

    /// <summary>DayOfWeek is 0=Sunday through 6=Saturday; times are relative to this day's midnight.</summary>
    public sealed class LocationBookingCalendarDayResponse
    {
        /// <summary>dayOfWeek</summary>
        [JsonField("dayOfWeek")]
        public int? DayOfWeek { get { return _DayOfWeek; } set { _DayOfWeek = value; } }
        private int? _DayOfWeek;

        /// <summary>slots</summary>
        [JsonField("slots")]
        public LocationBookingCalendarSlotResponse[] Slots { get { return _Slots; } set { _Slots = value; } }
        private LocationBookingCalendarSlotResponse[] _Slots;

        /// <summary>date ISO 8601 text, sent unchanged.</summary>
        [JsonField("date")]
        public string Date { get { return _Date; } set { _Date = value; } }
        private string _Date;

    }

    /// <summary>Units with the same valid stored calendar identity and effective dated schedule; status is Configured.</summary>
    public sealed class LocationBookingCalendarGroup
    {
        /// <summary>units</summary>
        [JsonField("units")]
        public LocationBookingCalendarUnit[] Units { get { return _Units; } set { _Units = value; } }
        private LocationBookingCalendarUnit[] _Units;

        /// <summary>status</summary>
        [JsonField("status")]
        public string Status { get { return _Status; } set { _Status = value; } }
        private string _Status;

        /// <summary>days</summary>
        [JsonField("days")]
        public LocationBookingCalendarDayResponse[] Days { get { return _Days; } set { _Days = value; } }
        private LocationBookingCalendarDayResponse[] _Days;

    }

    /// <summary>Local wall-clock minutes; Type is 0=reservation period, 1=chance period, 2=closed, 3=unknown.</summary>
    public sealed class LocationBookingCalendarSlotResponse
    {
        /// <summary>startMinute</summary>
        [JsonField("startMinute")]
        public int? StartMinute { get { return _StartMinute; } set { _StartMinute = value; } }
        private int? _StartMinute;

        /// <summary>durationMinutes</summary>
        [JsonField("durationMinutes")]
        public int? DurationMinutes { get { return _DurationMinutes; } set { _DurationMinutes = value; } }
        private int? _DurationMinutes;

        /// <summary>type</summary>
        [JsonField("type")]
        public int? Type { get { return _Type; } set { _Type = value; } }
        private int? _Type;

    }

    /// <summary>Authorized canonical unit KID and localized plain-text name.</summary>
    public sealed class LocationBookingCalendarUnit
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>name</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

    }

    /// <summary>The authorized location's effective dated calendars; no occupancy or booking rights.</summary>
    public sealed class LocationBookingCalendarsResponse
    {
        /// <summary>locationKid</summary>
        [JsonField("locationKid")]
        public string LocationKid { get { return _LocationKid; } set { _LocationKid = value; } }
        private string _LocationKid;

        /// <summary>groups</summary>
        [JsonField("groups")]
        public LocationBookingCalendarGroup[] Groups { get { return _Groups; } set { _Groups = value; } }
        private LocationBookingCalendarGroup[] _Groups;

        /// <summary>timeZone</summary>
        [JsonField("timeZone")]
        public string TimeZone { get { return _TimeZone; } set { _TimeZone = value; } }
        private string _TimeZone;

        /// <summary>from ISO 8601 text, sent unchanged.</summary>
        [JsonField("from")]
        public string From { get { return _From; } set { _From = value; } }
        private string _From;

        /// <summary>days</summary>
        [JsonField("days")]
        public int? Days { get { return _Days; } set { _Days = value; } }
        private int? _Days;

    }

    /// <summary>Stable code, localized plain text and whether the row needs attention. Never HTML.</summary>
    public sealed class LocationBookingRule
    {
        /// <summary>code</summary>
        [JsonField("code")]
        public string Code { get { return _Code; } set { _Code = value; } }
        private string _Code;

        /// <summary>text</summary>
        [JsonField("text")]
        public string Text { get { return _Text; } set { _Text = value; } }
        private string _Text;

        /// <summary>warning</summary>
        [JsonField("warning")]
        public bool? Warning { get { return _Warning; } set { _Warning = value; } }
        private bool? _Warning;

        /// <summary>Optional ordered plain-text parts. Concatenate text without separators to reproduce Text; clients may emphasize values. Fall back to Text when parts are absent or empty. Never markup.</summary>
        [JsonField("parts")]
        public LocationBookingRulePart[] Parts { get { return _Parts; } set { _Parts = value; } }
        private LocationBookingRulePart[] _Parts;

    }

    /// <summary>Localized heading/help, authorized units and rules for a compact display section.</summary>
    public sealed class LocationBookingRuleGroup
    {
        /// <summary>name</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

        /// <summary>units</summary>
        [JsonField("units")]
        public BookingRuleUnit[] Units { get { return _Units; } set { _Units = value; } }
        private BookingRuleUnit[] _Units;

        /// <summary>rules</summary>
        [JsonField("rules")]
        public LocationBookingRule[] Rules { get { return _Rules; } set { _Rules = value; } }
        private LocationBookingRule[] _Rules;

        /// <summary>common</summary>
        [JsonField("common")]
        public bool? Common { get { return _Common; } set { _Common = value; } }
        private bool? _Common;

        /// <summary>Optional localized explanation of how the section applies to its units.</summary>
        [JsonField("help")]
        public string Help { get { return _Help; } set { _Help = value; } }
        private string _Help;

    }

    /// <summary>Plain text and a semantic value flag; presentation is the client's responsibility.</summary>
    public sealed class LocationBookingRulePart
    {
        /// <summary>text</summary>
        [JsonField("text")]
        public string Text { get { return _Text; } set { _Text = value; } }
        private string _Text;

        /// <summary>isValue</summary>
        [JsonField("isValue")]
        public bool? IsValue { get { return _IsValue; } set { _IsValue = value; } }
        private bool? _IsValue;

    }

    /// <summary>Authorized configured booking rules, observed at calculatedAt. Not a booking availability decision.</summary>
    public sealed class LocationBookingRulesResponse
    {
        /// <summary>locationKid</summary>
        [JsonField("locationKid")]
        public string LocationKid { get { return _LocationKid; } set { _LocationKid = value; } }
        private string _LocationKid;

        /// <summary>calculatedAt ISO 8601 text, sent unchanged.</summary>
        [JsonField("calculatedAt")]
        public string CalculatedAt { get { return _CalculatedAt; } set { _CalculatedAt = value; } }
        private string _CalculatedAt;

        /// <summary>groups</summary>
        [JsonField("groups")]
        public LocationBookingRuleGroup[] Groups { get { return _Groups; } set { _Groups = value; } }
        private LocationBookingRuleGroup[] _Groups;

    }

    /// <summary>Exact number of locations matching the authorized, filtered directory at count time.</summary>
    public sealed class LocationCountResponse
    {
        /// <summary>count</summary>
        [JsonField("count")]
        public long? Count { get { return _Count; } set { _Count = value; } }
        private long? _Count;

    }

    /// <summary>One idempotent request; keep the same ID when reconciling an uncertain response.</summary>
    public sealed class LocationCreationRequest
    {
        /// <summary>requestId</summary>
        [JsonField("requestId")]
        public string RequestId { get { return _RequestId; } set { _RequestId = value; } }
        private string _RequestId;

    }

    /// <summary>Only the requesting manager can read this bank-bound operation.</summary>
    public sealed class LocationCreationResponse
    {
        /// <summary>requestId</summary>
        [JsonField("requestId")]
        public string RequestId { get { return _RequestId; } set { _RequestId = value; } }
        private string _RequestId;

        /// <summary>state</summary>
        [JsonField("state")]
        public string State { get { return _State; } set { _State = value; } }
        private string _State;

        /// <summary>locationKid</summary>
        [JsonField("locationKid")]
        public string LocationKid { get { return _LocationKid; } set { _LocationKid = value; } }
        private string _LocationKid;

        /// <summary>name</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

    }

    /// <summary>Bank and location identifiers are canonical KIDs. Activation codes are null without the required Create permission and scope.</summary>
    public sealed class LocationDirectoryItem
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>bankKid</summary>
        [JsonField("bankKid")]
        public string BankKid { get { return _BankKid; } set { _BankKid = value; } }
        private string _BankKid;

        /// <summary>bankName</summary>
        [JsonField("bankName")]
        public string BankName { get { return _BankName; } set { _BankName = value; } }
        private string _BankName;

        /// <summary>name</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

        /// <summary>vismaCustNo</summary>
        [JsonField("vismaCustNo")]
        public string VismaCustNo { get { return _VismaCustNo; } set { _VismaCustNo = value; } }
        private string _VismaCustNo;

        /// <summary>bankActivationCode</summary>
        [JsonField("bankActivationCode")]
        public string BankActivationCode { get { return _BankActivationCode; } set { _BankActivationCode = value; } }
        private string _BankActivationCode;

        /// <summary>locationActivationCode</summary>
        [JsonField("locationActivationCode")]
        public string LocationActivationCode { get { return _LocationActivationCode; } set { _LocationActivationCode = value; } }
        private string _LocationActivationCode;

        /// <summary>enabled</summary>
        [JsonField("enabled")]
        public bool? Enabled { get { return _Enabled; } set { _Enabled = value; } }
        private bool? _Enabled;

        /// <summary>deleted</summary>
        [JsonField("deleted")]
        public bool? Deleted { get { return _Deleted; } set { _Deleted = value; } }
        private bool? _Deleted;

        /// <summary>deletedAt ISO 8601 text, sent unchanged.</summary>
        [JsonField("deletedAt")]
        public string DeletedAt { get { return _DeletedAt; } set { _DeletedAt = value; } }
        private string _DeletedAt;

        /// <summary>address</summary>
        [JsonField("address")]
        public string Address { get { return _Address; } set { _Address = value; } }
        private string _Address;

        /// <summary>zip</summary>
        [JsonField("zip")]
        public string Zip { get { return _Zip; } set { _Zip = value; } }
        private string _Zip;

        /// <summary>longitude</summary>
        [JsonField("longitude")]
        public double? Longitude { get { return _Longitude; } set { _Longitude = value; } }
        private double? _Longitude;

        /// <summary>latitude</summary>
        [JsonField("latitude")]
        public double? Latitude { get { return _Latitude; } set { _Latitude = value; } }
        private double? _Latitude;

        /// <summary>teltonikaSms</summary>
        [JsonField("teltonikaSms")]
        public string TeltonikaSms { get { return _TeltonikaSms; } set { _TeltonikaSms = value; } }
        private string _TeltonikaSms;

        /// <summary>alternativeBankName</summary>
        [JsonField("alternativeBankName")]
        public string AlternativeBankName { get { return _AlternativeBankName; } set { _AlternativeBankName = value; } }
        private string _AlternativeBankName;

        /// <summary>mask</summary>
        [JsonField("mask")]
        public string Mask { get { return _Mask; } set { _Mask = value; } }
        private string _Mask;

        /// <summary>timeZone</summary>
        [JsonField("timeZone")]
        public string TimeZone { get { return _TimeZone; } set { _TimeZone = value; } }
        private string _TimeZone;

        /// <summary>online</summary>
        [JsonField("online")]
        public bool? Online { get { return _Online; } set { _Online = value; } }
        private bool? _Online;

        /// <summary>lastContactAt ISO 8601 text, sent unchanged.</summary>
        [JsonField("lastContactAt")]
        public string LastContactAt { get { return _LastContactAt; } set { _LastContactAt = value; } }
        private string _LastContactAt;

        /// <summary>vismaCrAcNo</summary>
        [JsonField("vismaCrAcNo")]
        public string VismaCrAcNo { get { return _VismaCrAcNo; } set { _VismaCrAcNo = value; } }
        private string _VismaCrAcNo;

        /// <summary>vismaInvoiceVersion</summary>
        [JsonField("vismaInvoiceVersion")]
        public string VismaInvoiceVersion { get { return _VismaInvoiceVersion; } set { _VismaInvoiceVersion = value; } }
        private string _VismaInvoiceVersion;

        /// <summary>vismaOrdre</summary>
        [JsonField("vismaOrdre")]
        public string VismaOrdre { get { return _VismaOrdre; } set { _VismaOrdre = value; } }
        private string _VismaOrdre;

        /// <summary>vismaPNTurnover</summary>
        [JsonField("vismaPNTurnover")]
        public string VismaPNTurnover { get { return _VismaPNTurnover; } set { _VismaPNTurnover = value; } }
        private string _VismaPNTurnover;

        /// <summary>vismaPNSettlement</summary>
        [JsonField("vismaPNSettlement")]
        public string VismaPNSettlement { get { return _VismaPNSettlement; } set { _VismaPNSettlement = value; } }
        private string _VismaPNSettlement;

        /// <summary>vismaSettlement</summary>
        [JsonField("vismaSettlement")]
        public string VismaSettlement { get { return _VismaSettlement; } set { _VismaSettlement = value; } }
        private string _VismaSettlement;

        /// <summary>vismaVAT</summary>
        [JsonField("vismaVAT")]
        public string VismaVAT { get { return _VismaVAT; } set { _VismaVAT = value; } }
        private string _VismaVAT;

        /// <summary>vismaServiceKey</summary>
        [JsonField("vismaServiceKey")]
        public string VismaServiceKey { get { return _VismaServiceKey; } set { _VismaServiceKey = value; } }
        private string _VismaServiceKey;

        /// <summary>vismaStart</summary>
        [JsonField("vismaStart")]
        public string VismaStart { get { return _VismaStart; } set { _VismaStart = value; } }
        private string _VismaStart;

        /// <summary>vismaNote</summary>
        [JsonField("vismaNote")]
        public string VismaNote { get { return _VismaNote; } set { _VismaNote = value; } }
        private string _VismaNote;

        /// <summary>hiddenNote</summary>
        [JsonField("hiddenNote")]
        public string HiddenNote { get { return _HiddenNote; } set { _HiddenNote = value; } }
        private string _HiddenNote;

        /// <summary>vismaGuaranteeMonth</summary>
        [JsonField("vismaGuaranteeMonth")]
        public string VismaGuaranteeMonth { get { return _VismaGuaranteeMonth; } set { _VismaGuaranteeMonth = value; } }
        private string _VismaGuaranteeMonth;

        /// <summary>vismaGuaranteeUnder</summary>
        [JsonField("vismaGuaranteeUnder")]
        public string VismaGuaranteeUnder { get { return _VismaGuaranteeUnder; } set { _VismaGuaranteeUnder = value; } }
        private string _VismaGuaranteeUnder;

        /// <summary>vismaGuarantee</summary>
        [JsonField("vismaGuarantee")]
        public string VismaGuarantee { get { return _VismaGuarantee; } set { _VismaGuarantee = value; } }
        private string _VismaGuarantee;

        /// <summary>vismaGuaranteeCustomer</summary>
        [JsonField("vismaGuaranteeCustomer")]
        public string VismaGuaranteeCustomer { get { return _VismaGuaranteeCustomer; } set { _VismaGuaranteeCustomer = value; } }
        private string _VismaGuaranteeCustomer;

        /// <summary>vismaGuaranteeOver</summary>
        [JsonField("vismaGuaranteeOver")]
        public string VismaGuaranteeOver { get { return _VismaGuaranteeOver; } set { _VismaGuaranteeOver = value; } }
        private string _VismaGuaranteeOver;

        /// <summary>gift</summary>
        [JsonField("gift")]
        public string Gift { get { return _Gift; } set { _Gift = value; } }
        private string _Gift;

        /// <summary>giftBegin</summary>
        [JsonField("giftBegin")]
        public string GiftBegin { get { return _GiftBegin; } set { _GiftBegin = value; } }
        private string _GiftBegin;

        /// <summary>giftEnd</summary>
        [JsonField("giftEnd")]
        public string GiftEnd { get { return _GiftEnd; } set { _GiftEnd = value; } }
        private string _GiftEnd;

        /// <summary>giftSplit</summary>
        [JsonField("giftSplit")]
        public string GiftSplit { get { return _GiftSplit; } set { _GiftSplit = value; } }
        private string _GiftSplit;

        /// <summary>giftPN</summary>
        [JsonField("giftPN")]
        public string GiftPN { get { return _GiftPN; } set { _GiftPN = value; } }
        private string _GiftPN;

        /// <summary>soapEnd</summary>
        [JsonField("soapEnd")]
        public string SoapEnd { get { return _SoapEnd; } set { _SoapEnd = value; } }
        private string _SoapEnd;

        /// <summary>API-computed icon identity; use unchanged in the icon image URL.</summary>
        [JsonField("iconKid")]
        public string IconKid { get { return _IconKid; } set { _IconKid = value; } }
        private string _IconKid;

        /// <summary>API-computed icon identity; use unchanged in the icon image URL.</summary>
        [JsonField("bankIconKid")]
        public string BankIconKid { get { return _BankIconKid; } set { _BankIconKid = value; } }
        private string _BankIconKid;

        /// <summary>Visible units, included only when requested and the manager has Unit Read.</summary>
        [JsonField("unitIcons")]
        public LocationDirectoryUnitIcon[] UnitIcons { get { return _UnitIcons; } set { _UnitIcons = value; } }
        private LocationDirectoryUnitIcon[] _UnitIcons;

        /// <summary>bankStatus</summary>
        [JsonField("bankStatus")]
        public BankLocationUnitStatus BankStatus { get { return _BankStatus; } set { _BankStatus = value; } }
        private BankLocationUnitStatus _BankStatus;

    }

    /// <summary>One authorized location page. Continue with NextCursor until null.</summary>
    public sealed class LocationDirectoryResponse
    {
        /// <summary>items</summary>
        [JsonField("items")]
        public LocationDirectoryItem[] Items { get { return _Items; } set { _Items = value; } }
        private LocationDirectoryItem[] _Items;

        /// <summary>nextCursor</summary>
        [JsonField("nextCursor")]
        public string NextCursor { get { return _NextCursor; } set { _NextCursor = value; } }
        private string _NextCursor;

        /// <summary>hasAllBanksAccess</summary>
        [JsonField("hasAllBanksAccess")]
        public bool? HasAllBanksAccess { get { return _HasAllBanksAccess; } set { _HasAllBanksAccess = value; } }
        private bool? _HasAllBanksAccess;

        /// <summary>fields</summary>
        [JsonField("fields")]
        public string[] Fields { get { return _Fields; } set { _Fields = value; } }
        private string[] _Fields;

    }

    /// <summary>Canonical unit identity and its display metadata.</summary>
    public sealed class LocationDirectoryUnitIcon
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>name</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

        /// <summary>API-computed icon identity; use unchanged in the icon image URL.</summary>
        [JsonField("iconKid")]
        public string IconKid { get { return _IconKid; } set { _IconKid = value; } }
        private string _IconKid;

        /// <summary>bankStatus</summary>
        [JsonField("bankStatus")]
        public BankLocationUnitStatus BankStatus { get { return _BankStatus; } set { _BankStatus = value; } }
        private BankLocationUnitStatus _BankStatus;

    }

    /// <summary>Null offline means empty or incomplete status, never a confirmed online location.</summary>
    public sealed class LocationIconResponse
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>iconKid</summary>
        [JsonField("iconKid")]
        public string IconKid { get { return _IconKid; } set { _IconKid = value; } }
        private string _IconKid;

        /// <summary>offline</summary>
        [JsonField("offline")]
        public bool? Offline { get { return _Offline; } set { _Offline = value; } }
        private bool? _Offline;

        /// <summary>status</summary>
        [JsonField("status")]
        public int? Status { get { return _Status; } set { _Status = value; } }
        private int? _Status;

    }

    /// <summary>Bounded lazy location icon lookup with independently authorized results.</summary>
    public sealed class LocationIconsResponse
    {
        /// <summary>items</summary>
        [JsonField("items")]
        public LocationIconResponse[] Items { get { return _Items; } set { _Items = value; } }
        private LocationIconResponse[] _Items;

    }

    /// <summary>One location name change on the organisation number-format page.</summary>
    public sealed class LocationNameRequest
    {
        /// <summary>Nonempty single-line name, at most 128 characters.</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

        /// <summary>Current name revision for this location.</summary>
        [JsonField("expectedRevision")]
        public string ExpectedRevision { get { return _ExpectedRevision; } set { _ExpectedRevision = value; } }
        private string _ExpectedRevision;

    }

    /// <summary>LocationNameValue</summary>
    public sealed class LocationNameValue
    {
        /// <summary>name</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

        /// <summary>revision</summary>
        [JsonField("revision")]
        public string Revision { get { return _Revision; } set { _Revision = value; } }
        private string _Revision;

    }

    /// <summary>One reviewed replacement of the location Access setting.</summary>
    public sealed class LocationNumberMaskRequest
    {
        /// <summary>Semicolon-separated masks or a manual-access sentinel.</summary>
        [JsonField("mask")]
        public string Mask { get { return _Mask; } set { _Mask = value; } }
        private string _Mask;

        /// <summary>Revision returned by the latest authorized read.</summary>
        [JsonField("expectedRevision")]
        public string ExpectedRevision { get { return _ExpectedRevision; } set { _ExpectedRevision = value; } }
        private string _ExpectedRevision;

    }

    /// <summary>Current location-bound mask and permission display data.</summary>
    public sealed class LocationNumberMaskResponse
    {
        /// <summary>Canonical same-tenant location KID.</summary>
        [JsonField("locationKid")]
        public string LocationKid { get { return _LocationKid; } set { _LocationKid = value; } }
        private string _LocationKid;

        /// <summary>Current mask text.</summary>
        [JsonField("mask")]
        public string Mask { get { return _Mask; } set { _Mask = value; } }
        private string _Mask;

        /// <summary>Opaque location-and-value revision.</summary>
        [JsonField("revision")]
        public string Revision { get { return _Revision; } set { _Revision = value; } }
        private string _Revision;

        /// <summary>Whether the manager has Location Write.</summary>
        [JsonField("canWrite")]
        public bool? CanWrite { get { return _CanWrite; } set { _CanWrite = value; } }
        private bool? _CanWrite;

    }

    /// <summary>A location's authorized schedules, calculated at an instant in its local time zone.</summary>
    public sealed class LocationOpeningHoursResponse
    {
        /// <summary>locationKid</summary>
        [JsonField("locationKid")]
        public string LocationKid { get { return _LocationKid; } set { _LocationKid = value; } }
        private string _LocationKid;

        /// <summary>timeZone</summary>
        [JsonField("timeZone")]
        public string TimeZone { get { return _TimeZone; } set { _TimeZone = value; } }
        private string _TimeZone;

        /// <summary>calculatedAt ISO 8601 text, sent unchanged.</summary>
        [JsonField("calculatedAt")]
        public string CalculatedAt { get { return _CalculatedAt; } set { _CalculatedAt = value; } }
        private string _CalculatedAt;

        /// <summary>groups</summary>
        [JsonField("groups")]
        public OpeningHoursGroup[] Groups { get { return _Groups; } set { _Groups = value; } }
        private OpeningHoursGroup[] _Groups;

    }

    /// <summary>Unit KID, local epoch start minute, absolute duration, UTC event revision and cancellation state.</summary>
    public sealed class LocationReservationHistoryItem
    {
        /// <summary>unitKid</summary>
        [JsonField("unitKid")]
        public string UnitKid { get { return _UnitKid; } set { _UnitKid = value; } }
        private string _UnitKid;

        /// <summary>startMinute</summary>
        [JsonField("startMinute")]
        public int? StartMinute { get { return _StartMinute; } set { _StartMinute = value; } }
        private int? _StartMinute;

        /// <summary>durationMinutes</summary>
        [JsonField("durationMinutes")]
        public int? DurationMinutes { get { return _DurationMinutes; } set { _DurationMinutes = value; } }
        private int? _DurationMinutes;

        /// <summary>revision</summary>
        [JsonField("revision")]
        public long? Revision { get { return _Revision; } set { _Revision = value; } }
        private long? _Revision;

        /// <summary>cancelled</summary>
        [JsonField("cancelled")]
        public bool? Cancelled { get { return _Cancelled; } set { _Cancelled = value; } }
        private bool? _Cancelled;

        /// <summary>userNumber</summary>
        [JsonField("userNumber")]
        public string UserNumber { get { return _UserNumber; } set { _UserNumber = value; } }
        private string _UserNumber;

        /// <summary>userName</summary>
        [JsonField("userName")]
        public string UserName { get { return _UserName; } set { _UserName = value; } }
        private string _UserName;

        /// <summary>userKid</summary>
        [JsonField("userKid")]
        public string UserKid { get { return _UserKid; } set { _UserKid = value; } }
        private string _UserKid;

    }

    /// <summary>Bank reservation history with resident display metadata.</summary>
    public sealed class LocationReservationHistoryResponse
    {
        /// <summary>locationKid</summary>
        [JsonField("locationKid")]
        public string LocationKid { get { return _LocationKid; } set { _LocationKid = value; } }
        private string _LocationKid;

        /// <summary>from ISO 8601 text, sent unchanged.</summary>
        [JsonField("from")]
        public string From { get { return _From; } set { _From = value; } }
        private string _From;

        /// <summary>days</summary>
        [JsonField("days")]
        public int? Days { get { return _Days; } set { _Days = value; } }
        private int? _Days;

        /// <summary>items</summary>
        [JsonField("items")]
        public LocationReservationHistoryItem[] Items { get { return _Items; } set { _Items = value; } }
        private LocationReservationHistoryItem[] _Items;

    }

    /// <summary>Unit KID, local epoch/weekly start minute and positive duration. No slot rounding.</summary>
    public sealed class LocationReservationResponse
    {
        /// <summary>unitKid</summary>
        [JsonField("unitKid")]
        public string UnitKid { get { return _UnitKid; } set { _UnitKid = value; } }
        private string _UnitKid;

        /// <summary>startMinute</summary>
        [JsonField("startMinute")]
        public int? StartMinute { get { return _StartMinute; } set { _StartMinute = value; } }
        private int? _StartMinute;

        /// <summary>durationMinutes</summary>
        [JsonField("durationMinutes")]
        public int? DurationMinutes { get { return _DurationMinutes; } set { _DurationMinutes = value; } }
        private int? _DurationMinutes;

        /// <summary>userNumber</summary>
        [JsonField("userNumber")]
        public string UserNumber { get { return _UserNumber; } set { _UserNumber = value; } }
        private string _UserNumber;

        /// <summary>userName</summary>
        [JsonField("userName")]
        public string UserName { get { return _UserName; } set { _UserName = value; } }
        private string _UserName;

        /// <summary>userKid</summary>
        [JsonField("userKid")]
        public string UserKid { get { return _UserKid; } set { _UserKid = value; } }
        private string _UserKid;

        /// <summary>revision</summary>
        [JsonField("revision")]
        public long? Revision { get { return _Revision; } set { _Revision = value; } }
        private long? _Revision;

    }

    /// <summary>Current active reservations, independent of calendar configuration, with resident display metadata.</summary>
    public sealed class LocationReservationsResponse
    {
        /// <summary>locationKid</summary>
        [JsonField("locationKid")]
        public string LocationKid { get { return _LocationKid; } set { _LocationKid = value; } }
        private string _LocationKid;

        /// <summary>from ISO 8601 text, sent unchanged.</summary>
        [JsonField("from")]
        public string From { get { return _From; } set { _From = value; } }
        private string _From;

        /// <summary>days</summary>
        [JsonField("days")]
        public int? Days { get { return _Days; } set { _Days = value; } }
        private int? _Days;

        /// <summary>items</summary>
        [JsonField("items")]
        public LocationReservationResponse[] Items { get { return _Items; } set { _Items = value; } }
        private LocationReservationResponse[] _Items;

    }

    /// <summary>An authorized location and its visible unit list.</summary>
    public sealed class LocationUnitsResponse
    {
        /// <summary>location</summary>
        [JsonField("location")]
        public BankLocationResponse Location { get { return _Location; } set { _Location = value; } }
        private BankLocationResponse _Location;

        /// <summary>items</summary>
        [JsonField("items")]
        public UnitOverviewResponse[] Items { get { return _Items; } set { _Items = value; } }
        private UnitOverviewResponse[] _Items;

    }

    /// <summary>Open-Meteo model conditions. Times are UTC; units are explicit in measurement names.</summary>
    public sealed class LocationWeatherCurrent
    {
        /// <summary>observedAtUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("observedAtUtc")]
        public string ObservedAtUtc { get { return _ObservedAtUtc; } set { _ObservedAtUtc = value; } }
        private string _ObservedAtUtc;

        /// <summary>retrievedAtUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("retrievedAtUtc")]
        public string RetrievedAtUtc { get { return _RetrievedAtUtc; } set { _RetrievedAtUtc = value; } }
        private string _RetrievedAtUtc;

        /// <summary>temperatureCelsius</summary>
        [JsonField("temperatureCelsius")]
        public double? TemperatureCelsius { get { return _TemperatureCelsius; } set { _TemperatureCelsius = value; } }
        private double? _TemperatureCelsius;

        /// <summary>apparentTemperatureCelsius</summary>
        [JsonField("apparentTemperatureCelsius")]
        public double? ApparentTemperatureCelsius { get { return _ApparentTemperatureCelsius; } set { _ApparentTemperatureCelsius = value; } }
        private double? _ApparentTemperatureCelsius;

        /// <summary>windSpeedMetresPerSecond</summary>
        [JsonField("windSpeedMetresPerSecond")]
        public double? WindSpeedMetresPerSecond { get { return _WindSpeedMetresPerSecond; } set { _WindSpeedMetresPerSecond = value; } }
        private double? _WindSpeedMetresPerSecond;

        /// <summary>precipitationMillimetres</summary>
        [JsonField("precipitationMillimetres")]
        public double? PrecipitationMillimetres { get { return _PrecipitationMillimetres; } set { _PrecipitationMillimetres = value; } }
        private double? _PrecipitationMillimetres;

        /// <summary>relativeHumidityPercent</summary>
        [JsonField("relativeHumidityPercent")]
        public double? RelativeHumidityPercent { get { return _RelativeHumidityPercent; } set { _RelativeHumidityPercent = value; } }
        private double? _RelativeHumidityPercent;

        /// <summary>weatherCode</summary>
        [JsonField("weatherCode")]
        public int? WeatherCode { get { return _WeatherCode; } set { _WeatherCode = value; } }
        private int? _WeatherCode;

        /// <summary>isDay</summary>
        [JsonField("isDay")]
        public bool? IsDay { get { return _IsDay; } set { _IsDay = value; } }
        private bool? _IsDay;

    }

    /// <summary>Weather for one authorized location. Null measurements mean unknown, never zero.</summary>
    public sealed class LocationWeatherResponse
    {
        /// <summary>locationKid</summary>
        [JsonField("locationKid")]
        public string LocationKid { get { return _LocationKid; } set { _LocationKid = value; } }
        private string _LocationKid;

        /// <summary>status</summary>
        [JsonField("status")]
        public string Status { get { return _Status; } set { _Status = value; } }
        private string _Status;

        /// <summary>address</summary>
        [JsonField("address")]
        public string Address { get { return _Address; } set { _Address = value; } }
        private string _Address;

        /// <summary>zip</summary>
        [JsonField("zip")]
        public string Zip { get { return _Zip; } set { _Zip = value; } }
        private string _Zip;

        /// <summary>positionSource</summary>
        [JsonField("positionSource")]
        public string PositionSource { get { return _PositionSource; } set { _PositionSource = value; } }
        private string _PositionSource;

        /// <summary>Current conditions, or null unless status is Available.</summary>
        [JsonField("current")]
        public LocationWeatherCurrent Current { get { return _Current; } set { _Current = value; } }
        private LocationWeatherCurrent _Current;

    }

    /// <summary>The canonical KID of the newly activated empty administrator.</summary>
    public sealed class ManagerCreationResponse
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

    }

    /// <summary>Read-only metadata from current bank-zero Log7 settings. Describes the listed manager, never grants the caller permissions. No credentials are returned.</summary>
    public sealed class ManagerDirectoryItem
    {
        /// <summary>Canonical manager KID belonging to the API site, bank zero.</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>Decoded display name; empty when absent.</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

        /// <summary>Decoded eSetting.Email; empty when absent.</summary>
        [JsonField("email")]
        public string Email { get { return _Email; } set { _Email = value; } }
        private string _Email;

        /// <summary>Recognized grants on this site; omitted stored tenants are resolved. An identifier never grants access.</summary>
        [JsonField("resourceGrants")]
        public ManagerResourceGrantResponse[] ResourceGrants { get { return _ResourceGrants; } set { _ResourceGrants = value; } }
        private ManagerResourceGrantResponse[] _ResourceGrants;

        /// <summary>Recognized eTab grants in AttributeMetaSortOrder, then numeric ID order. These are page grants, not effective operation permissions.</summary>
        [JsonField("tabs")]
        public ManagerTabResponse[] Tabs { get { return _Tabs; } set { _Tabs = value; } }
        private ManagerTabResponse[] _Tabs;

        /// <summary>API-computed icon identity; use unchanged in the icon image URL.</summary>
        [JsonField("iconKid")]
        public string IconKid { get { return _IconKid; } set { _IconKid = value; } }
        private string _IconKid;

        /// <summary>Optional Gravatar image URL when Email is valid; preferred over the stored icon. Uses SHA256, 96px, G rating and d=404; fall back to IconKid on image failure. Browser requests disclose the email hash and client IP to Gravatar.</summary>
        [JsonField("gravatarUrl")]
        public string GravatarUrl { get { return _GravatarUrl; } set { _GravatarUrl = value; } }
        private string _GravatarUrl;

        /// <summary>Decoded eSetting.Organisation, empty when absent.</summary>
        [JsonField("organisation")]
        public string Organisation { get { return _Organisation; } set { _Organisation = value; } }
        private string _Organisation;

        /// <summary>True for Enabled=1, false for 0, null for absent or invalid settings. This field alone does not establish account usability.</summary>
        [JsonField("enabled")]
        public bool? Enabled { get { return _Enabled; } set { _Enabled = value; } }
        private bool? _Enabled;

        /// <summary>Whether eSetting.Deleted contains a positive deletion timestamp. Deleted rows require the caller's retention allowance.</summary>
        [JsonField("deleted")]
        public bool? Deleted { get { return _Deleted; } set { _Deleted = value; } }
        private bool? _Deleted;

        /// <summary>Deletion time in UTC, or null for a non-deleted manager. ISO 8601 text, sent unchanged.</summary>
        [JsonField("deletedAt")]
        public string DeletedAt { get { return _DeletedAt; } set { _DeletedAt = value; } }
        private string _DeletedAt;

        /// <summary>Last recorded activity in UTC, from the current eSetting.Alive Log7 row's MS2000 (milliseconds since 2000-01-01 UTC), not Text. Null when absent, nonpositive or outside the supported date range. Reading the directory does not update activity. ISO 8601 text, sent unchanged.</summary>
        [JsonField("lastActiveAt")]
        public string LastActiveAt { get { return _LastActiveAt; } set { _LastActiveAt = value; } }
        private string _LastActiveAt;

        /// <summary>The listed manager's six independent Permission*2 masks, including Installer, with the same semantics as GetCurrentManager. Missing/empty values default to Read; malformed values grant nothing. Combine with account state, Tabs and resource grants.</summary>
        [JsonField("operationPermissions")]
        public ManagerOperationPermissionResponse[] OperationPermissions { get { return _OperationPermissions; } set { _OperationPermissions = value; } }
        private ManagerOperationPermissionResponse[] _OperationPermissions;

        /// <summary>The listed manager's RetentionDays: days of visibility after deletion for otherwise authorized records. Missing values default to 10; invalid or negative values become zero. Explicit zero is preserved. Does not alter the caller's retention or schedule deletion.</summary>
        [JsonField("retentionDays")]
        public int? RetentionDays { get { return _RetentionDays; } set { _RetentionDays = value; } }
        private int? _RetentionDays;

        /// <summary>GetManager with PDF catalog access only: selected activation-letter template ID, or empty when unset.</summary>
        [JsonField("activationCodePdfTemplate")]
        public string ActivationCodePdfTemplate { get { return _ActivationCodePdfTemplate; } set { _ActivationCodePdfTemplate = value; } }
        private string _ActivationCodePdfTemplate;

        /// <summary>Whether this record belongs to the caller. Own permission edits require the sole active tenant-wide manager exception.</summary>
        [JsonField("isCurrentManager")]
        public bool? IsCurrentManager { get { return _IsCurrentManager; } set { _IsCurrentManager = value; } }
        private bool? _IsCurrentManager;

        /// <summary>Caller has Managers Write and this is another administrator or the caller is the sole active tenant-wide manager. Display hint only: every write reauthorizes from current Log7.</summary>
        [JsonField("canEditPermissions")]
        public bool? CanEditPermissions { get { return _CanEditPermissions; } set { _CanEditPermissions = value; } }
        private bool? _CanEditPermissions;

        /// <summary>Whether the caller may edit this manager's Tabs, under the same policy as permission editing. A display hint only.</summary>
        [JsonField("canEditTabs")]
        public bool? CanEditTabs { get { return _CanEditTabs; } set { _CanEditTabs = value; } }
        private bool? _CanEditTabs;

        /// <summary>Whether the caller may edit profile fields. Template selection additionally requires access to the PDF catalog.</summary>
        [JsonField("canEditProfile")]
        public bool? CanEditProfile { get { return _CanEditProfile; } set { _CanEditProfile = value; } }
        private bool? _CanEditProfile;

        /// <summary>Opaque revision of all profile settings; send unchanged to SetManagerProfileField.</summary>
        [JsonField("profileRevision")]
        public string ProfileRevision { get { return _ProfileRevision; } set { _ProfileRevision = value; } }
        private string _ProfileRevision;

        /// <summary>Opaque concurrency revision of the complete stored Tabs value; copy unchanged to SetManagerTab.</summary>
        [JsonField("tabsRevision")]
        public string TabsRevision { get { return _TabsRevision; } set { _TabsRevision = value; } }
        private string _TabsRevision;

        /// <summary>Opaque revision of the complete stored Kids setting; send unchanged to SetManagerKid.</summary>
        [JsonField("kidsRevision")]
        public string KidsRevision { get { return _KidsRevision; } set { _KidsRevision = value; } }
        private string _KidsRevision;

        /// <summary>Whether the caller may edit resource grants. Uses the same policy and own-card exception as other manager changes.</summary>
        [JsonField("canEditKids")]
        public bool? CanEditKids { get { return _CanEditKids; } set { _CanEditKids = value; } }
        private bool? _CanEditKids;

        /// <summary>GetManager only: every known eTab except None/Length, numeric aliases deduplicated, ordered by metadata then ID. These are choices, not grants or a list of implemented portal pages.</summary>
        [JsonField("availableTabs")]
        public ManagerTabResponse[] AvailableTabs { get { return _AvailableTabs; } set { _AvailableTabs = value; } }
        private ManagerTabResponse[] _AvailableTabs;

        /// <summary>GetManager only: unique eIcon names with eIconSubject.Person metadata, in numeric enum order. The current display icon is prepended if outside this catalog; legacy values are display-only, not new assignments.</summary>
        [JsonField("availableIcons")]
        public string[] AvailableIcons { get { return _AvailableIcons; } set { _AvailableIcons = value; } }
        private string[] _AvailableIcons;

    }

    /// <summary>One authorized page in the requested order. Follow NextCursor even when Items is empty.</summary>
    public sealed class ManagerDirectoryResponse
    {
        /// <summary>At most pageSize visible manager records. Disabled accounts are included; deleted accounts follow requester retention.</summary>
        [JsonField("items")]
        public ManagerDirectoryItem[] Items { get { return _Items; } set { _Items = value; } }
        private ManagerDirectoryItem[] _Items;

        /// <summary>Opaque continuation bound to caller, site, page size, filter, sort and direction, or null when finished. Never decode it.</summary>
        [JsonField("nextCursor")]
        public string NextCursor { get { return _NextCursor; } set { _NextCursor = value; } }
        private string _NextCursor;

    }

    /// <summary>Another visible administrator sharing the source email; KID is canonical and tenant-bound.</summary>
    public sealed class ManagerEmailMatch
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>name</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

        /// <summary>API-computed icon identity used when Gravatar is missing or unavailable.</summary>
        [JsonField("iconKid")]
        public string IconKid { get { return _IconKid; } set { _IconKid = value; } }
        private string _IconKid;

        /// <summary>Preferred optional Gravatar URL, with the same semantics as GetManager.</summary>
        [JsonField("gravatarUrl")]
        public string GravatarUrl { get { return _GravatarUrl; } set { _GravatarUrl = value; } }
        private string _GravatarUrl;

    }

    /// <summary>Requests a recovery email on this API's tenant. Never log the body.</summary>
    public sealed class ManagerForgotPasswordRequest
    {
        /// <summary>The manager's existing login address, not the temporary delivery override.</summary>
        [JsonField("email")]
        public string Email { get { return _Email; } set { _Email = value; } }
        private string _Email;

        /// <summary>Email language: en (default), da or es.</summary>
        [JsonField("language")]
        public string Language { get { return _Language; } set { _Language = value; } }
        private string _Language;

    }

    /// <summary>Confirms the profile version shown when sending an invitation; the caller cannot override the recipient or link host.</summary>
    public sealed class ManagerInvitationRequest
    {
        /// <summary>The profileRevision returned by GetManager or the last confirmed profile save.</summary>
        [JsonField("expectedRevision")]
        public string ExpectedRevision { get { return _ExpectedRevision; } set { _ExpectedRevision = value; } }
        private string _ExpectedRevision;

        /// <summary>Email language: en (default), da or es.</summary>
        [JsonField("language")]
        public string Language { get { return _Language; } set { _Language = value; } }
        private string _Language;

    }

    /// <summary>An invitation was committed to the asynchronous mail queue; it does not confirm delivery.</summary>
    public sealed class ManagerInvitationResponse
    {
        /// <summary>code</summary>
        [JsonField("code")]
        public string Code { get { return _Code; } set { _Code = value; } }
        private string _Code;

    }

    /// <summary>Assign or remove a canonical tenant, bank or location grant.</summary>
    public sealed class ManagerKidChangeRequest
    {
        /// <summary>Canonical KID on this site. Tenant means all banks; Bank means its entire bank; Location means only that location.</summary>
        [JsonField("resourceKid")]
        public string ResourceKid { get { return _ResourceKid; } set { _ResourceKid = value; } }
        private string _ResourceKid;

        /// <summary>Required: true adds access; false removes this exact scope.</summary>
        [JsonField("enabled")]
        public bool? Enabled { get { return _Enabled; } set { _Enabled = value; } }
        private bool? _Enabled;

        /// <summary>Required kidsRevision from GetManager or the latest acknowledged SetManagerKid response.</summary>
        [JsonField("expectedRevision")]
        public string ExpectedRevision { get { return _ExpectedRevision; } set { _ExpectedRevision = value; } }
        private string _ExpectedRevision;

    }

    /// <summary>Authoritative site grants and next revision; CanEditKids=false means lock the entire editor.</summary>
    public sealed class ManagerKidChangeResponse
    {
        /// <summary>resourceGrants</summary>
        [JsonField("resourceGrants")]
        public ManagerResourceGrantResponse[] ResourceGrants { get { return _ResourceGrants; } set { _ResourceGrants = value; } }
        private ManagerResourceGrantResponse[] _ResourceGrants;

        /// <summary>kidsRevision</summary>
        [JsonField("kidsRevision")]
        public string KidsRevision { get { return _KidsRevision; } set { _KidsRevision = value; } }
        private string _KidsRevision;

        /// <summary>canEditKids</summary>
        [JsonField("canEditKids")]
        public bool? CanEditKids { get { return _CanEditKids; } set { _CanEditKids = value; } }
        private bool? _CanEditKids;

    }

    /// <summary>A known account-state reason returned only after verifying the manager's password.</summary>
    public sealed class ManagerLoginErrorResponse
    {
        /// <summary>The disabled, deleted, or account-settings reason; never stored values or credentials.</summary>
        [JsonField("code")]
        public string Code { get { return _Code; } set { _Code = value; } }
        private string _Code;

    }

    /// <summary>Exactly one manager credential pair submitted over HTTPS. Never log this body.</summary>
    public sealed class ManagerLoginRequest
    {
        /// <summary>Manager email for password login.</summary>
        [JsonField("email")]
        public string Email { get { return _Email; } set { _Email = value; } }
        private string _Email;

        /// <summary>Original manager password.</summary>
        [JsonField("password")]
        public string Password { get { return _Password; } set { _Password = value; } }
        private string _Password;

        /// <summary>Manager login username from Kid.ToUserId (tenant.0-userId), or canonical bank-zero manager KID, on this API's tenant.</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>Original case-sensitive API key, never its hash.</summary>
        [JsonField("apiKey")]
        public string ApiKey { get { return _ApiKey; } set { _ApiKey = value; } }
        private string _ApiKey;

    }

    /// <summary>A resource category's independent ePermission2 flags.</summary>
    public sealed class ManagerOperationPermissionResponse
    {
        /// <summary>Managers, Bank, Location, Unit, User, Installer, Service, Tabs or Kids. Match by resource name, not array position.</summary>
        [JsonField("resource")]
        public string Resource { get { return _Resource; } set { _Resource = value; } }
        private string _Resource;

        /// <summary>Enum text (possibly numeric for combinations), or null for invalid values. Use flags and capability booleans; missing values become Read.</summary>
        [JsonField("level")]
        public string Level { get { return _Level; } set { _Level = value; } }
        private string _Level;

        /// <summary>Whether reading is permitted at this operation level.</summary>
        [JsonField("canRead")]
        public bool? CanRead { get { return _CanRead; } set { _CanRead = value; } }
        private bool? _CanRead;

        /// <summary>Whether modification is permitted at this operation level.</summary>
        [JsonField("canWrite")]
        public bool? CanWrite { get { return _CanWrite; } set { _CanWrite = value; } }
        private bool? _CanWrite;

        /// <summary>Whether creation is permitted at this operation level.</summary>
        [JsonField("canCreate")]
        public bool? CanCreate { get { return _CanCreate; } set { _CanCreate = value; } }
        private bool? _CanCreate;

        /// <summary>Numeric bitmask: Read=1, Write=2, Create=4, Delete=8, RenameExtrenatId=16, Rename=32. None=0; null is invalid.</summary>
        [JsonField("flags")]
        public int? Flags { get { return _Flags; } set { _Flags = value; } }
        private int? _Flags;

        /// <summary>Whether Delete is explicitly granted.</summary>
        [JsonField("canDelete")]
        public bool? CanDelete { get { return _CanDelete; } set { _CanDelete = value; } }
        private bool? _CanDelete;

        /// <summary>Whether RenameExtrenatId is explicitly granted.</summary>
        [JsonField("canRenameExternalId")]
        public bool? CanRenameExternalId { get { return _CanRenameExternalId; } set { _CanRenameExternalId = value; } }
        private bool? _CanRenameExternalId;

        /// <summary>Whether Rename is explicitly granted.</summary>
        [JsonField("canRename")]
        public bool? CanRename { get { return _CanRename; } set { _CanRename = value; } }
        private bool? _CanRename;

    }

    /// <summary>A language-independent recovery result; never identifies a matching account.</summary>
    public sealed class ManagerPasswordResetResponse
    {
        /// <summary>code</summary>
        [JsonField("code")]
        public string Code { get { return _Code; } set { _Code = value; } }
        private string _Code;

    }

    /// <summary>Change one independent operation bit using the last displayed flags for concurrency.</summary>
    public sealed class ManagerPermissionChangeRequest
    {
        /// <summary>Exactly one ePermission2 bit (1, 2, 4, 8, 16 or 32), required.</summary>
        [JsonField("flag")]
        public int? Flag { get { return _Flag; } set { _Flag = value; } }
        private int? _Flag;

        /// <summary>The desired state of that bit, required.</summary>
        [JsonField("enabled")]
        public bool? Enabled { get { return _Enabled; } set { _Enabled = value; } }
        private bool? _Enabled;

        /// <summary>Required, including explicit null for an invalid stored mask. Read from GetManager.</summary>
        [JsonField("expectedFlags")]
        public int? ExpectedFlags { get { return _ExpectedFlags; } set { _ExpectedFlags = value; } }
        private int? _ExpectedFlags;

    }

    /// <summary>Apply a server-defined role to the complete permission matrix.</summary>
    public sealed class ManagerPermissionRoleRequest
    {
        /// <summary>accounting, caretaker, operator, technical-support, tenant-installer, tenant-accounting or combine; case-sensitive, required.</summary>
        [JsonField("role")]
        public string Role { get { return _Role; } set { _Role = value; } }
        private string _Role;

        /// <summary>Exactly Managers, Installer, Service, Bank, Location, Unit, User, Tabs and Kids with last displayed flags. Explicit null represents an invalid stored mask.</summary>
        [JsonField("expectedFlags")]
        public Dictionary<string, int> ExpectedFlags { get { return _ExpectedFlags; } set { _ExpectedFlags = value; } }
        private Dictionary<string, int> _ExpectedFlags;

        /// <summary>Required for accounting and combine: tabsRevision from GetManager or the last acknowledged edit.</summary>
        [JsonField("expectedTabsRevision")]
        public string ExpectedTabsRevision { get { return _ExpectedTabsRevision; } set { _ExpectedTabsRevision = value; } }
        private string _ExpectedTabsRevision;

        /// <summary>Required for combine: kidsRevision from GetManager or the last acknowledged edit.</summary>
        [JsonField("expectedKidsRevision")]
        public string ExpectedKidsRevision { get { return _ExpectedKidsRevision; } set { _ExpectedKidsRevision = value; } }
        private string _ExpectedKidsRevision;

    }

    /// <summary>The acknowledged preset and complete persisted permission matrix.</summary>
    public sealed class ManagerPermissionRoleResponse
    {
        /// <summary>The applied preset identity.</summary>
        [JsonField("role")]
        public string Role { get { return _Role; } set { _Role = value; } }
        private string _Role;

        /// <summary>All nine authoritative permission categories.</summary>
        [JsonField("operationPermissions")]
        public ManagerOperationPermissionResponse[] OperationPermissions { get { return _OperationPermissions; } set { _OperationPermissions = value; } }
        private ManagerOperationPermissionResponse[] _OperationPermissions;

        /// <summary>False when applying the role to yourself removes the required Managers permissions.</summary>
        [JsonField("canEditPermissions")]
        public bool? CanEditPermissions { get { return _CanEditPermissions; } set { _CanEditPermissions = value; } }
        private bool? _CanEditPermissions;

        /// <summary>Complete recognized selected tabs after the atomic role assignment.</summary>
        [JsonField("tabs")]
        public ManagerTabResponse[] Tabs { get { return _Tabs; } set { _Tabs = value; } }
        private ManagerTabResponse[] _Tabs;

        /// <summary>Revision for the next tab or role edit.</summary>
        [JsonField("tabsRevision")]
        public string TabsRevision { get { return _TabsRevision; } set { _TabsRevision = value; } }
        private string _TabsRevision;

        /// <summary>False when the change removes your required Managers access.</summary>
        [JsonField("canEditTabs")]
        public bool? CanEditTabs { get { return _CanEditTabs; } set { _CanEditTabs = value; } }
        private bool? _CanEditTabs;

        /// <summary>Authoritative resource grants after the role assignment.</summary>
        [JsonField("resourceGrants")]
        public ManagerResourceGrantResponse[] ResourceGrants { get { return _ResourceGrants; } set { _ResourceGrants = value; } }
        private ManagerResourceGrantResponse[] _ResourceGrants;

        /// <summary>Revision for the next resource-grant edit.</summary>
        [JsonField("kidsRevision")]
        public string KidsRevision { get { return _KidsRevision; } set { _KidsRevision = value; } }
        private string _KidsRevision;

        /// <summary>Whether the caller retains permission to edit resource grants.</summary>
        [JsonField("canEditKids")]
        public bool? CanEditKids { get { return _CanEditKids; } set { _CanEditKids = value; } }
        private bool? _CanEditKids;

    }

    /// <summary>One desired profile value plus the profile revision last shown to the caller.</summary>
    public sealed class ManagerProfileChangeRequest
    {
        /// <summary>Name/Organisation: string, maximum 200 characters, no controls. Enabled/Deleted: boolean. RetentionDays: integer 0 through 2147483647. Icon: exact eIcon name with eIconSubject.Person metadata. Email: one nonempty address, maximum 254 characters, no whitespace or controls. ActivationCodePdfTemplate: a published activation-letter template ID, or empty to clear.</summary>
        [JsonField("value")]
        public object Value { get { return _Value; } set { _Value = value; } }
        private object _Value;

        /// <summary>Required opaque profileRevision returned by GetManager or the previous successful edit.</summary>
        [JsonField("expectedRevision")]
        public string ExpectedRevision { get { return _ExpectedRevision; } set { _ExpectedRevision = value; } }
        private string _ExpectedRevision;

    }

    /// <summary>Authoritative profile after a confirmed save. A false CanEditProfile locks all editor controls.</summary>
    public sealed class ManagerProfileChangeResponse
    {
        /// <summary>The changed field's stable eSetting name.</summary>
        [JsonField("field")]
        public string Field { get { return _Field; } set { _Field = value; } }
        private string _Field;

        /// <summary>Saved display name.</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

        /// <summary>Saved organisation.</summary>
        [JsonField("organisation")]
        public string Organisation { get { return _Organisation; } set { _Organisation = value; } }
        private string _Organisation;

        /// <summary>Saved login email address. Changing it does not send an invitation or change the password.</summary>
        [JsonField("email")]
        public string Email { get { return _Email; } set { _Email = value; } }
        private string _Email;

        /// <summary>Saved icon identifier. New assignments accept only eIcon names with eIconSubject.Person metadata.</summary>
        [JsonField("iconKid")]
        public string IconKid { get { return _IconKid; } set { _IconKid = value; } }
        private string _IconKid;

        /// <summary>Optional Gravatar fallback; same semantics as GetManager. Refresh after Email or Icon changes.</summary>
        [JsonField("gravatarUrl")]
        public string GravatarUrl { get { return _GravatarUrl; } set { _GravatarUrl = value; } }
        private string _GravatarUrl;

        /// <summary>Person icon choices; the current display icon is first when it is outside that catalog.</summary>
        [JsonField("availableIcons")]
        public string[] AvailableIcons { get { return _AvailableIcons; } set { _AvailableIcons = value; } }
        private string[] _AvailableIcons;

        /// <summary>Saved Enabled state; null for an unchanged absent/invalid value.</summary>
        [JsonField("enabled")]
        public bool? Enabled { get { return _Enabled; } set { _Enabled = value; } }
        private bool? _Enabled;

        /// <summary>True when the saved deletion timestamp is positive.</summary>
        [JsonField("deleted")]
        public bool? Deleted { get { return _Deleted; } set { _Deleted = value; } }
        private bool? _Deleted;

        /// <summary>Exact stored deletion value: 0 or milliseconds since 2000-01-01 UTC. Not a Unix timestamp or boolean.</summary>
        [JsonField("deletedMs2000")]
        public long? DeletedMs2000 { get { return _DeletedMs2000; } set { _DeletedMs2000 = value; } }
        private long? _DeletedMs2000;

        /// <summary>Deletion time in UTC, null when DeletedMs2000 is zero. ISO 8601 text, sent unchanged.</summary>
        [JsonField("deletedAt")]
        public string DeletedAt { get { return _DeletedAt; } set { _DeletedAt = value; } }
        private string _DeletedAt;

        /// <summary>Saved visibility window for deleted records.</summary>
        [JsonField("retentionDays")]
        public int? RetentionDays { get { return _RetentionDays; } set { _RetentionDays = value; } }
        private int? _RetentionDays;

        /// <summary>Confirmed activation-letter template ID when that field was edited, or empty when cleared.</summary>
        [JsonField("activationCodePdfTemplate")]
        public string ActivationCodePdfTemplate { get { return _ActivationCodePdfTemplate; } set { _ActivationCodePdfTemplate = value; } }
        private string _ActivationCodePdfTemplate;

        /// <summary>Revision for the next profile edit.</summary>
        [JsonField("profileRevision")]
        public string ProfileRevision { get { return _ProfileRevision; } set { _ProfileRevision = value; } }
        private string _ProfileRevision;

        /// <summary>False after disabling/deleting yourself, or when deletion hides the target under caller retention.</summary>
        [JsonField("canEditProfile")]
        public bool? CanEditProfile { get { return _CanEditProfile; } set { _CanEditProfile = value; } }
        private bool? _CanEditProfile;

    }

    /// <summary>The authenticated manager's current display values and permission summary for this site.</summary>
    public sealed class ManagerProfileResponse
    {
        /// <summary>The manager ID. Treat it as an opaque, case-sensitive string: store and send it unchanged; do not decode or construct it. An ID does not grant access.</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>The manager's display name.</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

        /// <summary>Permitted eTab IDs, not flags. An empty array means no Tabs; it does not prevent login.</summary>
        [JsonField("tabs")]
        public int[] Tabs { get { return _Tabs; } set { _Tabs = value; } }
        private int[] _Tabs;

        /// <summary>Whether at least one bank/location grant applies on this site.</summary>
        [JsonField("hasBankAccess")]
        public bool? HasBankAccess { get { return _HasBankAccess; } set { _HasBankAccess = value; } }
        private bool? _HasBankAccess;

        /// <summary>Exact approved display ID for a read-only Wallboard session, resolved from its device record. Null for ordinary managers.</summary>
        [JsonField("wallboardDisplayId")]
        public string WallboardDisplayId { get { return _WallboardDisplayId; } set { _WallboardDisplayId = value; } }
        private string _WallboardDisplayId;

        /// <summary>API-computed icon identity; use unchanged in the icon image URL.</summary>
        [JsonField("iconKid")]
        public string IconKid { get { return _IconKid; } set { _IconKid = value; } }
        private string _IconKid;

        /// <summary>databaseAccess</summary>
        [JsonField("databaseAccess")]
        public DatabaseAccessResponse DatabaseAccess { get { return _DatabaseAccess; } set { _DatabaseAccess = value; } }
        private DatabaseAccessResponse _DatabaseAccess;

        /// <summary>Navigation labels from Log24 for explicitly scoped banks (including parents of granted locations). Requires Tabs and Bank Read. Empty for tenant-wide access. These labels do not grant bank-wide access; use resourceGrants. Names/icons are cached for one minute.</summary>
        [JsonField("navigationBanks")]
        public BankNavigationResponse[] NavigationBanks { get { return _NavigationBanks; } set { _NavigationBanks = value; } }
        private BankNavigationResponse[] _NavigationBanks;

        /// <summary>Optional organisation display text. Empty when absent; never an access grant.</summary>
        [JsonField("organisation")]
        public string Organisation { get { return _Organisation; } set { _Organisation = value; } }
        private string _Organisation;

        /// <summary>Optional API-computed Gravatar URL from the current manager's email. Prefer over IconKid; fall back on image failure. Uses SHA256, 96px, G rating and d=404. Direct browser requests disclose the email hash and client IP to Gravatar.</summary>
        [JsonField("gravatarUrl")]
        public string GravatarUrl { get { return _GravatarUrl; } set { _GravatarUrl = value; } }
        private string _GravatarUrl;

        /// <summary>Days after deletion that an otherwise authorized bank, location, unit, user or reservation remains visible. Zero hides deleted objects; missing settings default to 10 days; invalid settings default to zero. Does not grant access or schedule physical deletion.</summary>
        [JsonField("retentionDays")]
        public int? RetentionDays { get { return _RetentionDays; } set { _RetentionDays = value; } }
        private int? _RetentionDays;

        /// <summary>themeMode</summary>
        [JsonField("themeMode")]
        public int? ThemeMode { get { return _ThemeMode; } set { _ThemeMode = value; } }
        private int? _ThemeMode;

        /// <summary>Preferred icon set: g or line. Missing or unsupported stored values return line; an explicit g is preserved. This grants no permissions.</summary>
        [JsonField("iconSet")]
        public string IconSet { get { return _IconSet; } set { _IconSet = value; } }
        private string _IconSet;

        /// <summary>Personal eLanguage identity; null follows browser/tenant policy. Danish is zero.</summary>
        [JsonField("language")]
        public int? Language { get { return _Language; } set { _Language = value; } }
        private int? _Language;

        /// <summary>Allowlisted short-date pattern; empty follows the language.</summary>
        [JsonField("dateFormat")]
        public string DateFormat { get { return _DateFormat; } set { _DateFormat = value; } }
        private string _DateFormat;

        /// <summary>Number-format culture; empty follows the language. Does not change currency.</summary>
        [JsonField("numberFormat")]
        public string NumberFormat { get { return _NumberFormat; } set { _NumberFormat = value; } }
        private string _NumberFormat;

        /// <summary>Personal table/list vertical spacing factor: 0.75, 1, 1.25, 1.5, 1.75 or 2. Missing/invalid values use 1.</summary>
        [JsonField("lineSpacing")]
        public double? LineSpacing { get { return _LineSpacing; } set { _LineSpacing = value; } }
        private double? _LineSpacing;

        /// <summary>Maximum workspace banks; null means unlimited. This display preference grants no access.</summary>
        [JsonField("portalMaxOpenBanks")]
        public int? PortalMaxOpenBanks { get { return _PortalMaxOpenBanks; } set { _PortalMaxOpenBanks = value; } }
        private int? _PortalMaxOpenBanks;

        /// <summary>Names and IDs from the shared eTab enum, limited to the manager's recognized grants.</summary>
        [JsonField("tabDetails")]
        public ManagerTabResponse[] TabDetails { get { return _TabDetails; } set { _TabDetails = value; } }
        private ManagerTabResponse[] _TabDetails;

        /// <summary>Decoded bank/location scopes belonging only to this site. Empty means no bank/location access.</summary>
        [JsonField("resourceGrants")]
        public ManagerResourceGrantResponse[] ResourceGrants { get { return _ResourceGrants; } set { _ResourceGrants = value; } }
        private ManagerResourceGrantResponse[] _ResourceGrants;

        /// <summary>Independent operation permissions for Managers, Bank, Location, Unit, User, Installer, Service, Tabs and Kids; missing stored values default to Read.</summary>
        [JsonField("operationPermissions")]
        public ManagerOperationPermissionResponse[] OperationPermissions { get { return _OperationPermissions; } set { _OperationPermissions = value; } }
        private ManagerOperationPermissionResponse[] _OperationPermissions;

    }

    /// <summary>Redeems the emailed token. Never log this body or return its contents.</summary>
    public sealed class ManagerResetPasswordRequest
    {
        /// <summary>The opaque token from the email link, submitted unchanged.</summary>
        [JsonField("token")]
        public string Token { get { return _Token; } set { _Token = value; } }
        private string _Token;

        /// <summary>12–128 printable ASCII characters; no leading/trailing spaces. Uses the existing login hash.</summary>
        [JsonField("password")]
        public string Password { get { return _Password; } set { _Password = value; } }
        private string _Password;

        /// <summary>A second entry of the new password, matching Password exactly.</summary>
        [JsonField("confirmPassword")]
        public string ConfirmPassword { get { return _ConfirmPassword; } set { _ConfirmPassword = value; } }
        private string _ConfirmPassword;

    }

    /// <summary>A site-bound bank/location scope for the access overview.</summary>
    public sealed class ManagerResourceGrantResponse
    {
        /// <summary>The canonical tenant, bank, or location KID, with omitted stored tenants resolved to the API site.</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>Tenant means all banks/locations on this site; Bank means all locations in that bank; Location means only that location. No names or business records are fetched.</summary>
        [JsonField("scope")]
        public string Scope { get { return _Scope; } set { _Scope = value; } }
        private string _Scope;

    }

    /// <summary>A short-lived opaque API token; no refresh token is issued.</summary>
    public sealed class ManagerSessionResponse
    {
        /// <summary>Opaque token for Authorization: Bearer {accessToken}. Do not decode it as a JWT or put it in a URL.</summary>
        [JsonField("accessToken")]
        public string AccessToken { get { return _AccessToken; } set { _AccessToken = value; } }
        private string _AccessToken;

        /// <summary>Lifetime in seconds.</summary>
        [JsonField("expiresIn")]
        public long? ExpiresIn { get { return _ExpiresIn; } set { _ExpiresIn = value; } }
        private long? _ExpiresIn;

        /// <summary>The Authorization header scheme.</summary>
        [JsonField("tokenType")]
        public string TokenType { get { return _TokenType; } set { _TokenType = value; } }
        private string _TokenType;

    }

    /// <summary>Single-use mailbox proof for the pending manager.</summary>
    public sealed class ManagerSignUpConfirmation
    {
        /// <summary>Protected single-use mailbox proof.</summary>
        [JsonField("token")]
        public string Token { get { return _Token; } set { _Token = value; } }
        private string _Token;

    }

    /// <summary>Required self-registration profile with no permission selectors.</summary>
    public sealed class ManagerSignUpRequest
    {
        /// <summary>Mailbox to verify.</summary>
        [JsonField("email")]
        public string Email { get { return _Email; } set { _Email = value; } }
        private string _Email;

        /// <summary>Manager name.</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

        /// <summary>Manager organisation.</summary>
        [JsonField("organisation")]
        public string Organisation { get { return _Organisation; } set { _Organisation = value; } }
        private string _Organisation;

        /// <summary>Password chosen at registration.</summary>
        [JsonField("password")]
        public string Password { get { return _Password; } set { _Password = value; } }
        private string _Password;

        /// <summary>Matching password confirmation.</summary>
        [JsonField("confirmPassword")]
        public string ConfirmPassword { get { return _ConfirmPassword; } set { _ConfirmPassword = value; } }
        private string _ConfirmPassword;

        /// <summary>Optional email language: exactly lowercase en, da or es. Omitted/null uses English; empty or other values are invalid.</summary>
        [JsonField("language")]
        public string Language { get { return _Language; } set { _Language = value; } }
        private string _Language;

    }

    /// <summary>Desired state of one numeric eTab grant, using the last returned Tabs revision.</summary>
    public sealed class ManagerTabChangeRequest
    {
        /// <summary>Required boolean; true assigns the tab and false removes it.</summary>
        [JsonField("enabled")]
        public bool? Enabled { get { return _Enabled; } set { _Enabled = value; } }
        private bool? _Enabled;

        /// <summary>Required opaque tabsRevision from GetManager or the latest SetManagerTab response.</summary>
        [JsonField("expectedRevision")]
        public string ExpectedRevision { get { return _ExpectedRevision; } set { _ExpectedRevision = value; } }
        private string _ExpectedRevision;

    }

    /// <summary>The acknowledged tab selection and concurrency state.</summary>
    public sealed class ManagerTabChangeResponse
    {
        /// <summary>Complete recognized selected tabs, sorted by metadata then numeric ID.</summary>
        [JsonField("tabs")]
        public ManagerTabResponse[] Tabs { get { return _Tabs; } set { _Tabs = value; } }
        private ManagerTabResponse[] _Tabs;

        /// <summary>Opaque revision for the next edit, including preserved unknown numbers.</summary>
        [JsonField("tabsRevision")]
        public string TabsRevision { get { return _TabsRevision; } set { _TabsRevision = value; } }
        private string _TabsRevision;

        /// <summary>False if removing your own Managers1 grant removes edit access.</summary>
        [JsonField("canEditTabs")]
        public bool? CanEditTabs { get { return _CanEditTabs; } set { _CanEditTabs = value; } }
        private bool? _CanEditTabs;

        /// <summary>False if the same change removes your permission-editing access.</summary>
        [JsonField("canEditPermissions")]
        public bool? CanEditPermissions { get { return _CanEditPermissions; } set { _CanEditPermissions = value; } }
        private bool? _CanEditPermissions;

    }

    /// <summary>A permitted page's identity in the shared eTab enum.</summary>
    public sealed class ManagerTabResponse
    {
        /// <summary>The persisted eTab number.</summary>
        [JsonField("id")]
        public int? Id { get { return _Id; } set { _Id = value; } }
        private int? _Id;

        /// <summary>The shared enum member name.</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

        /// <summary>API-computed icon identity based on eTab AttributeMetaIcon, empty when absent or none. Calendar includes today's day in Text.</summary>
        [JsonField("iconKid")]
        public string IconKid { get { return _IconKid; } set { _IconKid = value; } }
        private string _IconKid;

    }

    /// <summary>Sets the caller's own appearance preference; no manager or tenant override is accepted.</summary>
    public sealed class ManagerThemeRequest
    {
        /// <summary>themeMode</summary>
        [JsonField("themeMode")]
        public int? ThemeMode { get { return _ThemeMode; } set { _ThemeMode = value; } }
        private int? _ThemeMode;

    }

    /// <summary>The manager's successfully stored appearance preference.</summary>
    public sealed class ManagerThemeResponse
    {
        /// <summary>themeMode</summary>
        [JsonField("themeMode")]
        public int? ThemeMode { get { return _ThemeMode; } set { _ThemeMode = value; } }
        private int? _ThemeMode;

    }

    /// <summary>Use the current opaque item id and two canonical resource KIDs on this site.</summary>
    public sealed class MoveCameraCaptureRequest
    {
        /// <summary>id</summary>
        [JsonField("id")]
        public string Id { get { return _Id; } set { _Id = value; } }
        private string _Id;

        /// <summary>fromResourceKid</summary>
        [JsonField("fromResourceKid")]
        public string FromResourceKid { get { return _FromResourceKid; } set { _FromResourceKid = value; } }
        private string _FromResourceKid;

        /// <summary>toResourceKid</summary>
        [JsonField("toResourceKid")]
        public string ToResourceKid { get { return _ToResourceKid; } set { _ToResourceKid = value; } }
        private string _ToResourceKid;

    }

    /// <summary>Moves one committed page between public and private layouts. Indexes are zero-based and bound to both revisions. ToPublic selects publication; SourceDisplayId then selects the private source instead of TargetDisplayId.</summary>
    public sealed class MovePublicWallboardPageRequest
    {
        /// <summary>revision</summary>
        [JsonField("revision")]
        public string Revision { get { return _Revision; } set { _Revision = value; } }
        private string _Revision;

        /// <summary>publicRevision</summary>
        [JsonField("publicRevision")]
        public string PublicRevision { get { return _PublicRevision; } set { _PublicRevision = value; } }
        private string _PublicRevision;

        /// <summary>pageIndex</summary>
        [JsonField("pageIndex")]
        public int? PageIndex { get { return _PageIndex; } set { _PageIndex = value; } }
        private int? _PageIndex;

        /// <summary>targetPageIndex</summary>
        [JsonField("targetPageIndex")]
        public int? TargetPageIndex { get { return _TargetPageIndex; } set { _TargetPageIndex = value; } }
        private int? _TargetPageIndex;

        /// <summary>targetDisplayId</summary>
        [JsonField("targetDisplayId")]
        public string TargetDisplayId { get { return _TargetDisplayId; } set { _TargetDisplayId = value; } }
        private string _TargetDisplayId;

        /// <summary>portrait</summary>
        [JsonField("portrait")]
        public bool? Portrait { get { return _Portrait; } set { _Portrait = value; } }
        private bool? _Portrait;

        /// <summary>toPublic</summary>
        [JsonField("toPublic")]
        public bool? ToPublic { get { return _ToPublic; } set { _ToPublic = value; } }
        private bool? _ToPublic;

        /// <summary>sourceDisplayId</summary>
        [JsonField("sourceDisplayId")]
        public string SourceDisplayId { get { return _SourceDisplayId; } set { _SourceDisplayId = value; } }
        private string _SourceDisplayId;

    }

    /// <summary>Both committed settings after an atomic page move across the public/private boundary.</summary>
    public sealed class MovePublicWallboardPageResponse
    {
        /// <summary>personal</summary>
        [JsonField("personal")]
        public PersonalWallboardsResponse Personal { get { return _Personal; } set { _Personal = value; } }
        private PersonalWallboardsResponse _Personal;

        /// <summary>public</summary>
        [JsonField("public")]
        public PublicWallboardEditorResponse Public { get { return _Public; } set { _Public = value; } }
        private PublicWallboardEditorResponse _Public;

    }

    /// <summary>Authorized display identity and great-circle distance in metres, without the caller's position.</summary>
    public sealed class NearestLocationItem
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>name</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

        /// <summary>bankName</summary>
        [JsonField("bankName")]
        public string BankName { get { return _BankName; } set { _BankName = value; } }
        private string _BankName;

        /// <summary>iconKid</summary>
        [JsonField("iconKid")]
        public string IconKid { get { return _IconKid; } set { _IconKid = value; } }
        private string _IconKid;

        /// <summary>distanceMeters</summary>
        [JsonField("distanceMeters")]
        public double? DistanceMeters { get { return _DistanceMeters; } set { _DistanceMeters = value; } }
        private double? _DistanceMeters;

    }

    /// <summary>Current own settings, stable revision and safe operation outcome; no inherited address.</summary>
    public sealed class ObjectAddressResponse
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>address</summary>
        [JsonField("address")]
        public string Address { get { return _Address; } set { _Address = value; } }
        private string _Address;

        /// <summary>zip</summary>
        [JsonField("zip")]
        public string Zip { get { return _Zip; } set { _Zip = value; } }
        private string _Zip;

        /// <summary>latitude</summary>
        [JsonField("latitude")]
        public long? Latitude { get { return _Latitude; } set { _Latitude = value; } }
        private long? _Latitude;

        /// <summary>longitude</summary>
        [JsonField("longitude")]
        public long? Longitude { get { return _Longitude; } set { _Longitude = value; } }
        private long? _Longitude;

        /// <summary>autoLatitudeLongitude</summary>
        [JsonField("autoLatitudeLongitude")]
        public long? AutoLatitudeLongitude { get { return _AutoLatitudeLongitude; } set { _AutoLatitudeLongitude = value; } }
        private long? _AutoLatitudeLongitude;

        /// <summary>revision</summary>
        [JsonField("revision")]
        public string Revision { get { return _Revision; } set { _Revision = value; } }
        private string _Revision;

        /// <summary>outcome</summary>
        [JsonField("outcome")]
        public string Outcome { get { return _Outcome; } set { _Outcome = value; } }
        private string _Outcome;

        /// <summary>Display hint from the current snapshot; every mutation independently reauthorizes.</summary>
        [JsonField("canWrite")]
        public bool? CanWrite { get { return _CanWrite; } set { _CanWrite = value; } }
        private bool? _CanWrite;

    }

    /// <summary>Revision for a deliberate coordinate lookup.</summary>
    public sealed class ObjectAddressRevisionRequest
    {
        /// <summary>expectedRevision</summary>
        [JsonField("expectedRevision")]
        public string ExpectedRevision { get { return _ExpectedRevision; } set { _ExpectedRevision = value; } }
        private string _ExpectedRevision;

    }

    /// <summary>Units sharing the same effective weekly plan and upcoming exceptions.</summary>
    public sealed class OpeningHoursGroup
    {
        /// <summary>units</summary>
        [JsonField("units")]
        public OpeningHoursUnit[] Units { get { return _Units; } set { _Units = value; } }
        private OpeningHoursUnit[] _Units;

        /// <summary>weekly</summary>
        [JsonField("weekly")]
        public OpeningHoursLine[] Weekly { get { return _Weekly; } set { _Weekly = value; } }
        private OpeningHoursLine[] _Weekly;

        /// <summary>exceptions</summary>
        [JsonField("exceptions")]
        public OpeningHoursLine[] Exceptions { get { return _Exceptions; } set { _Exceptions = value; } }
        private OpeningHoursLine[] _Exceptions;

        /// <summary>isOpenNow</summary>
        [JsonField("isOpenNow")]
        public bool? IsOpenNow { get { return _IsOpenNow; } set { _IsOpenNow = value; } }
        private bool? _IsOpenNow;

        /// <summary>nextChange ISO 8601 text, sent unchanged.</summary>
        [JsonField("nextChange")]
        public string NextChange { get { return _NextChange; } set { _NextChange = value; } }
        private string _NextChange;

    }

    /// <summary>Open, Closed, AllDay or Unknown; times are local HH:mm, with an explicit overnight flag.</summary>
    public sealed class OpeningHoursLine
    {
        /// <summary>label</summary>
        [JsonField("label")]
        public string Label { get { return _Label; } set { _Label = value; } }
        private string _Label;

        /// <summary>status</summary>
        [JsonField("status")]
        public string Status { get { return _Status; } set { _Status = value; } }
        private string _Status;

        /// <summary>opens</summary>
        [JsonField("opens")]
        public string Opens { get { return _Opens; } set { _Opens = value; } }
        private string _Opens;

        /// <summary>closes</summary>
        [JsonField("closes")]
        public string Closes { get { return _Closes; } set { _Closes = value; } }
        private string _Closes;

        /// <summary>closesNextDay</summary>
        [JsonField("closesNextDay")]
        public bool? ClosesNextDay { get { return _ClosesNextDay; } set { _ClosesNextDay = value; } }
        private bool? _ClosesNextDay;

        /// <summary>daysOfWeek</summary>
        [JsonField("daysOfWeek")]
        public int[] DaysOfWeek { get { return _DaysOfWeek; } set { _DaysOfWeek = value; } }
        private int[] _DaysOfWeek;

        /// <summary>date ISO 8601 text, sent unchanged.</summary>
        [JsonField("date")]
        public string Date { get { return _Date; } set { _Date = value; } }
        private string _Date;

    }

    /// <summary>An authorized unit identity and localized display name.</summary>
    public sealed class OpeningHoursUnit
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>name</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

    }

    /// <summary>Authorized machine, setting audit and revision. Status is null for an unknown nonzero stored code.</summary>
    public sealed class OutOfOrderItem
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>bankKid</summary>
        [JsonField("bankKid")]
        public string BankKid { get { return _BankKid; } set { _BankKid = value; } }
        private string _BankKid;

        /// <summary>locationKid</summary>
        [JsonField("locationKid")]
        public string LocationKid { get { return _LocationKid; } set { _LocationKid = value; } }
        private string _LocationKid;

        /// <summary>bankName</summary>
        [JsonField("bankName")]
        public string BankName { get { return _BankName; } set { _BankName = value; } }
        private string _BankName;

        /// <summary>locationName</summary>
        [JsonField("locationName")]
        public string LocationName { get { return _LocationName; } set { _LocationName = value; } }
        private string _LocationName;

        /// <summary>unitName</summary>
        [JsonField("unitName")]
        public string UnitName { get { return _UnitName; } set { _UnitName = value; } }
        private string _UnitName;

        /// <summary>unitType</summary>
        [JsonField("unitType")]
        public int? UnitType { get { return _UnitType; } set { _UnitType = value; } }
        private int? _UnitType;

        /// <summary>outOfOrder</summary>
        [JsonField("outOfOrder")]
        public int? OutOfOrder { get { return _OutOfOrder; } set { _OutOfOrder = value; } }
        private int? _OutOfOrder;

        /// <summary>status</summary>
        [JsonField("status")]
        public string Status { get { return _Status; } set { _Status = value; } }
        private string _Status;

        /// <summary>statusLabel</summary>
        [JsonField("statusLabel")]
        public string StatusLabel { get { return _StatusLabel; } set { _StatusLabel = value; } }
        private string _StatusLabel;

        /// <summary>timestampUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("timestampUtc")]
        public string TimestampUtc { get { return _TimestampUtc; } set { _TimestampUtc = value; } }
        private string _TimestampUtc;

        /// <summary>changedBy</summary>
        [JsonField("changedBy")]
        public UnitSettingEditorResponse ChangedBy { get { return _ChangedBy; } set { _ChangedBy = value; } }
        private UnitSettingEditorResponse _ChangedBy;

        /// <summary>revision</summary>
        [JsonField("revision")]
        public string Revision { get { return _Revision; } set { _Revision = value; } }
        private string _Revision;

        /// <summary>canRestore</summary>
        [JsonField("canRestore")]
        public bool? CanRestore { get { return _CanRestore; } set { _CanRestore = value; } }
        private bool? _CanRestore;

    }

    /// <summary>Current out-of-order settings and an opaque next-page cursor.</summary>
    public sealed class OutOfOrderPage
    {
        /// <summary>items</summary>
        [JsonField("items")]
        public OutOfOrderItem[] Items { get { return _Items; } set { _Items = value; } }
        private OutOfOrderItem[] _Items;

        /// <summary>nextCursor</summary>
        [JsonField("nextCursor")]
        public string NextCursor { get { return _NextCursor; } set { _NextCursor = value; } }
        private string _NextCursor;

        /// <summary>refreshAfterSeconds</summary>
        [JsonField("refreshAfterSeconds")]
        public int? RefreshAfterSeconds { get { return _RefreshAfterSeconds; } set { _RefreshAfterSeconds = value; } }
        private int? _RefreshAfterSeconds;

    }

    /// <summary>Revision from the list; the action always writes Enabled (0).</summary>
    public sealed class OutOfOrderRestoreRequest
    {
        /// <summary>expectedRevision</summary>
        [JsonField("expectedRevision")]
        public string ExpectedRevision { get { return _ExpectedRevision; } set { _ExpectedRevision = value; } }
        private string _ExpectedRevision;

    }

    /// <summary>Confirmed storage result; Sync zero is pending device synchronization, not physical acknowledgement.</summary>
    public sealed class OutOfOrderRestoreResponse
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>outOfOrder</summary>
        [JsonField("outOfOrder")]
        public int? OutOfOrder { get { return _OutOfOrder; } set { _OutOfOrder = value; } }
        private int? _OutOfOrder;

        /// <summary>status</summary>
        [JsonField("status")]
        public string Status { get { return _Status; } set { _Status = value; } }
        private string _Status;

        /// <summary>timestampUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("timestampUtc")]
        public string TimestampUtc { get { return _TimestampUtc; } set { _TimestampUtc = value; } }
        private string _TimestampUtc;

        /// <summary>revision</summary>
        [JsonField("revision")]
        public string Revision { get { return _Revision; } set { _Revision = value; } }
        private string _Revision;

        /// <summary>sync</summary>
        [JsonField("sync")]
        public int? Sync { get { return _Sync; } set { _Sync = value; } }
        private int? _Sync;

    }

    /// <summary>Authorized count and red badge icon; each operation documents its cache age and precision.</summary>
    public sealed class PeopleDirectoryCount
    {
        /// <summary>count</summary>
        [JsonField("count")]
        public long? Count { get { return _Count; } set { _Count = value; } }
        private long? _Count;

        /// <summary>iconKid</summary>
        [JsonField("iconKid")]
        public string IconKid { get { return _IconKid; } set { _IconKid = value; } }
        private string _IconKid;

    }

    /// <summary>Stable success/error code, containing no secrets.</summary>
    public sealed class PersonalAccountResult
    {
        /// <summary>code</summary>
        [JsonField("code")]
        public string Code { get { return _Code; } set { _Code = value; } }
        private string _Code;

    }

    /// <summary>Generate a replacement against the last acknowledged API-key revision.</summary>
    public sealed class PersonalApiKeyRequest
    {
        /// <summary>revision</summary>
        [JsonField("revision")]
        public string Revision { get { return _Revision; } set { _Revision = value; } }
        private string _Revision;

    }

    /// <summary>One-time plaintext key returned only after the hash was committed. Never log this response.</summary>
    public sealed class PersonalApiKeyResponse
    {
        /// <summary>apiKey</summary>
        [JsonField("apiKey")]
        public string ApiKey { get { return _ApiKey; } set { _ApiKey = value; } }
        private string _ApiKey;

        /// <summary>details</summary>
        [JsonField("details")]
        public PersonalManagerApiKey Details { get { return _Details; } set { _Details = value; } }
        private PersonalManagerApiKey _Details;

    }

    /// <summary>The single-use proof from the new mailbox.</summary>
    public sealed class PersonalEmailConfirmation
    {
        /// <summary>token</summary>
        [JsonField("token")]
        public string Token { get { return _Token; } set { _Token = value; } }
        private string _Token;

    }

    /// <summary>New address and reauthentication, without a caller-selected manager or return URL.</summary>
    public sealed class PersonalEmailRequest
    {
        /// <summary>email</summary>
        [JsonField("email")]
        public string Email { get { return _Email; } set { _Email = value; } }
        private string _Email;

        /// <summary>currentPassword</summary>
        [JsonField("currentPassword")]
        public string CurrentPassword { get { return _CurrentPassword; } set { _CurrentPassword = value; } }
        private string _CurrentPassword;

        /// <summary>language</summary>
        [JsonField("language")]
        public string Language { get { return _Language; } set { _Language = value; } }
        private string _Language;

    }

    /// <summary>Own API-key status; never contains the hash or plaintext key.</summary>
    public sealed class PersonalManagerApiKey
    {
        /// <summary>hasApiKey</summary>
        [JsonField("hasApiKey")]
        public bool? HasApiKey { get { return _HasApiKey; } set { _HasApiKey = value; } }
        private bool? _HasApiKey;

        /// <summary>revision</summary>
        [JsonField("revision")]
        public string Revision { get { return _Revision; } set { _Revision = value; } }
        private string _Revision;

    }

    /// <summary>Personal preferences; no credentials, administrative grants or internal verification proofs.</summary>
    public sealed class PersonalManagerProfile
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>name</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

        /// <summary>organisation</summary>
        [JsonField("organisation")]
        public string Organisation { get { return _Organisation; } set { _Organisation = value; } }
        private string _Organisation;

        /// <summary>iconKid</summary>
        [JsonField("iconKid")]
        public string IconKid { get { return _IconKid; } set { _IconKid = value; } }
        private string _IconKid;

        /// <summary>email</summary>
        [JsonField("email")]
        public string Email { get { return _Email; } set { _Email = value; } }
        private string _Email;

        /// <summary>emailVerified</summary>
        [JsonField("emailVerified")]
        public bool? EmailVerified { get { return _EmailVerified; } set { _EmailVerified = value; } }
        private bool? _EmailVerified;

        /// <summary>themeMode</summary>
        [JsonField("themeMode")]
        public int? ThemeMode { get { return _ThemeMode; } set { _ThemeMode = value; } }
        private int? _ThemeMode;

        /// <summary>revision</summary>
        [JsonField("revision")]
        public string Revision { get { return _Revision; } set { _Revision = value; } }
        private string _Revision;

        /// <summary>availableIcons</summary>
        [JsonField("availableIcons")]
        public string[] AvailableIcons { get { return _AvailableIcons; } set { _AvailableIcons = value; } }
        private string[] _AvailableIcons;

        /// <summary>retentionDays</summary>
        [JsonField("retentionDays")]
        public int? RetentionDays { get { return _RetentionDays; } set { _RetentionDays = value; } }
        private int? _RetentionDays;

        /// <summary>iconSet</summary>
        [JsonField("iconSet")]
        public string IconSet { get { return _IconSet; } set { _IconSet = value; } }
        private string _IconSet;

        /// <summary>language</summary>
        [JsonField("language")]
        public int? Language { get { return _Language; } set { _Language = value; } }
        private int? _Language;

        /// <summary>dateFormat</summary>
        [JsonField("dateFormat")]
        public string DateFormat { get { return _DateFormat; } set { _DateFormat = value; } }
        private string _DateFormat;

        /// <summary>numberFormat</summary>
        [JsonField("numberFormat")]
        public string NumberFormat { get { return _NumberFormat; } set { _NumberFormat = value; } }
        private string _NumberFormat;

        /// <summary>lineSpacing</summary>
        [JsonField("lineSpacing")]
        public double? LineSpacing { get { return _LineSpacing; } set { _LineSpacing = value; } }
        private double? _LineSpacing;

        /// <summary>portalMaxOpenBanks</summary>
        [JsonField("portalMaxOpenBanks")]
        public int? PortalMaxOpenBanks { get { return _PortalMaxOpenBanks; } set { _PortalMaxOpenBanks = value; } }
        private int? _PortalMaxOpenBanks;

        /// <summary>Selected template ID, empty for the standard letter, or null when the manager cannot choose.</summary>
        [JsonField("activationCodePdfTemplate")]
        public string ActivationCodePdfTemplate { get { return _ActivationCodePdfTemplate; } set { _ActivationCodePdfTemplate = value; } }
        private string _ActivationCodePdfTemplate;

    }

    /// <summary>A stable numeric tab identity and its enum-derived name.</summary>
    public sealed class PersonalManagerTab
    {
        /// <summary>id</summary>
        [JsonField("id")]
        public int? Id { get { return _Id; } set { _Id = value; } }
        private int? _Id;

        /// <summary>name</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

    }

    /// <summary>Own tab selection and the finite enum catalog. CanEdit requires an explicit site-wide KID grant.</summary>
    public sealed class PersonalManagerTabs
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>tabs</summary>
        [JsonField("tabs")]
        public PersonalManagerTab[] Tabs { get { return _Tabs; } set { _Tabs = value; } }
        private PersonalManagerTab[] _Tabs;

        /// <summary>availableTabs</summary>
        [JsonField("availableTabs")]
        public PersonalManagerTab[] AvailableTabs { get { return _AvailableTabs; } set { _AvailableTabs = value; } }
        private PersonalManagerTab[] _AvailableTabs;

        /// <summary>revision</summary>
        [JsonField("revision")]
        public string Revision { get { return _Revision; } set { _Revision = value; } }
        private string _Revision;

        /// <summary>canEdit</summary>
        [JsonField("canEdit")]
        public bool? CanEdit { get { return _CanEdit; } set { _CanEdit = value; } }
        private bool? _CanEdit;

    }

    /// <summary>Reauthentication and matching new password entries.</summary>
    public sealed class PersonalPasswordRequest
    {
        /// <summary>currentPassword</summary>
        [JsonField("currentPassword")]
        public string CurrentPassword { get { return _CurrentPassword; } set { _CurrentPassword = value; } }
        private string _CurrentPassword;

        /// <summary>password</summary>
        [JsonField("password")]
        public string Password { get { return _Password; } set { _Password = value; } }
        private string _Password;

        /// <summary>confirmPassword</summary>
        [JsonField("confirmPassword")]
        public string ConfirmPassword { get { return _ConfirmPassword; } set { _ConfirmPassword = value; } }
        private string _ConfirmPassword;

        /// <summary>language</summary>
        [JsonField("language")]
        public string Language { get { return _Language; } set { _Language = value; } }
        private string _Language;

    }

    /// <summary>One personal preference with the last acknowledged profile revision.</summary>
    public sealed class PersonalProfileRequest
    {
        /// <summary>revision</summary>
        [JsonField("revision")]
        public string Revision { get { return _Revision; } set { _Revision = value; } }
        private string _Revision;

        /// <summary>value</summary>
        [JsonField("value")]
        public object Value { get { return _Value; } set { _Value = value; } }
        private object _Value;

    }

    /// <summary>One own-tab toggle; the authenticated session is the sole target.</summary>
    public sealed class PersonalTabRequest
    {
        /// <summary>revision</summary>
        [JsonField("revision")]
        public string Revision { get { return _Revision; } set { _Revision = value; } }
        private string _Revision;

        /// <summary>enabled</summary>
        [JsonField("enabled")]
        public bool? Enabled { get { return _Enabled; } set { _Enabled = value; } }
        private bool? _Enabled;

    }

    /// <summary>Add a display to the authenticated manager's own layout list; grants no device or resource access.</summary>
    public sealed class PersonalWallboardRequest
    {
        /// <summary>displayId</summary>
        [JsonField("displayId")]
        public string DisplayId { get { return _DisplayId; } set { _DisplayId = value; } }
        private string _DisplayId;

        /// <summary>targetDisplayId</summary>
        [JsonField("targetDisplayId")]
        public string TargetDisplayId { get { return _TargetDisplayId; } set { _TargetDisplayId = value; } }
        private string _TargetDisplayId;

    }

    /// <summary>Own layout collection and opaque optimistic concurrency revision.</summary>
    public sealed class PersonalWallboardsResponse
    {
        /// <summary>wallboards</summary>
        [JsonField("wallboards")]
        public Wallboard[] Wallboards { get { return _Wallboards; } set { _Wallboards = value; } }
        private Wallboard[] _Wallboards;

        /// <summary>revision</summary>
        [JsonField("revision")]
        public string Revision { get { return _Revision; } set { _Revision = value; } }
        private string _Revision;

        /// <summary>storageUsedCharacters</summary>
        [JsonField("storageUsedCharacters")]
        public int? StorageUsedCharacters { get { return _StorageUsedCharacters; } set { _StorageUsedCharacters = value; } }
        private int? _StorageUsedCharacters;

        /// <summary>storageLimitCharacters</summary>
        [JsonField("storageLimitCharacters")]
        public int? StorageLimitCharacters { get { return _StorageLimitCharacters; } set { _StorageLimitCharacters = value; } }
        private int? _StorageLimitCharacters;

        /// <summary>portalWallboard</summary>
        [JsonField("portalWallboard")]
        public Wallboard PortalWallboard { get { return _PortalWallboard; } set { _PortalWallboard = value; } }
        private Wallboard _PortalWallboard;

        /// <summary>portalStorageUsedCharacters</summary>
        [JsonField("portalStorageUsedCharacters")]
        public int? PortalStorageUsedCharacters { get { return _PortalStorageUsedCharacters; } set { _PortalStorageUsedCharacters = value; } }
        private int? _PortalStorageUsedCharacters;

        /// <summary>portalStorageLimitCharacters</summary>
        [JsonField("portalStorageLimitCharacters")]
        public int? PortalStorageLimitCharacters { get { return _PortalStorageLimitCharacters; } set { _PortalStorageLimitCharacters = value; } }
        private int? _PortalStorageLimitCharacters;

        /// <summary>dateFormat</summary>
        [JsonField("dateFormat")]
        public string DateFormat { get { return _DateFormat; } set { _DateFormat = value; } }
        private string _DateFormat;

    }

    /// <summary>Current playback queue without exposing media paths.</summary>
    public sealed class PlexQueueResponse
    {
        /// <summary>Canonical reference requested by the caller.</summary>
        [JsonField("reference")]
        public string Reference { get { return _Reference; } set { _Reference = value; } }
        private string _Reference;

        /// <summary>Current video or playlist title.</summary>
        [JsonField("title")]
        public string Title { get { return _Title; } set { _Title = value; } }
        private string _Title;

        /// <summary>Current number of items, zero for an empty playlist.</summary>
        [JsonField("count")]
        public int? Count { get { return _Count; } set { _Count = value; } }
        private int? _Count;

    }

    /// <summary>A selectable private Plex item; contains no media URL or credential.</summary>
    public sealed class PlexSearchItem
    {
        /// <summary>Canonical machine/v-or-p/numeric-ID reference.</summary>
        [JsonField("reference")]
        public string Reference { get { return _Reference; } set { _Reference = value; } }
        private string _Reference;

        /// <summary>Plex title, at most 240 characters.</summary>
        [JsonField("title")]
        public string Title { get { return _Title; } set { _Title = value; } }
        private string _Title;

        /// <summary>video or playlist.</summary>
        [JsonField("kind")]
        public string Kind { get { return _Kind; } set { _Kind = value; } }
        private string _Kind;

    }

    /// <summary>At most thirty items from the caller's explicitly configured server.</summary>
    public sealed class PlexSearchResponse
    {
        /// <summary>Deduplicated selectable items.</summary>
        [JsonField("items")]
        public PlexSearchItem[] Items { get { return _Items; } set { _Items = value; } }
        private PlexSearchItem[] _Items;

    }

    /// <summary>An opaque ticket bound to the same authenticated manager/screen and selected layout.</summary>
    public sealed class PlexStartResponse
    {
        /// <summary>Append to the stream route; never contains a Plex credential.</summary>
        [JsonField("ticket")]
        public string Ticket { get { return _Ticket; } set { _Ticket = value; } }
        private string _Ticket;

    }

    /// <summary>One authorized personal Portal layout and its presentation and playback revision.</summary>
    public sealed class PortalWallboardViewResponse
    {
        /// <summary>portalWallboard</summary>
        [JsonField("portalWallboard")]
        public Wallboard PortalWallboard { get { return _PortalWallboard; } set { _PortalWallboard = value; } }
        private Wallboard _PortalWallboard;

        /// <summary>revision</summary>
        [JsonField("revision")]
        public string Revision { get { return _Revision; } set { _Revision = value; } }
        private string _Revision;

        /// <summary>dateFormat</summary>
        [JsonField("dateFormat")]
        public string DateFormat { get { return _DateFormat; } set { _DateFormat = value; } }
        private string _DateFormat;

    }

    /// <summary>ProblemDetails</summary>
    public sealed class ProblemDetails
    {
        /// <summary>type</summary>
        [JsonField("type")]
        public string Type { get { return _Type; } set { _Type = value; } }
        private string _Type;

        /// <summary>title</summary>
        [JsonField("title")]
        public string Title { get { return _Title; } set { _Title = value; } }
        private string _Title;

        /// <summary>status</summary>
        [JsonField("status")]
        public int? Status { get { return _Status; } set { _Status = value; } }
        private int? _Status;

        /// <summary>detail</summary>
        [JsonField("detail")]
        public string Detail { get { return _Detail; } set { _Detail = value; } }
        private string _Detail;

        /// <summary>instance</summary>
        [JsonField("instance")]
        public string Instance { get { return _Instance; } set { _Instance = value; } }
        private string _Instance;

    }

    /// <summary>The separately revisioned tenant-wide wallboard stored for user zero.</summary>
    public sealed class PublicWallboardEditorResponse
    {
        /// <summary>wallboard</summary>
        [JsonField("wallboard")]
        public Wallboard Wallboard { get { return _Wallboard; } set { _Wallboard = value; } }
        private Wallboard _Wallboard;

        /// <summary>Opaque revision.</summary>
        [JsonField("revision")]
        public string Revision { get { return _Revision; } set { _Revision = value; } }
        private string _Revision;

        /// <summary>Stored characters.</summary>
        [JsonField("storageUsedCharacters")]
        public int? StorageUsedCharacters { get { return _StorageUsedCharacters; } set { _StorageUsedCharacters = value; } }
        private int? _StorageUsedCharacters;

        /// <summary>Maximum characters.</summary>
        [JsonField("storageLimitCharacters")]
        public int? StorageLimitCharacters { get { return _StorageLimitCharacters; } set { _StorageLimitCharacters = value; } }
        private int? _StorageLimitCharacters;

    }

    /// <summary>RedeemWallboardPairing</summary>
    public sealed class RedeemWallboardPairing
    {
        /// <summary>deviceCode</summary>
        [JsonField("deviceCode")]
        public string DeviceCode { get { return _DeviceCode; } set { _DeviceCode = value; } }
        private string _DeviceCode;

    }

    /// <summary>The selected bank's most recent saved import preview.</summary>
    public sealed class ResidentImportArchiveDraft
    {
        /// <summary>savedAt ISO 8601 text, sent unchanged.</summary>
        [JsonField("savedAt")]
        public string SavedAt { get { return _SavedAt; } set { _SavedAt = value; } }
        private string _SavedAt;

        /// <summary>source</summary>
        [JsonField("source")]
        public ResidentImportArchiveSource Source { get { return _Source; } set { _Source = value; } }
        private ResidentImportArchiveSource _Source;

    }

    /// <summary>A resident list with sensitive columns removed, in its original column order.</summary>
    public sealed class ResidentImportArchiveSource
    {
        /// <summary>text</summary>
        [JsonField("text")]
        public string Text { get { return _Text; } set { _Text = value; } }
        private string _Text;

        /// <summary>mapping</summary>
        [JsonField("mapping")]
        public string[] Mapping { get { return _Mapping; } set { _Mapping = value; } }
        private string[] _Mapping;

        /// <summary>hasHeader</summary>
        [JsonField("hasHeader")]
        public bool? HasHeader { get { return _HasHeader; } set { _HasHeader = value; } }
        private bool? _HasHeader;

    }

    /// <summary>ResidentImportChange</summary>
    public sealed class ResidentImportChange
    {
        /// <summary>field</summary>
        [JsonField("field")]
        public string Field { get { return _Field; } set { _Field = value; } }
        private string _Field;

        /// <summary>before</summary>
        [JsonField("before")]
        public string Before { get { return _Before; } set { _Before = value; } }
        private string _Before;

        /// <summary>after</summary>
        [JsonField("after")]
        public string After { get { return _After; } set { _After = value; } }
        private string _After;

    }

    /// <summary>ResidentImportHistoryPage</summary>
    public sealed class ResidentImportHistoryPage
    {
        /// <summary>items</summary>
        [JsonField("items")]
        public ArchiveEntry[] Items { get { return _Items; } set { _Items = value; } }
        private ArchiveEntry[] _Items;

        /// <summary>nextBefore</summary>
        [JsonField("nextBefore")]
        public string NextBefore { get { return _NextBefore; } set { _NextBefore = value; } }
        private string _NextBefore;

    }

    /// <summary>ResidentImportHistorySource</summary>
    public sealed class ResidentImportHistorySource
    {
        /// <summary>id</summary>
        [JsonField("id")]
        public string Id { get { return _Id; } set { _Id = value; } }
        private string _Id;

        /// <summary>committedAt ISO 8601 text, sent unchanged.</summary>
        [JsonField("committedAt")]
        public string CommittedAt { get { return _CommittedAt; } set { _CommittedAt = value; } }
        private string _CommittedAt;

        /// <summary>createCount</summary>
        [JsonField("createCount")]
        public int? CreateCount { get { return _CreateCount; } set { _CreateCount = value; } }
        private int? _CreateCount;

        /// <summary>updateCount</summary>
        [JsonField("updateCount")]
        public int? UpdateCount { get { return _UpdateCount; } set { _UpdateCount = value; } }
        private int? _UpdateCount;

        /// <summary>unchangedCount</summary>
        [JsonField("unchangedCount")]
        public int? UnchangedCount { get { return _UnchangedCount; } set { _UnchangedCount = value; } }
        private int? _UnchangedCount;

        /// <summary>source</summary>
        [JsonField("source")]
        public ResidentImportArchiveSource Source { get { return _Source; } set { _Source = value; } }
        private ResidentImportArchiveSource _Source;

    }

    /// <summary>ResidentImportLocationIcon</summary>
    public sealed class ResidentImportLocationIcon
    {
        /// <summary>name</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

        /// <summary>iconKid</summary>
        [JsonField("iconKid")]
        public string IconKid { get { return _IconKid; } set { _IconKid = value; } }
        private string _IconKid;

        /// <summary>darkIconKid</summary>
        [JsonField("darkIconKid")]
        public string DarkIconKid { get { return _DarkIconKid; } set { _DarkIconKid = value; } }
        private string _DarkIconKid;

        /// <summary>state</summary>
        [JsonField("state")]
        public string State { get { return _State; } set { _State = value; } }
        private string _State;

    }

    /// <summary>ResidentImportPreviewRow</summary>
    public sealed class ResidentImportPreviewRow
    {
        /// <summary>line</summary>
        [JsonField("line")]
        public int? Line { get { return _Line; } set { _Line = value; } }
        private int? _Line;

        /// <summary>number</summary>
        [JsonField("number")]
        public string Number { get { return _Number; } set { _Number = value; } }
        private string _Number;

        /// <summary>action</summary>
        [JsonField("action")]
        public string Action { get { return _Action; } set { _Action = value; } }
        private string _Action;

        /// <summary>code</summary>
        [JsonField("code")]
        public string Code { get { return _Code; } set { _Code = value; } }
        private string _Code;

        /// <summary>changes</summary>
        [JsonField("changes")]
        public ResidentImportChange[] Changes { get { return _Changes; } set { _Changes = value; } }
        private ResidentImportChange[] _Changes;

        /// <summary>locationIcons</summary>
        [JsonField("locationIcons")]
        public ResidentImportLocationIcon[] LocationIcons { get { return _LocationIcons; } set { _LocationIcons = value; } }
        private ResidentImportLocationIcon[] _LocationIcons;

        /// <summary>removedLocationIcons</summary>
        [JsonField("removedLocationIcons")]
        public ResidentImportLocationIcon[] RemovedLocationIcons { get { return _RemovedLocationIcons; } set { _RemovedLocationIcons = value; } }
        private ResidentImportLocationIcon[] _RemovedLocationIcons;

    }

    /// <summary>Normalized resident rows. A commit must contain the same rows and the token from the preview.</summary>
    public sealed class ResidentImportRequest
    {
        /// <summary>rows</summary>
        [JsonField("rows")]
        public ResidentImportRow[] Rows { get { return _Rows; } set { _Rows = value; } }
        private ResidentImportRow[] _Rows;

        /// <summary>previewToken</summary>
        [JsonField("previewToken")]
        public string PreviewToken { get { return _PreviewToken; } set { _PreviewToken = value; } }
        private string _PreviewToken;

        /// <summary>source</summary>
        [JsonField("source")]
        public ResidentImportArchiveSource Source { get { return _Source; } set { _Source = value; } }
        private ResidentImportArchiveSource _Source;

    }

    /// <summary>ResidentImportResult</summary>
    public sealed class ResidentImportResult
    {
        /// <summary>rows</summary>
        [JsonField("rows")]
        public ResidentImportPreviewRow[] Rows { get { return _Rows; } set { _Rows = value; } }
        private ResidentImportPreviewRow[] _Rows;

        /// <summary>createCount</summary>
        [JsonField("createCount")]
        public int? CreateCount { get { return _CreateCount; } set { _CreateCount = value; } }
        private int? _CreateCount;

        /// <summary>updateCount</summary>
        [JsonField("updateCount")]
        public int? UpdateCount { get { return _UpdateCount; } set { _UpdateCount = value; } }
        private int? _UpdateCount;

        /// <summary>unchangedCount</summary>
        [JsonField("unchangedCount")]
        public int? UnchangedCount { get { return _UnchangedCount; } set { _UnchangedCount = value; } }
        private int? _UnchangedCount;

        /// <summary>errorCount</summary>
        [JsonField("errorCount")]
        public int? ErrorCount { get { return _ErrorCount; } set { _ErrorCount = value; } }
        private int? _ErrorCount;

        /// <summary>previewToken</summary>
        [JsonField("previewToken")]
        public string PreviewToken { get { return _PreviewToken; } set { _PreviewToken = value; } }
        private string _PreviewToken;

        /// <summary>archiveStatus</summary>
        [JsonField("archiveStatus")]
        public string ArchiveStatus { get { return _ArchiveStatus; } set { _ArchiveStatus = value; } }
        private string _ArchiveStatus;

    }

    /// <summary>ResidentImportRow</summary>
    public sealed class ResidentImportRow
    {
        /// <summary>line</summary>
        [JsonField("line")]
        public int? Line { get { return _Line; } set { _Line = value; } }
        private int? _Line;

        /// <summary>number</summary>
        [JsonField("number")]
        public string Number { get { return _Number; } set { _Number = value; } }
        private string _Number;

        /// <summary>fields</summary>
        [JsonField("fields")]
        public Dictionary<string, string> Fields { get { return _Fields; } set { _Fields = value; } }
        private Dictionary<string, string> _Fields;

    }

    /// <summary>ResidentNumberFormatPart</summary>
    public sealed class ResidentNumberFormatPart
    {
        /// <summary>length</summary>
        [JsonField("length")]
        public int? Length { get { return _Length; } set { _Length = value; } }
        private int? _Length;

        /// <summary>minimum</summary>
        [JsonField("minimum")]
        public string Minimum { get { return _Minimum; } set { _Minimum = value; } }
        private string _Minimum;

        /// <summary>maximum</summary>
        [JsonField("maximum")]
        public string Maximum { get { return _Maximum; } set { _Maximum = value; } }
        private string _Maximum;

        /// <summary>step</summary>
        [JsonField("step")]
        public int? Step { get { return _Step; } set { _Step = value; } }
        private int? _Step;

    }

    /// <summary>Visible resident whose stored number matches neither configured format.</summary>
    public sealed class ResidentNumberMismatch
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>number</summary>
        [JsonField("number")]
        public string Number { get { return _Number; } set { _Number = value; } }
        private string _Number;

        /// <summary>name</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

    }

    /// <summary>Up to 50 non-deleted residents in number order and the matching format revision.</summary>
    public sealed class ResidentNumberMismatchPage
    {
        /// <summary>revision</summary>
        [JsonField("revision")]
        public string Revision { get { return _Revision; } set { _Revision = value; } }
        private string _Revision;

        /// <summary>total</summary>
        [JsonField("total")]
        public int? Total { get { return _Total; } set { _Total = value; } }
        private int? _Total;

        /// <summary>items</summary>
        [JsonField("items")]
        public ResidentNumberMismatch[] Items { get { return _Items; } set { _Items = value; } }
        private ResidentNumberMismatch[] _Items;

    }

    /// <summary>ResourceNote</summary>
    public sealed class ResourceNote
    {
        /// <summary>ms2000</summary>
        [JsonField("ms2000")]
        public long? Ms2000 { get { return _Ms2000; } set { _Ms2000 = value; } }
        private long? _Ms2000;

        /// <summary>author</summary>
        [JsonField("author")]
        public string Author { get { return _Author; } set { _Author = value; } }
        private string _Author;

        /// <summary>text</summary>
        [JsonField("text")]
        public string Text { get { return _Text; } set { _Text = value; } }
        private string _Text;

        /// <summary>authorIconKid</summary>
        [JsonField("authorIconKid")]
        public string AuthorIconKid { get { return _AuthorIconKid; } set { _AuthorIconKid = value; } }
        private string _AuthorIconKid;

        /// <summary>media</summary>
        [JsonField("media")]
        public string Media { get { return _Media; } set { _Media = value; } }
        private string _Media;

        /// <summary>noteId</summary>
        [JsonField("noteId")]
        public int? NoteId { get { return _NoteId; } set { _NoteId = value; } }
        private int? _NoteId;

        /// <summary>canEdit</summary>
        [JsonField("canEdit")]
        public bool? CanEdit { get { return _CanEdit; } set { _CanEdit = value; } }
        private bool? _CanEdit;

        /// <summary>files</summary>
        [JsonField("files")]
        public string[] Files { get { return _Files; } set { _Files = value; } }
        private string[] _Files;

        /// <summary>scopeName</summary>
        [JsonField("scopeName")]
        public string ScopeName { get { return _ScopeName; } set { _ScopeName = value; } }
        private string _ScopeName;

        /// <summary>scopeKid</summary>
        [JsonField("scopeKid")]
        public string ScopeKid { get { return _ScopeKid; } set { _ScopeKid = value; } }
        private string _ScopeKid;

    }

    /// <summary>ResourceNotesPage</summary>
    public sealed class ResourceNotesPage
    {
        /// <summary>items</summary>
        [JsonField("items")]
        public ResourceNote[] Items { get { return _Items; } set { _Items = value; } }
        private ResourceNote[] _Items;

        /// <summary>nextBefore</summary>
        [JsonField("nextBefore")]
        public long? NextBefore { get { return _NextBefore; } set { _NextBefore = value; } }
        private long? _NextBefore;

        /// <summary>canWrite</summary>
        [JsonField("canWrite")]
        public bool? CanWrite { get { return _CanWrite; } set { _CanWrite = value; } }
        private bool? _CanWrite;

        /// <summary>canAttach</summary>
        [JsonField("canAttach")]
        public bool? CanAttach { get { return _CanAttach; } set { _CanAttach = value; } }
        private bool? _CanAttach;

        /// <summary>nextLocation</summary>
        [JsonField("nextLocation")]
        public int? NextLocation { get { return _NextLocation; } set { _NextLocation = value; } }
        private int? _NextLocation;

        /// <summary>nextUnit</summary>
        [JsonField("nextUnit")]
        public int? NextUnit { get { return _NextUnit; } set { _NextUnit = value; } }
        private int? _NextUnit;

    }

    /// <summary>Catalog groups and current settings for a single authorized bank or location.</summary>
    public sealed class ResourceSettingsResponse
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>location</summary>
        [JsonField("location")]
        public BankLocationResponse Location { get { return _Location; } set { _Location = value; } }
        private BankLocationResponse _Location;

        /// <summary>groups</summary>
        [JsonField("groups")]
        public string[] Groups { get { return _Groups; } set { _Groups = value; } }
        private string[] _Groups;

        /// <summary>group</summary>
        [JsonField("group")]
        public string Group { get { return _Group; } set { _Group = value; } }
        private string _Group;

        /// <summary>items</summary>
        [JsonField("items")]
        public UnitGroupFieldResponse[] Items { get { return _Items; } set { _Items = value; } }
        private UnitGroupFieldResponse[] _Items;

    }

    /// <summary>ResumeWallboardSession</summary>
    public sealed class ResumeWallboardSession
    {
        /// <summary>challenge</summary>
        [JsonField("challenge")]
        public string Challenge { get { return _Challenge; } set { _Challenge = value; } }
        private string _Challenge;

        /// <summary>signature</summary>
        [JsonField("signature")]
        public string Signature { get { return _Signature; } set { _Signature = value; } }
        private string _Signature;

    }

    /// <summary>Replaces own layouts only when the current revision matches; no automatic retries.</summary>
    public sealed class SavePersonalWallboardsRequest
    {
        /// <summary>revision</summary>
        [JsonField("revision")]
        public string Revision { get { return _Revision; } set { _Revision = value; } }
        private string _Revision;

        /// <summary>wallboards</summary>
        [JsonField("wallboards")]
        public object Wallboards { get { return _Wallboards; } set { _Wallboards = value; } }
        private object _Wallboards;

        /// <summary>portalWallboard</summary>
        [JsonField("portalWallboard")]
        public object PortalWallboard { get { return _PortalWallboard; } set { _PortalWallboard = value; } }
        private object _PortalWallboard;

    }

    /// <summary>A revision-checked replacement of the public wallboard.</summary>
    public sealed class SavePublicWallboardRequest
    {
        /// <summary>The revision from the editor read.</summary>
        [JsonField("revision")]
        public string Revision { get { return _Revision; } set { _Revision = value; } }
        private string _Revision;

        /// <summary>The compact wallboard layout.</summary>
        [JsonField("wallboard")]
        public object Wallboard { get { return _Wallboard; } set { _Wallboard = value; } }
        private object _Wallboard;

    }

    /// <summary>Mixed-result shape; kind is an enum-derived type. Kid identifies the result; optional BankKid identifies a resident's parent bank.</summary>
    public sealed class SearchResult
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>kind</summary>
        [JsonField("kind")]
        public string Kind { get { return _Kind; } set { _Kind = value; } }
        private string _Kind;

        /// <summary>name</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

        /// <summary>zip</summary>
        [JsonField("zip")]
        public string Zip { get { return _Zip; } set { _Zip = value; } }
        private string _Zip;

        /// <summary>matchedSetting</summary>
        [JsonField("matchedSetting")]
        public string MatchedSetting { get { return _MatchedSetting; } set { _MatchedSetting = value; } }
        private string _MatchedSetting;

        /// <summary>matchedValue</summary>
        [JsonField("matchedValue")]
        public string MatchedValue { get { return _MatchedValue; } set { _MatchedValue = value; } }
        private string _MatchedValue;

        /// <summary>isContext</summary>
        [JsonField("isContext")]
        public bool? IsContext { get { return _IsContext; } set { _IsContext = value; } }
        private bool? _IsContext;

        /// <summary>number</summary>
        [JsonField("number")]
        public string Number { get { return _Number; } set { _Number = value; } }
        private string _Number;

        /// <summary>Canonical parent bank KID for a resident result. This identity grants no bank access; names require authorized context results.</summary>
        [JsonField("bankKid")]
        public string BankKid { get { return _BankKid; } set { _BankKid = value; } }
        private string _BankKid;

        /// <summary>API-computed icon identity; use unchanged in the icon image URL.</summary>
        [JsonField("iconKid")]
        public string IconKid { get { return _IconKid; } set { _IconKid = value; } }
        private string _IconKid;

    }

    /// <summary>A bounded provider result; merge by canonical Kid.</summary>
    public sealed class SearchResults
    {
        /// <summary>items</summary>
        [JsonField("items")]
        public SearchResult[] Items { get { return _Items; } set { _Items = value; } }
        private SearchResult[] _Items;

        /// <summary>hasMore</summary>
        [JsonField("hasMore")]
        public bool? HasMore { get { return _HasMore; } set { _HasMore = value; } }
        private bool? _HasMore;

    }

    /// <summary>Rotate the service key only if the profile still matches the revision last read.</summary>
    public sealed class ServiceApiKeyRequest
    {
        /// <summary>expectedRevision</summary>
        [JsonField("expectedRevision")]
        public string ExpectedRevision { get { return _ExpectedRevision; } set { _ExpectedRevision = value; } }
        private string _ExpectedRevision;

    }

    /// <summary>ApiKey is returned only by the successful generation response. Do not log or persist this response. Details contains the committed hash and next profile revision, never another copy of the plaintext key.</summary>
    public sealed class ServiceApiKeyResponse
    {
        /// <summary>apiKey</summary>
        [JsonField("apiKey")]
        public string ApiKey { get { return _ApiKey; } set { _ApiKey = value; } }
        private string _ApiKey;

        /// <summary>details</summary>
        [JsonField("details")]
        public ServiceDetailsResponse Details { get { return _Details; } set { _Details = value; } }
        private ServiceDetailsResponse _Details;

    }

    /// <summary>ApiKeyHash is the hash stored in eSetting.ApiKeyHash (or an existing legacy Password-only service record) and is included only for callers with Service Write. The published JSON names are preserved; this is never a plaintext API key. CanEdit is only a display hint; every mutation independently reauthorizes.</summary>
    public sealed class ServiceDetailsResponse
    {
        /// <summary>service</summary>
        [JsonField("service")]
        public ServiceDirectoryItem Service { get { return _Service; } set { _Service = value; } }
        private ServiceDirectoryItem _Service;

        /// <summary>hasApiKeyHash</summary>
        [JsonField("hasApiKeyHash")]
        public bool? HasApiKeyHash { get { return _HasApiKeyHash; } set { _HasApiKeyHash = value; } }
        private bool? _HasApiKeyHash;

        /// <summary>apiKeyHash</summary>
        [JsonField("apiKeyHash")]
        public string ApiKeyHash { get { return _ApiKeyHash; } set { _ApiKeyHash = value; } }
        private string _ApiKeyHash;

        /// <summary>canEdit</summary>
        [JsonField("canEdit")]
        public bool? CanEdit { get { return _CanEdit; } set { _CanEdit = value; } }
        private bool? _CanEdit;

        /// <summary>profileRevision</summary>
        [JsonField("profileRevision")]
        public string ProfileRevision { get { return _ProfileRevision; } set { _ProfileRevision = value; } }
        private string _ProfileRevision;

        /// <summary>availableIcons</summary>
        [JsonField("availableIcons")]
        public string[] AvailableIcons { get { return _AvailableIcons; } set { _AvailableIcons = value; } }
        private string[] _AvailableIcons;

    }

    /// <summary>Canonical bank-zero, manager-shaped KID, eUserId.ToString() identity and tenant-specific Name/Icon.</summary>
    public sealed class ServiceDirectoryItem
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>identity</summary>
        [JsonField("identity")]
        public string Identity { get { return _Identity; } set { _Identity = value; } }
        private string _Identity;

        /// <summary>name</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

        /// <summary>Exact enum setting for the icon picker and Icon writes; use IconKid for images.</summary>
        [JsonField("iconName")]
        public string IconName { get { return _IconName; } set { _IconName = value; } }
        private string _IconName;

        /// <summary>API-computed icon identity; use unchanged in the icon image URL.</summary>
        [JsonField("iconKid")]
        public string IconKid { get { return _IconKid; } set { _IconKid = value; } }
        private string _IconKid;

    }

    /// <summary>The finite catalog of concrete service enum identities; never contains key hashes. NextCursor is always null.</summary>
    public sealed class ServiceDirectoryResponse
    {
        /// <summary>items</summary>
        [JsonField("items")]
        public ServiceDirectoryItem[] Items { get { return _Items; } set { _Items = value; } }
        private ServiceDirectoryItem[] _Items;

        /// <summary>nextCursor</summary>
        [JsonField("nextCursor")]
        public string NextCursor { get { return _NextCursor; } set { _NextCursor = value; } }
        private string _NextCursor;

    }

    /// <summary>Exact Name or Icon value plus the revision returned by GetService. Credentials cannot be edited manually.</summary>
    public sealed class ServiceProfileRequest
    {
        /// <summary>value</summary>
        [JsonField("value")]
        public string Value { get { return _Value; } set { _Value = value; } }
        private string _Value;

        /// <summary>expectedRevision</summary>
        [JsonField("expectedRevision")]
        public string ExpectedRevision { get { return _ExpectedRevision; } set { _ExpectedRevision = value; } }
        private string _ExpectedRevision;

    }

    /// <summary>One recognized coordinate provenance value and the current object revision.</summary>
    public sealed class SetObjectCoordinateProvenanceRequest
    {
        /// <summary>value</summary>
        [JsonField("value")]
        public int? Value { get { return _Value; } set { _Value = value; } }
        private int? _Value;

        /// <summary>expectedRevision</summary>
        [JsonField("expectedRevision")]
        public string ExpectedRevision { get { return _ExpectedRevision; } set { _ExpectedRevision = value; } }
        private string _ExpectedRevision;

    }

    /// <summary>Manual coordinates in integer millionths of degrees.</summary>
    public sealed class SetObjectCoordinatesRequest
    {
        /// <summary>latitude</summary>
        [JsonField("latitude")]
        public long? Latitude { get { return _Latitude; } set { _Latitude = value; } }
        private long? _Latitude;

        /// <summary>longitude</summary>
        [JsonField("longitude")]
        public long? Longitude { get { return _Longitude; } set { _Longitude = value; } }
        private long? _Longitude;

        /// <summary>expectedRevision</summary>
        [JsonField("expectedRevision")]
        public string ExpectedRevision { get { return _ExpectedRevision; } set { _ExpectedRevision = value; } }
        private string _ExpectedRevision;

    }

    /// <summary>Catalog group names by resource level and unit type.</summary>
    public sealed class SettingNavigationResponse
    {
        /// <summary>bank</summary>
        [JsonField("bank")]
        public string[] Bank { get { return _Bank; } set { _Bank = value; } }
        private string[] _Bank;

        /// <summary>location</summary>
        [JsonField("location")]
        public string[] Location { get { return _Location; } set { _Location = value; } }
        private string[] _Location;

        /// <summary>units</summary>
        [JsonField("units")]
        public Dictionary<string, string[]> Units { get { return _Units; } set { _Units = value; } }
        private Dictionary<string, string[]> _Units;

        /// <summary>unitStates</summary>
        [JsonField("unitStates")]
        public Dictionary<string, string[]> UnitStates { get { return _UnitStates; } set { _UnitStates = value; } }
        private Dictionary<string, string[]> _UnitStates;

        /// <summary>controller</summary>
        [JsonField("controller")]
        public string[] Controller { get { return _Controller; } set { _Controller = value; } }
        private string[] _Controller;

        /// <summary>controllerStates</summary>
        [JsonField("controllerStates")]
        public string[] ControllerStates { get { return _ControllerStates; } set { _ControllerStates = value; } }
        private string[] _ControllerStates;

    }

    /// <summary>Reconciled totals and supported formats for a closed settlement period.</summary>
    public sealed class SettlementDetailResponse
    {
        /// <summary>Canonical bank KID.</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>Period number; zero is provisional.</summary>
        [JsonField("period")]
        public int? Period { get { return _Period; } set { _Period = value; } }
        private int? _Period;

        /// <summary>Number of source entries before export exclusions.</summary>
        [JsonField("sourceEntries")]
        public int? SourceEntries { get { return _SourceEntries; } set { _SourceEntries = value; } }
        private int? _SourceEntries;

        /// <summary>Number after export exclusions.</summary>
        [JsonField("includedEntries")]
        public int? IncludedEntries { get { return _IncludedEntries; } set { _IncludedEntries = value; } }
        private int? _IncludedEntries;

        /// <summary>Totals separated by export group and currency.</summary>
        [JsonField("groups")]
        public SettlementGroupResponse[] Groups { get { return _Groups; } set { _Groups = value; } }
        private SettlementGroupResponse[] _Groups;

        /// <summary>Supported case-sensitive format identifiers.</summary>
        [JsonField("formats")]
        public string[] Formats { get { return _Formats; } set { _Formats = value; } }
        private string[] _Formats;

    }

    /// <summary>One export group in one currency; amounts keep their database sign.</summary>
    public sealed class SettlementGroupResponse
    {
        /// <summary>Stable export group identifier.</summary>
        [JsonField("group")]
        public string Group { get { return _Group; } set { _Group = value; } }
        private string _Group;

        /// <summary>Currency code.</summary>
        [JsonField("currency")]
        public string Currency { get { return _Currency; } set { _Currency = value; } }
        private string _Currency;

        /// <summary>Included entry count.</summary>
        [JsonField("entries")]
        public int? Entries { get { return _Entries; } set { _Entries = value; } }
        private int? _Entries;

        /// <summary>Signed sum in minor units.</summary>
        [JsonField("amountMinor")]
        public long? AmountMinor { get { return _AmountMinor; } set { _AmountMinor = value; } }
        private long? _AmountMinor;

    }

    /// <summary>Bank settlement metadata, independent of display language.</summary>
    public sealed class SettlementHistoryResponse
    {
        /// <summary>Canonical bank KID.</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>Next scheduled close in UTC; null when unknown. ISO 8601 text, sent unchanged.</summary>
        [JsonField("nextSettlement")]
        public string NextSettlement { get { return _NextSettlement; } set { _NextSettlement = value; } }
        private string _NextSettlement;

        /// <summary>Closed period metadata, newest first.</summary>
        [JsonField("periods")]
        public SettlementPeriodResponse[] Periods { get { return _Periods; } set { _Periods = value; } }
        private SettlementPeriodResponse[] _Periods;

        /// <summary>Pass as beforePeriod for older rows; null at the end.</summary>
        [JsonField("nextBeforePeriod")]
        public int? NextBeforePeriod { get { return _NextBeforePeriod; } set { _NextBeforePeriod = value; } }
        private int? _NextBeforePeriod;

    }

    /// <summary>Historical metadata from LogA; missing values are null.</summary>
    public sealed class SettlementPeriodResponse
    {
        /// <summary>Settlement period number; zero is never returned as a closed period.</summary>
        [JsonField("period")]
        public int? Period { get { return _Period; } set { _Period = value; } }
        private int? _Period;

        /// <summary>Period end in UTC. ISO 8601 text, sent unchanged.</summary>
        [JsonField("settlementDate")]
        public string SettlementDate { get { return _SettlementDate; } set { _SettlementDate = value; } }
        private string _SettlementDate;

        /// <summary>Recorded execution time in UTC. ISO 8601 text, sent unchanged.</summary>
        [JsonField("settlementRun")]
        public string SettlementRun { get { return _SettlementRun; } set { _SettlementRun = value; } }
        private string _SettlementRun;

        /// <summary>First recorded transaction time in UTC. ISO 8601 text, sent unchanged.</summary>
        [JsonField("firstTransaction")]
        public string FirstTransaction { get { return _FirstTransaction; } set { _FirstTransaction = value; } }
        private string _FirstTransaction;

        /// <summary>Last recorded transaction time in UTC. ISO 8601 text, sent unchanged.</summary>
        [JsonField("lastTransaction")]
        public string LastTransaction { get { return _LastTransaction; } set { _LastTransaction = value; } }
        private string _LastTransaction;

        /// <summary>Signed stored total in minor units, with no implied currency or export filtering.</summary>
        [JsonField("amountMinor")]
        public long? AmountMinor { get { return _AmountMinor; } set { _AmountMinor = value; } }
        private long? _AmountMinor;

        /// <summary>Stored transaction count.</summary>
        [JsonField("transactionCount")]
        public long? TransactionCount { get { return _TransactionCount; } set { _TransactionCount = value; } }
        private long? _TransactionCount;

    }

    /// <summary>StartWallboardPairing</summary>
    public sealed class StartWallboardPairing
    {
        /// <summary>displayId</summary>
        [JsonField("displayId")]
        public string DisplayId { get { return _DisplayId; } set { _DisplayId = value; } }
        private string _DisplayId;

        /// <summary>publicKey</summary>
        [JsonField("publicKey")]
        public string PublicKey { get { return _PublicKey; } set { _PublicKey = value; } }
        private string _PublicKey;

    }

    /// <summary>Five required camera setting names mapped to their values and expected revisions.</summary>
    public sealed class StreetViewRequest
    {
        /// <summary>fields</summary>
        [JsonField("fields")]
        public Dictionary<string, UnitSettingRequest> Fields { get { return _Fields; } set { _Fields = value; } }
        private Dictionary<string, UnitSettingRequest> _Fields;

    }

    /// <summary>Confirmed heading, pitch, zoom, camera latitude and camera longitude, in that order.</summary>
    public sealed class StreetViewResponse
    {
        /// <summary>items</summary>
        [JsonField("items")]
        public BankSettingResponse[] Items { get { return _Items; } set { _Items = value; } }
        private BankSettingResponse[] _Items;

    }

    /// <summary>One alert with canonical object KIDs and a UTC last-contact or out-of-order timestamp.</summary>
    public sealed class TenantStatusItem
    {
        /// <summary>kind</summary>
        [JsonField("kind")]
        public string Kind { get { return _Kind; } set { _Kind = value; } }
        private string _Kind;

        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>bankKid</summary>
        [JsonField("bankKid")]
        public string BankKid { get { return _BankKid; } set { _BankKid = value; } }
        private string _BankKid;

        /// <summary>locationKid</summary>
        [JsonField("locationKid")]
        public string LocationKid { get { return _LocationKid; } set { _LocationKid = value; } }
        private string _LocationKid;

        /// <summary>bankName</summary>
        [JsonField("bankName")]
        public string BankName { get { return _BankName; } set { _BankName = value; } }
        private string _BankName;

        /// <summary>locationName</summary>
        [JsonField("locationName")]
        public string LocationName { get { return _LocationName; } set { _LocationName = value; } }
        private string _LocationName;

        /// <summary>unitName</summary>
        [JsonField("unitName")]
        public string UnitName { get { return _UnitName; } set { _UnitName = value; } }
        private string _UnitName;

        /// <summary>computerName</summary>
        [JsonField("computerName")]
        public string ComputerName { get { return _ComputerName; } set { _ComputerName = value; } }
        private string _ComputerName;

        /// <summary>bankType</summary>
        [JsonField("bankType")]
        public string BankType { get { return _BankType; } set { _BankType = value; } }
        private string _BankType;

        /// <summary>unitType</summary>
        [JsonField("unitType")]
        public int? UnitType { get { return _UnitType; } set { _UnitType = value; } }
        private int? _UnitType;

        /// <summary>errorId</summary>
        [JsonField("errorId")]
        public int? ErrorId { get { return _ErrorId; } set { _ErrorId = value; } }
        private int? _ErrorId;

        /// <summary>timestampUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("timestampUtc")]
        public string TimestampUtc { get { return _TimestampUtc; } set { _TimestampUtc = value; } }
        private string _TimestampUtc;

        /// <summary>iconKid</summary>
        [JsonField("iconKid")]
        public string IconKid { get { return _IconKid; } set { _IconKid = value; } }
        private string _IconKid;

        /// <summary>API-computed bank icon; use unchanged in the selected icon set's image URL.</summary>
        [JsonField("bankIconKid")]
        public string BankIconKid { get { return _BankIconKid; } set { _BankIconKid = value; } }
        private string _BankIconKid;

        /// <summary>API-computed location icon including its location number in Kid.Text.</summary>
        [JsonField("locationIconKid")]
        public string LocationIconKid { get { return _LocationIconKid; } set { _LocationIconKid = value; } }
        private string _LocationIconKid;

    }

    /// <summary>One lazy-loaded page from a bounded, authorized status snapshot.</summary>
    public sealed class TenantStatusPageResponse
    {
        /// <summary>status</summary>
        [JsonField("status")]
        public TenantStatusResponse Status { get { return _Status; } set { _Status = value; } }
        private TenantStatusResponse _Status;

        /// <summary>offset</summary>
        [JsonField("offset")]
        public int? Offset { get { return _Offset; } set { _Offset = value; } }
        private int? _Offset;

        /// <summary>totalCount</summary>
        [JsonField("totalCount")]
        public int? TotalCount { get { return _TotalCount; } set { _TotalCount = value; } }
        private int? _TotalCount;

        /// <summary>previousCursor</summary>
        [JsonField("previousCursor")]
        public string PreviousCursor { get { return _PreviousCursor; } set { _PreviousCursor = value; } }
        private string _PreviousCursor;

        /// <summary>nextCursor</summary>
        [JsonField("nextCursor")]
        public string NextCursor { get { return _NextCursor; } set { _NextCursor = value; } }
        private string _NextCursor;

    }

    /// <summary>A bounded operational snapshot; failed sources are explicit, never reported as healthy.</summary>
    public sealed class TenantStatusResponse
    {
        /// <summary>measuredAtUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("measuredAtUtc")]
        public string MeasuredAtUtc { get { return _MeasuredAtUtc; } set { _MeasuredAtUtc = value; } }
        private string _MeasuredAtUtc;

        /// <summary>refreshAfterSeconds</summary>
        [JsonField("refreshAfterSeconds")]
        public int? RefreshAfterSeconds { get { return _RefreshAfterSeconds; } set { _RefreshAfterSeconds = value; } }
        private int? _RefreshAfterSeconds;

        /// <summary>sources</summary>
        [JsonField("sources")]
        public TenantStatusSourceResult[] Sources { get { return _Sources; } set { _Sources = value; } }
        private TenantStatusSourceResult[] _Sources;

        /// <summary>items</summary>
        [JsonField("items")]
        public TenantStatusItem[] Items { get { return _Items; } set { _Items = value; } }
        private TenantStatusItem[] _Items;

    }

    /// <summary>Outcome of one independently executed lookup. HasMore means the per-source limit was reached.</summary>
    public sealed class TenantStatusSourceResult
    {
        /// <summary>kind</summary>
        [JsonField("kind")]
        public string Kind { get { return _Kind; } set { _Kind = value; } }
        private string _Kind;

        /// <summary>count</summary>
        [JsonField("count")]
        public int? Count { get { return _Count; } set { _Count = value; } }
        private int? _Count;

        /// <summary>hasMore</summary>
        [JsonField("hasMore")]
        public bool? HasMore { get { return _HasMore; } set { _HasMore = value; } }
        private bool? _HasMore;

        /// <summary>errorCode</summary>
        [JsonField("errorCode")]
        public string ErrorCode { get { return _ErrorCode; } set { _ErrorCode = value; } }
        private string _ErrorCode;

    }

    /// <summary>One nondefault, nonzero data property returned by the installed Flex KID parser.</summary>
    public sealed class ToolKidField
    {
        /// <summary>Exact Kid property name, independent of display language.</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

        /// <summary>Exact invariant numeric value or decoded text; numbers remain strings to avoid JavaScript precision loss.</summary>
        [JsonField("value")]
        public string Value { get { return _Value; } set { _Value = value; } }
        private string _Value;

        /// <summary>The actual enum ToString() name, or null when the enum value has no name.</summary>
        [JsonField("enumName")]
        public string EnumName { get { return _EnumName; } set { _EnumName = value; } }
        private string _EnumName;

        /// <summary>Exact enum numeric value as a string; null for properties that are not enums.</summary>
        [JsonField("enumNumber")]
        public string EnumNumber { get { return _EnumNumber; } set { _EnumNumber = value; } }
        private string _EnumNumber;

        /// <summary>Zero-based original list position for Settings and Icons, otherwise null.</summary>
        [JsonField("index")]
        public int? Index { get { return _Index; } set { _Index = value; } }
        private int? _Index;

    }

    /// <summary>Input to the KID inspection tool. Parsing never resolves resources or grants access.</summary>
    public sealed class ToolKidInspectionRequest
    {
        /// <summary>A Flex KID in a representation accepted by the installed Kid parser, up to 2048 characters.</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

    }

    /// <summary>Parsed KID data only, without database lookups, inferred scope, or derived display identities.</summary>
    public sealed class ToolKidInspectionResponse
    {
        /// <summary>The installed parser's ToString() output.</summary>
        [JsonField("canonicalKid")]
        public string CanonicalKid { get { return _CanonicalKid; } set { _CanonicalKid = value; } }
        private string _CanonicalKid;

        /// <summary>Nondefault, nonzero properties, with all nonzero Settings and Icons preserved in their original order.</summary>
        [JsonField("fields")]
        public ToolKidField[] Fields { get { return _Fields; } set { _Fields = value; } }
        private ToolKidField[] _Fields;

        /// <summary>True when the installed parser reserialized the input differently, including ignored input or whitespace.</summary>
        [JsonField("normalized")]
        public bool? Normalized { get { return _Normalized; } set { _Normalized = value; } }
        private bool? _Normalized;

    }

    /// <summary>No recipient, tenant or message fields are accepted for a self-addressed test mail.</summary>
    public sealed class ToolTestMailRequest
    {
    }

    /// <summary>Confirms only that the fixed test message was queued.</summary>
    public sealed class ToolTestMailResponse
    {
        /// <summary>Effective recipient after applying the tenant’s recipient policy.</summary>
        [JsonField("recipient")]
        public string Recipient { get { return _Recipient; } set { _Recipient = value; } }
        private string _Recipient;

    }

    /// <summary>One possible offset for a local time repeated at the end of daylight saving time.</summary>
    public sealed class ToolTimeOffsetChoice
    {
        /// <summary>offset</summary>
        [JsonField("offset")]
        public string Offset { get { return _Offset; } set { _Offset = value; } }
        private string _Offset;

        /// <summary>utc</summary>
        [JsonField("utc")]
        public string Utc { get { return _Utc; } set { _Utc = value; } }
        private string _Utc;

    }

    /// <summary>Pure conversion input. Format is ms2000, mi2000, ss2000, utc or local; all numbers travel as strings.</summary>
    public sealed class ToolTimeRequest
    {
        /// <summary>format</summary>
        [JsonField("format")]
        public string Format { get { return _Format; } set { _Format = value; } }
        private string _Format;

        /// <summary>value</summary>
        [JsonField("value")]
        public string Value { get { return _Value; } set { _Value = value; } }
        private string _Value;

        /// <summary>timeZone</summary>
        [JsonField("timeZone")]
        public string TimeZone { get { return _TimeZone; } set { _TimeZone = value; } }
        private string _TimeZone;

        /// <summary>offset</summary>
        [JsonField("offset")]
        public string Offset { get { return _Offset; } set { _Offset = value; } }
        private string _Offset;

    }

    /// <summary>A validation outcome, or one instant expressed in all supported reversible formats.</summary>
    public sealed class ToolTimeResponse
    {
        /// <summary>success</summary>
        [JsonField("success")]
        public bool? Success { get { return _Success; } set { _Success = value; } }
        private bool? _Success;

        /// <summary>error</summary>
        [JsonField("error")]
        public string Error { get { return _Error; } set { _Error = value; } }
        private string _Error;

        /// <summary>result</summary>
        [JsonField("result")]
        public ToolTimeResult Result { get { return _Result; } set { _Result = value; } }
        private ToolTimeResult _Result;

        /// <summary>offsetChoices</summary>
        [JsonField("offsetChoices")]
        public ToolTimeOffsetChoice[] OffsetChoices { get { return _OffsetChoices; } set { _OffsetChoices = value; } }
        private ToolTimeOffsetChoice[] _OffsetChoices;

    }

    /// <summary>MS2000 preserves input milliseconds. Date input follows Kombine.Flex.Time's two-millisecond truncation; DateInputRounded reports any lost ticks. MI2000 and SS2000 are null outside their reversible Int32 range. MillisecondRemainder is the part lost by SS2000; SecondRemainder is the seconds lost by MI2000. Local is an offset-free ISO wall time in the explicitly supplied IANA TimeZone; Offset identifies the instant.</summary>
    public sealed class ToolTimeResult
    {
        /// <summary>ms2000</summary>
        [JsonField("ms2000")]
        public string Ms2000 { get { return _Ms2000; } set { _Ms2000 = value; } }
        private string _Ms2000;

        /// <summary>mi2000</summary>
        [JsonField("mi2000")]
        public string Mi2000 { get { return _Mi2000; } set { _Mi2000 = value; } }
        private string _Mi2000;

        /// <summary>ss2000</summary>
        [JsonField("ss2000")]
        public string Ss2000 { get { return _Ss2000; } set { _Ss2000 = value; } }
        private string _Ss2000;

        /// <summary>utc</summary>
        [JsonField("utc")]
        public string Utc { get { return _Utc; } set { _Utc = value; } }
        private string _Utc;

        /// <summary>local</summary>
        [JsonField("local")]
        public string Local { get { return _Local; } set { _Local = value; } }
        private string _Local;

        /// <summary>timeZone</summary>
        [JsonField("timeZone")]
        public string TimeZone { get { return _TimeZone; } set { _TimeZone = value; } }
        private string _TimeZone;

        /// <summary>offset</summary>
        [JsonField("offset")]
        public string Offset { get { return _Offset; } set { _Offset = value; } }
        private string _Offset;

        /// <summary>dateInputRounded</summary>
        [JsonField("dateInputRounded")]
        public bool? DateInputRounded { get { return _DateInputRounded; } set { _DateInputRounded = value; } }
        private bool? _DateInputRounded;

        /// <summary>millisecondRemainder</summary>
        [JsonField("millisecondRemainder")]
        public string MillisecondRemainder { get { return _MillisecondRemainder; } set { _MillisecondRemainder = value; } }
        private string _MillisecondRemainder;

        /// <summary>secondRemainder</summary>
        [JsonField("secondRemainder")]
        public string SecondRemainder { get { return _SecondRemainder; } set { _SecondRemainder = value; } }
        private string _SecondRemainder;

    }

    /// <summary>A tagged timestamp, sanitized machine metadata and bounded numeric values as strings.</summary>
    public sealed class UnitCycleInfoEntry
    {
        /// <summary>ms2000</summary>
        [JsonField("ms2000")]
        public long? Ms2000 { get { return _Ms2000; } set { _Ms2000 = value; } }
        private long? _Ms2000;

        /// <summary>unitType</summary>
        /// <summary>Wire values: None</summary>
        [JsonField("unitType")]
        public object UnitType { get { return _UnitType; } set { _UnitType = value; } }
        private object _UnitType;

        /// <summary>machineType</summary>
        /// <summary>Wire values: None</summary>
        [JsonField("machineType")]
        public object MachineType { get { return _MachineType; } set { _MachineType = value; } }
        private object _MachineType;

        /// <summary>machineProgramSet</summary>
        /// <summary>Wire values: None</summary>
        [JsonField("machineProgramSet")]
        public object MachineProgramSet { get { return _MachineProgramSet; } set { _MachineProgramSet = value; } }
        private object _MachineProgramSet;

        /// <summary>version</summary>
        /// <summary>Wire values: None</summary>
        [JsonField("version")]
        public object Version { get { return _Version; } set { _Version = value; } }
        private object _Version;

        /// <summary>values</summary>
        [JsonField("values")]
        public Dictionary<string, string> Values { get { return _Values; } set { _Values = value; } }
        private Dictionary<string, string> _Values;

        /// <summary>Recorded offsets mapped to the machine's original error codes.</summary>
        [JsonField("errors")]
        public Dictionary<string, string> Errors { get { return _Errors; } set { _Errors = value; } }
        private Dictionary<string, string> _Errors;

    }

    /// <summary>Sanitized CycleInfo samples belonging to one document.</summary>
    public sealed class UnitCycleInfoResponse
    {
        /// <summary>cycleKid</summary>
        [JsonField("cycleKid")]
        public string CycleKid { get { return _CycleKid; } set { _CycleKid = value; } }
        private string _CycleKid;

        /// <summary>unitKid</summary>
        [JsonField("unitKid")]
        public string UnitKid { get { return _UnitKid; } set { _UnitKid = value; } }
        private string _UnitKid;

        /// <summary>entries</summary>
        [JsonField("entries")]
        public UnitCycleInfoEntry[] Entries { get { return _Entries; } set { _Entries = value; } }
        private UnitCycleInfoEntry[] _Entries;

    }

    /// <summary>Authorized unit with the declared groups for its resolved type. No setting/state values or write permissions are returned.</summary>
    public sealed class UnitDetailsResponse
    {
        /// <summary>location</summary>
        [JsonField("location")]
        public BankLocationResponse Location { get { return _Location; } set { _Location = value; } }
        private BankLocationResponse _Location;

        /// <summary>unit</summary>
        [JsonField("unit")]
        public UnitOverviewResponse Unit { get { return _Unit; } set { _Unit = value; } }
        private UnitOverviewResponse _Unit;

        /// <summary>descriptorAvailable</summary>
        [JsonField("descriptorAvailable")]
        public bool? DescriptorAvailable { get { return _DescriptorAvailable; } set { _DescriptorAvailable = value; } }
        private bool? _DescriptorAvailable;

        /// <summary>settingGroups</summary>
        [JsonField("settingGroups")]
        public string[] SettingGroups { get { return _SettingGroups; } set { _SettingGroups = value; } }
        private string[] _SettingGroups;

        /// <summary>stateGroups</summary>
        [JsonField("stateGroups")]
        public string[] StateGroups { get { return _StateGroups; } set { _StateGroups = value; } }
        private string[] _StateGroups;

    }

    /// <summary>Unit and parent identities, display names/icons, activation/deletion state and requested unit columns.</summary>
    public sealed class UnitDirectoryItem
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>bankKid</summary>
        [JsonField("bankKid")]
        public string BankKid { get { return _BankKid; } set { _BankKid = value; } }
        private string _BankKid;

        /// <summary>locationKid</summary>
        [JsonField("locationKid")]
        public string LocationKid { get { return _LocationKid; } set { _LocationKid = value; } }
        private string _LocationKid;

        /// <summary>name</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

        /// <summary>iconKid</summary>
        [JsonField("iconKid")]
        public string IconKid { get { return _IconKid; } set { _IconKid = value; } }
        private string _IconKid;

        /// <summary>bankName</summary>
        [JsonField("bankName")]
        public string BankName { get { return _BankName; } set { _BankName = value; } }
        private string _BankName;

        /// <summary>bankIconKid</summary>
        [JsonField("bankIconKid")]
        public string BankIconKid { get { return _BankIconKid; } set { _BankIconKid = value; } }
        private string _BankIconKid;

        /// <summary>locationName</summary>
        [JsonField("locationName")]
        public string LocationName { get { return _LocationName; } set { _LocationName = value; } }
        private string _LocationName;

        /// <summary>locationIconKid</summary>
        [JsonField("locationIconKid")]
        public string LocationIconKid { get { return _LocationIconKid; } set { _LocationIconKid = value; } }
        private string _LocationIconKid;

        /// <summary>enabled</summary>
        [JsonField("enabled")]
        public bool? Enabled { get { return _Enabled; } set { _Enabled = value; } }
        private bool? _Enabled;

        /// <summary>deleted</summary>
        [JsonField("deleted")]
        public bool? Deleted { get { return _Deleted; } set { _Deleted = value; } }
        private bool? _Deleted;

        /// <summary>deletedAt ISO 8601 text, sent unchanged.</summary>
        [JsonField("deletedAt")]
        public string DeletedAt { get { return _DeletedAt; } set { _DeletedAt = value; } }
        private string _DeletedAt;

        /// <summary>unitType</summary>
        [JsonField("unitType")]
        public string UnitType { get { return _UnitType; } set { _UnitType = value; } }
        private string _UnitType;

        /// <summary>washDocId</summary>
        [JsonField("washDocId")]
        public string WashDocId { get { return _WashDocId; } set { _WashDocId = value; } }
        private string _WashDocId;

        /// <summary>outOfOrder</summary>
        [JsonField("outOfOrder")]
        public string OutOfOrder { get { return _OutOfOrder; } set { _OutOfOrder = value; } }
        private string _OutOfOrder;

        /// <summary>latitude</summary>
        [JsonField("latitude")]
        public double? Latitude { get { return _Latitude; } set { _Latitude = value; } }
        private double? _Latitude;

        /// <summary>longitude</summary>
        [JsonField("longitude")]
        public double? Longitude { get { return _Longitude; } set { _Longitude = value; } }
        private double? _Longitude;

        /// <summary>Stored eSetting.MashineType text, only when machineType is selected; null if not selected or absent.</summary>
        [JsonField("machineType")]
        public string MachineType { get { return _MachineType; } set { _MachineType = value; } }
        private string _MachineType;

        /// <summary>Stored eSetting.MashineProgramSet text, only when machineProgramSet is selected; null if not selected or absent.</summary>
        [JsonField("machineProgramSet")]
        public string MachineProgramSet { get { return _MachineProgramSet; } set { _MachineProgramSet = value; } }
        private string _MachineProgramSet;

        /// <summary>Stored eSetting.CurrentVersion text; omitted when absent or unselected.</summary>
        [JsonField("currentVersion")]
        public string CurrentVersion { get { return _CurrentVersion; } set { _CurrentVersion = value; } }
        private string _CurrentVersion;

        /// <summary>Last stored eState.ErrorUnit JSON text; null unless selected, empty when absent. May describe a historical fault.</summary>
        [JsonField("errorUnit")]
        public string ErrorUnit { get { return _ErrorUnit; } set { _ErrorUnit = value; } }
        private string _ErrorUnit;

        /// <summary>Stored AutoOutOfOrder JSON when autoOutOfOrderOnly is true; otherwise null.</summary>
        [JsonField("autoOutOfOrder")]
        public string AutoOutOfOrder { get { return _AutoOutOfOrder; } set { _AutoOutOfOrder = value; } }
        private string _AutoOutOfOrder;

        /// <summary>Requested terminal eState.VersionMinor as decoded text; null unless selected, empty when absent.</summary>
        [JsonField("versionMinor")]
        public string VersionMinor { get { return _VersionMinor; } set { _VersionMinor = value; } }
        private string _VersionMinor;

        /// <summary>Requested terminal eState.BootReason as decoded text; null unless selected, empty when absent.</summary>
        [JsonField("bootReason")]
        public string BootReason { get { return _BootReason; } set { _BootReason = value; } }
        private string _BootReason;

        /// <summary>Requested terminal eSetting.Booted as decoded text; null unless selected, empty when absent.</summary>
        [JsonField("booted")]
        public string Booted { get { return _Booted; } set { _Booted = value; } }
        private string _Booted;

        /// <summary>Requested terminal eState.Firmware as decoded text; null unless selected, empty when absent.</summary>
        [JsonField("firmware")]
        public string Firmware { get { return _Firmware; } set { _Firmware = value; } }
        private string _Firmware;

        /// <summary>Requested terminal eState.StorageCardSerialNumber as decoded text; null unless selected, empty when absent.</summary>
        [JsonField("storageCardSerialNumber")]
        public string StorageCardSerialNumber { get { return _StorageCardSerialNumber; } set { _StorageCardSerialNumber = value; } }
        private string _StorageCardSerialNumber;

        /// <summary>Requested terminal eState.Page as decoded text; null unless selected, empty when absent.</summary>
        [JsonField("page")]
        public string Page { get { return _Page; } set { _Page = value; } }
        private string _Page;

        /// <summary>Requested terminal eState.BackLight as decoded text; null unless selected, empty when absent.</summary>
        [JsonField("backLight")]
        public string BackLight { get { return _BackLight; } set { _BackLight = value; } }
        private string _BackLight;

        /// <summary>The terminal's last recorded contact in UTC when selected for the exact location. ISO 8601 text, sent unchanged.</summary>
        [JsonField("lastContactAt")]
        public string LastContactAt { get { return _LastContactAt; } set { _LastContactAt = value; } }
        private string _LastContactAt;

        /// <summary>terminal</summary>
        [JsonField("terminal")]
        public UnitTerminalResponse Terminal { get { return _Terminal; } set { _Terminal = value; } }
        private UnitTerminalResponse _Terminal;

        /// <summary>progress</summary>
        [JsonField("progress")]
        public UnitProgressResponse Progress { get { return _Progress; } set { _Progress = value; } }
        private UnitProgressResponse _Progress;

    }

    /// <summary>A scoped Units1 or Terminals1 page. Identifiers are canonical KIDs; map coordinates belong to the parent location.</summary>
    public sealed class UnitDirectoryResponse
    {
        /// <summary>items</summary>
        [JsonField("items")]
        public UnitDirectoryItem[] Items { get { return _Items; } set { _Items = value; } }
        private UnitDirectoryItem[] _Items;

        /// <summary>nextCursor</summary>
        [JsonField("nextCursor")]
        public string NextCursor { get { return _NextCursor; } set { _NextCursor = value; } }
        private string _NextCursor;

        /// <summary>hasAllBanksAccess</summary>
        [JsonField("hasAllBanksAccess")]
        public bool? HasAllBanksAccess { get { return _HasAllBanksAccess; } set { _HasAllBanksAccess = value; } }
        private bool? _HasAllBanksAccess;

        /// <summary>fields</summary>
        [JsonField("fields")]
        public string[] Fields { get { return _Fields; } set { _Fields = value; } }
        private string[] _Fields;

    }

    /// <summary>Distinct document count and effective inclusive UTC history bounds for the exact authorized unit.</summary>
    public sealed class UnitDocumentCount
    {
        /// <summary>count</summary>
        [JsonField("count")]
        public long? Count { get { return _Count; } set { _Count = value; } }
        private long? _Count;

        /// <summary>from ISO 8601 text, sent unchanged.</summary>
        [JsonField("from")]
        public string From { get { return _From; } set { _From = value; } }
        private string _From;

        /// <summary>through ISO 8601 text, sent unchanged.</summary>
        [JsonField("through")]
        public string Through { get { return _Through; } set { _Through = value; } }
        private string _Through;

    }

    /// <summary>One bounded, sorted document page for the exact authorized unit.</summary>
    public sealed class UnitDocumentPage
    {
        /// <summary>Document identities and authorized unit display metadata.</summary>
        [JsonField("items")]
        public BankDocumentItem[] Items { get { return _Items; } set { _Items = value; } }
        private BankDocumentItem[] _Items;

        /// <summary>Effective inclusive UTC search start. ISO 8601 text, sent unchanged.</summary>
        [JsonField("from")]
        public string From { get { return _From; } set { _From = value; } }
        private string _From;

        /// <summary>Effective inclusive UTC search end. ISO 8601 text, sent unchanged.</summary>
        [JsonField("through")]
        public string Through { get { return _Through; } set { _Through = value; } }
        private string _Through;

        /// <summary>Effective sort field.</summary>
        [JsonField("sort")]
        public string Sort { get { return _Sort; } set { _Sort = value; } }
        private string _Sort;

        /// <summary>Effective sort direction.</summary>
        [JsonField("direction")]
        public string Direction { get { return _Direction; } set { _Direction = value; } }
        private string _Direction;

        /// <summary>Effective offset.</summary>
        [JsonField("offset")]
        public int? Offset { get { return _Offset; } set { _Offset = value; } }
        private int? _Offset;

        /// <summary>Effective page size.</summary>
        [JsonField("limit")]
        public int? Limit { get { return _Limit; } set { _Limit = value; } }
        private int? _Limit;

        /// <summary>Another page existed when this query ran.</summary>
        [JsonField("hasMore")]
        public bool? HasMore { get { return _HasMore; } set { _HasMore = value; } }
        private bool? _HasMore;

    }

    /// <summary>One authorized error event. Null description/code/count means that the stored payload does not provide it.</summary>
    public sealed class UnitErrorItem
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>bankKid</summary>
        [JsonField("bankKid")]
        public string BankKid { get { return _BankKid; } set { _BankKid = value; } }
        private string _BankKid;

        /// <summary>locationKid</summary>
        [JsonField("locationKid")]
        public string LocationKid { get { return _LocationKid; } set { _LocationKid = value; } }
        private string _LocationKid;

        /// <summary>unitKid</summary>
        [JsonField("unitKid")]
        public string UnitKid { get { return _UnitKid; } set { _UnitKid = value; } }
        private string _UnitKid;

        /// <summary>bankName</summary>
        [JsonField("bankName")]
        public string BankName { get { return _BankName; } set { _BankName = value; } }
        private string _BankName;

        /// <summary>locationName</summary>
        [JsonField("locationName")]
        public string LocationName { get { return _LocationName; } set { _LocationName = value; } }
        private string _LocationName;

        /// <summary>unitName</summary>
        [JsonField("unitName")]
        public string UnitName { get { return _UnitName; } set { _UnitName = value; } }
        private string _UnitName;

        /// <summary>unitType</summary>
        [JsonField("unitType")]
        public int? UnitType { get { return _UnitType; } set { _UnitType = value; } }
        private int? _UnitType;

        /// <summary>timestampUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("timestampUtc")]
        public string TimestampUtc { get { return _TimestampUtc; } set { _TimestampUtc = value; } }
        private string _TimestampUtc;

        /// <summary>severity</summary>
        [JsonField("severity")]
        public string Severity { get { return _Severity; } set { _Severity = value; } }
        private string _Severity;

        /// <summary>level</summary>
        [JsonField("level")]
        public string Level { get { return _Level; } set { _Level = value; } }
        private string _Level;

        /// <summary>code</summary>
        [JsonField("code")]
        public int? Code { get { return _Code; } set { _Code = value; } }
        private int? _Code;

        /// <summary>count</summary>
        [JsonField("count")]
        public int? Count { get { return _Count; } set { _Count = value; } }
        private int? _Count;

        /// <summary>description</summary>
        [JsonField("description")]
        public string Description { get { return _Description; } set { _Description = value; } }
        private string _Description;

        /// <summary>payloadFormat</summary>
        [JsonField("payloadFormat")]
        public string PayloadFormat { get { return _PayloadFormat; } set { _PayloadFormat = value; } }
        private string _PayloadFormat;

        /// <summary>acknowledged</summary>
        [JsonField("acknowledged")]
        public bool? Acknowledged { get { return _Acknowledged; } set { _Acknowledged = value; } }
        private bool? _Acknowledged;

        /// <summary>revision</summary>
        [JsonField("revision")]
        public string Revision { get { return _Revision; } set { _Revision = value; } }
        private string _Revision;

        /// <summary>canAcknowledge</summary>
        [JsonField("canAcknowledge")]
        public bool? CanAcknowledge { get { return _CanAcknowledge; } set { _CanAcknowledge = value; } }
        private bool? _CanAcknowledge;

    }

    /// <summary>A keyset page with a fixed UTC time window and optional opaque continuation.</summary>
    public sealed class UnitErrorPage
    {
        /// <summary>items</summary>
        [JsonField("items")]
        public UnitErrorItem[] Items { get { return _Items; } set { _Items = value; } }
        private UnitErrorItem[] _Items;

        /// <summary>nextCursor</summary>
        [JsonField("nextCursor")]
        public string NextCursor { get { return _NextCursor; } set { _NextCursor = value; } }
        private string _NextCursor;

        /// <summary>fromUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("fromUtc")]
        public string FromUtc { get { return _FromUtc; } set { _FromUtc = value; } }
        private string _FromUtc;

        /// <summary>untilUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("untilUtc")]
        public string UntilUtc { get { return _UntilUtc; } set { _UntilUtc = value; } }
        private string _UntilUtc;

    }

    /// <summary>Stored current-unit value, or an explicit absence/scope/redaction status. MS2000 is the source krumb timestamp.</summary>
    public sealed class UnitGroupFieldResponse
    {
        /// <summary>name</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

        /// <summary>valueType</summary>
        [JsonField("valueType")]
        public string ValueType { get { return _ValueType; } set { _ValueType = value; } }
        private string _ValueType;

        /// <summary>scope</summary>
        [JsonField("scope")]
        public string Scope { get { return _Scope; } set { _Scope = value; } }
        private string _Scope;

        /// <summary>valueStatus</summary>
        [JsonField("valueStatus")]
        public string ValueStatus { get { return _ValueStatus; } set { _ValueStatus = value; } }
        private string _ValueStatus;

        /// <summary>value</summary>
        [JsonField("value")]
        public string Value { get { return _Value; } set { _Value = value; } }
        private string _Value;

        /// <summary>ms2000</summary>
        [JsonField("ms2000")]
        public long? Ms2000 { get { return _Ms2000; } set { _Ms2000 = value; } }
        private long? _Ms2000;

        /// <summary>canEdit</summary>
        [JsonField("canEdit")]
        public bool? CanEdit { get { return _CanEdit; } set { _CanEdit = value; } }
        private bool? _CanEdit;

        /// <summary>revision</summary>
        [JsonField("revision")]
        public string Revision { get { return _Revision; } set { _Revision = value; } }
        private string _Revision;

        /// <summary>required</summary>
        [JsonField("required")]
        public bool? Required { get { return _Required; } set { _Required = value; } }
        private bool? _Required;

        /// <summary>minimum</summary>
        [JsonField("minimum")]
        public int? Minimum { get { return _Minimum; } set { _Minimum = value; } }
        private int? _Minimum;

        /// <summary>maximum</summary>
        [JsonField("maximum")]
        public int? Maximum { get { return _Maximum; } set { _Maximum = value; } }
        private int? _Maximum;

        /// <summary>options</summary>
        [JsonField("options")]
        public UnitSettingOption[] Options { get { return _Options; } set { _Options = value; } }
        private UnitSettingOption[] _Options;

        /// <summary>sync</summary>
        [JsonField("sync")]
        public int? Sync { get { return _Sync; } set { _Sync = value; } }
        private int? _Sync;

        /// <summary>changedBy</summary>
        [JsonField("changedBy")]
        public UnitSettingEditorResponse ChangedBy { get { return _ChangedBy; } set { _ChangedBy = value; } }
        private UnitSettingEditorResponse _ChangedBy;

        /// <summary>canReadHistory</summary>
        [JsonField("canReadHistory")]
        public bool? CanReadHistory { get { return _CanReadHistory; } set { _CanReadHistory = value; } }
        private bool? _CanReadHistory;

        /// <summary>hasHistory</summary>
        [JsonField("hasHistory")]
        public bool? HasHistory { get { return _HasHistory; } set { _HasHistory = value; } }
        private bool? _HasHistory;

        /// <summary>valueFormat</summary>
        [JsonField("valueFormat")]
        public string ValueFormat { get { return _ValueFormat; } set { _ValueFormat = value; } }
        private string _ValueFormat;

        /// <summary>pattern</summary>
        [JsonField("pattern")]
        public string Pattern { get { return _Pattern; } set { _Pattern = value; } }
        private string _Pattern;

        /// <summary>createOnly</summary>
        [JsonField("createOnly")]
        public bool? CreateOnly { get { return _CreateOnly; } set { _CreateOnly = value; } }
        private bool? _CreateOnly;

    }

    /// <summary>The authorized unit and one catalog-defined group, with read-only stored values.</summary>
    public sealed class UnitGroupResponse
    {
        /// <summary>location</summary>
        [JsonField("location")]
        public BankLocationResponse Location { get { return _Location; } set { _Location = value; } }
        private BankLocationResponse _Location;

        /// <summary>unit</summary>
        [JsonField("unit")]
        public UnitOverviewResponse Unit { get { return _Unit; } set { _Unit = value; } }
        private UnitOverviewResponse _Unit;

        /// <summary>kind</summary>
        [JsonField("kind")]
        public string Kind { get { return _Kind; } set { _Kind = value; } }
        private string _Kind;

        /// <summary>group</summary>
        [JsonField("group")]
        public string Group { get { return _Group; } set { _Group = value; } }
        private string _Group;

        /// <summary>items</summary>
        [JsonField("items")]
        public UnitGroupFieldResponse[] Items { get { return _Items; } set { _Items = value; } }
        private UnitGroupFieldResponse[] _Items;

    }

    /// <summary>Status 200 carries an icon; missing Alive is unknown, never an offline error.</summary>
    public sealed class UnitIconResponse
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>iconKid</summary>
        [JsonField("iconKid")]
        public string IconKid { get { return _IconKid; } set { _IconKid = value; } }
        private string _IconKid;

        /// <summary>offline</summary>
        [JsonField("offline")]
        public bool? Offline { get { return _Offline; } set { _Offline = value; } }
        private bool? _Offline;

        /// <summary>status</summary>
        [JsonField("status")]
        public int? Status { get { return _Status; } set { _Status = value; } }
        private int? _Status;

    }

    /// <summary>Bounded lazy icon lookup, with independent errors for inaccessible units.</summary>
    public sealed class UnitIconsResponse
    {
        /// <summary>items</summary>
        [JsonField("items")]
        public UnitIconResponse[] Items { get { return _Items; } set { _Items = value; } }
        private UnitIconResponse[] _Items;

    }

    /// <summary>Unit name and validated eIcon name, identified only by its canonical KID.</summary>
    public sealed class UnitOverviewResponse
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>name</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

        /// <summary>cycle</summary>
        [JsonField("cycle")]
        public string Cycle { get { return _Cycle; } set { _Cycle = value; } }
        private string _Cycle;

        /// <summary>cycleText</summary>
        [JsonField("cycleText")]
        public string CycleText { get { return _CycleText; } set { _CycleText = value; } }
        private string _CycleText;

        /// <summary>unitType</summary>
        [JsonField("unitType")]
        public int? UnitType { get { return _UnitType; } set { _UnitType = value; } }
        private int? _UnitType;

        /// <summary>unitTypeName</summary>
        [JsonField("unitTypeName")]
        public string UnitTypeName { get { return _UnitTypeName; } set { _UnitTypeName = value; } }
        private string _UnitTypeName;

        /// <summary>unitTypeSource</summary>
        [JsonField("unitTypeSource")]
        public string UnitTypeSource { get { return _UnitTypeSource; } set { _UnitTypeSource = value; } }
        private string _UnitTypeSource;

        /// <summary>API-computed icon identity; use unchanged in the icon image URL.</summary>
        [JsonField("iconKid")]
        public string IconKid { get { return _IconKid; } set { _IconKid = value; } }
        private string _IconKid;

        /// <summary>progress</summary>
        [JsonField("progress")]
        public UnitProgressResponse Progress { get { return _Progress; } set { _Progress = value; } }
        private UnitProgressResponse _Progress;

        /// <summary>terminal</summary>
        [JsonField("terminal")]
        public UnitTerminalResponse Terminal { get { return _Terminal; } set { _Terminal = value; } }
        private UnitTerminalResponse _Terminal;

    }

    /// <summary>API-calculated progress. Percent and remaining time are estimates, not hardware completion signals.</summary>
    public sealed class UnitProgressResponse
    {
        /// <summary>status</summary>
        [JsonField("status")]
        public string Status { get { return _Status; } set { _Status = value; } }
        private string _Status;

        /// <summary>percent</summary>
        [JsonField("percent")]
        public int? Percent { get { return _Percent; } set { _Percent = value; } }
        private int? _Percent;

        /// <summary>remainingSeconds</summary>
        [JsonField("remainingSeconds")]
        public int? RemainingSeconds { get { return _RemainingSeconds; } set { _RemainingSeconds = value; } }
        private int? _RemainingSeconds;

        /// <summary>calculatedAtUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("calculatedAtUtc")]
        public string CalculatedAtUtc { get { return _CalculatedAtUtc; } set { _CalculatedAtUtc = value; } }
        private string _CalculatedAtUtc;

    }

    /// <summary>Display-only audit identity; does not grant directory/account access. UserId zero has no editor; unknown nonzero identities have no KID.</summary>
    public sealed class UnitSettingEditorResponse
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>kind</summary>
        [JsonField("kind")]
        public string Kind { get { return _Kind; } set { _Kind = value; } }
        private string _Kind;

        /// <summary>name</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

        /// <summary>API-computed icon identity; use unchanged in the icon image URL.</summary>
        [JsonField("iconKid")]
        public string IconKid { get { return _IconKid; } set { _IconKid = value; } }
        private string _IconKid;

    }

    /// <summary>The stored value, exact source timestamp, acknowledgement flag and editor display identity.</summary>
    public sealed class UnitSettingHistoryItem
    {
        /// <summary>value</summary>
        [JsonField("value")]
        public string Value { get { return _Value; } set { _Value = value; } }
        private string _Value;

        /// <summary>ms2000</summary>
        [JsonField("ms2000")]
        public long? Ms2000 { get { return _Ms2000; } set { _Ms2000 = value; } }
        private long? _Ms2000;

        /// <summary>sync</summary>
        [JsonField("sync")]
        public int? Sync { get { return _Sync; } set { _Sync = value; } }
        private int? _Sync;

        /// <summary>changedBy</summary>
        [JsonField("changedBy")]
        public UnitSettingEditorResponse ChangedBy { get { return _ChangedBy; } set { _ChangedBy = value; } }
        private UnitSettingEditorResponse _ChangedBy;

    }

    /// <summary>A page of setting changes, newest first; an exclusive timestamp continues to older rows.</summary>
    public sealed class UnitSettingHistoryResponse
    {
        /// <summary>unitKid</summary>
        [JsonField("unitKid")]
        public string UnitKid { get { return _UnitKid; } set { _UnitKid = value; } }
        private string _UnitKid;

        /// <summary>group</summary>
        [JsonField("group")]
        public string Group { get { return _Group; } set { _Group = value; } }
        private string _Group;

        /// <summary>setting</summary>
        [JsonField("setting")]
        public string Setting { get { return _Setting; } set { _Setting = value; } }
        private string _Setting;

        /// <summary>items</summary>
        [JsonField("items")]
        public UnitSettingHistoryItem[] Items { get { return _Items; } set { _Items = value; } }
        private UnitSettingHistoryItem[] _Items;

        /// <summary>nextBeforeMs2000</summary>
        [JsonField("nextBeforeMs2000")]
        public long? NextBeforeMs2000 { get { return _NextBeforeMs2000; } set { _NextBeforeMs2000 = value; } }
        private long? _NextBeforeMs2000;

        /// <summary>valueFormat</summary>
        [JsonField("valueFormat")]
        public string ValueFormat { get { return _ValueFormat; } set { _ValueFormat = value; } }
        private string _ValueFormat;

    }

    /// <summary>A selectable persisted value and its localized catalog label.</summary>
    public sealed class UnitSettingOption
    {
        /// <summary>value</summary>
        [JsonField("value")]
        public string Value { get { return _Value; } set { _Value = value; } }
        private string _Value;

        /// <summary>label</summary>
        [JsonField("label")]
        public string Label { get { return _Label; } set { _Label = value; } }
        private string _Label;

    }

    /// <summary>Invariant setting text with the revision obtained from GetUnitGroup.</summary>
    public sealed class UnitSettingRequest
    {
        /// <summary>value</summary>
        [JsonField("value")]
        public string Value { get { return _Value; } set { _Value = value; } }
        private string _Value;

        /// <summary>expectedRevision</summary>
        [JsonField("expectedRevision")]
        public string ExpectedRevision { get { return _ExpectedRevision; } set { _ExpectedRevision = value; } }
        private string _ExpectedRevision;

    }

    /// <summary>Confirmed stored setting and a new revision for subsequent edits.</summary>
    public sealed class UnitSettingResponse
    {
        /// <summary>unitKid</summary>
        [JsonField("unitKid")]
        public string UnitKid { get { return _UnitKid; } set { _UnitKid = value; } }
        private string _UnitKid;

        /// <summary>group</summary>
        [JsonField("group")]
        public string Group { get { return _Group; } set { _Group = value; } }
        private string _Group;

        /// <summary>setting</summary>
        [JsonField("setting")]
        public string Setting { get { return _Setting; } set { _Setting = value; } }
        private string _Setting;

        /// <summary>value</summary>
        [JsonField("value")]
        public string Value { get { return _Value; } set { _Value = value; } }
        private string _Value;

        /// <summary>ms2000</summary>
        [JsonField("ms2000")]
        public long? Ms2000 { get { return _Ms2000; } set { _Ms2000 = value; } }
        private long? _Ms2000;

        /// <summary>revision</summary>
        [JsonField("revision")]
        public string Revision { get { return _Revision; } set { _Revision = value; } }
        private string _Revision;

        /// <summary>sync</summary>
        [JsonField("sync")]
        public int? Sync { get { return _Sync; } set { _Sync = value; } }
        private int? _Sync;

        /// <summary>changedBy</summary>
        [JsonField("changedBy")]
        public UnitSettingEditorResponse ChangedBy { get { return _ChangedBy; } set { _ChangedBy = value; } }
        private UnitSettingEditorResponse _ChangedBy;

    }

    /// <summary>One reported value and its original Log4 timestamp.</summary>
    public sealed class UnitStateHistoryItem
    {
        /// <summary>value</summary>
        [JsonField("value")]
        public string Value { get { return _Value; } set { _Value = value; } }
        private string _Value;

        /// <summary>ms2000</summary>
        [JsonField("ms2000")]
        public long? Ms2000 { get { return _Ms2000; } set { _Ms2000 = value; } }
        private long? _Ms2000;

    }

    /// <summary>Read-only state history for one unit, newest values first.</summary>
    public sealed class UnitStateHistoryResponse
    {
        /// <summary>unitKid</summary>
        [JsonField("unitKid")]
        public string UnitKid { get { return _UnitKid; } set { _UnitKid = value; } }
        private string _UnitKid;

        /// <summary>group</summary>
        [JsonField("group")]
        public string Group { get { return _Group; } set { _Group = value; } }
        private string _Group;

        /// <summary>state</summary>
        [JsonField("state")]
        public string State { get { return _State; } set { _State = value; } }
        private string _State;

        /// <summary>items</summary>
        [JsonField("items")]
        public UnitStateHistoryItem[] Items { get { return _Items; } set { _Items = value; } }
        private UnitStateHistoryItem[] _Items;

        /// <summary>nextBeforeMs2000</summary>
        [JsonField("nextBeforeMs2000")]
        public long? NextBeforeMs2000 { get { return _NextBeforeMs2000; } set { _NextBeforeMs2000 = value; } }
        private long? _NextBeforeMs2000;

    }

    /// <summary>Visible authorized main terminal identified by a canonical unit KID; no extra access is granted.</summary>
    public sealed class UnitTerminalResponse
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>name</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

        /// <summary>API-computed terminal icon identity, including its controller number.</summary>
        [JsonField("iconKid")]
        public string IconKid { get { return _IconKid; } set { _IconKid = value; } }
        private string _IconKid;

    }

    /// <summary>One readable enum field; numeric IDs remain stable.</summary>
    public sealed class UnitTimelineField
    {
        /// <summary>kind</summary>
        [JsonField("kind")]
        public string Kind { get { return _Kind; } set { _Kind = value; } }
        private string _Kind;

        /// <summary>id</summary>
        [JsonField("id")]
        public int? Id { get { return _Id; } set { _Id = value; } }
        private int? _Id;

        /// <summary>name</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

    }

    /// <summary>Authorized context and capabilities; a capability never replaces endpoint authorization.</summary>
    public sealed class UnitTimelineFields
    {
        /// <summary>unitKid</summary>
        [JsonField("unitKid")]
        public string UnitKid { get { return _UnitKid; } set { _UnitKid = value; } }
        private string _UnitKid;

        /// <summary>bankName</summary>
        [JsonField("bankName")]
        public string BankName { get { return _BankName; } set { _BankName = value; } }
        private string _BankName;

        /// <summary>locationName</summary>
        [JsonField("locationName")]
        public string LocationName { get { return _LocationName; } set { _LocationName = value; } }
        private string _LocationName;

        /// <summary>unitName</summary>
        [JsonField("unitName")]
        public string UnitName { get { return _UnitName; } set { _UnitName = value; } }
        private string _UnitName;

        /// <summary>unitType</summary>
        [JsonField("unitType")]
        public int? UnitType { get { return _UnitType; } set { _UnitType = value; } }
        private int? _UnitType;

        /// <summary>sources</summary>
        [JsonField("sources")]
        public string[] Sources { get { return _Sources; } set { _Sources = value; } }
        private string[] _Sources;

        /// <summary>fields</summary>
        [JsonField("fields")]
        public UnitTimelineField[] Fields { get { return _Fields; } set { _Fields = value; } }
        private UnitTimelineField[] _Fields;

        /// <summary>canReadTextDiagnostics</summary>
        [JsonField("canReadTextDiagnostics")]
        public bool? CanReadTextDiagnostics { get { return _CanReadTextDiagnostics; } set { _CanReadTextDiagnostics = value; } }
        private bool? _CanReadTextDiagnostics;

        /// <summary>canReadDocuments</summary>
        [JsonField("canReadDocuments")]
        public bool? CanReadDocuments { get { return _CanReadDocuments; } set { _CanReadDocuments = value; } }
        private bool? _CanReadDocuments;

    }

    /// <summary>One log row; eventKey is a unit-local source/time key, not a resource grant or object KID.</summary>
    public sealed class UnitTimelineItem
    {
        /// <summary>eventKey</summary>
        [JsonField("eventKey")]
        public string EventKey { get { return _EventKey; } set { _EventKey = value; } }
        private string _EventKey;

        /// <summary>source</summary>
        [JsonField("source")]
        public string Source { get { return _Source; } set { _Source = value; } }
        private string _Source;

        /// <summary>ms2000</summary>
        [JsonField("ms2000")]
        public string Ms2000 { get { return _Ms2000; } set { _Ms2000 = value; } }
        private string _Ms2000;

        /// <summary>timestampUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("timestampUtc")]
        public string TimestampUtc { get { return _TimestampUtc; } set { _TimestampUtc = value; } }
        private string _TimestampUtc;

        /// <summary>sync</summary>
        [JsonField("sync")]
        public int? Sync { get { return _Sync; } set { _Sync = value; } }
        private int? _Sync;

        /// <summary>field</summary>
        [JsonField("field")]
        public string Field { get { return _Field; } set { _Field = value; } }
        private string _Field;

        /// <summary>amount</summary>
        [JsonField("amount")]
        public string Amount { get { return _Amount; } set { _Amount = value; } }
        private string _Amount;

        /// <summary>currency</summary>
        [JsonField("currency")]
        public string Currency { get { return _Currency; } set { _Currency = value; } }
        private string _Currency;

        /// <summary>text</summary>
        [JsonField("text")]
        public string Text { get { return _Text; } set { _Text = value; } }
        private string _Text;

        /// <summary>contentStatus</summary>
        [JsonField("contentStatus")]
        public string ContentStatus { get { return _ContentStatus; } set { _ContentStatus = value; } }
        private string _ContentStatus;

        /// <summary>period</summary>
        [JsonField("period")]
        public int? Period { get { return _Period; } set { _Period = value; } }
        private int? _Period;

        /// <summary>userKid</summary>
        [JsonField("userKid")]
        public string UserKid { get { return _UserKid; } set { _UserKid = value; } }
        private string _UserKid;

        /// <summary>documentKid</summary>
        [JsonField("documentKid")]
        public string DocumentKid { get { return _DocumentKid; } set { _DocumentKid = value; } }
        private string _DocumentKid;

        /// <summary>auxiliaryValue</summary>
        [JsonField("auxiliaryValue")]
        public string AuxiliaryValue { get { return _AuxiliaryValue; } set { _AuxiliaryValue = value; } }
        private string _AuxiliaryValue;

    }

    /// <summary>Chronological page over an inclusive/exclusive UTC range.</summary>
    public sealed class UnitTimelinePage
    {
        /// <summary>context</summary>
        [JsonField("context")]
        public UnitTimelineFields Context { get { return _Context; } set { _Context = value; } }
        private UnitTimelineFields _Context;

        /// <summary>fromUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("fromUtc")]
        public string FromUtc { get { return _FromUtc; } set { _FromUtc = value; } }
        private string _FromUtc;

        /// <summary>untilUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("untilUtc")]
        public string UntilUtc { get { return _UntilUtc; } set { _UntilUtc = value; } }
        private string _UntilUtc;

        /// <summary>items</summary>
        [JsonField("items")]
        public UnitTimelineItem[] Items { get { return _Items; } set { _Items = value; } }
        private UnitTimelineItem[] _Items;

        /// <summary>nextCursor</summary>
        [JsonField("nextCursor")]
        public string NextCursor { get { return _NextCursor; } set { _NextCursor = value; } }
        private string _NextCursor;

    }

    /// <summary>Both address components and the last observed revision are required.</summary>
    public sealed class UpdateObjectAddressRequest
    {
        /// <summary>address</summary>
        [JsonField("address")]
        public string Address { get { return _Address; } set { _Address = value; } }
        private string _Address;

        /// <summary>zip</summary>
        [JsonField("zip")]
        public string Zip { get { return _Zip; } set { _Zip = value; } }
        private string _Zip;

        /// <summary>expectedRevision</summary>
        [JsonField("expectedRevision")]
        public string ExpectedRevision { get { return _ExpectedRevision; } set { _ExpectedRevision = value; } }
        private string _ExpectedRevision;

    }

    /// <summary>Activation credential for an active resident; returned only to bank-wide User Create managers.</summary>
    public sealed class UserActivationResponse
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>name</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

        /// <summary>number</summary>
        [JsonField("number")]
        public string Number { get { return _Number; } set { _Number = value; } }
        private string _Number;

        /// <summary>activationCode</summary>
        [JsonField("activationCode")]
        public string ActivationCode { get { return _ActivationCode; } set { _ActivationCode = value; } }
        private string _ActivationCode;

        /// <summary>Opaque QR payload in the existing FlexORM/FlexCipherLongs format. Empty when the tenant has no activation URL. Render the QR image in the client.</summary>
        [JsonField("qrCodeDataV1")]
        public string QrCodeDataV1 { get { return _QrCodeDataV1; } set { _QrCodeDataV1 = value; } }
        private string _QrCodeDataV1;

        /// <summary>Version 2: the same three values, a random 30-bit noise value, and a 30-bit checksum (0–1073741823), (((bankCode * 31 + userCode) * 31 + seconds) * 31 + noise) modulo 1073741824. Decode five values with FlexCipherLongs. Empty when the tenant has no activation URL.</summary>
        [JsonField("qrCodeDataV2")]
        public string QrCodeDataV2 { get { return _QrCodeDataV2; } set { _QrCodeDataV2 = value; } }
        private string _QrCodeDataV2;

    }

    /// <summary>Canonical eUserAttribute name and value; -1 means no numeric value.</summary>
    public sealed class UserAttributeInput
    {
        /// <summary>attribute</summary>
        [JsonField("attribute")]
        public string Attribute { get { return _Attribute; } set { _Attribute = value; } }
        private string _Attribute;

        /// <summary>value</summary>
        [JsonField("value")]
        public long? Value { get { return _Value; } set { _Value = value; } }
        private long? _Value;

    }

    /// <summary>An eUserAttribute identifier and stored value; negative values mean no numeric value.</summary>
    public sealed class UserAttributeResponse
    {
        /// <summary>attribute</summary>
        [JsonField("attribute")]
        public string Attribute { get { return _Attribute; } set { _Attribute = value; } }
        private string _Attribute;

        /// <summary>value</summary>
        [JsonField("value")]
        public long? Value { get { return _Value; } set { _Value = value; } }
        private long? _Value;

    }

    /// <summary>Signed balances in minor currency units (øre for DKK). Missing/hidden residents have status not-found and null balances.</summary>
    public sealed class UserBalanceItem
    {
        /// <summary>Canonical resident KID.</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>ok or not-found; hidden and missing residents are indistinguishable.</summary>
        [JsonField("status")]
        public string Status { get { return _Status; } set { _Status = value; } }
        private string _Status;

        /// <summary>Current signed balance, including discount and settlement correction.</summary>
        [JsonField("currentBalanceMinor")]
        public long? CurrentBalanceMinor { get { return _CurrentBalanceMinor; } set { _CurrentBalanceMinor = value; } }
        private long? _CurrentBalanceMinor;

        /// <summary>Latest positive period's sum, or the provisional period's corrected balance. Null when absent.</summary>
        [JsonField("previousBalanceMinor")]
        public long? PreviousBalanceMinor { get { return _PreviousBalanceMinor; } set { _PreviousBalanceMinor = value; } }
        private long? _PreviousBalanceMinor;

        /// <summary>Resident's latest positive period, or bank's highest Log1 period plus one for a provisional period. Null when absent.</summary>
        [JsonField("previousPeriod")]
        public int? PreviousPeriod { get { return _PreviousPeriod; } set { _PreviousPeriod = value; } }
        private int? _PreviousPeriod;

        /// <summary>True only for a computed, unpersisted period caused by delayed settlement. False when absent.</summary>
        [JsonField("previousPeriodIsProvisional")]
        public bool? PreviousPeriodIsProvisional { get { return _PreviousPeriodIsProvisional; } set { _PreviousPeriodIsProvisional = value; } }
        private bool? _PreviousPeriodIsProvisional;

        /// <summary>Latest Log1 posting time across all periods and entry types, as UTC milliseconds since 2000-01-01. Zero when no postings exist; null for not-found.</summary>
        [JsonField("latestPostingMs2000")]
        public long? LatestPostingMs2000 { get { return _LatestPostingMs2000; } set { _LatestPostingMs2000 = value; } }
        private long? _LatestPostingMs2000;

        /// <summary>Active card/SEPA subscription using the authorized bank's Orders state (Flags and CR2000 positive, ActionCode OK/AUTHORIZE). Null for not-found.</summary>
        [JsonField("hasActiveSubscription")]
        public bool? HasActiveSubscription { get { return _HasActiveSubscription; } set { _HasActiveSubscription = value; } }
        private bool? _HasActiveSubscription;

        /// <summary>Separate balances by normalized Log1 currency; empty for no postings/discount or not-found. Prefer these to the legacy cross-currency scalar fields.</summary>
        [JsonField("balances")]
        public UserCurrencyBalanceItem[] Balances { get { return _Balances; } set { _Balances = value; } }
        private UserCurrencyBalanceItem[] _Balances;

    }

    /// <summary>One to fifty canonical resident KIDs from the bank in the route. Duplicates are returned once.</summary>
    public sealed class UserBalancesRequest
    {
        /// <summary>One to fifty canonical resident KIDs.</summary>
        [JsonField("userKids")]
        public string[] UserKids { get { return _UserKids; } set { _UserKids = value; } }
        private string[] _UserKids;

    }

    /// <summary>Results in requested order, without duplicate KIDs; no results are silently truncated.</summary>
    public sealed class UserBalancesResponse
    {
        /// <summary>items</summary>
        [JsonField("items")]
        public UserBalanceItem[] Items { get { return _Items; } set { _Items = value; } }
        private UserBalanceItem[] _Items;

    }

    /// <summary>One bounded resident command. Existing residents require a revision or a conditional tag/location state. KIDs must belong to the site and bank.</summary>
    public sealed class UserCommandRequest
    {
        /// <summary>action</summary>
        [JsonField("action")]
        public string Action { get { return _Action; } set { _Action = value; } }
        private string _Action;

        /// <summary>revision</summary>
        [JsonField("revision")]
        public string Revision { get { return _Revision; } set { _Revision = value; } }
        private string _Revision;

        /// <summary>name</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

        /// <summary>number</summary>
        [JsonField("number")]
        public string Number { get { return _Number; } set { _Number = value; } }
        private string _Number;

        /// <summary>deleteAtUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("deleteAtUtc")]
        public string DeleteAtUtc { get { return _DeleteAtUtc; } set { _DeleteAtUtc = value; } }
        private string _DeleteAtUtc;

        /// <summary>tagKid</summary>
        [JsonField("tagKid")]
        public string TagKid { get { return _TagKid; } set { _TagKid = value; } }
        private string _TagKid;

        /// <summary>state</summary>
        [JsonField("state")]
        public string State { get { return _State; } set { _State = value; } }
        private string _State;

        /// <summary>locationKid</summary>
        [JsonField("locationKid")]
        public string LocationKid { get { return _LocationKid; } set { _LocationKid = value; } }
        private string _LocationKid;

        /// <summary>attributes</summary>
        [JsonField("attributes")]
        public UserAttributeInput[] Attributes { get { return _Attributes; } set { _Attributes = value; } }
        private UserAttributeInput[] _Attributes;

        /// <summary>icon</summary>
        [JsonField("icon")]
        public string Icon { get { return _Icon; } set { _Icon = value; } }
        private string _Icon;

        /// <summary>expectedState</summary>
        [JsonField("expectedState")]
        public string ExpectedState { get { return _ExpectedState; } set { _ExpectedState = value; } }
        private string _ExpectedState;

        /// <summary>When assigning a scanned tag, retire its previous assignments in the same bank.</summary>
        [JsonField("transferTag")]
        public bool? TransferTag { get { return _TransferTag; } set { _TransferTag = value; } }
        private bool? _TransferTag;

    }

    /// <summary>Signed legacy minor units per currency, with no conversion. Null Currency means no stored currency code. Discount applies to DKK only.</summary>
    public sealed class UserCurrencyBalanceItem
    {
        /// <summary>currency</summary>
        [JsonField("currency")]
        public string Currency { get { return _Currency; } set { _Currency = value; } }
        private string _Currency;

        /// <summary>currentBalanceMinor</summary>
        [JsonField("currentBalanceMinor")]
        public long? CurrentBalanceMinor { get { return _CurrentBalanceMinor; } set { _CurrentBalanceMinor = value; } }
        private long? _CurrentBalanceMinor;

        /// <summary>previousBalanceMinor</summary>
        [JsonField("previousBalanceMinor")]
        public long? PreviousBalanceMinor { get { return _PreviousBalanceMinor; } set { _PreviousBalanceMinor = value; } }
        private long? _PreviousBalanceMinor;

        /// <summary>previousPeriod</summary>
        [JsonField("previousPeriod")]
        public int? PreviousPeriod { get { return _PreviousPeriod; } set { _PreviousPeriod = value; } }
        private int? _PreviousPeriod;

        /// <summary>previousPeriodIsProvisional</summary>
        [JsonField("previousPeriodIsProvisional")]
        public bool? PreviousPeriodIsProvisional { get { return _PreviousPeriodIsProvisional; } set { _PreviousPeriodIsProvisional = value; } }
        private bool? _PreviousPeriodIsProvisional;

    }

    /// <summary>Resident and parent bank identities with display metadata only.</summary>
    public sealed class UserDirectoryItem
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>bankKid</summary>
        [JsonField("bankKid")]
        public string BankKid { get { return _BankKid; } set { _BankKid = value; } }
        private string _BankKid;

        /// <summary>name</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

        /// <summary>number</summary>
        [JsonField("number")]
        public string Number { get { return _Number; } set { _Number = value; } }
        private string _Number;

        /// <summary>iconKid</summary>
        [JsonField("iconKid")]
        public string IconKid { get { return _IconKid; } set { _IconKid = value; } }
        private string _IconKid;

        /// <summary>deletedAt ISO 8601 text, sent unchanged.</summary>
        [JsonField("deletedAt")]
        public string DeletedAt { get { return _DeletedAt; } set { _DeletedAt = value; } }
        private string _DeletedAt;

    }

    /// <summary>Authorized resident page. A short page may still have a continuation.</summary>
    public sealed class UserDirectoryResponse
    {
        /// <summary>items</summary>
        [JsonField("items")]
        public UserDirectoryItem[] Items { get { return _Items; } set { _Items = value; } }
        private UserDirectoryItem[] _Items;

        /// <summary>nextCursor</summary>
        [JsonField("nextCursor")]
        public string NextCursor { get { return _NextCursor; } set { _NextCursor = value; } }
        private string _NextCursor;

        /// <summary>scanLimitReached</summary>
        [JsonField("scanLimitReached")]
        public bool? ScanLimitReached { get { return _ScanLimitReached; } set { _ScanLimitReached = value; } }
        private bool? _ScanLimitReached;

    }

    /// <summary>A sensitive resident login URL. Never log, persist, prefetch or share it. ExpiresAtUtc is the legacy admission deadline, not the duration of the resulting eVaskeri session.</summary>
    public sealed class UserEvaskeriSession
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>url</summary>
        [JsonField("url")]
        public string Url { get { return _Url; } set { _Url = value; } }
        private string _Url;

        /// <summary>expiresAtUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("expiresAtUtc")]
        public string ExpiresAtUtc { get { return _ExpiresAtUtc; } set { _ExpiresAtUtc = value; } }
        private string _ExpiresAtUtc;

    }

    /// <summary>The resident's recorded location access and available audit details.</summary>
    public sealed class UserLocationAccessLastChangeResponse
    {
        /// <summary>The current Access or NoAccess state.</summary>
        [JsonField("state")]
        public string State { get { return _State; } set { _State = value; } }
        private string _State;

        /// <summary>The last recorded change in UTC, if available. ISO 8601 text, sent unchanged.</summary>
        [JsonField("changedAtUtc")]
        public string ChangedAtUtc { get { return _ChangedAtUtc; } set { _ChangedAtUtc = value; } }
        private string _ChangedAtUtc;

        /// <summary>The recorded manager's display name, if available.</summary>
        [JsonField("changedBy")]
        public string ChangedBy { get { return _ChangedBy; } set { _ChangedBy = value; } }
        private string _ChangedBy;

        /// <summary>The manager's icon, if available.</summary>
        [JsonField("changedByIconKid")]
        public string ChangedByIconKid { get { return _ChangedByIconKid; } set { _ChangedByIconKid = value; } }
        private string _ChangedByIconKid;

        /// <summary>Acknowledgement state for the recorded access change in Log0.</summary>
        [JsonField("terminalDelivery")]
        public string TerminalDelivery { get { return _TerminalDelivery; } set { _TerminalDelivery = value; } }
        private string _TerminalDelivery;

    }

    /// <summary>A location KID, Access/NoAccess state and eIcon name (default house), cached up to 60 seconds. Location-scoped managers see only their locations.</summary>
    public sealed class UserLocationResponse
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>state</summary>
        [JsonField("state")]
        public string State { get { return _State; } set { _State = value; } }
        private string _State;

        /// <summary>name</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

        /// <summary>API-computed icon identity; use unchanged in the icon image URL.</summary>
        [JsonField("iconKid")]
        public string IconKid { get { return _IconKid; } set { _IconKid = value; } }
        private string _IconKid;

    }

    /// <summary>Non-reserving number suggestion. Number is empty when no configured candidate is available.</summary>
    public sealed class UserNumberSuggestionResponse
    {
        /// <summary>bankKid</summary>
        [JsonField("bankKid")]
        public string BankKid { get { return _BankKid; } set { _BankKid = value; } }
        private string _BankKid;

        /// <summary>number</summary>
        [JsonField("number")]
        public string Number { get { return _Number; } set { _Number = value; } }
        private string _Number;

    }

    /// <summary>One local day/location/type/period/currency group. Amounts are signed minor units.</summary>
    public sealed class UserReceipt
    {
        /// <summary>key</summary>
        [JsonField("key")]
        public string Key { get { return _Key; } set { _Key = value; } }
        private string _Key;

        /// <summary>date ISO 8601 text, sent unchanged.</summary>
        [JsonField("date")]
        public string Date { get { return _Date; } set { _Date = value; } }
        private string _Date;

        /// <summary>locationKid</summary>
        [JsonField("locationKid")]
        public string LocationKid { get { return _LocationKid; } set { _LocationKid = value; } }
        private string _LocationKid;

        /// <summary>locationName</summary>
        [JsonField("locationName")]
        public string LocationName { get { return _LocationName; } set { _LocationName = value; } }
        private string _LocationName;

        /// <summary>period</summary>
        [JsonField("period")]
        public int? Period { get { return _Period; } set { _Period = value; } }
        private int? _Period;

        /// <summary>provisional</summary>
        [JsonField("provisional")]
        public bool? Provisional { get { return _Provisional; } set { _Provisional = value; } }
        private bool? _Provisional;

        /// <summary>kind</summary>
        [JsonField("kind")]
        public string Kind { get { return _Kind; } set { _Kind = value; } }
        private string _Kind;

        /// <summary>currency</summary>
        [JsonField("currency")]
        public string Currency { get { return _Currency; } set { _Currency = value; } }
        private string _Currency;

        /// <summary>totalMinor</summary>
        [JsonField("totalMinor")]
        public long? TotalMinor { get { return _TotalMinor; } set { _TotalMinor = value; } }
        private long? _TotalMinor;

        /// <summary>vatMinor</summary>
        [JsonField("vatMinor")]
        public long? VatMinor { get { return _VatMinor; } set { _VatMinor = value; } }
        private long? _VatMinor;

        /// <summary>balanceAfterMinor</summary>
        [JsonField("balanceAfterMinor")]
        public long? BalanceAfterMinor { get { return _BalanceAfterMinor; } set { _BalanceAfterMinor = value; } }
        private long? _BalanceAfterMinor;

        /// <summary>lines</summary>
        [JsonField("lines")]
        public UserReceiptLine[] Lines { get { return _Lines; } set { _Lines = value; } }
        private UserReceiptLine[] _Lines;

    }

    /// <summary>One decoded document; calculated adjustments have no transaction KID.</summary>
    public sealed class UserReceiptLine
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>occurredAt ISO 8601 text, sent unchanged.</summary>
        [JsonField("occurredAt")]
        public string OccurredAt { get { return _OccurredAt; } set { _OccurredAt = value; } }
        private string _OccurredAt;

        /// <summary>unitKid</summary>
        [JsonField("unitKid")]
        public string UnitKid { get { return _UnitKid; } set { _UnitKid = value; } }
        private string _UnitKid;

        /// <summary>unitName</summary>
        [JsonField("unitName")]
        public string UnitName { get { return _UnitName; } set { _UnitName = value; } }
        private string _UnitName;

        /// <summary>texts</summary>
        [JsonField("texts")]
        public string[] Texts { get { return _Texts; } set { _Texts = value; } }
        private string[] _Texts;

        /// <summary>amountMinor</summary>
        [JsonField("amountMinor")]
        public long? AmountMinor { get { return _AmountMinor; } set { _AmountMinor = value; } }
        private long? _AmountMinor;

        /// <summary>calculated</summary>
        [JsonField("calculated")]
        public bool? Calculated { get { return _Calculated; } set { _Calculated = value; } }
        private bool? _Calculated;

    }

    /// <summary>A complete page of resident receipts. Offsets count receipts, never posting lines.</summary>
    public sealed class UserReceiptsResponse
    {
        /// <summary>userKid</summary>
        [JsonField("userKid")]
        public string UserKid { get { return _UserKid; } set { _UserKid = value; } }
        private string _UserKid;

        /// <summary>revision</summary>
        [JsonField("revision")]
        public string Revision { get { return _Revision; } set { _Revision = value; } }
        private string _Revision;

        /// <summary>items</summary>
        [JsonField("items")]
        public UserReceipt[] Items { get { return _Items; } set { _Items = value; } }
        private UserReceipt[] _Items;

        /// <summary>nextOffset</summary>
        [JsonField("nextOffset")]
        public int? NextOffset { get { return _NextOffset; } set { _NextOffset = value; } }
        private int? _NextOffset;

        /// <summary>periodCount</summary>
        [JsonField("periodCount")]
        public int? PeriodCount { get { return _PeriodCount; } set { _PeriodCount = value; } }
        private int? _PeriodCount;

    }

    /// <summary>Canonical location or tag KID with its current state.</summary>
    public sealed class UserScopeState
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>state</summary>
        [JsonField("state")]
        public string State { get { return _State; } set { _State = value; } }
        private string _State;

    }

    /// <summary>Latest change and, when retained history confirms it, when and by whom the tag was assigned to the resident.</summary>
    public sealed class UserTagLastChangeResponse
    {
        /// <summary>changedAtUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("changedAtUtc")]
        public string ChangedAtUtc { get { return _ChangedAtUtc; } set { _ChangedAtUtc = value; } }
        private string _ChangedAtUtc;

        /// <summary>changedBy</summary>
        [JsonField("changedBy")]
        public string ChangedBy { get { return _ChangedBy; } set { _ChangedBy = value; } }
        private string _ChangedBy;

        /// <summary>addedAtUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("addedAtUtc")]
        public string AddedAtUtc { get { return _AddedAtUtc; } set { _AddedAtUtc = value; } }
        private string _AddedAtUtc;

        /// <summary>addedBy</summary>
        [JsonField("addedBy")]
        public string AddedBy { get { return _AddedBy; } set { _AddedBy = value; } }
        private string _AddedBy;

        /// <summary>latestPurchase</summary>
        [JsonField("latestPurchase")]
        public UserTagPurchaseResponse LatestPurchase { get { return _LatestPurchase; } set { _LatestPurchase = value; } }
        private UserTagPurchaseResponse _LatestPurchase;

        /// <summary>state</summary>
        [JsonField("state")]
        public string State { get { return _State; } set { _State = value; } }
        private string _State;

        /// <summary>The latest manager's public icon identity when a display name and configured icon are available.</summary>
        [JsonField("changedByIconKid")]
        public string ChangedByIconKid { get { return _ChangedByIconKid; } set { _ChangedByIconKid = value; } }
        private string _ChangedByIconKid;

        /// <summary>Visible previous residents with this tag recorded in History, when requested.</summary>
        [JsonField("previousOwners")]
        public UserTagPreviousOwnerResponse[] PreviousOwners { get { return _PreviousOwners; } set { _PreviousOwners = value; } }
        private UserTagPreviousOwnerResponse[] _PreviousOwners;

        /// <summary>Acknowledgement state for the tag change in the authorized locations.</summary>
        [JsonField("terminalDelivery")]
        public string TerminalDelivery { get { return _TerminalDelivery; } set { _TerminalDelivery = value; } }
        private string _TerminalDelivery;

    }

    /// <summary>Display details for a visible former owner of the tag.</summary>
    public sealed class UserTagPreviousOwnerResponse
    {
        /// <summary>Resident number.</summary>
        [JsonField("number")]
        public string Number { get { return _Number; } set { _Number = value; } }
        private string _Number;

        /// <summary>Resident name.</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

        /// <summary>Resident icon.</summary>
        [JsonField("iconKid")]
        public string IconKid { get { return _IconKid; } set { _IconKid = value; } }
        private string _IconKid;

    }

    /// <summary>One authorized purchase with a canonical account entry KID.</summary>
    public sealed class UserTagPurchaseResponse
    {
        /// <summary>entryKid</summary>
        [JsonField("entryKid")]
        public string EntryKid { get { return _EntryKid; } set { _EntryKid = value; } }
        private string _EntryKid;

        /// <summary>recordedAtUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("recordedAtUtc")]
        public string RecordedAtUtc { get { return _RecordedAtUtc; } set { _RecordedAtUtc = value; } }
        private string _RecordedAtUtc;

        /// <summary>amountMinor</summary>
        [JsonField("amountMinor")]
        public long? AmountMinor { get { return _AmountMinor; } set { _AmountMinor = value; } }
        private long? _AmountMinor;

        /// <summary>currency</summary>
        [JsonField("currency")]
        public string Currency { get { return _Currency; } set { _Currency = value; } }
        private string _Currency;

        /// <summary>The accounting period that identifies the posting together with its entry KID.</summary>
        [JsonField("period")]
        public int? Period { get { return _Period; } set { _Period = value; } }
        private int? _Period;

        /// <summary>The location's display name, or its number if the label is unavailable.</summary>
        [JsonField("locationName")]
        public string LocationName { get { return _LocationName; } set { _LocationName = value; } }
        private string _LocationName;

        /// <summary>The icon identity for the authorized posting's location.</summary>
        [JsonField("locationIconKid")]
        public string LocationIconKid { get { return _LocationIconKid; } set { _LocationIconKid = value; } }
        private string _LocationIconKid;

        /// <summary>The unit's display name, or its number if the label is unavailable.</summary>
        [JsonField("unitName")]
        public string UnitName { get { return _UnitName; } set { _UnitName = value; } }
        private string _UnitName;

        /// <summary>The icon identity for the authorized posting's unit.</summary>
        [JsonField("unitIconKid")]
        public string UnitIconKid { get { return _UnitIconKid; } set { _UnitIconKid = value; } }
        private string _UnitIconKid;

    }

    /// <summary>A tag KID and eTagState name.</summary>
    public sealed class UserTagResponse
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>state</summary>
        [JsonField("state")]
        public string State { get { return _State; } set { _State = value; } }
        private string _State;

    }

    /// <summary>Authoritative resident details and revision, with permitted operation levels and asynchronous backend synchronization.</summary>
    public sealed class UserWorkspaceResponse
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>revision</summary>
        [JsonField("revision")]
        public string Revision { get { return _Revision; } set { _Revision = value; } }
        private string _Revision;

        /// <summary>name</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

        /// <summary>number</summary>
        [JsonField("number")]
        public string Number { get { return _Number; } set { _Number = value; } }
        private string _Number;

        /// <summary>deletedAtUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("deletedAtUtc")]
        public string DeletedAtUtc { get { return _DeletedAtUtc; } set { _DeletedAtUtc = value; } }
        private string _DeletedAtUtc;

        /// <summary>deleteAtUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("deleteAtUtc")]
        public string DeleteAtUtc { get { return _DeleteAtUtc; } set { _DeleteAtUtc = value; } }
        private string _DeleteAtUtc;

        /// <summary>locations</summary>
        [JsonField("locations")]
        public UserScopeState[] Locations { get { return _Locations; } set { _Locations = value; } }
        private UserScopeState[] _Locations;

        /// <summary>tags</summary>
        [JsonField("tags")]
        public UserScopeState[] Tags { get { return _Tags; } set { _Tags = value; } }
        private UserScopeState[] _Tags;

        /// <summary>attributes</summary>
        [JsonField("attributes")]
        public UserAttributeInput[] Attributes { get { return _Attributes; } set { _Attributes = value; } }
        private UserAttributeInput[] _Attributes;

        /// <summary>canWrite</summary>
        [JsonField("canWrite")]
        public bool? CanWrite { get { return _CanWrite; } set { _CanWrite = value; } }
        private bool? _CanWrite;

        /// <summary>canCreate</summary>
        [JsonField("canCreate")]
        public bool? CanCreate { get { return _CanCreate; } set { _CanCreate = value; } }
        private bool? _CanCreate;

        /// <summary>synchronization</summary>
        [JsonField("synchronization")]
        public string Synchronization { get { return _Synchronization; } set { _Synchronization = value; } }
        private string _Synchronization;

        /// <summary>canDelete</summary>
        [JsonField("canDelete")]
        public bool? CanDelete { get { return _CanDelete; } set { _CanDelete = value; } }
        private bool? _CanDelete;

        /// <summary>canRenameExternalId</summary>
        [JsonField("canRenameExternalId")]
        public bool? CanRenameExternalId { get { return _CanRenameExternalId; } set { _CanRenameExternalId = value; } }
        private bool? _CanRenameExternalId;

        /// <summary>canRename</summary>
        [JsonField("canRename")]
        public bool? CanRename { get { return _CanRename; } set { _CanRename = value; } }
        private bool? _CanRename;

        /// <summary>Current display icon. New assignments must use the Person catalog.</summary>
        [JsonField("iconKid")]
        public string IconKid { get { return _IconKid; } set { _IconKid = value; } }
        private string _IconKid;

        /// <summary>All Person icons, with a current non-Person icon prepended for display only.</summary>
        [JsonField("availableIcons")]
        public string[] AvailableIcons { get { return _AvailableIcons; } set { _AvailableIcons = value; } }
        private string[] _AvailableIcons;

        /// <summary>Display hint: User Write and an active resident. Commands always reauthorize.</summary>
        [JsonField("canEditIcon")]
        public bool? CanEditIcon { get { return _CanEditIcon; } set { _CanEditIcon = value; } }
        private bool? _CanEditIcon;

    }

    /// <summary>ValidationProblemDetails</summary>
    public sealed class ValidationProblemDetails
    {
        /// <summary>type</summary>
        [JsonField("type")]
        public string Type { get { return _Type; } set { _Type = value; } }
        private string _Type;

        /// <summary>title</summary>
        [JsonField("title")]
        public string Title { get { return _Title; } set { _Title = value; } }
        private string _Title;

        /// <summary>status</summary>
        [JsonField("status")]
        public int? Status { get { return _Status; } set { _Status = value; } }
        private int? _Status;

        /// <summary>detail</summary>
        [JsonField("detail")]
        public string Detail { get { return _Detail; } set { _Detail = value; } }
        private string _Detail;

        /// <summary>instance</summary>
        [JsonField("instance")]
        public string Instance { get { return _Instance; } set { _Instance = value; } }
        private string _Instance;

        /// <summary>errors</summary>
        [JsonField("errors")]
        public Dictionary<string, string[]> Errors { get { return _Errors; } set { _Errors = value; } }
        private Dictionary<string, string[]> _Errors;

    }

    /// <summary>A canonical provider reference and plain-text title.</summary>
    public sealed class VideoSearchItem
    {
        /// <summary>id</summary>
        [JsonField("id")]
        public string Id { get { return _Id; } set { _Id = value; } }
        private string _Id;

        /// <summary>name</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

        /// <summary>sourceUrl</summary>
        [JsonField("sourceUrl")]
        public string SourceUrl { get { return _SourceUrl; } set { _SourceUrl = value; } }
        private string _SourceUrl;

    }

    /// <summary>At most twenty results, identifying provider search or cited public web discovery.</summary>
    public sealed class VideoSearchResponse
    {
        /// <summary>items</summary>
        [JsonField("items")]
        public VideoSearchItem[] Items { get { return _Items; } set { _Items = value; } }
        private VideoSearchItem[] _Items;

        /// <summary>source</summary>
        [JsonField("source")]
        public string Source { get { return _Source; } set { _Source = value; } }
        private string _Source;

    }

    /// <summary>Wallboard</summary>
    public sealed class Wallboard
    {
        /// <summary>i</summary>
        [JsonField("i")]
        public string[] I { get { return _I; } set { _I = value; } }
        private string[] _I;

        /// <summary>n</summary>
        [JsonField("n")]
        public string N { get { return _N; } set { _N = value; } }
        private string _N;

        /// <summary>a</summary>
        [JsonField("a")]
        public double? A { get { return _A; } set { _A = value; } }
        private double? _A;

        /// <summary>c</summary>
        [JsonField("c")]
        public int[][] C { get { return _C; } set { _C = value; } }
        private int[][] _C;

        /// <summary>s</summary>
        [JsonField("s")]
        public WallboardPage[] S { get { return _S; } set { _S = value; } }
        private WallboardPage[] _S;

    }

    /// <summary>One reservation without resident or payment details, in local minutes since 2000-01-01.</summary>
    public sealed class WallboardAnonymousReservation
    {
        /// <summary>unitKid</summary>
        [JsonField("unitKid")]
        public string UnitKid { get { return _UnitKid; } set { _UnitKid = value; } }
        private string _UnitKid;

        /// <summary>startMinute</summary>
        [JsonField("startMinute")]
        public int? StartMinute { get { return _StartMinute; } set { _StartMinute = value; } }
        private int? _StartMinute;

        /// <summary>durationMinutes</summary>
        [JsonField("durationMinutes")]
        public int? DurationMinutes { get { return _DurationMinutes; } set { _DurationMinutes = value; } }
        private int? _DurationMinutes;

    }

    /// <summary>Saved byte measurements and their individual registration times; null means unknown.</summary>
    public sealed class WallboardBankStorageItem
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>name</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

        /// <summary>dataBytes</summary>
        [JsonField("dataBytes")]
        public string DataBytes { get { return _DataBytes; } set { _DataBytes = value; } }
        private string _DataBytes;

        /// <summary>indexBytes</summary>
        [JsonField("indexBytes")]
        public string IndexBytes { get { return _IndexBytes; } set { _IndexBytes = value; } }
        private string _IndexBytes;

        /// <summary>freeBytes</summary>
        [JsonField("freeBytes")]
        public string FreeBytes { get { return _FreeBytes; } set { _FreeBytes = value; } }
        private string _FreeBytes;

        /// <summary>dataRecordedAtUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("dataRecordedAtUtc")]
        public string DataRecordedAtUtc { get { return _DataRecordedAtUtc; } set { _DataRecordedAtUtc = value; } }
        private string _DataRecordedAtUtc;

        /// <summary>indexRecordedAtUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("indexRecordedAtUtc")]
        public string IndexRecordedAtUtc { get { return _IndexRecordedAtUtc; } set { _IndexRecordedAtUtc = value; } }
        private string _IndexRecordedAtUtc;

        /// <summary>freeRecordedAtUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("freeRecordedAtUtc")]
        public string FreeRecordedAtUtc { get { return _FreeRecordedAtUtc; } set { _FreeRecordedAtUtc = value; } }
        private string _FreeRecordedAtUtc;

    }

    /// <summary>Bank storage values visible to this authorized Wallboard session.</summary>
    public sealed class WallboardBankStorageResponse
    {
        /// <summary>fetchedAtUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("fetchedAtUtc")]
        public string FetchedAtUtc { get { return _FetchedAtUtc; } set { _FetchedAtUtc = value; } }
        private string _FetchedAtUtc;

        /// <summary>refreshAfterSeconds</summary>
        [JsonField("refreshAfterSeconds")]
        public int? RefreshAfterSeconds { get { return _RefreshAfterSeconds; } set { _RefreshAfterSeconds = value; } }
        private int? _RefreshAfterSeconds;

        /// <summary>items</summary>
        [JsonField("items")]
        public WallboardBankStorageItem[] Items { get { return _Items; } set { _Items = value; } }
        private WallboardBankStorageItem[] _Items;

    }

    /// <summary>WallboardDeviceChallenge</summary>
    public sealed class WallboardDeviceChallenge
    {
        /// <summary>challenge</summary>
        [JsonField("challenge")]
        public string Challenge { get { return _Challenge; } set { _Challenge = value; } }
        private string _Challenge;

        /// <summary>message</summary>
        [JsonField("message")]
        public string Message { get { return _Message; } set { _Message = value; } }
        private string _Message;

        /// <summary>expiresIn</summary>
        [JsonField("expiresIn")]
        public int? ExpiresIn { get { return _ExpiresIn; } set { _ExpiresIn = value; } }
        private int? _ExpiresIn;

    }

    /// <summary>WallboardDeviceInfo</summary>
    public sealed class WallboardDeviceInfo
    {
        /// <summary>deviceId</summary>
        [JsonField("deviceId")]
        public string DeviceId { get { return _DeviceId; } set { _DeviceId = value; } }
        private string _DeviceId;

        /// <summary>displayId</summary>
        [JsonField("displayId")]
        public string DisplayId { get { return _DisplayId; } set { _DisplayId = value; } }
        private string _DisplayId;

        /// <summary>createdAt ISO 8601 text, sent unchanged.</summary>
        [JsonField("createdAt")]
        public string CreatedAt { get { return _CreatedAt; } set { _CreatedAt = value; } }
        private string _CreatedAt;

        /// <summary>location</summary>
        [JsonField("location")]
        public WallboardScanLocation Location { get { return _Location; } set { _Location = value; } }
        private WallboardScanLocation _Location;

    }

    /// <summary>One display's selected orientation; null means no configured layout.</summary>
    public sealed class WallboardDisplayResponse
    {
        /// <summary>layout</summary>
        [JsonField("layout")]
        public Wallboard Layout { get { return _Layout; } set { _Layout = value; } }
        private Wallboard _Layout;

        /// <summary>revision</summary>
        [JsonField("revision")]
        public string Revision { get { return _Revision; } set { _Revision = value; } }
        private string _Revision;

        /// <summary>dateFormat</summary>
        [JsonField("dateFormat")]
        public string DateFormat { get { return _DateFormat; } set { _DateFormat = value; } }
        private string _DateFormat;

    }

    /// <summary>The selected location's canonical identity and stored name, without other location metadata.</summary>
    public sealed class WallboardLocationInfoResponse
    {
        /// <summary>locationKid</summary>
        [JsonField("locationKid")]
        public string LocationKid { get { return _LocationKid; } set { _LocationKid = value; } }
        private string _LocationKid;

        /// <summary>name</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

    }

    /// <summary>A location's canonical identity, name and WGS84 coordinates in decimal degrees.</summary>
    public sealed class WallboardLocationMapItem
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>name</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

        /// <summary>latitude</summary>
        [JsonField("latitude")]
        public double? Latitude { get { return _Latitude; } set { _Latitude = value; } }
        private double? _Latitude;

        /// <summary>longitude</summary>
        [JsonField("longitude")]
        public double? Longitude { get { return _Longitude; } set { _Longitude = value; } }
        private double? _Longitude;

    }

    /// <summary>Authorized visible locations with valid coordinates, never a partial catalogue.</summary>
    public sealed class WallboardLocationMapResponse
    {
        /// <summary>fetchedAtUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("fetchedAtUtc")]
        public string FetchedAtUtc { get { return _FetchedAtUtc; } set { _FetchedAtUtc = value; } }
        private string _FetchedAtUtc;

        /// <summary>refreshAfterSeconds</summary>
        [JsonField("refreshAfterSeconds")]
        public int? RefreshAfterSeconds { get { return _RefreshAfterSeconds; } set { _RefreshAfterSeconds = value; } }
        private int? _RefreshAfterSeconds;

        /// <summary>items</summary>
        [JsonField("items")]
        public WallboardLocationMapItem[] Items { get { return _Items; } set { _Items = value; } }
        private WallboardLocationMapItem[] _Items;

    }

    /// <summary>WallboardPage</summary>
    public sealed class WallboardPage
    {
        /// <summary>n</summary>
        [JsonField("n")]
        public string N { get { return _N; } set { _N = value; } }
        private string _N;

        /// <summary>d</summary>
        [JsonField("d")]
        public int? D { get { return _D; } set { _D = value; } }
        private int? _D;

        /// <summary>s</summary>
        [JsonField("s")]
        public WallboardWidget[] S { get { return _S; } set { _S = value; } }
        private WallboardWidget[] _S;

    }

    /// <summary>WallboardPairingInfo</summary>
    public sealed class WallboardPairingInfo
    {
        /// <summary>pairingId</summary>
        [JsonField("pairingId")]
        public string PairingId { get { return _PairingId; } set { _PairingId = value; } }
        private string _PairingId;

        /// <summary>displayId</summary>
        [JsonField("displayId")]
        public string DisplayId { get { return _DisplayId; } set { _DisplayId = value; } }
        private string _DisplayId;

        /// <summary>expiresAt ISO 8601 text, sent unchanged.</summary>
        [JsonField("expiresAt")]
        public string ExpiresAt { get { return _ExpiresAt; } set { _ExpiresAt = value; } }
        private string _ExpiresAt;

        /// <summary>approved</summary>
        [JsonField("approved")]
        public bool? Approved { get { return _Approved; } set { _Approved = value; } }
        private bool? _Approved;

    }

    /// <summary>WallboardPairingStarted</summary>
    public sealed class WallboardPairingStarted
    {
        /// <summary>pairingId</summary>
        [JsonField("pairingId")]
        public string PairingId { get { return _PairingId; } set { _PairingId = value; } }
        private string _PairingId;

        /// <summary>deviceCode</summary>
        [JsonField("deviceCode")]
        public string DeviceCode { get { return _DeviceCode; } set { _DeviceCode = value; } }
        private string _DeviceCode;

        /// <summary>displayId</summary>
        [JsonField("displayId")]
        public string DisplayId { get { return _DisplayId; } set { _DisplayId = value; } }
        private string _DisplayId;

        /// <summary>expiresAt ISO 8601 text, sent unchanged.</summary>
        [JsonField("expiresAt")]
        public string ExpiresAt { get { return _ExpiresAt; } set { _ExpiresAt = value; } }
        private string _ExpiresAt;

        /// <summary>intervalSeconds</summary>
        [JsonField("intervalSeconds")]
        public int? IntervalSeconds { get { return _IntervalSeconds; } set { _IntervalSeconds = value; } }
        private int? _IntervalSeconds;

    }

    /// <summary>WallboardPairingToken</summary>
    public sealed class WallboardPairingToken
    {
        /// <summary>status</summary>
        [JsonField("status")]
        public string Status { get { return _Status; } set { _Status = value; } }
        private string _Status;

        /// <summary>accessToken</summary>
        [JsonField("accessToken")]
        public string AccessToken { get { return _AccessToken; } set { _AccessToken = value; } }
        private string _AccessToken;

        /// <summary>expiresIn</summary>
        [JsonField("expiresIn")]
        public long? ExpiresIn { get { return _ExpiresIn; } set { _ExpiresIn = value; } }
        private long? _ExpiresIn;

        /// <summary>displayId</summary>
        [JsonField("displayId")]
        public string DisplayId { get { return _DisplayId; } set { _DisplayId = value; } }
        private string _DisplayId;

    }

    /// <summary>Configured dated calendars and anonymous current reservations in location-local time.</summary>
    public sealed class WallboardReservationCalendarResponse
    {
        /// <summary>locationKid</summary>
        [JsonField("locationKid")]
        public string LocationKid { get { return _LocationKid; } set { _LocationKid = value; } }
        private string _LocationKid;

        /// <summary>groups</summary>
        [JsonField("groups")]
        public LocationBookingCalendarGroup[] Groups { get { return _Groups; } set { _Groups = value; } }
        private LocationBookingCalendarGroup[] _Groups;

        /// <summary>timeZone</summary>
        [JsonField("timeZone")]
        public string TimeZone { get { return _TimeZone; } set { _TimeZone = value; } }
        private string _TimeZone;

        /// <summary>from ISO 8601 text, sent unchanged.</summary>
        [JsonField("from")]
        public string From { get { return _From; } set { _From = value; } }
        private string _From;

        /// <summary>days</summary>
        [JsonField("days")]
        public int? Days { get { return _Days; } set { _Days = value; } }
        private int? _Days;

        /// <summary>reservations</summary>
        [JsonField("reservations")]
        public WallboardAnonymousReservation[] Reservations { get { return _Reservations; } set { _Reservations = value; } }
        private WallboardAnonymousReservation[] _Reservations;

    }

    /// <summary>WallboardScanLocation</summary>
    public sealed class WallboardScanLocation
    {
        /// <summary>latitude</summary>
        [JsonField("latitude")]
        public double? Latitude { get { return _Latitude; } set { _Latitude = value; } }
        private double? _Latitude;

        /// <summary>longitude</summary>
        [JsonField("longitude")]
        public double? Longitude { get { return _Longitude; } set { _Longitude = value; } }
        private double? _Longitude;

        /// <summary>accuracyMeters</summary>
        [JsonField("accuracyMeters")]
        public double? AccuracyMeters { get { return _AccuracyMeters; } set { _AccuracyMeters = value; } }
        private double? _AccuracyMeters;

        /// <summary>capturedAt ISO 8601 text, sent unchanged.</summary>
        [JsonField("capturedAt")]
        public string CapturedAt { get { return _CapturedAt; } set { _CapturedAt = value; } }
        private string _CapturedAt;

    }

    /// <summary>WallboardWidget</summary>
    public sealed class WallboardWidget
    {
        /// <summary>t</summary>
        [JsonField("t")]
        public int? T { get { return _T; } set { _T = value; } }
        private int? _T;

        /// <summary>k</summary>
        [JsonField("k")]
        public string K { get { return _K; } set { _K = value; } }
        private string _K;

        /// <summary>r</summary>
        [JsonField("r")]
        public int[] R { get { return _R; } set { _R = value; } }
        private int[] _R;

    }

    /// <summary>Actual SoapInfo event. Missing duration/amounts remain null; quantity is never inferred from duration.</summary>
    public sealed class WashDocChartDosing
    {
        /// <summary>ms2000</summary>
        [JsonField("ms2000")]
        public long? Ms2000 { get { return _Ms2000; } set { _Ms2000 = value; } }
        private long? _Ms2000;

        /// <summary>name</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

        /// <summary>durationMs</summary>
        [JsonField("durationMs")]
        public long? DurationMs { get { return _DurationMs; } set { _DurationMs = value; } }
        private long? _DurationMs;

        /// <summary>volumeMl</summary>
        [JsonField("volumeMl")]
        public double? VolumeMl { get { return _VolumeMl; } set { _VolumeMl = value; } }
        private double? _VolumeMl;

        /// <summary>massGrams</summary>
        [JsonField("massGrams")]
        public double? MassGrams { get { return _MassGrams; } set { _MassGrams = value; } }
        private double? _MassGrams;

        /// <summary>process</summary>
        [JsonField("process")]
        public string Process { get { return _Process; } set { _Process = value; } }
        private string _Process;

        /// <summary>step</summary>
        [JsonField("step")]
        public string Step { get { return _Step; } set { _Step = value; } }
        private string _Step;

    }

    /// <summary>A stored Cycle, Process, CycleSub or Error transition. Process retains the legacy eProcess byte, independently of newer cycle enums. Stable name/value and localization key are independent of the display label.</summary>
    public sealed class WashDocChartEvent
    {
        /// <summary>ms2000</summary>
        [JsonField("ms2000")]
        public long? Ms2000 { get { return _Ms2000; } set { _Ms2000 = value; } }
        private long? _Ms2000;

        /// <summary>kind</summary>
        [JsonField("kind")]
        public string Kind { get { return _Kind; } set { _Kind = value; } }
        private string _Kind;

        /// <summary>name</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

        /// <summary>value</summary>
        [JsonField("value")]
        public double? Value { get { return _Value; } set { _Value = value; } }
        private double? _Value;

        /// <summary>label</summary>
        [JsonField("label")]
        public string Label { get { return _Label; } set { _Label = value; } }
        private string _Label;

        /// <summary>localization</summary>
        [JsonField("localization")]
        public string Localization { get { return _Localization; } set { _Localization = value; } }
        private string _Localization;

        /// <summary>isCalculated</summary>
        [JsonField("isCalculated")]
        public bool? IsCalculated { get { return _IsCalculated; } set { _IsCalculated = value; } }
        private bool? _IsCalculated;

        /// <summary>Set on device-originated error events so renderers can distinguish them from archived terminal events.</summary>
        [JsonField("isMachineError")]
        public bool? IsMachineError { get { return _IsMachineError; } set { _IsMachineError = value; } }
        private bool? _IsMachineError;

    }

    /// <summary>One stored timestamp. Null values break curves. Edge samples anchor drawing but are outside the visible window.</summary>
    public sealed class WashDocChartPoint
    {
        /// <summary>ms2000</summary>
        [JsonField("ms2000")]
        public long? Ms2000 { get { return _Ms2000; } set { _Ms2000 = value; } }
        private long? _Ms2000;

        /// <summary>value</summary>
        [JsonField("value")]
        public double? Value { get { return _Value; } set { _Value = value; } }
        private double? _Value;

        /// <summary>isCalculated</summary>
        [JsonField("isCalculated")]
        public bool? IsCalculated { get { return _IsCalculated; } set { _IsCalculated = value; } }
        private bool? _IsCalculated;

        /// <summary>isEdge</summary>
        [JsonField("isEdge")]
        public bool? IsEdge { get { return _IsEdge; } set { _IsEdge = value; } }
        private bool? _IsEdge;

        /// <summary>unit</summary>
        [JsonField("unit")]
        public string Unit { get { return _Unit; } set { _Unit = value; } }
        private string _Unit;

    }

    /// <summary>Renderer-independent WashDoc measurements. All times are UTC milliseconds since 2000-01-01.</summary>
    public sealed class WashDocChartResponse
    {
        /// <summary>cycleKid</summary>
        [JsonField("cycleKid")]
        public string CycleKid { get { return _CycleKid; } set { _CycleKid = value; } }
        private string _CycleKid;

        /// <summary>unitKid</summary>
        [JsonField("unitKid")]
        public string UnitKid { get { return _UnitKid; } set { _UnitKid = value; } }
        private string _UnitKid;

        /// <summary>unitName</summary>
        [JsonField("unitName")]
        public string UnitName { get { return _UnitName; } set { _UnitName = value; } }
        private string _UnitName;

        /// <summary>finished</summary>
        [JsonField("finished")]
        public bool? Finished { get { return _Finished; } set { _Finished = value; } }
        private bool? _Finished;

        /// <summary>fromMs2000</summary>
        [JsonField("fromMs2000")]
        public long? FromMs2000 { get { return _FromMs2000; } set { _FromMs2000 = value; } }
        private long? _FromMs2000;

        /// <summary>toMs2000</summary>
        [JsonField("toMs2000")]
        public long? ToMs2000 { get { return _ToMs2000; } set { _ToMs2000 = value; } }
        private long? _ToMs2000;

        /// <summary>startedMs2000</summary>
        [JsonField("startedMs2000")]
        public long? StartedMs2000 { get { return _StartedMs2000; } set { _StartedMs2000 = value; } }
        private long? _StartedMs2000;

        /// <summary>endedMs2000</summary>
        [JsonField("endedMs2000")]
        public long? EndedMs2000 { get { return _EndedMs2000; } set { _EndedMs2000 = value; } }
        private long? _EndedMs2000;

        /// <summary>series</summary>
        [JsonField("series")]
        public WashDocChartSeries[] Series { get { return _Series; } set { _Series = value; } }
        private WashDocChartSeries[] _Series;

        /// <summary>events</summary>
        [JsonField("events")]
        public WashDocChartEvent[] Events { get { return _Events; } set { _Events = value; } }
        private WashDocChartEvent[] _Events;

        /// <summary>signals</summary>
        [JsonField("signals")]
        public WashDocChartSignal[] Signals { get { return _Signals; } set { _Signals = value; } }
        private WashDocChartSignal[] _Signals;

        /// <summary>dosing</summary>
        [JsonField("dosing")]
        public WashDocChartDosing[] Dosing { get { return _Dosing; } set { _Dosing = value; } }
        private WashDocChartDosing[] _Dosing;

        /// <summary>presentation</summary>
        [JsonField("presentation")]
        public WashDocPresentation Presentation { get { return _Presentation; } set { _Presentation = value; } }
        private WashDocPresentation _Presentation;

    }

    /// <summary>A sparse measurement or target series. Unit is null when not known or not uniform. Raw values are not visual band coordinates.</summary>
    public sealed class WashDocChartSeries
    {
        /// <summary>kind</summary>
        [JsonField("kind")]
        public string Kind { get { return _Kind; } set { _Kind = value; } }
        private string _Kind;

        /// <summary>name</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

        /// <summary>label</summary>
        [JsonField("label")]
        public string Label { get { return _Label; } set { _Label = value; } }
        private string _Label;

        /// <summary>localization</summary>
        [JsonField("localization")]
        public string Localization { get { return _Localization; } set { _Localization = value; } }
        private string _Localization;

        /// <summary>group</summary>
        [JsonField("group")]
        public string Group { get { return _Group; } set { _Group = value; } }
        private string _Group;

        /// <summary>role</summary>
        [JsonField("role")]
        public string Role { get { return _Role; } set { _Role = value; } }
        private string _Role;

        /// <summary>unit</summary>
        [JsonField("unit")]
        public string Unit { get { return _Unit; } set { _Unit = value; } }
        private string _Unit;

        /// <summary>step</summary>
        [JsonField("step")]
        public bool? Step { get { return _Step; } set { _Step = value; } }
        private bool? _Step;

        /// <summary>points</summary>
        [JsonField("points")]
        public WashDocChartPoint[] Points { get { return _Points; } set { _Points = value; } }
        private WashDocChartPoint[] _Points;

    }

    /// <summary>Actual InOutletHeat changes interpreted by the trusted machine profile. Null means unknown or inapplicable, never off. Holds until next stored change.</summary>
    public sealed class WashDocChartSignal
    {
        /// <summary>ms2000</summary>
        [JsonField("ms2000")]
        public long? Ms2000 { get { return _Ms2000; } set { _Ms2000 = value; } }
        private long? _Ms2000;

        /// <summary>flags</summary>
        [JsonField("flags")]
        public int? Flags { get { return _Flags; } set { _Flags = value; } }
        private int? _Flags;

        /// <summary>heat</summary>
        [JsonField("heat")]
        public bool? Heat { get { return _Heat; } set { _Heat = value; } }
        private bool? _Heat;

        /// <summary>inlet</summary>
        [JsonField("inlet")]
        public bool? Inlet { get { return _Inlet; } set { _Inlet = value; } }
        private bool? _Inlet;

        /// <summary>outlet</summary>
        [JsonField("outlet")]
        public bool? Outlet { get { return _Outlet; } set { _Outlet = value; } }
        private bool? _Outlet;

        /// <summary>isCalculated</summary>
        [JsonField("isCalculated")]
        public bool? IsCalculated { get { return _IsCalculated; } set { _IsCalculated = value; } }
        private bool? _IsCalculated;

        /// <summary>Alliance dryer airflow switch. Null for other protocols or unknown input.</summary>
        [JsonField("airflow")]
        public bool? Airflow { get { return _Airflow; } set { _Airflow = value; } }
        private bool? _Airflow;

    }

    /// <summary>Server-selected presentation for the original, decoded UnitType. Group order is a preference, not a measurement filter.</summary>
    public sealed class WashDocPresentation
    {
        /// <summary>unitType</summary>
        [JsonField("unitType")]
        public int? UnitType { get { return _UnitType; } set { _UnitType = value; } }
        private int? _UnitType;

        /// <summary>kind</summary>
        [JsonField("kind")]
        public string Kind { get { return _Kind; } set { _Kind = value; } }
        private string _Kind;

        /// <summary>groupOrder</summary>
        [JsonField("groupOrder")]
        public string[] GroupOrder { get { return _GroupOrder; } set { _GroupOrder = value; } }
        private string[] _GroupOrder;

    }

    /// <summary>Public tenant-wide count; does not expose or grant access to any individual account.</summary>
    public sealed class ActiveUsersResponse
    {
        /// <summary>The configured site's tenant KID.</summary>
        [JsonField("tenantKid")]
        public string TenantKid { get { return _TenantKid; } set { _TenantKid = value; } }
        private string _TenantKid;

        /// <summary>Distinct qualifying bank/user pairs, including a genuine zero when no pairs match.</summary>
        [JsonField("count")]
        public long? Count { get { return _Count; } set { _Count = value; } }
        private long? _Count;

        /// <summary>The fixed 100-day lookback.</summary>
        [JsonField("lookbackDays")]
        public int? LookbackDays { get { return _LookbackDays; } set { _LookbackDays = value; } }
        private int? _LookbackDays;

        /// <summary>Exclusive UTC lower bound used for Log7.MS2000. ISO 8601 text, sent unchanged.</summary>
        [JsonField("sinceUtc")]
        public string SinceUtc { get { return _SinceUtc; } set { _SinceUtc = value; } }
        private string _SinceUtc;

        /// <summary>UTC time used for this cached count; it may be up to 5 minutes old. ISO 8601 text, sent unchanged.</summary>
        [JsonField("measuredAtUtc")]
        public string MeasuredAtUtc { get { return _MeasuredAtUtc; } set { _MeasuredAtUtc = value; } }
        private string _MeasuredAtUtc;

    }

    /// <summary>Describes public service availability without exposing database or customer data.</summary>
    public sealed class ApiStatusResponse
    {
        /// <summary>The public service name.</summary>
        [JsonField("service")]
        public string Service { get { return _Service; } set { _Service = value; } }
        private string _Service;

        /// <summary>The service availability.</summary>
        [JsonField("status")]
        public string Status { get { return _Status; } set { _Status = value; } }
        private string _Status;

        /// <summary>The API contract version.</summary>
        [JsonField("apiVersion")]
        public string ApiVersion { get { return _ApiVersion; } set { _ApiVersion = value; } }
        private string _ApiVersion;

    }

    /// <summary>Public presentation for the shared chart, without business data or credentials.</summary>
    public sealed class CycleChartPresentationResponse
    {
        /// <summary>Culture selected by Accept-Language.</summary>
        [JsonField("language")]
        public string Language { get { return _Language; } set { _Language = value; } }
        private string _Language;

        /// <summary>Localized graph labels, help and status messages from the portal resources.</summary>
        [JsonField("messages")]
        public Dictionary<string, string> Messages { get { return _Messages; } set { _Messages = value; } }
        private Dictionary<string, string> _Messages;

        /// <summary>Stable enum identifiers for grouped controls.</summary>
        [JsonField("stateNames")]
        public Dictionary<string, string> StateNames { get { return _StateNames; } set { _StateNames = value; } }
        private Dictionary<string, string> _StateNames;

    }

    /// <summary>Opaque image identity: eIcon name for an icon alone, otherwise canonical Kid.ToString().</summary>
    public sealed class IconPresentationResponse
    {
        /// <summary>iconKid</summary>
        [JsonField("iconKid")]
        public string IconKid { get { return _IconKid; } set { _IconKid = value; } }
        private string _IconKid;

    }

    /// <summary>Minimal public site-tenant machine display, without resident or payment fields.</summary>
    public sealed class LiveMachineResponse
    {
        /// <summary>unitKid</summary>
        [JsonField("unitKid")]
        public string UnitKid { get { return _UnitKid; } set { _UnitKid = value; } }
        private string _UnitKid;

        /// <summary>unitName</summary>
        [JsonField("unitName")]
        public string UnitName { get { return _UnitName; } set { _UnitName = value; } }
        private string _UnitName;

        /// <summary>locationName</summary>
        [JsonField("locationName")]
        public string LocationName { get { return _LocationName; } set { _LocationName = value; } }
        private string _LocationName;

        /// <summary>startedAtUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("startedAtUtc")]
        public string StartedAtUtc { get { return _StartedAtUtc; } set { _StartedAtUtc = value; } }
        private string _StartedAtUtc;

        /// <summary>doneAtUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("doneAtUtc")]
        public string DoneAtUtc { get { return _DoneAtUtc; } set { _DoneAtUtc = value; } }
        private string _DoneAtUtc;

        /// <summary>temperature</summary>
        [JsonField("temperature")]
        public double? Temperature { get { return _Temperature; } set { _Temperature = value; } }
        private double? _Temperature;

    }

    /// <summary>Public thumbnail URL and relative portal destination; no original or sensor metadata.</summary>
    public sealed class PublicCameraPhoto
    {
        /// <summary>thumbnailUrl</summary>
        [JsonField("thumbnailUrl")]
        public string ThumbnailUrl { get { return _ThumbnailUrl; } set { _ThumbnailUrl = value; } }
        private string _ThumbnailUrl;

        /// <summary>workspacePath</summary>
        [JsonField("workspacePath")]
        public string WorkspacePath { get { return _WorkspacePath; } set { _WorkspacePath = value; } }
        private string _WorkspacePath;

    }

    /// <summary>Explicitly public, minimal WashDoc presentation. GraphSvg is text-free first-party SVG, not a raw measurement table.</summary>
    public sealed class PublicCycleWidgetResponse
    {
        /// <summary>cycleKid</summary>
        [JsonField("cycleKid")]
        public string CycleKid { get { return _CycleKid; } set { _CycleKid = value; } }
        private string _CycleKid;

        /// <summary>unitKid</summary>
        [JsonField("unitKid")]
        public string UnitKid { get { return _UnitKid; } set { _UnitKid = value; } }
        private string _UnitKid;

        /// <summary>unitName</summary>
        [JsonField("unitName")]
        public string UnitName { get { return _UnitName; } set { _UnitName = value; } }
        private string _UnitName;

        /// <summary>locationName</summary>
        [JsonField("locationName")]
        public string LocationName { get { return _LocationName; } set { _LocationName = value; } }
        private string _LocationName;

        /// <summary>startedAtUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("startedAtUtc")]
        public string StartedAtUtc { get { return _StartedAtUtc; } set { _StartedAtUtc = value; } }
        private string _StartedAtUtc;

        /// <summary>endedAtUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("endedAtUtc")]
        public string EndedAtUtc { get { return _EndedAtUtc; } set { _EndedAtUtc = value; } }
        private string _EndedAtUtc;

        /// <summary>finished</summary>
        [JsonField("finished")]
        public bool? Finished { get { return _Finished; } set { _Finished = value; } }
        private bool? _Finished;

        /// <summary>graphSvg</summary>
        [JsonField("graphSvg")]
        public string GraphSvg { get { return _GraphSvg; } set { _GraphSvg = value; } }
        private string _GraphSvg;

        /// <summary>refreshAfterSeconds</summary>
        [JsonField("refreshAfterSeconds")]
        public int? RefreshAfterSeconds { get { return _RefreshAfterSeconds; } set { _RefreshAfterSeconds = value; } }
        private int? _RefreshAfterSeconds;

        /// <summary>cycleKidText</summary>
        [JsonField("cycleKidText")]
        public string CycleKidText { get { return _CycleKidText; } set { _CycleKidText = value; } }
        private string _CycleKidText;

    }

    /// <summary>Public identity, display names and error code; no raw state payload.</summary>
    public sealed class PublicMachineError
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>name</summary>
        [JsonField("name")]
        public string Name { get { return _Name; } set { _Name = value; } }
        private string _Name;

        /// <summary>bankName</summary>
        [JsonField("bankName")]
        public string BankName { get { return _BankName; } set { _BankName = value; } }
        private string _BankName;

        /// <summary>locationName</summary>
        [JsonField("locationName")]
        public string LocationName { get { return _LocationName; } set { _LocationName = value; } }
        private string _LocationName;

        /// <summary>errorId</summary>
        [JsonField("errorId")]
        public string ErrorId { get { return _ErrorId; } set { _ErrorId = value; } }
        private string _ErrorId;

    }

    /// <summary>Public machine-error page, with a protected next-page cursor and refresh interval.</summary>
    public sealed class PublicMachineErrorsPage
    {
        /// <summary>items</summary>
        [JsonField("items")]
        public PublicMachineError[] Items { get { return _Items; } set { _Items = value; } }
        private PublicMachineError[] _Items;

        /// <summary>nextCursor</summary>
        [JsonField("nextCursor")]
        public string NextCursor { get { return _NextCursor; } set { _NextCursor = value; } }
        private string _NextCursor;

        /// <summary>refreshAfterSeconds</summary>
        [JsonField("refreshAfterSeconds")]
        public int? RefreshAfterSeconds { get { return _RefreshAfterSeconds; } set { _RefreshAfterSeconds = value; } }
        private int? _RefreshAfterSeconds;

    }

    /// <summary>Minimal public unit display and expected timing.</summary>
    public sealed class PublicScopedProgressItem
    {
        /// <summary>Canonical site-bound unit identity.</summary>
        [JsonField("unitKid")]
        public string UnitKid { get { return _UnitKid; } set { _UnitKid = value; } }
        private string _UnitKid;

        /// <summary>Localized unit name.</summary>
        [JsonField("unitName")]
        public string UnitName { get { return _UnitName; } set { _UnitName = value; } }
        private string _UnitName;

        /// <summary>Localized location name.</summary>
        [JsonField("locationName")]
        public string LocationName { get { return _LocationName; } set { _LocationName = value; } }
        private string _LocationName;

        /// <summary>Expected start or null for unknown timing. ISO 8601 text, sent unchanged.</summary>
        [JsonField("startedAtUtc")]
        public string StartedAtUtc { get { return _StartedAtUtc; } set { _StartedAtUtc = value; } }
        private string _StartedAtUtc;

        /// <summary>Expected end or null for unknown timing. ISO 8601 text, sent unchanged.</summary>
        [JsonField("doneAtUtc")]
        public string DoneAtUtc { get { return _DoneAtUtc; } set { _DoneAtUtc = value; } }
        private string _DoneAtUtc;

        /// <summary>progress</summary>
        [JsonField("progress")]
        public UnitProgressResponse Progress { get { return _Progress; } set { _Progress = value; } }
        private UnitProgressResponse _Progress;

    }

    /// <summary>A bounded page of public progress for the exact site-bound scope.</summary>
    public sealed class PublicScopedProgressResponse
    {
        /// <summary>Requested canonical KID.</summary>
        [JsonField("scopeKid")]
        public string ScopeKid { get { return _ScopeKid; } set { _ScopeKid = value; } }
        private string _ScopeKid;

        /// <summary>Unit, Location or Bank enum name.</summary>
        [JsonField("scopeKind")]
        public string ScopeKind { get { return _ScopeKind; } set { _ScopeKind = value; } }
        private string _ScopeKind;

        /// <summary>UTC calculation time. ISO 8601 text, sent unchanged.</summary>
        [JsonField("calculatedAtUtc")]
        public string CalculatedAtUtc { get { return _CalculatedAtUtc; } set { _CalculatedAtUtc = value; } }
        private string _CalculatedAtUtc;

        /// <summary>Recommended refresh interval.</summary>
        [JsonField("refreshAfterSeconds")]
        public int? RefreshAfterSeconds { get { return _RefreshAfterSeconds; } set { _RefreshAfterSeconds = value; } }
        private int? _RefreshAfterSeconds;

        /// <summary>Public units in numeric identity order.</summary>
        [JsonField("items")]
        public PublicScopedProgressItem[] Items { get { return _Items; } set { _Items = value; } }
        private PublicScopedProgressItem[] _Items;

        /// <summary>Opaque next-page cursor, or null after the last page.</summary>
        [JsonField("nextCursor")]
        public string NextCursor { get { return _NextCursor; } set { _NextCursor = value; } }
        private string _NextCursor;

    }

    /// <summary>Public presentation selected by this API site's trusted tenant.</summary>
    public sealed class PublicWidgetPresentationResponse
    {
        /// <summary>Resolved supported culture for labels, names and number formatting.</summary>
        [JsonField("language")]
        public string Language { get { return _Language; } set { _Language = value; } }
        private string _Language;

        /// <summary>Hyphen-separated RGB hex palette for the API's circle SVGs.</summary>
        [JsonField("colors")]
        public string Colors { get { return _Colors; } set { _Colors = value; } }
        private string _Colors;

        /// <summary>RGB hex background inside the progress circle.</summary>
        [JsonField("background")]
        public string Background { get { return _Background; } set { _Background = value; } }
        private string _Background;

        /// <summary>Trusted HTTPS portal origin for the public purchase map, or null when unavailable.</summary>
        [JsonField("webBase")]
        public string WebBase { get { return _WebBase; } set { _WebBase = value; } }
        private string _WebBase;

        /// <summary>Existing localized portal text keys used by the widgets; contains no account data.</summary>
        [JsonField("labels")]
        public Dictionary<string, string> Labels { get { return _Labels; } set { _Labels = value; } }
        private Dictionary<string, string> _Labels;

        /// <summary>Public browser Maps key, restricted by HTTP referrer at Google; never a server credential. Null when maps are not configured.</summary>
        [JsonField("googleMapsBrowserKey")]
        public string GoogleMapsBrowserKey { get { return _GoogleMapsBrowserKey; } set { _GoogleMapsBrowserKey = value; } }
        private string _GoogleMapsBrowserKey;

        /// <summary>Trusted tenant's wallboard map renderer: google or maptiler. Applies to LocationMap (36), purchase-map (7) and revenue heatmap (8); other maps retain their current renderer.</summary>
        [JsonField("mapProvider")]
        public string MapProvider { get { return _MapProvider; } set { _MapProvider = value; } }
        private string _MapProvider;

        /// <summary>Public MapTiler browser key, restricted by allowed HTTP origins at MapTiler; never a server credential. Null when disabled or not configured. An enabled provider without its key is unavailable and must not silently change providers.</summary>
        [JsonField("mapTilerBrowserKey")]
        public string MapTilerBrowserKey { get { return _MapTilerBrowserKey; } set { _MapTilerBrowserKey = value; } }
        private string _MapTilerBrowserKey;

        /// <summary>Public tenant branding icon. Local assets use the configured tenant Web origin; null if that origin is unavailable.</summary>
        [JsonField("brandIconUrl")]
        public string BrandIconUrl { get { return _BrandIconUrl; } set { _BrandIconUrl = value; } }
        private string _BrandIconUrl;

        /// <summary>Display name from the trusted tenant's branding profile.</summary>
        [JsonField("brandName")]
        public string BrandName { get { return _BrandName; } set { _BrandName = value; } }
        private string _BrandName;

        /// <summary>Light-presentation tenant logo; local paths use the configured HTTPS Web origin, or null if unavailable.</summary>
        [JsonField("brandLogoUrl")]
        public string BrandLogoUrl { get { return _BrandLogoUrl; } set { _BrandLogoUrl = value; } }
        private string _BrandLogoUrl;

        /// <summary>Dark-presentation tenant logo; local paths use the configured HTTPS Web origin, or null if unavailable.</summary>
        [JsonField("brandDarkLogoUrl")]
        public string BrandDarkLogoUrl { get { return _BrandDarkLogoUrl; } set { _BrandDarkLogoUrl = value; } }
        private string _BrandDarkLogoUrl;

        /// <summary>Tenant's symbol-only light logo, or null when this variant is unavailable.</summary>
        [JsonField("brandLogoMarkUrl")]
        public string BrandLogoMarkUrl { get { return _BrandLogoMarkUrl; } set { _BrandLogoMarkUrl = value; } }
        private string _BrandLogoMarkUrl;

        /// <summary>Tenant's symbol-only dark logo, or null when this variant is unavailable.</summary>
        [JsonField("brandDarkLogoMarkUrl")]
        public string BrandDarkLogoMarkUrl { get { return _BrandDarkLogoMarkUrl; } set { _BrandDarkLogoMarkUrl = value; } }
        private string _BrandDarkLogoMarkUrl;

        /// <summary>Tenant's text-only light logo, or null when this variant is unavailable.</summary>
        [JsonField("brandLogoWordmarkUrl")]
        public string BrandLogoWordmarkUrl { get { return _BrandLogoWordmarkUrl; } set { _BrandLogoWordmarkUrl = value; } }
        private string _BrandLogoWordmarkUrl;

        /// <summary>Tenant's text-only dark logo, or null when this variant is unavailable.</summary>
        [JsonField("brandDarkLogoWordmarkUrl")]
        public string BrandDarkLogoWordmarkUrl { get { return _BrandDarkLogoWordmarkUrl; } set { _BrandDarkLogoWordmarkUrl = value; } }
        private string _BrandDarkLogoWordmarkUrl;

        /// <summary>Public validated CSS custom properties for this tenant's light presentation.</summary>
        [JsonField("brandLightTokens")]
        public Dictionary<string, string> BrandLightTokens { get { return _BrandLightTokens; } set { _BrandLightTokens = value; } }
        private Dictionary<string, string> _BrandLightTokens;

        /// <summary>Public validated CSS custom properties for this tenant's dark presentation.</summary>
        [JsonField("brandDarkTokens")]
        public Dictionary<string, string> BrandDarkTokens { get { return _BrandDarkTokens; } set { _BrandDarkTokens = value; } }
        private Dictionary<string, string> _BrandDarkTokens;

    }

    /// <summary>Purchase count and total for one currency; no currency conversion is performed.</summary>
    public sealed class PurchaseCurrencySnapshot
    {
        /// <summary>Stored currency code; null represents purchases with no currency code.</summary>
        [JsonField("currency")]
        public string Currency { get { return _Currency; } set { _Currency = value; } }
        private string _Currency;

        /// <summary>Number of matching purchase rows for this currency.</summary>
        [JsonField("count")]
        public long? Count { get { return _Count; } set { _Count = value; } }
        private long? _Count;

        /// <summary>Positive total in major currency units (negated stored Amount divided by 100).</summary>
        [JsonField("amount")]
        public double? Amount { get { return _Amount; } set { _Amount = value; } }
        private double? _Amount;

    }

    /// <summary>Total revenue at a coordinate across all retained purchases, independent of the coin limit.</summary>
    public sealed class PurchaseHeatmapPoint
    {
        /// <summary>latitude</summary>
        [JsonField("latitude")]
        public double? Latitude { get { return _Latitude; } set { _Latitude = value; } }
        private double? _Latitude;

        /// <summary>longitude</summary>
        [JsonField("longitude")]
        public double? Longitude { get { return _Longitude; } set { _Longitude = value; } }
        private double? _Longitude;

        /// <summary>amount</summary>
        [JsonField("amount")]
        public double? Amount { get { return _Amount; } set { _Amount = value; } }
        private double? _Amount;

    }

    /// <summary>Canonical transaction KID and UTC display time (original MS2000 without an offset). Amount is positive major units; currencies are not converted.</summary>
    public sealed class PurchaseMapPoint
    {
        /// <summary>kid</summary>
        [JsonField("kid")]
        public string Kid { get { return _Kid; } set { _Kid = value; } }
        private string _Kid;

        /// <summary>latitude</summary>
        [JsonField("latitude")]
        public double? Latitude { get { return _Latitude; } set { _Latitude = value; } }
        private double? _Latitude;

        /// <summary>longitude</summary>
        [JsonField("longitude")]
        public double? Longitude { get { return _Longitude; } set { _Longitude = value; } }
        private double? _Longitude;

        /// <summary>timestampUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("timestampUtc")]
        public string TimestampUtc { get { return _TimestampUtc; } set { _TimestampUtc = value; } }
        private string _TimestampUtc;

        /// <summary>amount</summary>
        [JsonField("amount")]
        public double? Amount { get { return _Amount; } set { _Amount = value; } }
        private double? _Amount;

    }

    /// <summary>A bounded, public display sample, not a complete transaction ledger.</summary>
    public sealed class PurchaseMapSnapshot
    {
        /// <summary>measuredAtUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("measuredAtUtc")]
        public string MeasuredAtUtc { get { return _MeasuredAtUtc; } set { _MeasuredAtUtc = value; } }
        private string _MeasuredAtUtc;

        /// <summary>refreshAfterSeconds</summary>
        [JsonField("refreshAfterSeconds")]
        public int? RefreshAfterSeconds { get { return _RefreshAfterSeconds; } set { _RefreshAfterSeconds = value; } }
        private int? _RefreshAfterSeconds;

        /// <summary>items</summary>
        [JsonField("items")]
        public PurchaseMapPoint[] Items { get { return _Items; } set { _Items = value; } }
        private PurchaseMapPoint[] _Items;

        /// <summary>Complete retained purchase revenue grouped by coordinates; never limited by the animated coin count.</summary>
        [JsonField("heatmap")]
        public PurchaseHeatmapPoint[] Heatmap { get { return _Heatmap; } set { _Heatmap = value; } }
        private PurchaseHeatmapPoint[] _Heatmap;

    }

    /// <summary>Public purchase aggregate in Log1Hour, cached for up to one minute.</summary>
    public sealed class PurchasesResponse
    {
        /// <summary>Configured site tenant.</summary>
        [JsonField("tenantKid")]
        public string TenantKid { get { return _TenantKid; } set { _TenantKid = value; } }
        private string _TenantKid;

        /// <summary>Number of matching purchase rows.</summary>
        [JsonField("count")]
        public long? Count { get { return _Count; } set { _Count = value; } }
        private long? _Count;

        /// <summary>Nominal one-hour window maintained by the database.</summary>
        [JsonField("lookbackHours")]
        public int? LookbackHours { get { return _LookbackHours; } set { _LookbackHours = value; } }
        private int? _LookbackHours;

        /// <summary>Nominal window start; actual rows depend on Log1Hour cleanup. ISO 8601 text, sent unchanged.</summary>
        [JsonField("sinceUtc")]
        public string SinceUtc { get { return _SinceUtc; } set { _SinceUtc = value; } }
        private string _SinceUtc;

        /// <summary>UTC measurement time. ISO 8601 text, sent unchanged.</summary>
        [JsonField("measuredAtUtc")]
        public string MeasuredAtUtc { get { return _MeasuredAtUtc; } set { _MeasuredAtUtc = value; } }
        private string _MeasuredAtUtc;

        /// <summary>One count and amount per stored currency; empty for no matches. No currency conversion.</summary>
        [JsonField("currencies")]
        public PurchaseCurrencySnapshot[] Currencies { get { return _Currencies; } set { _Currencies = value; } }
        private PurchaseCurrencySnapshot[] _Currencies;

    }

    /// <summary>Public count of reservations that have not ended.</summary>
    public sealed class ReservationsStatisticsResponse
    {
        /// <summary>Configured site's canonical tenant KID.</summary>
        [JsonField("tenantKid")]
        public string TenantKid { get { return _TenantKid; } set { _TenantKid = value; } }
        private string _TenantKid;

        /// <summary>Qualifying reservations; zero only for a successful empty count.</summary>
        [JsonField("count")]
        public long? Count { get { return _Count; } set { _Count = value; } }
        private long? _Count;

        /// <summary>UTC instant used for the strict reservation-end comparison. ISO 8601 text, sent unchanged.</summary>
        [JsonField("measuredAtUtc")]
        public string MeasuredAtUtc { get { return _MeasuredAtUtc; } set { _MeasuredAtUtc = value; } }
        private string _MeasuredAtUtc;

        /// <summary>Recommended polling interval, 60 seconds.</summary>
        [JsonField("refreshAfterSeconds")]
        public int? RefreshAfterSeconds { get { return _RefreshAfterSeconds; } set { _RefreshAfterSeconds = value; } }
        private int? _RefreshAfterSeconds;

    }

    /// <summary>Public count of machines with an ongoing dated reservation.</summary>
    public sealed class ReservedMachinesStatisticsResponse
    {
        /// <summary>Configured site's canonical tenant KID.</summary>
        [JsonField("tenantKid")]
        public string TenantKid { get { return _TenantKid; } set { _TenantKid = value; } }
        private string _TenantKid;

        /// <summary>Distinct qualifying machines; zero only for a successful empty count.</summary>
        [JsonField("count")]
        public long? Count { get { return _Count; } set { _Count = value; } }
        private long? _Count;

        /// <summary>UTC instant used for the location-local start/end comparison. ISO 8601 text, sent unchanged.</summary>
        [JsonField("measuredAtUtc")]
        public string MeasuredAtUtc { get { return _MeasuredAtUtc; } set { _MeasuredAtUtc = value; } }
        private string _MeasuredAtUtc;

        /// <summary>Recommended polling interval, 60 seconds.</summary>
        [JsonField("refreshAfterSeconds")]
        public int? RefreshAfterSeconds { get { return _RefreshAfterSeconds; } set { _RefreshAfterSeconds = value; } }
        private int? _RefreshAfterSeconds;

    }

    /// <summary>Minimal public site-tenant machine display, without resident or payment fields.</summary>
    public sealed class RunningMachineResponse
    {
        /// <summary>unitKid</summary>
        [JsonField("unitKid")]
        public string UnitKid { get { return _UnitKid; } set { _UnitKid = value; } }
        private string _UnitKid;

        /// <summary>startedAtUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("startedAtUtc")]
        public string StartedAtUtc { get { return _StartedAtUtc; } set { _StartedAtUtc = value; } }
        private string _StartedAtUtc;

        /// <summary>doneAtUtc ISO 8601 text, sent unchanged.</summary>
        [JsonField("doneAtUtc")]
        public string DoneAtUtc { get { return _DoneAtUtc; } set { _DoneAtUtc = value; } }
        private string _DoneAtUtc;

        /// <summary>unitType</summary>
        [JsonField("unitType")]
        public int? UnitType { get { return _UnitType; } set { _UnitType = value; } }
        private int? _UnitType;

        /// <summary>cycle</summary>
        [JsonField("cycle")]
        public int? Cycle { get { return _Cycle; } set { _Cycle = value; } }
        private int? _Cycle;

    }

    /// <summary>Public count of currently running machines.</summary>
    public sealed class RunningMachinesResponse
    {
        /// <summary>Configured site's canonical tenant KID.</summary>
        [JsonField("tenantKid")]
        public string TenantKid { get { return _TenantKid; } set { _TenantKid = value; } }
        private string _TenantKid;

        /// <summary>Distinct qualifying machines; zero only for a successful empty count.</summary>
        [JsonField("count")]
        public long? Count { get { return _Count; } set { _Count = value; } }
        private long? _Count;

        /// <summary>UTC instant used for both strict time comparisons. ISO 8601 text, sent unchanged.</summary>
        [JsonField("measuredAtUtc")]
        public string MeasuredAtUtc { get { return _MeasuredAtUtc; } set { _MeasuredAtUtc = value; } }
        private string _MeasuredAtUtc;

        /// <summary>Recommended polling interval, 15 seconds.</summary>
        [JsonField("refreshAfterSeconds")]
        public int? RefreshAfterSeconds { get { return _RefreshAfterSeconds; } set { _RefreshAfterSeconds = value; } }
        private int? _RefreshAfterSeconds;

    }

    /// <summary>Optional query/header parameters for GetBankAccountLatestPurchase. Null values use API defaults.</summary>
    public sealed class GetBankAccountLatestPurchaseOptions
    {
        /// <summary>userKid</summary>
        public string UserKid { get { return _UserKid; } set { _UserKid = value; } }
        private string _UserKid;

        /// <summary>includeDetails</summary>
        public bool? IncludeDetails { get { return _IncludeDetails; } set { _IncludeDetails = value; } }
        private bool? _IncludeDetails;

    }

    /// <summary>Optional query/header parameters for GetBankAccount. Null values use API defaults.</summary>
    public sealed class GetBankAccountOptions
    {
        /// <summary>First inclusive date in TimeZone; defaults to today. ISO 8601 text, sent unchanged.</summary>
        public string From { get { return _From; } set { _From = value; } }
        private string _From;

        /// <summary>Optional last inclusive date in TimeZone; omitted means no upper date boundary. ISO 8601 text, sent unchanged.</summary>
        public string Through { get { return _Through; } set { _Through = value; } }
        private string _Through;

        /// <summary>IANA/OS time zone for date filters; defaults to Europe/Copenhagen.</summary>
        public string TimeZone { get { return _TimeZone; } set { _TimeZone = value; } }
        private string _TimeZone;

        /// <summary>Settlement period; zero is current. When supplied, replaces the date interval.</summary>
        public int? Period { get { return _Period; } set { _Period = value; } }
        private int? _Period;

        /// <summary>Optional canonical location KID in this bank.</summary>
        public string LocationKid { get { return _LocationKid; } set { _LocationKid = value; } }
        private string _LocationKid;

        /// <summary>Repeated canonical location KIDs (at most 1000).</summary>
        public string[] LocationKids { get { return _LocationKids; } set { _LocationKids = value; } }
        private string[] _LocationKids;

        /// <summary>Optional canonical unit KID in this bank.</summary>
        public string UnitKid { get { return _UnitKid; } set { _UnitKid = value; } }
        private string _UnitKid;

        /// <summary>Repeated canonical unit KIDs in this bank (at most 255).</summary>
        public string[] UnitKids { get { return _UnitKids; } set { _UnitKids = value; } }
        private string[] _UnitKids;

        /// <summary>Optional canonical resident KID in this bank.</summary>
        public string UserKid { get { return _UserKid; } set { _UserKid = value; } }
        private string _UserKid;

        /// <summary>all, debit (negative) or credit (positive).</summary>
        public string Kind { get { return _Kind; } set { _Kind = value; } }
        private string _Kind;

        /// <summary>Include zero postings (default true).</summary>
        public bool? IncludeZero { get { return _IncludeZero; } set { _IncludeZero = value; } }
        private bool? _IncludeZero;

        /// <summary>Include Booking entries (default true).</summary>
        public bool? IncludeBookings { get { return _IncludeBookings; } set { _IncludeBookings = value; } }
        private bool? _IncludeBookings;

        /// <summary>Include Month entries (default true).</summary>
        public bool? IncludeMonthly { get { return _IncludeMonthly; } set { _IncludeMonthly = value; } }
        private bool? _IncludeMonthly;

        /// <summary>Zero-based row offset, at most 100000.</summary>
        public int? Offset { get { return _Offset; } set { _Offset = value; } }
        private int? _Offset;

        /// <summary>Page size 1..200, default 50.</summary>
        public int? Limit { get { return _Limit; } set { _Limit = value; } }
        private int? _Limit;

        /// <summary>deferReversals</summary>
        public bool? DeferReversals { get { return _DeferReversals; } set { _DeferReversals = value; } }
        private bool? _DeferReversals;

        /// <summary>findLatestDayWhenEmpty</summary>
        public bool? FindLatestDayWhenEmpty { get { return _FindLatestDayWhenEmpty; } set { _FindLatestDayWhenEmpty = value; } }
        private bool? _FindLatestDayWhenEmpty;

        /// <summary>deferSelectionMetadata</summary>
        public bool? DeferSelectionMetadata { get { return _DeferSelectionMetadata; } set { _DeferSelectionMetadata = value; } }
        private bool? _DeferSelectionMetadata;

    }

    /// <summary>Optional query/header parameters for GetBankAccountEntry. Null values use API defaults.</summary>
    public sealed class GetBankAccountEntryOptions
    {
        /// <summary>period</summary>
        public int? Period { get { return _Period; } set { _Period = value; } }
        private int? _Period;

    }

    /// <summary>Optional query/header parameters for GetBankAccountEntryTag. Null values use API defaults.</summary>
    public sealed class GetBankAccountEntryTagOptions
    {
        /// <summary>period</summary>
        public int? Period { get { return _Period; } set { _Period = value; } }
        private int? _Period;

    }

    /// <summary>Optional query/header parameters for GetBankAccountTagStates. Null values use API defaults.</summary>
    public sealed class GetBankAccountTagStatesOptions
    {
        /// <summary>entryKid</summary>
        public string[] EntryKid { get { return _EntryKid; } set { _EntryKid = value; } }
        private string[] _EntryKid;

        /// <summary>period</summary>
        public int[] Period { get { return _Period; } set { _Period = value; } }
        private int[] _Period;

    }

    /// <summary>Optional query/header parameters for GetBankAccountReversalStatus. Null values use API defaults.</summary>
    public sealed class GetBankAccountReversalStatusOptions
    {
        /// <summary>entryKid</summary>
        public string[] EntryKid { get { return _EntryKid; } set { _EntryKid = value; } }
        private string[] _EntryKid;

    }

    /// <summary>Optional query/header parameters for GetBankAccountRevision. Null values use API defaults.</summary>
    public sealed class GetBankAccountRevisionOptions
    {
        /// <summary>First inclusive date in TimeZone; defaults to today. ISO 8601 text, sent unchanged.</summary>
        public string From { get { return _From; } set { _From = value; } }
        private string _From;

        /// <summary>Optional last inclusive date in TimeZone; omitted means no upper date boundary. ISO 8601 text, sent unchanged.</summary>
        public string Through { get { return _Through; } set { _Through = value; } }
        private string _Through;

        /// <summary>IANA/OS time zone for date filters; defaults to Europe/Copenhagen.</summary>
        public string TimeZone { get { return _TimeZone; } set { _TimeZone = value; } }
        private string _TimeZone;

        /// <summary>Settlement period; zero is current. When supplied, replaces the date interval.</summary>
        public int? Period { get { return _Period; } set { _Period = value; } }
        private int? _Period;

        /// <summary>Optional canonical location KID in this bank.</summary>
        public string LocationKid { get { return _LocationKid; } set { _LocationKid = value; } }
        private string _LocationKid;

        /// <summary>Repeated canonical location KIDs (at most 1000).</summary>
        public string[] LocationKids { get { return _LocationKids; } set { _LocationKids = value; } }
        private string[] _LocationKids;

        /// <summary>Optional canonical unit KID in this bank.</summary>
        public string UnitKid { get { return _UnitKid; } set { _UnitKid = value; } }
        private string _UnitKid;

        /// <summary>Repeated canonical unit KIDs in this bank (at most 255).</summary>
        public string[] UnitKids { get { return _UnitKids; } set { _UnitKids = value; } }
        private string[] _UnitKids;

        /// <summary>Optional canonical resident KID in this bank.</summary>
        public string UserKid { get { return _UserKid; } set { _UserKid = value; } }
        private string _UserKid;

        /// <summary>all, debit (negative) or credit (positive).</summary>
        public string Kind { get { return _Kind; } set { _Kind = value; } }
        private string _Kind;

        /// <summary>Include zero postings (default true).</summary>
        public bool? IncludeZero { get { return _IncludeZero; } set { _IncludeZero = value; } }
        private bool? _IncludeZero;

        /// <summary>Include Booking entries (default true).</summary>
        public bool? IncludeBookings { get { return _IncludeBookings; } set { _IncludeBookings = value; } }
        private bool? _IncludeBookings;

        /// <summary>Include Month entries (default true).</summary>
        public bool? IncludeMonthly { get { return _IncludeMonthly; } set { _IncludeMonthly = value; } }
        private bool? _IncludeMonthly;

        /// <summary>Zero-based row offset, at most 100000.</summary>
        public int? Offset { get { return _Offset; } set { _Offset = value; } }
        private int? _Offset;

        /// <summary>Page size 1..200, default 50.</summary>
        public int? Limit { get { return _Limit; } set { _Limit = value; } }
        private int? _Limit;

    }

    /// <summary>Optional query/header parameters for GetBankExportCount. Null values use API defaults.</summary>
    public sealed class GetBankExportCountOptions
    {
        /// <summary>filter</summary>
        public string Filter { get { return _Filter; } set { _Filter = value; } }
        private string _Filter;

        /// <summary>sort</summary>
        public string Sort { get { return _Sort; } set { _Sort = value; } }
        private string _Sort;

        /// <summary>direction</summary>
        public string Direction { get { return _Direction; } set { _Direction = value; } }
        private string _Direction;

        /// <summary>enabledOnly</summary>
        public bool? EnabledOnly { get { return _EnabledOnly; } set { _EnabledOnly = value; } }
        private bool? _EnabledOnly;

        /// <summary>fields</summary>
        public string Fields { get { return _Fields; } set { _Fields = value; } }
        private string _Fields;

        /// <summary>bankType</summary>
        public string BankType { get { return _BankType; } set { _BankType = value; } }
        private string _BankType;

    }

    /// <summary>Optional query/header parameters for GetBanks. Null values use API defaults.</summary>
    public sealed class GetBanksOptions
    {
        /// <summary>pageSize</summary>
        public int? PageSize { get { return _PageSize; } set { _PageSize = value; } }
        private int? _PageSize;

        /// <summary>cursor</summary>
        public string Cursor { get { return _Cursor; } set { _Cursor = value; } }
        private string _Cursor;

        /// <summary>filter</summary>
        public string Filter { get { return _Filter; } set { _Filter = value; } }
        private string _Filter;

        /// <summary>sort</summary>
        public string Sort { get { return _Sort; } set { _Sort = value; } }
        private string _Sort;

        /// <summary>direction</summary>
        public string Direction { get { return _Direction; } set { _Direction = value; } }
        private string _Direction;

        /// <summary>enabledOnly</summary>
        public bool? EnabledOnly { get { return _EnabledOnly; } set { _EnabledOnly = value; } }
        private bool? _EnabledOnly;

        /// <summary>fields</summary>
        public string Fields { get { return _Fields; } set { _Fields = value; } }
        private string _Fields;

        /// <summary>bankType</summary>
        public string BankType { get { return _BankType; } set { _BankType = value; } }
        private string _BankType;

    }

    /// <summary>Optional query/header parameters for GetBankDocuments. Null values use API defaults.</summary>
    public sealed class GetBankDocumentsOptions
    {
        /// <summary>Canonical location KID in this bank.</summary>
        public string LocationKid { get { return _LocationKid; } set { _LocationKid = value; } }
        private string _LocationKid;

        /// <summary>Repeated canonical location KIDs in this bank, maximum 1000; omitted selects all visible locations.</summary>
        public string[] LocationKids { get { return _LocationKids; } set { _LocationKids = value; } }
        private string[] _LocationKids;

        /// <summary>UTC date yyyy-MM-dd. When supplied, selects that complete day and earlier history since 2000; cannot combine with from/through.</summary>
        public string Date { get { return _Date; } set { _Date = value; } }
        private string _Date;

        /// <summary>Exact numeric Doc ID or canonical document KID within the selected scope.</summary>
        public string Search { get { return _Search; } set { _Search = value; } }
        private string _Search;

        /// <summary>Repeated canonical unit KIDs, maximum 255; omitted selects all visible units. Applied before paging/counting.</summary>
        public string[] UnitKids { get { return _UnitKids; } set { _UnitKids = value; } }
        private string[] _UnitKids;

        /// <summary>activity (default) or documentId; ties use location/unit/document identity.</summary>
        public string Sort { get { return _Sort; } set { _Sort = value; } }
        private string _Sort;

        /// <summary>asc or desc (default).</summary>
        public string Direction { get { return _Direction; } set { _Direction = value; } }
        private string _Direction;

        /// <summary>Canonical unit KID in this bank; also restricts the location.</summary>
        public string UnitKid { get { return _UnitKid; } set { _UnitKid = value; } }
        private string _UnitKid;

        /// <summary>Inclusive ISO 8601 start with an explicit UTC offset; defaults to 24 hours before through.</summary>
        public string From { get { return _From; } set { _From = value; } }
        private string _From;

        /// <summary>Inclusive ISO 8601 end with an explicit UTC offset; defaults to now.</summary>
        public string Through { get { return _Through; } set { _Through = value; } }
        private string _Through;

        /// <summary>Zero-based offset, up to 100000.</summary>
        public int? Offset { get { return _Offset; } set { _Offset = value; } }
        private int? _Offset;

        /// <summary>Page size, 1–100; defaults to 25.</summary>
        public int? Limit { get { return _Limit; } set { _Limit = value; } }
        private int? _Limit;

    }

    /// <summary>Optional query/header parameters for GetBankDocumentsCount. Null values use API defaults.</summary>
    public sealed class GetBankDocumentsCountOptions
    {
        /// <summary>Canonical location KID in this bank.</summary>
        public string LocationKid { get { return _LocationKid; } set { _LocationKid = value; } }
        private string _LocationKid;

        /// <summary>Repeated canonical location KIDs in this bank, maximum 1000; omitted selects all visible locations.</summary>
        public string[] LocationKids { get { return _LocationKids; } set { _LocationKids = value; } }
        private string[] _LocationKids;

        /// <summary>UTC date yyyy-MM-dd. When supplied, selects that complete day and earlier history since 2000; cannot combine with from/through.</summary>
        public string Date { get { return _Date; } set { _Date = value; } }
        private string _Date;

        /// <summary>Exact numeric Doc ID or canonical document KID within the selected scope.</summary>
        public string Search { get { return _Search; } set { _Search = value; } }
        private string _Search;

        /// <summary>Repeated canonical unit KIDs, maximum 255; omitted selects all visible units. Applied before paging/counting.</summary>
        public string[] UnitKids { get { return _UnitKids; } set { _UnitKids = value; } }
        private string[] _UnitKids;

        /// <summary>activity (default) or documentId; ties use location/unit/document identity.</summary>
        public string Sort { get { return _Sort; } set { _Sort = value; } }
        private string _Sort;

        /// <summary>asc or desc (default).</summary>
        public string Direction { get { return _Direction; } set { _Direction = value; } }
        private string _Direction;

        /// <summary>Canonical unit KID in this bank; also restricts the location.</summary>
        public string UnitKid { get { return _UnitKid; } set { _UnitKid = value; } }
        private string _UnitKid;

        /// <summary>Inclusive ISO 8601 start with an explicit UTC offset; defaults to 24 hours before through.</summary>
        public string From { get { return _From; } set { _From = value; } }
        private string _From;

        /// <summary>Inclusive ISO 8601 end with an explicit UTC offset; defaults to now.</summary>
        public string Through { get { return _Through; } set { _Through = value; } }
        private string _Through;

        /// <summary>Zero-based offset, up to 100000.</summary>
        public int? Offset { get { return _Offset; } set { _Offset = value; } }
        private int? _Offset;

        /// <summary>Page size, 1–100; defaults to 25.</summary>
        public int? Limit { get { return _Limit; } set { _Limit = value; } }
        private int? _Limit;

    }

    /// <summary>Optional query/header parameters for GetLocationDocuments. Null values use API defaults.</summary>
    public sealed class GetLocationDocumentsOptions
    {
        /// <summary>UTC date yyyy-MM-dd. When supplied, selects that complete day and earlier history since 2000; cannot combine with from/through.</summary>
        public string Date { get { return _Date; } set { _Date = value; } }
        private string _Date;

        /// <summary>Exact numeric Doc ID or canonical document KID within the selected scope.</summary>
        public string Search { get { return _Search; } set { _Search = value; } }
        private string _Search;

        /// <summary>Repeated canonical unit KIDs, maximum 255; omitted selects all visible units. Applied before paging/counting.</summary>
        public string[] UnitKids { get { return _UnitKids; } set { _UnitKids = value; } }
        private string[] _UnitKids;

        /// <summary>activity (default) or documentId; ties use location/unit/document identity.</summary>
        public string Sort { get { return _Sort; } set { _Sort = value; } }
        private string _Sort;

        /// <summary>asc or desc (default).</summary>
        public string Direction { get { return _Direction; } set { _Direction = value; } }
        private string _Direction;

        /// <summary>Canonical unit KID in this bank; also restricts the location.</summary>
        public string UnitKid { get { return _UnitKid; } set { _UnitKid = value; } }
        private string _UnitKid;

        /// <summary>Inclusive ISO 8601 start with an explicit UTC offset; defaults to 24 hours before through.</summary>
        public string From { get { return _From; } set { _From = value; } }
        private string _From;

        /// <summary>Inclusive ISO 8601 end with an explicit UTC offset; defaults to now.</summary>
        public string Through { get { return _Through; } set { _Through = value; } }
        private string _Through;

        /// <summary>Zero-based offset, up to 100000.</summary>
        public int? Offset { get { return _Offset; } set { _Offset = value; } }
        private int? _Offset;

        /// <summary>Page size, 1–100; defaults to 25.</summary>
        public int? Limit { get { return _Limit; } set { _Limit = value; } }
        private int? _Limit;

    }

    /// <summary>Optional query/header parameters for GetLocationDocumentsCount. Null values use API defaults.</summary>
    public sealed class GetLocationDocumentsCountOptions
    {
        /// <summary>UTC date yyyy-MM-dd. When supplied, selects that complete day and earlier history since 2000; cannot combine with from/through.</summary>
        public string Date { get { return _Date; } set { _Date = value; } }
        private string _Date;

        /// <summary>Exact numeric Doc ID or canonical document KID within the selected scope.</summary>
        public string Search { get { return _Search; } set { _Search = value; } }
        private string _Search;

        /// <summary>Repeated canonical unit KIDs, maximum 255; omitted selects all visible units. Applied before paging/counting.</summary>
        public string[] UnitKids { get { return _UnitKids; } set { _UnitKids = value; } }
        private string[] _UnitKids;

        /// <summary>activity (default) or documentId; ties use location/unit/document identity.</summary>
        public string Sort { get { return _Sort; } set { _Sort = value; } }
        private string _Sort;

        /// <summary>asc or desc (default).</summary>
        public string Direction { get { return _Direction; } set { _Direction = value; } }
        private string _Direction;

        /// <summary>Canonical unit KID in this bank; also restricts the location.</summary>
        public string UnitKid { get { return _UnitKid; } set { _UnitKid = value; } }
        private string _UnitKid;

        /// <summary>Inclusive ISO 8601 start with an explicit UTC offset; defaults to 24 hours before through.</summary>
        public string From { get { return _From; } set { _From = value; } }
        private string _From;

        /// <summary>Inclusive ISO 8601 end with an explicit UTC offset; defaults to now.</summary>
        public string Through { get { return _Through; } set { _Through = value; } }
        private string _Through;

        /// <summary>Zero-based offset, up to 100000.</summary>
        public int? Offset { get { return _Offset; } set { _Offset = value; } }
        private int? _Offset;

        /// <summary>Page size, 1–100; defaults to 25.</summary>
        public int? Limit { get { return _Limit; } set { _Limit = value; } }
        private int? _Limit;

    }

    /// <summary>Optional query/header parameters for GetBankIcons. Null values use API defaults.</summary>
    public sealed class GetBankIconsOptions
    {
        /// <summary>kid</summary>
        public string[] Kid { get { return _Kid; } set { _Kid = value; } }
        private string[] _Kid;

    }

    /// <summary>Optional query/header parameters for GetBankLocations. Null values use API defaults.</summary>
    public sealed class GetBankLocationsOptions
    {
        /// <summary>includeAccessMasks</summary>
        public bool? IncludeAccessMasks { get { return _IncludeAccessMasks; } set { _IncludeAccessMasks = value; } }
        private bool? _IncludeAccessMasks;

    }

    /// <summary>Optional query/header parameters for GetBankResidentNumberMismatches. Null values use API defaults.</summary>
    public sealed class GetBankResidentNumberMismatchesOptions
    {
        /// <summary>offset</summary>
        public int? Offset { get { return _Offset; } set { _Offset = value; } }
        private int? _Offset;

    }

    /// <summary>Optional query/header parameters for SearchBanks. Null values use API defaults.</summary>
    public sealed class SearchBanksOptions
    {
        /// <summary>q</summary>
        public string Q { get { return _Q; } set { _Q = value; } }
        private string _Q;

    }

    /// <summary>Optional query/header parameters for SearchBankActivation. Null values use API defaults.</summary>
    public sealed class SearchBankActivationOptions
    {
        /// <summary>q</summary>
        public string Q { get { return _Q; } set { _Q = value; } }
        private string _Q;

    }

    /// <summary>Optional query/header parameters for GetResidentTagLastChange. Null values use API defaults.</summary>
    public sealed class GetResidentTagLastChangeOptions
    {
        /// <summary>includePreviousOwners</summary>
        public bool? IncludePreviousOwners { get { return _IncludePreviousOwners; } set { _IncludePreviousOwners = value; } }
        private bool? _IncludePreviousOwners;

    }

    /// <summary>Optional query/header parameters for GetBankUserExportCount. Null values use API defaults.</summary>
    public sealed class GetBankUserExportCountOptions
    {
        /// <summary>filter</summary>
        public string Filter { get { return _Filter; } set { _Filter = value; } }
        private string _Filter;

        /// <summary>sort</summary>
        public string Sort { get { return _Sort; } set { _Sort = value; } }
        private string _Sort;

        /// <summary>direction</summary>
        public string Direction { get { return _Direction; } set { _Direction = value; } }
        private string _Direction;

        /// <summary>locationKid</summary>
        public string LocationKid { get { return _LocationKid; } set { _LocationKid = value; } }
        private string _LocationKid;

        /// <summary>deleted</summary>
        public string Deleted { get { return _Deleted; } set { _Deleted = value; } }
        private string _Deleted;

        /// <summary>locationKids</summary>
        public string[] LocationKids { get { return _LocationKids; } set { _LocationKids = value; } }
        private string[] _LocationKids;

    }

    /// <summary>Optional query/header parameters for GetBankUsers. Null values use API defaults.</summary>
    public sealed class GetBankUsersOptions
    {
        /// <summary>pageSize</summary>
        public int? PageSize { get { return _PageSize; } set { _PageSize = value; } }
        private int? _PageSize;

        /// <summary>cursor</summary>
        public string Cursor { get { return _Cursor; } set { _Cursor = value; } }
        private string _Cursor;

        /// <summary>sort</summary>
        public string Sort { get { return _Sort; } set { _Sort = value; } }
        private string _Sort;

        /// <summary>direction</summary>
        public string Direction { get { return _Direction; } set { _Direction = value; } }
        private string _Direction;

        /// <summary>filter</summary>
        public string Filter { get { return _Filter; } set { _Filter = value; } }
        private string _Filter;

        /// <summary>userKid</summary>
        public string UserKid { get { return _UserKid; } set { _UserKid = value; } }
        private string _UserKid;

        /// <summary>locationKid</summary>
        public string LocationKid { get { return _LocationKid; } set { _LocationKid = value; } }
        private string _LocationKid;

        /// <summary>deleted</summary>
        public string Deleted { get { return _Deleted; } set { _Deleted = value; } }
        private string _Deleted;

        /// <summary>locationKids</summary>
        public string[] LocationKids { get { return _LocationKids; } set { _LocationKids = value; } }
        private string[] _LocationKids;

        /// <summary>includeActivationCode</summary>
        public bool? IncludeActivationCode { get { return _IncludeActivationCode; } set { _IncludeActivationCode = value; } }
        private bool? _IncludeActivationCode;

        /// <summary>enabledLocationsOnly</summary>
        public bool? EnabledLocationsOnly { get { return _EnabledLocationsOnly; } set { _EnabledLocationsOnly = value; } }
        private bool? _EnabledLocationsOnly;

    }

    /// <summary>Optional query/header parameters for GetBankBookings. Null values use API defaults.</summary>
    public sealed class GetBankBookingsOptions
    {
        /// <summary>from ISO 8601 text, sent unchanged.</summary>
        public string From { get { return _From; } set { _From = value; } }
        private string _From;

        /// <summary>through ISO 8601 text, sent unchanged.</summary>
        public string Through { get { return _Through; } set { _Through = value; } }
        private string _Through;

        /// <summary>locationKid</summary>
        public string LocationKid { get { return _LocationKid; } set { _LocationKid = value; } }
        private string _LocationKid;

        /// <summary>unitKid</summary>
        public string UnitKid { get { return _UnitKid; } set { _UnitKid = value; } }
        private string _UnitKid;

        /// <summary>userKid</summary>
        public string UserKid { get { return _UserKid; } set { _UserKid = value; } }
        private string _UserKid;

        /// <summary>status</summary>
        public string Status { get { return _Status; } set { _Status = value; } }
        private string _Status;

        /// <summary>search</summary>
        public string Search { get { return _Search; } set { _Search = value; } }
        private string _Search;

        /// <summary>offset</summary>
        public int? Offset { get { return _Offset; } set { _Offset = value; } }
        private int? _Offset;

        /// <summary>limit</summary>
        public int? Limit { get { return _Limit; } set { _Limit = value; } }
        private int? _Limit;

        /// <summary>locationKids</summary>
        public string[] LocationKids { get { return _LocationKids; } set { _LocationKids = value; } }
        private string[] _LocationKids;

    }

    /// <summary>Optional query/header parameters for GetCameraNearestLocation. Null values use API defaults.</summary>
    public sealed class GetCameraNearestLocationOptions
    {
        /// <summary>latitude</summary>
        public double? Latitude { get { return _Latitude; } set { _Latitude = value; } }
        private double? _Latitude;

        /// <summary>longitude</summary>
        public double? Longitude { get { return _Longitude; } set { _Longitude = value; } }
        private double? _Longitude;

        /// <summary>accuracyMeters</summary>
        public double? AccuracyMeters { get { return _AccuracyMeters; } set { _AccuracyMeters = value; } }
        private double? _AccuracyMeters;

    }

    /// <summary>Optional query/header parameters for GetCameraResource. Null values use API defaults.</summary>
    public sealed class GetCameraResourceOptions
    {
        /// <summary>resourceKid</summary>
        public string ResourceKid { get { return _ResourceKid; } set { _ResourceKid = value; } }
        private string _ResourceKid;

    }

    /// <summary>Optional query/header parameters for GetCameraAvailability. Null values use API defaults.</summary>
    public sealed class GetCameraAvailabilityOptions
    {
        /// <summary>resourceKid</summary>
        public string ResourceKid { get { return _ResourceKid; } set { _ResourceKid = value; } }
        private string _ResourceKid;

    }

    /// <summary>Optional query/header parameters for SaveCameraCapture. Null values use API defaults.</summary>
    public sealed class SaveCameraCaptureOptions
    {
        /// <summary>When true, 202 acknowledges validated temporary staging only. Poll ConfirmCameraCapture with the same ticket; retain original bytes until confirmed. Host restart may require retry. Default false retains synchronous 200 confirmation.</summary>
        public bool? Background { get { return _Background; } set { _Background = value; } }
        private bool? _Background;

    }

    /// <summary>Optional query/header parameters for GetCameraCaptures. Null values use API defaults.</summary>
    public sealed class GetCameraCapturesOptions
    {
        /// <summary>resourceKid</summary>
        public string ResourceKid { get { return _ResourceKid; } set { _ResourceKid = value; } }
        private string _ResourceKid;

        /// <summary>cursor</summary>
        public string Cursor { get { return _Cursor; } set { _Cursor = value; } }
        private string _Cursor;

    }

    /// <summary>Optional query/header parameters for GetCameraCaptureContent. Null values use API defaults.</summary>
    public sealed class GetCameraCaptureContentOptions
    {
        /// <summary>part</summary>
        public string Part { get { return _Part; } set { _Part = value; } }
        private string _Part;

        /// <summary>Optional single byte range, for example bytes=0-1023. Valid ranges return 206; invalid ranges return 416.</summary>
        public string Range { get { return _Range; } set { _Range = value; } }
        private string _Range;

    }

    /// <summary>Optional query/header parameters for GetCameraNote. Null values use API defaults.</summary>
    public sealed class GetCameraNoteOptions
    {
        /// <summary>resourceKid</summary>
        public string ResourceKid { get { return _ResourceKid; } set { _ResourceKid = value; } }
        private string _ResourceKid;

    }

    /// <summary>Optional query/header parameters for GetChecklist. Null values use API defaults.</summary>
    public sealed class GetChecklistOptions
    {
        /// <summary>scopeKid</summary>
        public string ScopeKid { get { return _ScopeKid; } set { _ScopeKid = value; } }
        private string _ScopeKid;

        /// <summary>includeResolved</summary>
        public bool? IncludeResolved { get { return _IncludeResolved; } set { _IncludeResolved = value; } }
        private bool? _IncludeResolved;

        /// <summary>pageSize</summary>
        public int? PageSize { get { return _PageSize; } set { _PageSize = value; } }
        private int? _PageSize;

        /// <summary>cursor</summary>
        public string Cursor { get { return _Cursor; } set { _Cursor = value; } }
        private string _Cursor;

    }

    /// <summary>Optional query/header parameters for GetWallboardDisplayDatabaseLoadHistory. Null values use API defaults.</summary>
    public sealed class GetWallboardDisplayDatabaseLoadHistoryOptions
    {
        /// <summary>portrait</summary>
        public bool? Portrait { get { return _Portrait; } set { _Portrait = value; } }
        private bool? _Portrait;

    }

    /// <summary>Optional query/header parameters for ExportBankAccount. Null values use API defaults.</summary>
    public sealed class ExportBankAccountOptions
    {
        /// <summary>First inclusive date in TimeZone; defaults to today. ISO 8601 text, sent unchanged.</summary>
        public string From { get { return _From; } set { _From = value; } }
        private string _From;

        /// <summary>Optional last inclusive date in TimeZone; omitted means no upper date boundary. ISO 8601 text, sent unchanged.</summary>
        public string Through { get { return _Through; } set { _Through = value; } }
        private string _Through;

        /// <summary>IANA/OS time zone for date filters; defaults to Europe/Copenhagen.</summary>
        public string TimeZone { get { return _TimeZone; } set { _TimeZone = value; } }
        private string _TimeZone;

        /// <summary>Settlement period; zero is current. When supplied, replaces the date interval.</summary>
        public int? Period { get { return _Period; } set { _Period = value; } }
        private int? _Period;

        /// <summary>Optional canonical location KID in this bank.</summary>
        public string LocationKid { get { return _LocationKid; } set { _LocationKid = value; } }
        private string _LocationKid;

        /// <summary>Repeated canonical location KIDs (at most 1000).</summary>
        public string[] LocationKids { get { return _LocationKids; } set { _LocationKids = value; } }
        private string[] _LocationKids;

        /// <summary>Optional canonical unit KID in this bank.</summary>
        public string UnitKid { get { return _UnitKid; } set { _UnitKid = value; } }
        private string _UnitKid;

        /// <summary>Repeated canonical unit KIDs in this bank (at most 255).</summary>
        public string[] UnitKids { get { return _UnitKids; } set { _UnitKids = value; } }
        private string[] _UnitKids;

        /// <summary>Optional canonical resident KID in this bank.</summary>
        public string UserKid { get { return _UserKid; } set { _UserKid = value; } }
        private string _UserKid;

        /// <summary>all, debit (negative) or credit (positive).</summary>
        public string Kind { get { return _Kind; } set { _Kind = value; } }
        private string _Kind;

        /// <summary>Include zero postings (default true).</summary>
        public bool? IncludeZero { get { return _IncludeZero; } set { _IncludeZero = value; } }
        private bool? _IncludeZero;

        /// <summary>Include Booking entries (default true).</summary>
        public bool? IncludeBookings { get { return _IncludeBookings; } set { _IncludeBookings = value; } }
        private bool? _IncludeBookings;

        /// <summary>Include Month entries (default true).</summary>
        public bool? IncludeMonthly { get { return _IncludeMonthly; } set { _IncludeMonthly = value; } }
        private bool? _IncludeMonthly;

        /// <summary>Zero-based row offset, at most 100000.</summary>
        public int? Offset { get { return _Offset; } set { _Offset = value; } }
        private int? _Offset;

        /// <summary>Page size 1..200, default 50.</summary>
        public int? Limit { get { return _Limit; } set { _Limit = value; } }
        private int? _Limit;

        /// <summary>format</summary>
        public string Format { get { return _Format; } set { _Format = value; } }
        private string _Format;

    }

    /// <summary>Optional query/header parameters for ExportBankUsers. Null values use API defaults.</summary>
    public sealed class ExportBankUsersOptions
    {
        /// <summary>filter</summary>
        public string Filter { get { return _Filter; } set { _Filter = value; } }
        private string _Filter;

        /// <summary>locationKid</summary>
        public string LocationKid { get { return _LocationKid; } set { _LocationKid = value; } }
        private string _LocationKid;

        /// <summary>deleted</summary>
        public string Deleted { get { return _Deleted; } set { _Deleted = value; } }
        private string _Deleted;

        /// <summary>sort</summary>
        public string Sort { get { return _Sort; } set { _Sort = value; } }
        private string _Sort;

        /// <summary>direction</summary>
        public string Direction { get { return _Direction; } set { _Direction = value; } }
        private string _Direction;

        /// <summary>locationKids</summary>
        public string[] LocationKids { get { return _LocationKids; } set { _LocationKids = value; } }
        private string[] _LocationKids;

    }

    /// <summary>Optional query/header parameters for DownloadBankSettlement. Null values use API defaults.</summary>
    public sealed class DownloadBankSettlementOptions
    {
        /// <summary>format</summary>
        public string Format { get { return _Format; } set { _Format = value; } }
        private string _Format;

    }

    /// <summary>Optional query/header parameters for DownloadUnitDocumentCsv. Null values use API defaults.</summary>
    public sealed class DownloadUnitDocumentCsvOptions
    {
        /// <summary>Exact comma-separated eState names; omit for permitted states or empty for none.</summary>
        public string States { get { return _States; } set { _States = value; } }
        private string _States;

        /// <summary>Exact comma-separated eSetting names; omit for permitted settings or empty for none.</summary>
        public string Settings { get { return _Settings; } set { _Settings = value; } }
        private string _Settings;

        /// <summary>Also permit the fixed historical WashDoc measurement/event fields, independently of today's unit model. Default false; graph2 always enables this.</summary>
        public bool? HistoricalMeasurements { get { return _HistoricalMeasurements; } set { _HistoricalMeasurements = value; } }
        private bool? _HistoricalMeasurements;

    }

    /// <summary>Optional query/header parameters for DownloadUnitDocumentXls. Null values use API defaults.</summary>
    public sealed class DownloadUnitDocumentXlsOptions
    {
        /// <summary>Exact comma-separated eState names; omit for permitted states or empty for none.</summary>
        public string States { get { return _States; } set { _States = value; } }
        private string _States;

        /// <summary>Exact comma-separated eSetting names; omit for permitted settings or empty for none.</summary>
        public string Settings { get { return _Settings; } set { _Settings = value; } }
        private string _Settings;

        /// <summary>Also permit the fixed historical WashDoc measurement/event fields, independently of today's unit model. Default false; graph2 always enables this.</summary>
        public bool? HistoricalMeasurements { get { return _HistoricalMeasurements; } set { _HistoricalMeasurements = value; } }
        private bool? _HistoricalMeasurements;

    }

    /// <summary>Optional query/header parameters for GetBankErrors. Null values use API defaults.</summary>
    public sealed class GetBankErrorsOptions
    {
        /// <summary>days</summary>
        public int? Days { get { return _Days; } set { _Days = value; } }
        private int? _Days;

        /// <summary>level</summary>
        public string Level { get { return _Level; } set { _Level = value; } }
        private string _Level;

        /// <summary>includeAcknowledged</summary>
        public bool? IncludeAcknowledged { get { return _IncludeAcknowledged; } set { _IncludeAcknowledged = value; } }
        private bool? _IncludeAcknowledged;

        /// <summary>pageSize</summary>
        public int? PageSize { get { return _PageSize; } set { _PageSize = value; } }
        private int? _PageSize;

        /// <summary>cursor</summary>
        public string Cursor { get { return _Cursor; } set { _Cursor = value; } }
        private string _Cursor;

    }

    /// <summary>Optional query/header parameters for GetHostingLogs. Null values use API defaults.</summary>
    public sealed class GetHostingLogsOptions
    {
        /// <summary>environment</summary>
        public string Environment { get { return _Environment; } set { _Environment = value; } }
        private string _Environment;

        /// <summary>application</summary>
        public string Application { get { return _Application; } set { _Application = value; } }
        private string _Application;

    }

    /// <summary>Optional query/header parameters for GetHostingMetrics. Null values use API defaults.</summary>
    public sealed class GetHostingMetricsOptions
    {
        /// <summary>environment</summary>
        public string Environment { get { return _Environment; } set { _Environment = value; } }
        private string _Environment;

        /// <summary>application</summary>
        public string Application { get { return _Application; } set { _Application = value; } }
        private string _Application;

        /// <summary>hours</summary>
        public int? Hours { get { return _Hours; } set { _Hours = value; } }
        private int? _Hours;

    }

    /// <summary>Optional query/header parameters for GetInstallerExportCount. Null values use API defaults.</summary>
    public sealed class GetInstallerExportCountOptions
    {
        /// <summary>filter</summary>
        public string Filter { get { return _Filter; } set { _Filter = value; } }
        private string _Filter;

        /// <summary>sort</summary>
        public string Sort { get { return _Sort; } set { _Sort = value; } }
        private string _Sort;

        /// <summary>direction</summary>
        public string Direction { get { return _Direction; } set { _Direction = value; } }
        private string _Direction;

        /// <summary>includeActivationCode</summary>
        public bool? IncludeActivationCode { get { return _IncludeActivationCode; } set { _IncludeActivationCode = value; } }
        private bool? _IncludeActivationCode;

    }

    /// <summary>Optional query/header parameters for GetInstallers. Null values use API defaults.</summary>
    public sealed class GetInstallersOptions
    {
        /// <summary>pageSize</summary>
        public int? PageSize { get { return _PageSize; } set { _PageSize = value; } }
        private int? _PageSize;

        /// <summary>cursor</summary>
        public string Cursor { get { return _Cursor; } set { _Cursor = value; } }
        private string _Cursor;

        /// <summary>filter</summary>
        public string Filter { get { return _Filter; } set { _Filter = value; } }
        private string _Filter;

        /// <summary>sort</summary>
        public string Sort { get { return _Sort; } set { _Sort = value; } }
        private string _Sort;

        /// <summary>direction</summary>
        public string Direction { get { return _Direction; } set { _Direction = value; } }
        private string _Direction;

        /// <summary>includeActivationCode</summary>
        public bool? IncludeActivationCode { get { return _IncludeActivationCode; } set { _IncludeActivationCode = value; } }
        private bool? _IncludeActivationCode;

    }

    /// <summary>Optional query/header parameters for GetInstallerChanges. Null values use API defaults.</summary>
    public sealed class GetInstallerChangesOptions
    {
        /// <summary>after</summary>
        public long? After { get { return _After; } set { _After = value; } }
        private long? _After;

    }

    /// <summary>Optional query/header parameters for GetInstallerChangeHistory. Null values use API defaults.</summary>
    public sealed class GetInstallerChangeHistoryOptions
    {
        /// <summary>beforeMs2000</summary>
        public long? BeforeMs2000 { get { return _BeforeMs2000; } set { _BeforeMs2000 = value; } }
        private long? _BeforeMs2000;

        /// <summary>beforeUnit</summary>
        public int? BeforeUnit { get { return _BeforeUnit; } set { _BeforeUnit = value; } }
        private int? _BeforeUnit;

    }

    /// <summary>Optional query/header parameters for GetBankLocationCreation. Null values use API defaults.</summary>
    public sealed class GetBankLocationCreationOptions
    {
        /// <summary>requestId</summary>
        public string RequestId { get { return _RequestId; } set { _RequestId = value; } }
        private string _RequestId;

    }

    /// <summary>Optional query/header parameters for GetActiveLocationCount. Null values use API defaults.</summary>
    public sealed class GetActiveLocationCountOptions
    {
        /// <summary>bankKid</summary>
        public string BankKid { get { return _BankKid; } set { _BankKid = value; } }
        private string _BankKid;

    }

    /// <summary>Optional query/header parameters for GetLocations. Null values use API defaults.</summary>
    public sealed class GetLocationsOptions
    {
        /// <summary>pageSize</summary>
        public int? PageSize { get { return _PageSize; } set { _PageSize = value; } }
        private int? _PageSize;

        /// <summary>cursor</summary>
        public string Cursor { get { return _Cursor; } set { _Cursor = value; } }
        private string _Cursor;

        /// <summary>filter</summary>
        public string Filter { get { return _Filter; } set { _Filter = value; } }
        private string _Filter;

        /// <summary>sort</summary>
        public string Sort { get { return _Sort; } set { _Sort = value; } }
        private string _Sort;

        /// <summary>direction</summary>
        public string Direction { get { return _Direction; } set { _Direction = value; } }
        private string _Direction;

        /// <summary>enabledOnly</summary>
        public bool? EnabledOnly { get { return _EnabledOnly; } set { _EnabledOnly = value; } }
        private bool? _EnabledOnly;

        /// <summary>fields</summary>
        public string Fields { get { return _Fields; } set { _Fields = value; } }
        private string _Fields;

        /// <summary>includeCoordinates</summary>
        public bool? IncludeCoordinates { get { return _IncludeCoordinates; } set { _IncludeCoordinates = value; } }
        private bool? _IncludeCoordinates;

        /// <summary>bankKid</summary>
        public string BankKid { get { return _BankKid; } set { _BankKid = value; } }
        private string _BankKid;

        /// <summary>includeBankStatus</summary>
        public bool? IncludeBankStatus { get { return _IncludeBankStatus; } set { _IncludeBankStatus = value; } }
        private bool? _IncludeBankStatus;

        /// <summary>includeInstallerLetter</summary>
        public bool? IncludeInstallerLetter { get { return _IncludeInstallerLetter; } set { _IncludeInstallerLetter = value; } }
        private bool? _IncludeInstallerLetter;

    }

    /// <summary>Optional query/header parameters for GetLocationCount. Null values use API defaults.</summary>
    public sealed class GetLocationCountOptions
    {
        /// <summary>filter</summary>
        public string Filter { get { return _Filter; } set { _Filter = value; } }
        private string _Filter;

        /// <summary>sort</summary>
        public string Sort { get { return _Sort; } set { _Sort = value; } }
        private string _Sort;

        /// <summary>direction</summary>
        public string Direction { get { return _Direction; } set { _Direction = value; } }
        private string _Direction;

        /// <summary>enabledOnly</summary>
        public bool? EnabledOnly { get { return _EnabledOnly; } set { _EnabledOnly = value; } }
        private bool? _EnabledOnly;

        /// <summary>fields</summary>
        public string Fields { get { return _Fields; } set { _Fields = value; } }
        private string _Fields;

        /// <summary>bankKid</summary>
        public string BankKid { get { return _BankKid; } set { _BankKid = value; } }
        private string _BankKid;

    }

    /// <summary>Optional query/header parameters for SearchLocations. Null values use API defaults.</summary>
    public sealed class SearchLocationsOptions
    {
        /// <summary>q</summary>
        public string Q { get { return _Q; } set { _Q = value; } }
        private string _Q;

    }

    /// <summary>Optional query/header parameters for SearchLocationActivation. Null values use API defaults.</summary>
    public sealed class SearchLocationActivationOptions
    {
        /// <summary>q</summary>
        public string Q { get { return _Q; } set { _Q = value; } }
        private string _Q;

    }

    /// <summary>Optional query/header parameters for GetLocationBookingCalendars. Null values use API defaults.</summary>
    public sealed class GetLocationBookingCalendarsOptions
    {
        /// <summary>Accept-Language</summary>
        public string AcceptLanguage { get { return _AcceptLanguage; } set { _AcceptLanguage = value; } }
        private string _AcceptLanguage;

        /// <summary>from ISO 8601 text, sent unchanged.</summary>
        public string From { get { return _From; } set { _From = value; } }
        private string _From;

        /// <summary>days</summary>
        public int? Days { get { return _Days; } set { _Days = value; } }
        private int? _Days;

    }

    /// <summary>Optional query/header parameters for GetLocationBookingRules. Null values use API defaults.</summary>
    public sealed class GetLocationBookingRulesOptions
    {
        /// <summary>Accept-Language</summary>
        public string AcceptLanguage { get { return _AcceptLanguage; } set { _AcceptLanguage = value; } }
        private string _AcceptLanguage;

    }

    /// <summary>Optional query/header parameters for GetControllerOverview. Null values use API defaults.</summary>
    public sealed class GetControllerOverviewOptions
    {
        /// <summary>Accept-Language</summary>
        public string AcceptLanguage { get { return _AcceptLanguage; } set { _AcceptLanguage = value; } }
        private string _AcceptLanguage;

    }

    /// <summary>Optional query/header parameters for GetControllerGroup. Null values use API defaults.</summary>
    public sealed class GetControllerGroupOptions
    {
        /// <summary>Accept-Language</summary>
        public string AcceptLanguage { get { return _AcceptLanguage; } set { _AcceptLanguage = value; } }
        private string _AcceptLanguage;

    }

    /// <summary>Optional query/header parameters for GetLocationUnits. Null values use API defaults.</summary>
    public sealed class GetLocationUnitsOptions
    {
        /// <summary>Accept-Language</summary>
        public string AcceptLanguage { get { return _AcceptLanguage; } set { _AcceptLanguage = value; } }
        private string _AcceptLanguage;

    }

    /// <summary>Optional query/header parameters for GetUnitOverview. Null values use API defaults.</summary>
    public sealed class GetUnitOverviewOptions
    {
        /// <summary>Accept-Language</summary>
        public string AcceptLanguage { get { return _AcceptLanguage; } set { _AcceptLanguage = value; } }
        private string _AcceptLanguage;

    }

    /// <summary>Optional query/header parameters for GetUnitGroup. Null values use API defaults.</summary>
    public sealed class GetUnitGroupOptions
    {
        /// <summary>Accept-Language</summary>
        public string AcceptLanguage { get { return _AcceptLanguage; } set { _AcceptLanguage = value; } }
        private string _AcceptLanguage;

    }

    /// <summary>Optional query/header parameters for GetUnitSettingHistory. Null values use API defaults.</summary>
    public sealed class GetUnitSettingHistoryOptions
    {
        /// <summary>beforeMs2000</summary>
        public long? BeforeMs2000 { get { return _BeforeMs2000; } set { _BeforeMs2000 = value; } }
        private long? _BeforeMs2000;

        /// <summary>limit</summary>
        public int? Limit { get { return _Limit; } set { _Limit = value; } }
        private int? _Limit;

    }

    /// <summary>Optional query/header parameters for GetUnitStateHistory. Null values use API defaults.</summary>
    public sealed class GetUnitStateHistoryOptions
    {
        /// <summary>beforeMs2000</summary>
        public long? BeforeMs2000 { get { return _BeforeMs2000; } set { _BeforeMs2000 = value; } }
        private long? _BeforeMs2000;

        /// <summary>limit</summary>
        public int? Limit { get { return _Limit; } set { _Limit = value; } }
        private int? _Limit;

    }

    /// <summary>Optional query/header parameters for GetUnitIcons. Null values use API defaults.</summary>
    public sealed class GetUnitIconsOptions
    {
        /// <summary>kid</summary>
        public string[] Kid { get { return _Kid; } set { _Kid = value; } }
        private string[] _Kid;

    }

    /// <summary>Optional query/header parameters for GetLocationIcons. Null values use API defaults.</summary>
    public sealed class GetLocationIconsOptions
    {
        /// <summary>kid</summary>
        public string[] Kid { get { return _Kid; } set { _Kid = value; } }
        private string[] _Kid;

    }

    /// <summary>Optional query/header parameters for GetLocationOpeningHours. Null values use API defaults.</summary>
    public sealed class GetLocationOpeningHoursOptions
    {
        /// <summary>Accept-Language</summary>
        public string AcceptLanguage { get { return _AcceptLanguage; } set { _AcceptLanguage = value; } }
        private string _AcceptLanguage;

    }

    /// <summary>Optional query/header parameters for GetLocationReservationHistory. Null values use API defaults.</summary>
    public sealed class GetLocationReservationHistoryOptions
    {
        /// <summary>from ISO 8601 text, sent unchanged.</summary>
        public string From { get { return _From; } set { _From = value; } }
        private string _From;

        /// <summary>days</summary>
        public int? Days { get { return _Days; } set { _Days = value; } }
        private int? _Days;

        /// <summary>Accept-Language</summary>
        public string AcceptLanguage { get { return _AcceptLanguage; } set { _AcceptLanguage = value; } }
        private string _AcceptLanguage;

    }

    /// <summary>Optional query/header parameters for GetLocationReservations. Null values use API defaults.</summary>
    public sealed class GetLocationReservationsOptions
    {
        /// <summary>from ISO 8601 text, sent unchanged.</summary>
        public string From { get { return _From; } set { _From = value; } }
        private string _From;

        /// <summary>days</summary>
        public int? Days { get { return _Days; } set { _Days = value; } }
        private int? _Days;

        /// <summary>Accept-Language</summary>
        public string AcceptLanguage { get { return _AcceptLanguage; } set { _AcceptLanguage = value; } }
        private string _AcceptLanguage;

    }

    /// <summary>Optional query/header parameters for GetManagers. Null values use API defaults.</summary>
    public sealed class GetManagersOptions
    {
        /// <summary>Candidate batch size, 1–250, default 50. May change while following a cursor.</summary>
        public int? PageSize { get { return _PageSize; } set { _PageSize = value; } }
        private int? _PageSize;

        /// <summary>Opaque continuation returned by the previous request, scoped to this site and caller.</summary>
        public string Cursor { get { return _Cursor; } set { _Cursor = value; } }
        private string _Cursor;

        /// <summary>Optional name/email substring, at most 128 characters, trimmed. Empty lists all permitted managers.</summary>
        public string Filter { get { return _Filter; } set { _Filter = value; } }
        private string _Filter;

        /// <summary>identity (default), name, email, organisation, kids, deleted, enabled or lastActive. Applied before pagination.</summary>
        public string Sort { get { return _Sort; } set { _Sort = value; } }
        private string _Sort;

        /// <summary>asc (default) or desc. Identity breaks ties in the same direction.</summary>
        public string Direction { get { return _Direction; } set { _Direction = value; } }
        private string _Direction;

    }

    /// <summary>Optional query/header parameters for GetManagerExportCount. Null values use API defaults.</summary>
    public sealed class GetManagerExportCountOptions
    {
        /// <summary>filter</summary>
        public string Filter { get { return _Filter; } set { _Filter = value; } }
        private string _Filter;

        /// <summary>sort</summary>
        public string Sort { get { return _Sort; } set { _Sort = value; } }
        private string _Sort;

        /// <summary>direction</summary>
        public string Direction { get { return _Direction; } set { _Direction = value; } }
        private string _Direction;

    }

    /// <summary>Optional query/header parameters for LoginManager. Null values use API defaults.</summary>
    public sealed class LoginManagerOptions
    {
        /// <summary>Optional IPv4/IPv6 address observed by a server-side portal for its browser client. Logged only as caller-reported metadata on failed logins, alongside the API-observed IP. Invalid/multiple values are ignored. Never changes authentication, tenant scope, local-login checks or rate limits.</summary>
        public string XPortalLoginClientIP { get { return _XPortalLoginClientIP; } set { _XPortalLoginClientIP = value; } }
        private string _XPortalLoginClientIP;

    }

    /// <summary>Optional query/header parameters for GetCurrentManager. Null values use API defaults.</summary>
    public sealed class GetCurrentManagerOptions
    {
        /// <summary>refresh</summary>
        public bool? Refresh { get { return _Refresh; } set { _Refresh = value; } }
        private bool? _Refresh;

    }

    /// <summary>Optional query/header parameters for GetNearestLocations. Null values use API defaults.</summary>
    public sealed class GetNearestLocationsOptions
    {
        /// <summary>latitude</summary>
        public double? Latitude { get { return _Latitude; } set { _Latitude = value; } }
        private double? _Latitude;

        /// <summary>longitude</summary>
        public double? Longitude { get { return _Longitude; } set { _Longitude = value; } }
        private double? _Longitude;

    }

    /// <summary>Optional query/header parameters for GetMyActivationLetterTemplateOptions. Null values use API defaults.</summary>
    public sealed class GetMyActivationLetterTemplateOptionsOptions
    {
        /// <summary>after</summary>
        public string After { get { return _After; } set { _After = value; } }
        private string _After;

    }

    /// <summary>Optional query/header parameters for GetMyManagerWallboards. Null values use API defaults.</summary>
    public sealed class GetMyManagerWallboardsOptions
    {
        /// <summary>after</summary>
        public string After { get { return _After; } set { _After = value; } }
        private string _After;

    }

    /// <summary>Optional query/header parameters for GetMyPortalWallboardView. Null values use API defaults.</summary>
    public sealed class GetMyPortalWallboardViewOptions
    {
        /// <summary>after</summary>
        public string After { get { return _After; } set { _After = value; } }
        private string _After;

    }

    /// <summary>Optional query/header parameters for GetMyManagerWallboardDisplay. Null values use API defaults.</summary>
    public sealed class GetMyManagerWallboardDisplayOptions
    {
        /// <summary>portrait</summary>
        public bool? Portrait { get { return _Portrait; } set { _Portrait = value; } }
        private bool? _Portrait;

        /// <summary>after</summary>
        public string After { get { return _After; } set { _After = value; } }
        private string _After;

    }

    /// <summary>Optional query/header parameters for GetPublicWallboard. Null values use API defaults.</summary>
    public sealed class GetPublicWallboardOptions
    {
        /// <summary>Optional 64-character hexadecimal public revision. If unchanged, wait for a public commit or at most eight seconds, then reread and apply the anonymous projection. Invalid revisions return 400; watch capacity is bounded (429).</summary>
        public string After { get { return _After; } set { _After = value; } }
        private string _After;

    }

    /// <summary>Optional query/header parameters for GetResourceNotePresence. Null values use API defaults.</summary>
    public sealed class GetResourceNotePresenceOptions
    {
        /// <summary>kid</summary>
        public string[] Kid { get { return _Kid; } set { _Kid = value; } }
        private string[] _Kid;

        /// <summary>textOnly</summary>
        public bool? TextOnly { get { return _TextOnly; } set { _TextOnly = value; } }
        private bool? _TextOnly;

    }

    /// <summary>Optional query/header parameters for GetResourceNotes. Null values use API defaults.</summary>
    public sealed class GetResourceNotesOptions
    {
        /// <summary>before</summary>
        public long? Before { get { return _Before; } set { _Before = value; } }
        private long? _Before;

        /// <summary>limit</summary>
        public int? Limit { get { return _Limit; } set { _Limit = value; } }
        private int? _Limit;

        /// <summary>textOnly</summary>
        public bool? TextOnly { get { return _TextOnly; } set { _TextOnly = value; } }
        private bool? _TextOnly;

        /// <summary>includeChildren</summary>
        public bool? IncludeChildren { get { return _IncludeChildren; } set { _IncludeChildren = value; } }
        private bool? _IncludeChildren;

        /// <summary>beforeLocation</summary>
        public int? BeforeLocation { get { return _BeforeLocation; } set { _BeforeLocation = value; } }
        private int? _BeforeLocation;

        /// <summary>beforeUnit</summary>
        public int? BeforeUnit { get { return _BeforeUnit; } set { _BeforeUnit = value; } }
        private int? _BeforeUnit;

    }

    /// <summary>Optional query/header parameters for GetResourceSettingHistory. Null values use API defaults.</summary>
    public sealed class GetResourceSettingHistoryOptions
    {
        /// <summary>beforeMs2000</summary>
        public long? BeforeMs2000 { get { return _BeforeMs2000; } set { _BeforeMs2000 = value; } }
        private long? _BeforeMs2000;

        /// <summary>limit</summary>
        public int? Limit { get { return _Limit; } set { _Limit = value; } }
        private int? _Limit;

    }

    /// <summary>Optional query/header parameters for GetServiceExportCount. Null values use API defaults.</summary>
    public sealed class GetServiceExportCountOptions
    {
        /// <summary>filter</summary>
        public string Filter { get { return _Filter; } set { _Filter = value; } }
        private string _Filter;

        /// <summary>sort</summary>
        public string Sort { get { return _Sort; } set { _Sort = value; } }
        private string _Sort;

        /// <summary>direction</summary>
        public string Direction { get { return _Direction; } set { _Direction = value; } }
        private string _Direction;

    }

    /// <summary>Optional query/header parameters for GetServices. Null values use API defaults.</summary>
    public sealed class GetServicesOptions
    {
        /// <summary>filter</summary>
        public string Filter { get { return _Filter; } set { _Filter = value; } }
        private string _Filter;

        /// <summary>sort</summary>
        public string Sort { get { return _Sort; } set { _Sort = value; } }
        private string _Sort;

        /// <summary>direction</summary>
        public string Direction { get { return _Direction; } set { _Direction = value; } }
        private string _Direction;

    }

    /// <summary>Optional query/header parameters for GetBankSettlements. Null values use API defaults.</summary>
    public sealed class GetBankSettlementsOptions
    {
        /// <summary>beforePeriod</summary>
        public int? BeforePeriod { get { return _BeforePeriod; } set { _BeforePeriod = value; } }
        private int? _BeforePeriod;

    }

    /// <summary>Optional query/header parameters for GetTenantStatus. Null values use API defaults.</summary>
    public sealed class GetTenantStatusOptions
    {
        /// <summary>limit</summary>
        public int? Limit { get { return _Limit; } set { _Limit = value; } }
        private int? _Limit;

    }

    /// <summary>Optional query/header parameters for GetTenantStatusPage. Null values use API defaults.</summary>
    public sealed class GetTenantStatusPageOptions
    {
        /// <summary>pageSize</summary>
        public int? PageSize { get { return _PageSize; } set { _PageSize = value; } }
        private int? _PageSize;

        /// <summary>cursor</summary>
        public string Cursor { get { return _Cursor; } set { _Cursor = value; } }
        private string _Cursor;

        /// <summary>offset</summary>
        public int? Offset { get { return _Offset; } set { _Offset = value; } }
        private int? _Offset;

        /// <summary>anchor</summary>
        public string Anchor { get { return _Anchor; } set { _Anchor = value; } }
        private string _Anchor;

    }

    /// <summary>Optional query/header parameters for GetUnitTimeline. Null values use API defaults.</summary>
    public sealed class GetUnitTimelineOptions
    {
        /// <summary>fromUtc ISO 8601 text, sent unchanged.</summary>
        public string FromUtc { get { return _FromUtc; } set { _FromUtc = value; } }
        private string _FromUtc;

        /// <summary>untilUtc ISO 8601 text, sent unchanged.</summary>
        public string UntilUtc { get { return _UntilUtc; } set { _UntilUtc = value; } }
        private string _UntilUtc;

        /// <summary>sources</summary>
        public string Sources { get { return _Sources; } set { _Sources = value; } }
        private string _Sources;

        /// <summary>field</summary>
        public string Field { get { return _Field; } set { _Field = value; } }
        private string _Field;

        /// <summary>pageSize</summary>
        public int? PageSize { get { return _PageSize; } set { _PageSize = value; } }
        private int? _PageSize;

        /// <summary>cursor</summary>
        public string Cursor { get { return _Cursor; } set { _Cursor = value; } }
        private string _Cursor;

    }

    /// <summary>Optional query/header parameters for GetUnitDocuments. Null values use API defaults.</summary>
    public sealed class GetUnitDocumentsOptions
    {
        /// <summary>activity (default) or documentId. Document IDs sort numerically.</summary>
        public string Sort { get { return _Sort; } set { _Sort = value; } }
        private string _Sort;

        /// <summary>asc or desc (default).</summary>
        public string Direction { get { return _Direction; } set { _Direction = value; } }
        private string _Direction;

        /// <summary>Zero-based offset, up to 100000.</summary>
        public int? Offset { get { return _Offset; } set { _Offset = value; } }
        private int? _Offset;

        /// <summary>Page size, 1–100; defaults to 25.</summary>
        public int? Limit { get { return _Limit; } set { _Limit = value; } }
        private int? _Limit;

        /// <summary>Optional exact numeric Doc ID or canonical document KID belonging to the selected unit. Applies within the selected date cutoff.</summary>
        public string Search { get { return _Search; } set { _Search = value; } }
        private string _Search;

        /// <summary>UTC calendar date (yyyy-MM-dd), inclusive through its last millisecond; defaults to UTC today.</summary>
        public string Date { get { return _Date; } set { _Date = value; } }
        private string _Date;

    }

    /// <summary>Optional query/header parameters for GetUnitDocumentsCount. Null values use API defaults.</summary>
    public sealed class GetUnitDocumentsCountOptions
    {
        /// <summary>Optional exact numeric Doc ID or canonical document KID belonging to the selected unit. Applies within the selected date cutoff.</summary>
        public string Search { get { return _Search; } set { _Search = value; } }
        private string _Search;

        /// <summary>UTC calendar date (yyyy-MM-dd), inclusive through its last millisecond; defaults to UTC today.</summary>
        public string Date { get { return _Date; } set { _Date = value; } }
        private string _Date;

    }

    /// <summary>Optional query/header parameters for GetUnitDocumentTable. Null values use API defaults.</summary>
    public sealed class GetUnitDocumentTableOptions
    {
        /// <summary>Exact comma-separated eState names; omit for permitted states or empty for none.</summary>
        public string States { get { return _States; } set { _States = value; } }
        private string _States;

        /// <summary>Exact comma-separated eSetting names; omit for permitted settings or empty for none.</summary>
        public string Settings { get { return _Settings; } set { _Settings = value; } }
        private string _Settings;

        /// <summary>Also permit the fixed historical WashDoc measurement/event fields, independently of today's unit model. Default false; graph2 always enables this.</summary>
        public bool? HistoricalMeasurements { get { return _HistoricalMeasurements; } set { _HistoricalMeasurements = value; } }
        private bool? _HistoricalMeasurements;

    }

    /// <summary>Optional query/header parameters for GetUnitDocumentHtml. Null values use API defaults.</summary>
    public sealed class GetUnitDocumentHtmlOptions
    {
        /// <summary>Exact comma-separated eState names; omit for permitted states or empty for none.</summary>
        public string States { get { return _States; } set { _States = value; } }
        private string _States;

        /// <summary>Exact comma-separated eSetting names; omit for permitted settings or empty for none.</summary>
        public string Settings { get { return _Settings; } set { _Settings = value; } }
        private string _Settings;

        /// <summary>Also permit the fixed historical WashDoc measurement/event fields, independently of today's unit model. Default false; graph2 always enables this.</summary>
        public bool? HistoricalMeasurements { get { return _HistoricalMeasurements; } set { _HistoricalMeasurements = value; } }
        private bool? _HistoricalMeasurements;

    }

    /// <summary>Optional query/header parameters for GetUnitDocumentMeasurements. Null values use API defaults.</summary>
    public sealed class GetUnitDocumentMeasurementsOptions
    {
        /// <summary>Exact comma-separated eState names; omit for permitted states or empty for none.</summary>
        public string States { get { return _States; } set { _States = value; } }
        private string _States;

        /// <summary>Exact comma-separated eSetting names; omit for permitted settings or empty for none.</summary>
        public string Settings { get { return _Settings; } set { _Settings = value; } }
        private string _Settings;

        /// <summary>Also permit the fixed historical WashDoc measurement/event fields, independently of today's unit model. Default false; graph2 always enables this.</summary>
        public bool? HistoricalMeasurements { get { return _HistoricalMeasurements; } set { _HistoricalMeasurements = value; } }
        private bool? _HistoricalMeasurements;

    }

    /// <summary>Optional query/header parameters for GetUnitDocumentSvg. Null values use API defaults.</summary>
    public sealed class GetUnitDocumentSvgOptions
    {
        /// <summary>Exact comma-separated eState names; omit for permitted states or empty for none.</summary>
        public string States { get { return _States; } set { _States = value; } }
        private string _States;

        /// <summary>Exact comma-separated eSetting names; omit for permitted settings or empty for none.</summary>
        public string Settings { get { return _Settings; } set { _Settings = value; } }
        private string _Settings;

        /// <summary>Also permit the fixed historical WashDoc measurement/event fields, independently of today's unit model. Default false; graph2 always enables this.</summary>
        public bool? HistoricalMeasurements { get { return _HistoricalMeasurements; } set { _HistoricalMeasurements = value; } }
        private bool? _HistoricalMeasurements;

        /// <summary>width</summary>
        public int? Width { get { return _Width; } set { _Width = value; } }
        private int? _Width;

    }

    /// <summary>Optional query/header parameters for GetUnitDocumentSvg2. Null values use API defaults.</summary>
    public sealed class GetUnitDocumentSvg2Options
    {
        /// <summary>Exact comma-separated eState names; omit for permitted states or empty for none.</summary>
        public string States { get { return _States; } set { _States = value; } }
        private string _States;

        /// <summary>Exact comma-separated eSetting names; omit for permitted settings or empty for none.</summary>
        public string Settings { get { return _Settings; } set { _Settings = value; } }
        private string _Settings;

        /// <summary>Also permit the fixed historical WashDoc measurement/event fields, independently of today's unit model. Default false; graph2 always enables this.</summary>
        public bool? HistoricalMeasurements { get { return _HistoricalMeasurements; } set { _HistoricalMeasurements = value; } }
        private bool? _HistoricalMeasurements;

    }

    /// <summary>Optional query/header parameters for GetUnitDocumentGraph. Null values use API defaults.</summary>
    public sealed class GetUnitDocumentGraphOptions
    {
        /// <summary>Exact comma-separated eState names; omit for permitted states or empty for none.</summary>
        public string States { get { return _States; } set { _States = value; } }
        private string _States;

        /// <summary>Exact comma-separated eSetting names; omit for permitted settings or empty for none.</summary>
        public string Settings { get { return _Settings; } set { _Settings = value; } }
        private string _Settings;

        /// <summary>Also permit the fixed historical WashDoc measurement/event fields, independently of today's unit model. Default false; graph2 always enables this.</summary>
        public bool? HistoricalMeasurements { get { return _HistoricalMeasurements; } set { _HistoricalMeasurements = value; } }
        private bool? _HistoricalMeasurements;

    }

    /// <summary>Optional query/header parameters for GetUnitDocumentPng. Null values use API defaults.</summary>
    public sealed class GetUnitDocumentPngOptions
    {
        /// <summary>Exact comma-separated eState names; omit for permitted states or empty for none.</summary>
        public string States { get { return _States; } set { _States = value; } }
        private string _States;

        /// <summary>Exact comma-separated eSetting names; omit for permitted settings or empty for none.</summary>
        public string Settings { get { return _Settings; } set { _Settings = value; } }
        private string _Settings;

        /// <summary>Also permit the fixed historical WashDoc measurement/event fields, independently of today's unit model. Default false; graph2 always enables this.</summary>
        public bool? HistoricalMeasurements { get { return _HistoricalMeasurements; } set { _HistoricalMeasurements = value; } }
        private bool? _HistoricalMeasurements;

    }

    /// <summary>Optional query/header parameters for GetUnitDocumentIcon. Null values use API defaults.</summary>
    public sealed class GetUnitDocumentIconOptions
    {
        /// <summary>Exact comma-separated eState names; omit for permitted states or empty for none.</summary>
        public string States { get { return _States; } set { _States = value; } }
        private string _States;

        /// <summary>Exact comma-separated eSetting names; omit for permitted settings or empty for none.</summary>
        public string Settings { get { return _Settings; } set { _Settings = value; } }
        private string _Settings;

        /// <summary>Also permit the fixed historical WashDoc measurement/event fields, independently of today's unit model. Default false; graph2 always enables this.</summary>
        public bool? HistoricalMeasurements { get { return _HistoricalMeasurements; } set { _HistoricalMeasurements = value; } }
        private bool? _HistoricalMeasurements;

    }

    /// <summary>Optional query/header parameters for GetUnitDocumentPreview. Null values use API defaults.</summary>
    public sealed class GetUnitDocumentPreviewOptions
    {
        /// <summary>Exact comma-separated eState names; omit for permitted states or empty for none.</summary>
        public string States { get { return _States; } set { _States = value; } }
        private string _States;

        /// <summary>Exact comma-separated eSetting names; omit for permitted settings or empty for none.</summary>
        public string Settings { get { return _Settings; } set { _Settings = value; } }
        private string _Settings;

        /// <summary>Also permit the fixed historical WashDoc measurement/event fields, independently of today's unit model. Default false; graph2 always enables this.</summary>
        public bool? HistoricalMeasurements { get { return _HistoricalMeasurements; } set { _HistoricalMeasurements = value; } }
        private bool? _HistoricalMeasurements;

    }

    /// <summary>Optional query/header parameters for GetOutOfOrderUnits. Null values use API defaults.</summary>
    public sealed class GetOutOfOrderUnitsOptions
    {
        /// <summary>pageSize</summary>
        public int? PageSize { get { return _PageSize; } set { _PageSize = value; } }
        private int? _PageSize;

        /// <summary>cursor</summary>
        public string Cursor { get { return _Cursor; } set { _Cursor = value; } }
        private string _Cursor;

    }

    /// <summary>Optional query/header parameters for GetUnitExportCount. Null values use API defaults.</summary>
    public sealed class GetUnitExportCountOptions
    {
        /// <summary>filter</summary>
        public string Filter { get { return _Filter; } set { _Filter = value; } }
        private string _Filter;

        /// <summary>sort</summary>
        public string Sort { get { return _Sort; } set { _Sort = value; } }
        private string _Sort;

        /// <summary>direction</summary>
        public string Direction { get { return _Direction; } set { _Direction = value; } }
        private string _Direction;

        /// <summary>enabledOnly</summary>
        public bool? EnabledOnly { get { return _EnabledOnly; } set { _EnabledOnly = value; } }
        private bool? _EnabledOnly;

        /// <summary>fields</summary>
        public string Fields { get { return _Fields; } set { _Fields = value; } }
        private string _Fields;

        /// <summary>locationKid</summary>
        public string LocationKid { get { return _LocationKid; } set { _LocationKid = value; } }
        private string _LocationKid;

        /// <summary>terminalKid</summary>
        public string TerminalKid { get { return _TerminalKid; } set { _TerminalKid = value; } }
        private string _TerminalKid;

        /// <summary>runningOnly</summary>
        public bool? RunningOnly { get { return _RunningOnly; } set { _RunningOnly = value; } }
        private bool? _RunningOnly;

        /// <summary>autoOutOfOrderOnly</summary>
        public bool? AutoOutOfOrderOnly { get { return _AutoOutOfOrderOnly; } set { _AutoOutOfOrderOnly = value; } }
        private bool? _AutoOutOfOrderOnly;

    }

    /// <summary>Optional query/header parameters for GetTerminalExportCount. Null values use API defaults.</summary>
    public sealed class GetTerminalExportCountOptions
    {
        /// <summary>filter</summary>
        public string Filter { get { return _Filter; } set { _Filter = value; } }
        private string _Filter;

        /// <summary>sort</summary>
        public string Sort { get { return _Sort; } set { _Sort = value; } }
        private string _Sort;

        /// <summary>direction</summary>
        public string Direction { get { return _Direction; } set { _Direction = value; } }
        private string _Direction;

        /// <summary>enabledOnly</summary>
        public bool? EnabledOnly { get { return _EnabledOnly; } set { _EnabledOnly = value; } }
        private bool? _EnabledOnly;

        /// <summary>fields</summary>
        public string Fields { get { return _Fields; } set { _Fields = value; } }
        private string _Fields;

        /// <summary>locationKid</summary>
        public string LocationKid { get { return _LocationKid; } set { _LocationKid = value; } }
        private string _LocationKid;

        /// <summary>terminalKid</summary>
        public string TerminalKid { get { return _TerminalKid; } set { _TerminalKid = value; } }
        private string _TerminalKid;

        /// <summary>runningOnly</summary>
        public bool? RunningOnly { get { return _RunningOnly; } set { _RunningOnly = value; } }
        private bool? _RunningOnly;

    }

    /// <summary>Optional query/header parameters for GetUnits. Null values use API defaults.</summary>
    public sealed class GetUnitsOptions
    {
        /// <summary>pageSize</summary>
        public int? PageSize { get { return _PageSize; } set { _PageSize = value; } }
        private int? _PageSize;

        /// <summary>cursor</summary>
        public string Cursor { get { return _Cursor; } set { _Cursor = value; } }
        private string _Cursor;

        /// <summary>filter</summary>
        public string Filter { get { return _Filter; } set { _Filter = value; } }
        private string _Filter;

        /// <summary>sort</summary>
        public string Sort { get { return _Sort; } set { _Sort = value; } }
        private string _Sort;

        /// <summary>direction</summary>
        public string Direction { get { return _Direction; } set { _Direction = value; } }
        private string _Direction;

        /// <summary>enabledOnly</summary>
        public bool? EnabledOnly { get { return _EnabledOnly; } set { _EnabledOnly = value; } }
        private bool? _EnabledOnly;

        /// <summary>fields</summary>
        public string Fields { get { return _Fields; } set { _Fields = value; } }
        private string _Fields;

        /// <summary>includeCoordinates</summary>
        public bool? IncludeCoordinates { get { return _IncludeCoordinates; } set { _IncludeCoordinates = value; } }
        private bool? _IncludeCoordinates;

        /// <summary>locationKid</summary>
        public string LocationKid { get { return _LocationKid; } set { _LocationKid = value; } }
        private string _LocationKid;

        /// <summary>terminalKid</summary>
        public string TerminalKid { get { return _TerminalKid; } set { _TerminalKid = value; } }
        private string _TerminalKid;

        /// <summary>runningOnly</summary>
        public bool? RunningOnly { get { return _RunningOnly; } set { _RunningOnly = value; } }
        private bool? _RunningOnly;

        /// <summary>autoOutOfOrderOnly</summary>
        public bool? AutoOutOfOrderOnly { get { return _AutoOutOfOrderOnly; } set { _AutoOutOfOrderOnly = value; } }
        private bool? _AutoOutOfOrderOnly;

    }

    /// <summary>Optional query/header parameters for GetTerminals. Null values use API defaults.</summary>
    public sealed class GetTerminalsOptions
    {
        /// <summary>pageSize</summary>
        public int? PageSize { get { return _PageSize; } set { _PageSize = value; } }
        private int? _PageSize;

        /// <summary>cursor</summary>
        public string Cursor { get { return _Cursor; } set { _Cursor = value; } }
        private string _Cursor;

        /// <summary>filter</summary>
        public string Filter { get { return _Filter; } set { _Filter = value; } }
        private string _Filter;

        /// <summary>sort</summary>
        public string Sort { get { return _Sort; } set { _Sort = value; } }
        private string _Sort;

        /// <summary>direction</summary>
        public string Direction { get { return _Direction; } set { _Direction = value; } }
        private string _Direction;

        /// <summary>enabledOnly</summary>
        public bool? EnabledOnly { get { return _EnabledOnly; } set { _EnabledOnly = value; } }
        private bool? _EnabledOnly;

        /// <summary>fields</summary>
        public string Fields { get { return _Fields; } set { _Fields = value; } }
        private string _Fields;

        /// <summary>includeCoordinates</summary>
        public bool? IncludeCoordinates { get { return _IncludeCoordinates; } set { _IncludeCoordinates = value; } }
        private bool? _IncludeCoordinates;

        /// <summary>locationKid</summary>
        public string LocationKid { get { return _LocationKid; } set { _LocationKid = value; } }
        private string _LocationKid;

        /// <summary>terminalKid</summary>
        public string TerminalKid { get { return _TerminalKid; } set { _TerminalKid = value; } }
        private string _TerminalKid;

        /// <summary>runningOnly</summary>
        public bool? RunningOnly { get { return _RunningOnly; } set { _RunningOnly = value; } }
        private bool? _RunningOnly;

    }

    /// <summary>Optional query/header parameters for GetBankNextUserNumber. Null values use API defaults.</summary>
    public sealed class GetBankNextUserNumberOptions
    {
        /// <summary>userNumber</summary>
        public string UserNumber { get { return _UserNumber; } set { _UserNumber = value; } }
        private string _UserNumber;

    }

    /// <summary>Optional query/header parameters for ListBankResidentImports. Null values use API defaults.</summary>
    public sealed class ListBankResidentImportsOptions
    {
        /// <summary>before</summary>
        public string Before { get { return _Before; } set { _Before = value; } }
        private string _Before;

    }

    /// <summary>Optional query/header parameters for GetUserExportCount. Null values use API defaults.</summary>
    public sealed class GetUserExportCountOptions
    {
        /// <summary>filter</summary>
        public string Filter { get { return _Filter; } set { _Filter = value; } }
        private string _Filter;

        /// <summary>sort</summary>
        public string Sort { get { return _Sort; } set { _Sort = value; } }
        private string _Sort;

        /// <summary>direction</summary>
        public string Direction { get { return _Direction; } set { _Direction = value; } }
        private string _Direction;

        /// <summary>enabledOnly</summary>
        public bool? EnabledOnly { get { return _EnabledOnly; } set { _EnabledOnly = value; } }
        private bool? _EnabledOnly;

    }

    /// <summary>Optional query/header parameters for GetUsers. Null values use API defaults.</summary>
    public sealed class GetUsersOptions
    {
        /// <summary>pageSize</summary>
        public int? PageSize { get { return _PageSize; } set { _PageSize = value; } }
        private int? _PageSize;

        /// <summary>cursor</summary>
        public string Cursor { get { return _Cursor; } set { _Cursor = value; } }
        private string _Cursor;

        /// <summary>filter</summary>
        public string Filter { get { return _Filter; } set { _Filter = value; } }
        private string _Filter;

        /// <summary>sort</summary>
        public string Sort { get { return _Sort; } set { _Sort = value; } }
        private string _Sort;

        /// <summary>direction</summary>
        public string Direction { get { return _Direction; } set { _Direction = value; } }
        private string _Direction;

        /// <summary>enabledOnly</summary>
        public bool? EnabledOnly { get { return _EnabledOnly; } set { _EnabledOnly = value; } }
        private bool? _EnabledOnly;

    }

    /// <summary>Optional query/header parameters for GetUserReceipts. Null values use API defaults.</summary>
    public sealed class GetUserReceiptsOptions
    {
        /// <summary>offset</summary>
        public int? Offset { get { return _Offset; } set { _Offset = value; } }
        private int? _Offset;

        /// <summary>revision</summary>
        public string Revision { get { return _Revision; } set { _Revision = value; } }
        private string _Revision;

    }

    /// <summary>Optional query/header parameters for SearchUsers. Null values use API defaults.</summary>
    public sealed class SearchUsersOptions
    {
        /// <summary>q</summary>
        public string Q { get { return _Q; } set { _Q = value; } }
        private string _Q;

        /// <summary>kidOnly</summary>
        public bool? KidOnly { get { return _KidOnly; } set { _KidOnly = value; } }
        private bool? _KidOnly;

    }

    /// <summary>Optional query/header parameters for SearchUserSms. Null values use API defaults.</summary>
    public sealed class SearchUserSmsOptions
    {
        /// <summary>q</summary>
        public string Q { get { return _Q; } set { _Q = value; } }
        private string _Q;

    }

    /// <summary>Optional query/header parameters for SearchUserActivation. Null values use API defaults.</summary>
    public sealed class SearchUserActivationOptions
    {
        /// <summary>q</summary>
        public string Q { get { return _Q; } set { _Q = value; } }
        private string _Q;

    }

    /// <summary>Optional query/header parameters for GetWallboardDisplayBankStorage. Null values use API defaults.</summary>
    public sealed class GetWallboardDisplayBankStorageOptions
    {
        /// <summary>portrait</summary>
        public bool? Portrait { get { return _Portrait; } set { _Portrait = value; } }
        private bool? _Portrait;

    }

    /// <summary>Optional query/header parameters for GetMyWallboardLocationInfo. Null values use API defaults.</summary>
    public sealed class GetMyWallboardLocationInfoOptions
    {
        /// <summary>locationKid</summary>
        public string LocationKid { get { return _LocationKid; } set { _LocationKid = value; } }
        private string _LocationKid;

    }

    /// <summary>Optional query/header parameters for GetWallboardDisplayLocationInfo. Null values use API defaults.</summary>
    public sealed class GetWallboardDisplayLocationInfoOptions
    {
        /// <summary>locationKid</summary>
        public string LocationKid { get { return _LocationKid; } set { _LocationKid = value; } }
        private string _LocationKid;

        /// <summary>portrait</summary>
        public bool? Portrait { get { return _Portrait; } set { _Portrait = value; } }
        private bool? _Portrait;

    }

    /// <summary>Optional query/header parameters for GetWallboardDisplayLocationMap. Null values use API defaults.</summary>
    public sealed class GetWallboardDisplayLocationMapOptions
    {
        /// <summary>portrait</summary>
        public bool? Portrait { get { return _Portrait; } set { _Portrait = value; } }
        private bool? _Portrait;

    }

    /// <summary>Optional query/header parameters for GetWallboardDisplayActiveManagers. Null values use API defaults.</summary>
    public sealed class GetWallboardDisplayActiveManagersOptions
    {
        /// <summary>portrait</summary>
        public bool? Portrait { get { return _Portrait; } set { _Portrait = value; } }
        private bool? _Portrait;

    }

    /// <summary>Optional query/header parameters for GetWallboardDisplayApplicationLoadHistory. Null values use API defaults.</summary>
    public sealed class GetWallboardDisplayApplicationLoadHistoryOptions
    {
        /// <summary>portrait</summary>
        public bool? Portrait { get { return _Portrait; } set { _Portrait = value; } }
        private bool? _Portrait;

    }

    /// <summary>Optional query/header parameters for FindWallboardPairings. Null values use API defaults.</summary>
    public sealed class FindWallboardPairingsOptions
    {
        /// <summary>displayId</summary>
        public string DisplayId { get { return _DisplayId; } set { _DisplayId = value; } }
        private string _DisplayId;

    }

    /// <summary>Optional query/header parameters for SearchMyWallboardPlex. Null values use API defaults.</summary>
    public sealed class SearchMyWallboardPlexOptions
    {
        /// <summary>query</summary>
        public string Query { get { return _Query; } set { _Query = value; } }
        private string _Query;

    }

    /// <summary>Optional query/header parameters for GetMyWallboardPlexQueue. Null values use API defaults.</summary>
    public sealed class GetMyWallboardPlexQueueOptions
    {
        /// <summary>reference</summary>
        public string Reference { get { return _Reference; } set { _Reference = value; } }
        private string _Reference;

        /// <summary>displayId</summary>
        public string DisplayId { get { return _DisplayId; } set { _DisplayId = value; } }
        private string _DisplayId;

        /// <summary>portrait</summary>
        public bool? Portrait { get { return _Portrait; } set { _Portrait = value; } }
        private bool? _Portrait;

    }

    /// <summary>Optional query/header parameters for StartMyWallboardPlexPlayback. Null values use API defaults.</summary>
    public sealed class StartMyWallboardPlexPlaybackOptions
    {
        /// <summary>reference</summary>
        public string Reference { get { return _Reference; } set { _Reference = value; } }
        private string _Reference;

        /// <summary>index</summary>
        public int? Index { get { return _Index; } set { _Index = value; } }
        private int? _Index;

        /// <summary>displayId</summary>
        public string DisplayId { get { return _DisplayId; } set { _DisplayId = value; } }
        private string _DisplayId;

        /// <summary>portrait</summary>
        public bool? Portrait { get { return _Portrait; } set { _Portrait = value; } }
        private bool? _Portrait;

    }

    /// <summary>Optional query/header parameters for GetMyWallboardReservationCalendar. Null values use API defaults.</summary>
    public sealed class GetMyWallboardReservationCalendarOptions
    {
        /// <summary>locationKid</summary>
        public string LocationKid { get { return _LocationKid; } set { _LocationKid = value; } }
        private string _LocationKid;

    }

    /// <summary>Optional query/header parameters for GetWallboardDisplayReservationCalendar. Null values use API defaults.</summary>
    public sealed class GetWallboardDisplayReservationCalendarOptions
    {
        /// <summary>locationKid</summary>
        public string LocationKid { get { return _LocationKid; } set { _LocationKid = value; } }
        private string _LocationKid;

        /// <summary>portrait</summary>
        public bool? Portrait { get { return _Portrait; } set { _Portrait = value; } }
        private bool? _Portrait;

    }

    /// <summary>Optional query/header parameters for SearchMyWallboardVideos. Null values use API defaults.</summary>
    public sealed class SearchMyWallboardVideosOptions
    {
        /// <summary>widgetType</summary>
        public int? WidgetType { get { return _WidgetType; } set { _WidgetType = value; } }
        private int? _WidgetType;

        /// <summary>query</summary>
        public string Query { get { return _Query; } set { _Query = value; } }
        private string _Query;

    }

    /// <summary>Optional query/header parameters for GetIconPresentation. Null values use API defaults.</summary>
    public sealed class GetIconPresentationOptions
    {
        /// <summary>iconKid</summary>
        public string IconKid { get { return _IconKid; } set { _IconKid = value; } }
        private string _IconKid;

        /// <summary>text</summary>
        public string Text { get { return _Text; } set { _Text = value; } }
        private string _Text;

        /// <summary>count</summary>
        public long? Count { get { return _Count; } set { _Count = value; } }
        private long? _Count;

        /// <summary>color</summary>
        public int? Color { get { return _Color; } set { _Color = value; } }
        private int? _Color;

        /// <summary>useCalendarText</summary>
        public bool? UseCalendarText { get { return _UseCalendarText; } set { _UseCalendarText = value; } }
        private bool? _UseCalendarText;

    }

    /// <summary>Optional query/header parameters for GetPublicMachineErrors. Null values use API defaults.</summary>
    public sealed class GetPublicMachineErrorsOptions
    {
        /// <summary>pageSize</summary>
        public int? PageSize { get { return _PageSize; } set { _PageSize = value; } }
        private int? _PageSize;

        /// <summary>cursor</summary>
        public string Cursor { get { return _Cursor; } set { _Cursor = value; } }
        private string _Cursor;

    }

    /// <summary>Optional query/header parameters for GetPublicCycleWidget. Null values use API defaults.</summary>
    public sealed class GetPublicCycleWidgetOptions
    {
        /// <summary>cycleKid</summary>
        public string CycleKid { get { return _CycleKid; } set { _CycleKid = value; } }
        private string _CycleKid;

        /// <summary>unitKid</summary>
        public string UnitKid { get { return _UnitKid; } set { _UnitKid = value; } }
        private string _UnitKid;

    }

    /// <summary>Optional query/header parameters for GetPublicDisp73. Null values use API defaults.</summary>
    public sealed class GetPublicDisp73Options
    {
        /// <summary>limit</summary>
        public int? Limit { get { return _Limit; } set { _Limit = value; } }
        private int? _Limit;

    }

    /// <summary>Optional query/header parameters for GetPublicScopedUnitProgress. Null values use API defaults.</summary>
    public sealed class GetPublicScopedUnitProgressOptions
    {
        /// <summary>pageSize</summary>
        public int? PageSize { get { return _PageSize; } set { _PageSize = value; } }
        private int? _PageSize;

        /// <summary>cursor</summary>
        public string Cursor { get { return _Cursor; } set { _Cursor = value; } }
        private string _Cursor;

    }

}

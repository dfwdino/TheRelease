namespace Releases.Shared.Models;

/// <summary>
/// The decrypted contents of a UserPartnerSTDStatus DataBlob.
/// Each instance represents one test visit.
/// </summary>
public sealed class STDStatusRecord
{
    public Guid StatusGuid { get; set; }
    public Guid PartnerGuid { get; set; }

    // The actual date the test was taken -- not the date it was logged.
    public DateOnly TestDate { get; set; }

    // True when the user has personally seen documentation confirming the results.
    public bool Verified { get; set; }

    public string Notes { get; set; } = string.Empty;

    // One entry per STD type tested. Untested STDs have result "NotTested".
    public List<STDResult> Results { get; set; } = [];

    // Set by the client after loading -- not stored in the blob.
    public DateTime CreatedDate { get; set; }
    public DateTime ModifiedDate { get; set; }
}

/// <summary>
/// The result for a single STD type within a test visit.
/// </summary>
public sealed class STDResult
{
    // Name from the STDTypes lookup table (e.g. "HIV", "HPV", "Chlamydia").
    public string StdType { get; set; } = string.Empty;

    // "Positive", "Negative", or "NotTested".
    public string Result { get; set; } = "NotTested";
}

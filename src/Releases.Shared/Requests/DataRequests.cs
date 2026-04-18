namespace Releases.Shared.Requests;

/// <summary>
/// All data write requests carry only an encrypted blob.
/// The server never reads the blob content -- it stores and returns it as-is.
/// </summary>
public sealed class SaveActivityRequest
{
    // AES-256 encrypted JSON of ActivityRecord. Produced entirely by the client.
    public string DataBlob { get; set; } = string.Empty;
}

public sealed class SavePartnerRequest
{
    // AES-256 encrypted JSON of PartnerRecord.
    public string DataBlob { get; set; } = string.Empty;
}

public sealed class SaveSTDStatusRequest
{
    // AES-256 encrypted JSON of STDStatusRecord.
    public string DataBlob { get; set; } = string.Empty;
}

public sealed class SaveUserProfileRequest
{
    // AES-256 encrypted JSON of UserProfileRecord.
    public string DataBlob { get; set; } = string.Empty;
}

public sealed class LookupItemRequest
{
    public string Name { get; set; } = string.Empty;
}

namespace Releases.Shared.Responses;

/// <summary>
/// API responses for user-owned data records.
/// Each response carries only metadata (GUIDs, timestamps) + the encrypted blob.
/// The client decrypts the blob and maps it to the appropriate Record model.
/// </summary>
public sealed class ActivityResponse
{
    public Guid ActivityGuid { get; init; }
    public DateTime CreatedDate { get; init; }
    public DateTime ModifiedDate { get; init; }
    public string DataBlob { get; init; } = string.Empty;
}

public sealed class PartnerResponse
{
    public Guid PartnerGuid { get; init; }
    public DateTime LastUsedDate { get; init; }
    public DateTime CreatedDate { get; init; }
    public DateTime ModifiedDate { get; init; }
    public string DataBlob { get; init; } = string.Empty;
}

public sealed class STDStatusResponse
{
    public Guid StatusGuid { get; init; }
    public Guid PartnerGuid { get; init; }
    public DateTime CreatedDate { get; init; }
    public DateTime ModifiedDate { get; init; }
    public string DataBlob { get; init; } = string.Empty;
}

public sealed class UserProfileResponse
{
    public Guid ProfileGuid { get; init; }
    public DateTime CreatedDate { get; init; }
    public DateTime ModifiedDate { get; init; }
    public string DataBlob { get; init; } = string.Empty;
}

public sealed class LookupItemResponse
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public bool IsActive { get; init; }
}

/// <summary>
/// Standard error envelope returned for all non-2xx API responses.
/// Message is always user-facing -- no stack traces or internal details ever exposed.
/// </summary>
public sealed class ErrorResponse
{
    public string Message { get; init; } = string.Empty;
}

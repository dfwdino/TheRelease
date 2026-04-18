namespace Releases.Shared.Responses;

public sealed class SaltResponse
{
    public string Salt { get; init; } = string.Empty;
}

public sealed class LoginResponse
{
    // JWT Bearer token. Held in Blazor memory only -- never written to any storage.
    // Included in the Authorization header of every subsequent API call.
    public string Jwt { get; init; } = string.Empty;

    // Returned so the client can decrypt Key 2 using its locally-held Key 1.
    // After this response is processed, the client holds Key 2 in memory
    // and this value is no longer needed.
    public string EncryptedKey2 { get; init; } = string.Empty;
}

/// <summary>
/// Returned when login fails due to lockout.
/// Separate from a generic failure so the client can show the exact wait time.
/// </summary>
public sealed class LockoutResponse
{
    public string Message { get; init; } = string.Empty;
    public int MinutesRemaining { get; init; }
}

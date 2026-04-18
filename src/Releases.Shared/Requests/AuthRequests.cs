namespace Releases.Shared.Requests;

/// <summary>
/// Step 1 of login -- client requests the per-user salt by email so it can
/// derive Key 1 and compute the AuthVerifier locally before sending credentials.
/// This endpoint is unauthenticated -- the server returns a fake salt for
/// unknown emails to prevent user enumeration.
/// </summary>
public sealed class GetSaltRequest
{
    public string Email { get; set; } = string.Empty;
}

public sealed class LoginRequest
{
    public string Email { get; set; } = string.Empty;

    // SHA-256(Key1) -- derived by the client, not the raw password.
    // The server compares this to the stored AuthVerifier.
    // See User.AuthVerifier for the full zero-knowledge auth explanation.
    public string AuthVerifier { get; set; } = string.Empty;
}

public sealed class RegisterRequest
{
    public string Email { get; set; } = string.Empty;

    // PBKDF2 salt generated randomly on the client at registration time.
    // Stored by the server and returned on login so the client can re-derive Key 1.
    public string Salt { get; set; } = string.Empty;

    // Key 2 encrypted by Key 1 -- stored by server, decrypted by client on login.
    public string EncryptedKey2 { get; set; } = string.Empty;

    // SHA-256(Key1) -- stored for future login verification.
    public string AuthVerifier { get; set; } = string.Empty;

    // Registration is blocked server-side if this is false.
    public bool AgreedToTos { get; set; }
}

/// <summary>
/// Password change request. The client re-derives Key1 from the new password,
/// re-encrypts the in-memory Key2, and sends the new credentials.
/// The server verifies OldAuthVerifier matches the stored value before swapping.
/// The plaintext password never leaves the browser.
/// </summary>
public sealed class ChangePasswordRequest
{
    // Proof that the user knows the current password.
    public string OldAuthVerifier { get; set; } = string.Empty;

    // New PBKDF2 salt (freshly generated on the client).
    public string NewSalt { get; set; } = string.Empty;

    // Key2 re-encrypted with the new Key1.
    public string NewEncryptedKey2 { get; set; } = string.Empty;

    // SHA-256(new Key1) -- replaces the stored AuthVerifier.
    public string NewAuthVerifier { get; set; } = string.Empty;
}

public sealed class AdminLoginRequest
{
    public string Email { get; set; } = string.Empty;

    // Admin passwords are sent to the server and verified with stored PBKDF2 hash.
    // This is different from user auth -- admin accounts have no encryption keys.
    public string Password { get; set; } = string.Empty;
}

/// <summary>
/// User email change. AuthVerifier proves the user knows their current password
/// without sending the plaintext password (zero-knowledge, same as login).
/// </summary>
public sealed class ChangeEmailRequest
{
    public string NewEmail { get; set; } = string.Empty;

    // SHA-256(Key1 derived from current password) -- proves identity.
    public string AuthVerifier { get; set; } = string.Empty;
}

/// <summary>
/// Admin email change. Admin passwords are verified server-side with PBKDF2,
/// so the plaintext password is sent over HTTPS (no client-side key derivation).
/// </summary>
public sealed class AdminChangeEmailRequest
{
    public string NewEmail  { get; set; } = string.Empty;
    public string Password  { get; set; } = string.Empty;
}

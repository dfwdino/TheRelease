namespace Releases.Domain.Entities;

/// <summary>
/// Represents a registered user account.
/// Email is stored plaintext only for login lookup.
/// Everything else is either a control field or does not exist here --
/// actual user data lives in UserActivity, UserPartners, etc. as encrypted blobs.
/// </summary>
public sealed class User
{
    public int Id { get; init; }

    // Exposed in API responses and used as the foreign key in all user-owned tables.
    // We never expose the integer Id through the API to prevent enumeration attacks.
    public Guid UserGuid { get; init; }

    // Stored unencrypted -- the only plaintext personal data on the server.
    // Required for login lookup before Key 2 can be decrypted.
    public string Email { get; init; } = string.Empty;

    // Key 2 encrypted with the user's Key 1 (which is derived from their password).
    // The server stores this but can never decrypt it -- Key 1 never leaves the client.
    public string EncryptedKey2 { get; init; } = string.Empty;

    // PBKDF2 salt used when deriving Key 1 from the user's password.
    // Stored as a Base64 string. Per-user unique salt prevents rainbow table attacks.
    public string Salt { get; init; } = string.Empty;

    // SHA-256 hash of Key 1, stored so the server can verify the correct password
    // was used without ever seeing Key 1 itself.
    //
    // Zero-knowledge auth flow:
    //   Client:  Key1 = PBKDF2(password, Salt, 600_000)
    //   Client:  AuthVerifier = SHA256(Key1)  <-- one-way, Key1 cannot be recovered
    //   Client:  sends AuthVerifier to server (never the password or Key1)
    //   Server:  compares AuthVerifier to this stored value
    //   Server:  if match, returns EncryptedKey2
    //   Client:  decrypts Key2 locally using Key1 it already has in memory
    //
    // PBKDF2 (600k iterations) is still the rate-limiting step for brute force,
    // so SHA256(Key1) is not a meaningful weakening of the security model.
    public string AuthVerifier { get; init; } = string.Empty;

    public DateTime CreatedDate { get; init; }
    public DateTime LastActiveDate { get; set; }
    public DateTime ModifiedDate { get; set; }

    // Incremented on each failed login attempt. Reset to 0 on successful login.
    public int FailedLoginCount { get; set; }

    // Set when FailedLoginCount reaches 5. Null means no active lockout.
    public DateTime? LockoutEndTime { get; set; }

    // True while the account is locked. Only admin can clear this before LockoutEndTime.
    public bool IsLocked { get; set; }
}

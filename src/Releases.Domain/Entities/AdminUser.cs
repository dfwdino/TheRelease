namespace Releases.Domain.Entities;

/// <summary>
/// An admin account used to manage users and lookup tables.
/// Admin accounts are created directly in the database -- no registration page.
/// Passwords are hashed with PBKDF2-SHA256 (same algorithm, different purpose:
/// here it is a stored password hash, not a key derivation step).
/// Admin accounts cannot see or decrypt any user data -- zero knowledge is preserved.
/// </summary>
public sealed class AdminUser
{
    public int Id { get; init; }
    public Guid AdminGuid { get; init; }
    public string Email { get; init; } = string.Empty;

    // PBKDF2-SHA256 hash stored as Base64. Admin passwords ARE stored (unlike user
    // passwords which derive Key 1 and are never persisted).
    public string PasswordHash { get; init; } = string.Empty;

    // Per-admin unique salt for the password hash.
    public string Salt { get; init; } = string.Empty;

    public DateTime CreatedDate { get; init; }
    public DateTime ModifiedDate { get; set; }
}

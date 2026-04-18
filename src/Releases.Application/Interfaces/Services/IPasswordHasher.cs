namespace Releases.Application.Interfaces.Services;

/// <summary>
/// Server-side password hashing for admin accounts only.
///
/// Admin passwords are stored as a hash because admin accounts have no encryption
/// keys -- they only manage metadata. This is fundamentally different from user
/// passwords which derive Key 1 client-side and are never stored anywhere.
///
/// Algorithm: PBKDF2-SHA256, 600,000 iterations, 32-byte output.
/// Same iteration count as the user key derivation -- consistent hardness.
/// </summary>
public interface IPasswordHasher
{
    // Hashes the password and returns (hash, salt) both as Base64 strings.
    // Salt is generated internally -- callers do not provide it on creation.
    (string Hash, string Salt) Hash(string password);

    // Returns true if the password produces the same hash given the stored salt.
    bool Verify(string password, string storedHash, string storedSalt);
}

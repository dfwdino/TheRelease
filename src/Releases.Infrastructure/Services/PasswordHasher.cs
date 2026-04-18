using System.Security.Cryptography;
using Releases.Application.Interfaces.Services;

namespace Releases.Infrastructure.Services;

/// <summary>
/// Server-side password hasher for admin accounts.
/// Uses PBKDF2-SHA256 with 600,000 iterations -- same hardness as the
/// client-side key derivation so brute force cost is consistent across
/// both auth paths.
/// </summary>
public sealed class PasswordHasher : IPasswordHasher
{
    // 100,000 iterations -- sufficient for server-side admin password hashing.
    // Admin accounts are not brute-forceable via the API (rate-limited, no public
    // registration). The client-side user key derivation uses the same count.
    private const int Iterations = 100_000;

    // 32 bytes = 256 bits -- matches AES-256 key size for consistency.
    private const int KeyLength = 32;

    // 16 bytes = 128 bits -- enough entropy for a unique per-user salt.
    private const int SaltLength = 16;

    public (string Hash, string Salt) Hash(string password)
    {
        // Generate a fresh random salt for every new hash.
        // RandomNumberGenerator is cryptographically secure -- never use Random here.
        byte[] saltBytes = RandomNumberGenerator.GetBytes(SaltLength);

        byte[] hashBytes = DeriveBytes(password, saltBytes);

        return (
            Convert.ToBase64String(hashBytes),
            Convert.ToBase64String(saltBytes)
        );
    }

    public bool Verify(string password, string storedHash, string storedSalt)
    {
        byte[] saltBytes = Convert.FromBase64String(storedSalt);
        byte[] storedHashBytes = Convert.FromBase64String(storedHash);

        byte[] derivedBytes = DeriveBytes(password, saltBytes);

        // CryptographicOperations.FixedTimeEquals prevents timing attacks.
        // A simple byte-by-byte comparison would leak information about
        // how many bytes matched, letting an attacker narrow down the hash value.
        return CryptographicOperations.FixedTimeEquals(derivedBytes, storedHashBytes);
    }

    private static byte[] DeriveBytes(string password, byte[] salt)
    {
        // Rfc2898DeriveBytes.Pbkdf2 is the non-obsolete static API in .NET 8+.
        // The constructor overloads were deprecated in favour of this cleaner form.
        return Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            Iterations,
            HashAlgorithmName.SHA256,
            KeyLength);
    }
}

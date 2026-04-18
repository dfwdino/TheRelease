using Releases.Application.Results;

namespace Releases.Application.Interfaces.Services;

/// <summary>
/// Handles user registration and login.
/// All operations involving passwords happen client-side -- this service
/// deals only with the derived AuthVerifier and encrypted keys.
/// </summary>
public interface IAuthService
{
    /// <summary>
    /// Returns the per-user PBKDF2 salt so the client can derive Key 1 and AuthVerifier
    /// before attempting login. This endpoint is unauthenticated.
    ///
    /// Important: always return a fake salt for unknown emails rather than returning
    /// an error. This prevents user enumeration via the salt endpoint.
    /// </summary>
    Task<Result<string>> GetSaltAsync(string email);

    /// <summary>
    /// Validates the AuthVerifier against the stored value, enforces lockout rules,
    /// and returns a JWT + EncryptedKey2 on success.
    ///
    /// Returns Fail() with a user-facing message on:
    ///   - Wrong credentials (AuthVerifier mismatch)
    ///   - Account locked (message includes minutes remaining)
    ///   - Any internal error (generic message only -- no internal detail exposed)
    /// </summary>
    Task<Result<LoginServiceResult>> LoginAsync(string email, string authVerifier);

    /// <summary>
    /// Creates a new user account. The client sends derived values only --
    /// the server never receives or handles the plaintext password.
    /// </summary>
    Task<Result<string>> RegisterAsync(
        string email,
        string salt,
        string encryptedKey2,
        string authVerifier,
        bool agreedToTos);

    /// <summary>
    /// Changes a user's password. The client re-derives Key1 from the new password,
    /// re-encrypts Key2, and sends the new credentials. The server verifies the old
    /// AuthVerifier before swapping in the new salt, encryptedKey2, and authVerifier.
    /// </summary>
    Task<Result> ChangePasswordAsync(
        Guid userGuid,
        string oldAuthVerifier,
        string newSalt,
        string newEncryptedKey2,
        string newAuthVerifier);

    /// <summary>
    /// Changes a user's email address. AuthVerifier proves the user knows their
    /// current password. Returns failure if the new email is already taken.
    /// </summary>
    Task<Result> ChangeEmailAsync(Guid userGuid, string authVerifier, string newEmail);

    /// <summary>
    /// Admin login -- validates against the AdminUsers table using server-side
    /// PBKDF2 hash comparison (admin passwords are stored, unlike user passwords).
    /// </summary>
    Task<Result<string>> AdminLoginAsync(string email, string password);
}

/// <summary>
/// Returned on successful user login.
/// JWT is the Bearer token the client uses for all subsequent API calls.
/// EncryptedKey2 is passed to the client so it can decrypt Key 2 locally using Key 1.
/// </summary>
public sealed class LoginServiceResult
{
    public string Jwt { get; init; } = string.Empty;
    public string EncryptedKey2 { get; init; } = string.Empty;
}

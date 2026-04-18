namespace Releases.Application.Interfaces.Services;

/// <summary>
/// Generates and validates JWT Bearer tokens used to authenticate API requests.
///
/// Tokens contain:
///   - sub   (UserGuid or AdminGuid -- never the integer Id)
///   - email (used for display only, not for lookups after login)
///   - role  ("User" or "Admin")
///   - jti   (unique token id -- for future revocation support)
///   - exp   (expiry -- aligned with the 30-minute session timeout)
///
/// Tokens are held in Blazor WASM memory only. They are never written to
/// localStorage, sessionStorage, or cookies. They are cleared on logout
/// and session timeout along with Key 2.
/// </summary>
public interface IJwtService
{
    // Returns a signed JWT string. role should be "User" or "Admin".
    string GenerateToken(Guid subjectGuid, string email, string role);

    // Returns true and sets subjectGuid if the token is valid and not expired.
    // Returns false for any invalid, expired, or tampered token.
    bool ValidateToken(string token, out Guid subjectGuid, out string role);
}

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Releases.Application.Interfaces.Services;

namespace Releases.Api.Configuration;

/// <summary>
/// Generates and validates JWT Bearer tokens.
///
/// Configuration (appsettings.json):
///   "Jwt": {
///     "Key":     "your-secret-key-min-32-chars",   -- CHANGE THIS, never commit real key
///     "Issuer":  "Releases.Api",
///     "Audience": "Releases.Web",
///     "ExpiryMinutes": 30                          -- matches 30-min session timeout
///   }
///
/// Tokens contain: sub (UserGuid or AdminGuid), email, role, jti (unique id), exp.
/// They are held in Blazor WASM memory only -- never written to any storage.
/// </summary>
public sealed class JwtService(IConfiguration config) : IJwtService
{
    public string GenerateToken(Guid subjectGuid, string email, string role)
    {
        var key     = GetSigningKey();
        var expiry  = int.Parse(config["Jwt:ExpiryMinutes"] ?? "30");
        var claims  = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub,   subjectGuid.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, email),
            new Claim(ClaimTypes.Role,               role),
            // jti (JWT ID) uniquely identifies this token -- useful for future revocation.
            new Claim(JwtRegisteredClaimNames.Jti,   Guid.NewGuid().ToString()),
        };

        var token = new JwtSecurityToken(
            issuer:             config["Jwt:Issuer"],
            audience:           config["Jwt:Audience"],
            claims:             claims,
            notBefore:          DateTime.UtcNow,
            expires:            DateTime.UtcNow.AddMinutes(expiry),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public bool ValidateToken(string token, out Guid subjectGuid, out string role)
    {
        subjectGuid = Guid.Empty;
        role        = string.Empty;

        try
        {
            var handler    = new JwtSecurityTokenHandler();
            var parameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey         = GetSigningKey(),
                ValidateIssuer           = true,
                ValidIssuer              = config["Jwt:Issuer"],
                ValidateAudience         = true,
                ValidAudience            = config["Jwt:Audience"],
                ValidateLifetime         = true,
                ClockSkew                = TimeSpan.Zero, // no tolerance -- strict expiry
            };

            var principal = handler.ValidateToken(token, parameters, out _);

            var sub  = principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
            var r    = principal.FindFirst(ClaimTypes.Role)?.Value;

            if (sub is null || r is null || !Guid.TryParse(sub, out subjectGuid))
                return false;

            role = r;
            return true;
        }
        catch
        {
            // Any validation failure (expired, tampered, wrong key) returns false.
            // Never expose exception details to the caller.
            return false;
        }
    }

    private SymmetricSecurityKey GetSigningKey()
    {
        var keyString = config["Jwt:Key"]
            ?? throw new InvalidOperationException("Jwt:Key is not configured.");

        // 32 bytes minimum for HMAC-SHA256 -- shorter keys are rejected by the library.
        if (keyString.Length < 32)
            throw new InvalidOperationException("Jwt:Key must be at least 32 characters.");

        return new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyString));
    }
}

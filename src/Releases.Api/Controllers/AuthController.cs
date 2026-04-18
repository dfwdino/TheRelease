using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Releases.Application.Interfaces.Services;
using Releases.Shared.Requests;
using Releases.Shared.Responses;

namespace Releases.Api.Controllers;

[Route("api/auth")]
public sealed class AuthController(IAuthService authService) : ApiControllerBase
{
    // Step 1 of login -- client requests the salt so it can derive Key1 locally.
    // Unauthenticated. Returns a fake salt for unknown emails to prevent enumeration.
    [HttpGet("salt")]
    [AllowAnonymous]
    public async Task<IActionResult> GetSalt([FromQuery] string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return BadRequest(new ErrorResponse { Message = "Email is required." });

        var result = await authService.GetSaltAsync(email);
        return Ok(new SaltResponse { Salt = result.Value! });
    }

    // Step 2 of login -- client sends AuthVerifier (SHA-256 of Key1, never the password).
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await authService.LoginAsync(request.Email, request.AuthVerifier);
        if (result.IsFailure)
            return BadRequest(new ErrorResponse { Message = result.Error! });

        return Ok(new LoginResponse
        {
            Jwt           = result.Value!.Jwt,
            EncryptedKey2 = result.Value.EncryptedKey2,
        });
    }

    [HttpPut("change-email")]
    [Authorize]
    public async Task<IActionResult> ChangeEmail([FromBody] ChangeEmailRequest request)
    {
        var result = await authService.ChangeEmailAsync(
            CurrentUserGuid,
            request.AuthVerifier,
            request.NewEmail);

        return FromResult(result);
    }

    [HttpPut("change-password")]
    [Authorize]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
    {
        var userGuid = CurrentUserGuid;
        var result   = await authService.ChangePasswordAsync(
            userGuid,
            request.OldAuthVerifier,
            request.NewSalt,
            request.NewEncryptedKey2,
            request.NewAuthVerifier);

        return FromResult(result);
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var result = await authService.RegisterAsync(
            request.Email,
            request.Salt,
            request.EncryptedKey2,
            request.AuthVerifier,
            request.AgreedToTos);

        if (result.IsFailure)
            return BadRequest(new ErrorResponse { Message = result.Error! });

        // Return the JWT so the client is logged in immediately after registration.
        return Ok(new LoginResponse { Jwt = result.Value! });
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Releases.Application.Interfaces.Repositories;
using Releases.Application.Interfaces.Services;
using Releases.Shared.Requests;
using Releases.Shared.Responses;

namespace Releases.Api.Controllers;

[Route("api/admin")]
[Authorize(Roles = "Admin")]
public sealed class AdminController(
    IAdminService adminService,
    IAdminRepository adminRepo,
    IPasswordHasher passwordHasher,
    IJwtService jwtService) : ApiControllerBase
{
    // Admin login is handled here directly -- IAuthService handles user auth only.
    // Admin passwords are stored server-side and compared with PBKDF2.
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] AdminLoginRequest request)
    {
        const string failMessage = "Invalid email or password.";

        var admin = await adminRepo.GetByEmailAsync(request.Email);
        if (admin is null)
        {
            // Run a fake verify so timing is consistent regardless of whether the email exists.
            passwordHasher.Verify("fake", Convert.ToBase64String(new byte[32]), Convert.ToBase64String(new byte[16]));
            return BadRequest(new ErrorResponse { Message = failMessage });
        }

        if (!passwordHasher.Verify(request.Password, admin.PasswordHash, admin.Salt))
            return BadRequest(new ErrorResponse { Message = failMessage });

        var jwt = jwtService.GenerateToken(admin.AdminGuid, admin.Email, "Admin");
        return Ok(new LoginResponse { Jwt = jwt });
    }

    [HttpPut("change-email")]
    public async Task<IActionResult> ChangeEmail([FromBody] AdminChangeEmailRequest request)
    {
        const string failMessage = "Invalid password.";

        var admin = await adminRepo.GetByGuidAsync(CurrentAdminGuid);
        if (admin is null)
            return BadRequest(new ErrorResponse { Message = failMessage });

        if (!passwordHasher.Verify(request.Password, admin.PasswordHash, admin.Salt))
            return BadRequest(new ErrorResponse { Message = failMessage });

        // Reject if the new email is already taken by another admin account.
        var existing = await adminRepo.GetByEmailAsync(request.NewEmail);
        if (existing is not null && existing.AdminGuid != admin.AdminGuid)
            return BadRequest(new ErrorResponse { Message = "That email address is already in use." });

        var result = await adminRepo.UpdateEmailAsync(admin.AdminGuid, request.NewEmail);
        return FromResult(result);
    }

    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard()
    {
        var result = await adminService.GetDashboardStatsAsync();
        return Ok(new AdminDashboardResponse
        {
            TotalUsers          = result.Value!.TotalUsers,
            ActiveLast7Days     = result.Value.ActiveLast7Days,
            InactiveSince30Days = result.Value.InactiveSince30Days,
            InactiveSince60Days = result.Value.InactiveSince60Days,
        });
    }

    [HttpGet("users")]
    public async Task<IActionResult> GetUsers()
    {
        var result = await adminService.GetAllUsersAsync();
        return Ok(result.Value!.Select(u => new AdminUserResponse
        {
            UserGuid       = u.UserGuid,
            Email          = u.Email,
            CreatedDate    = u.CreatedDate,
            LastActiveDate = u.LastActiveDate,
            IsLocked       = u.IsLocked,
            LockoutEndTime = u.LockoutEndTime,
        }));
    }

    [HttpDelete("users/{userGuid:guid}")]
    public async Task<IActionResult> DeleteUser(Guid userGuid)
        => FromResult(await adminService.DeleteUserAsync(userGuid));

    [HttpPut("users/{userGuid:guid}/unlock")]
    public async Task<IActionResult> UnlockUser(Guid userGuid)
        => FromResult(await adminService.UnlockUserAsync(userGuid));
}

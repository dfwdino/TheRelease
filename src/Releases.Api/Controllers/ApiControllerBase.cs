using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Releases.Application.Results;
using Releases.Shared.Responses;

namespace Releases.Api.Controllers;

[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    // Extracts the UserGuid from the JWT sub claim.
    // Only valid inside [Authorize] endpoints -- will throw if claim is missing.
    protected Guid CurrentUserGuid =>
        Guid.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);

    protected Guid CurrentAdminGuid =>
        Guid.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);

    // Maps a Result to a standard HTTP response.
    // Success  → 200 OK with the value
    // Failure  → 400 Bad Request with an ErrorResponse body
    protected IActionResult FromResult<T>(Result<T> result) =>
        result.IsSuccess
            ? Ok(result.Value)
            : BadRequest(new ErrorResponse { Message = result.Error! });

    protected IActionResult FromResult(Result result) =>
        result.IsSuccess
            ? Ok()
            : BadRequest(new ErrorResponse { Message = result.Error! });
}

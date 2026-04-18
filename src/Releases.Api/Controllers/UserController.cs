using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Releases.Application.Interfaces.Services;
using Releases.Shared.Responses;

namespace Releases.Api.Controllers;

[Route("api/user")]
[Authorize(Roles = "User")]
public sealed class UserController(IUserService service) : ApiControllerBase
{
    // Hard deletes the authenticated user and all their data.
    // The client must show an explicit confirmation before calling this.
    [HttpDelete]
    public async Task<IActionResult> DeleteAccount()
        => FromResult(await service.DeleteAccountAsync(CurrentUserGuid));
}

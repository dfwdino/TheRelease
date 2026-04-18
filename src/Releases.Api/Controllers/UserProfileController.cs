using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Releases.Application.Interfaces.Services;
using Releases.Shared.Requests;
using Releases.Shared.Responses;

namespace Releases.Api.Controllers;

[Route("api/profile")]
[Authorize(Roles = "User")]
public sealed class UserProfileController(IUserProfileService service) : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var result = await service.GetAsync(CurrentUserGuid);
        if (result.Value is null)
            return NoContent(); // 204 -- profile not yet created, not an error

        return Ok(new UserProfileResponse
        {
            ProfileGuid  = result.Value.ProfileGuid,
            CreatedDate  = result.Value.CreatedDate,
            ModifiedDate = result.Value.ModifiedDate,
            DataBlob     = result.Value.DataBlob,
        });
    }

    [HttpPut]
    public async Task<IActionResult> Save([FromBody] SaveUserProfileRequest request)
        => FromResult(await service.SaveAsync(CurrentUserGuid, request.DataBlob));
}

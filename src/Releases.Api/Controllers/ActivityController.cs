using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Releases.Application.Interfaces.Services;
using Releases.Shared.Requests;
using Releases.Shared.Responses;

namespace Releases.Api.Controllers;

[Route("api/activities")]
[Authorize(Roles = "User")]
public sealed class ActivityController(IActivityService service) : ApiControllerBase
{
    // Returns last 365 days. Called automatically on login.
    [HttpGet]
    public async Task<IActionResult> GetRecent()
    {
        var result = await service.GetRecentAsync(CurrentUserGuid);
        return Ok(result.Value!.Select(a => new ActivityResponse
        {
            ActivityGuid = a.ActivityGuid,
            CreatedDate  = a.CreatedDate,
            ModifiedDate = a.ModifiedDate,
            DataBlob     = a.DataBlob,
        }));
    }

    // Full history -- called only when user explicitly requests it.
    [HttpGet("all")]
    public async Task<IActionResult> GetAll()
    {
        var result = await service.GetAllAsync(CurrentUserGuid);
        return Ok(result.Value!.Select(a => new ActivityResponse
        {
            ActivityGuid = a.ActivityGuid,
            CreatedDate  = a.CreatedDate,
            ModifiedDate = a.ModifiedDate,
            DataBlob     = a.DataBlob,
        }));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] SaveActivityRequest request)
    {
        var result = await service.CreateAsync(CurrentUserGuid, request.DataBlob);
        if (result.IsFailure)
            return BadRequest(new ErrorResponse { Message = result.Error! });

        return Ok(new ActivityResponse
        {
            ActivityGuid = result.Value!.ActivityGuid,
            CreatedDate  = result.Value.CreatedDate,
            ModifiedDate = result.Value.ModifiedDate,
            DataBlob     = result.Value.DataBlob,
        });
    }

    [HttpPut("{activityGuid:guid}")]
    public async Task<IActionResult> Update(Guid activityGuid, [FromBody] SaveActivityRequest request)
        => FromResult(await service.UpdateAsync(activityGuid, CurrentUserGuid, request.DataBlob));

    [HttpDelete("{activityGuid:guid}")]
    public async Task<IActionResult> Delete(Guid activityGuid)
        => FromResult(await service.DeleteAsync(activityGuid, CurrentUserGuid));
}

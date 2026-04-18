using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Releases.Application.Interfaces.Services;
using Releases.Shared.Requests;
using Releases.Shared.Responses;

namespace Releases.Api.Controllers;

[Route("api/partners")]
[Authorize(Roles = "User")]
public sealed class PartnerController(IPartnerService service) : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await service.GetAllAsync(CurrentUserGuid);
        return Ok(result.Value!.Select(p => new PartnerResponse
        {
            PartnerGuid  = p.PartnerGuid,
            LastUsedDate = p.LastUsedDate,
            CreatedDate  = p.CreatedDate,
            ModifiedDate = p.ModifiedDate,
            DataBlob     = p.DataBlob,
        }));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] SavePartnerRequest request)
    {
        var result = await service.CreateAsync(CurrentUserGuid, request.DataBlob);
        if (result.IsFailure)
            return BadRequest(new ErrorResponse { Message = result.Error! });

        return Ok(new PartnerResponse
        {
            PartnerGuid  = result.Value!.PartnerGuid,
            LastUsedDate = result.Value.LastUsedDate,
            CreatedDate  = result.Value.CreatedDate,
            ModifiedDate = result.Value.ModifiedDate,
            DataBlob     = result.Value.DataBlob,
        });
    }

    [HttpPut("{partnerGuid:guid}")]
    public async Task<IActionResult> Update(Guid partnerGuid, [FromBody] SavePartnerRequest request)
        => FromResult(await service.UpdateAsync(partnerGuid, CurrentUserGuid, request.DataBlob));

    [HttpDelete("{partnerGuid:guid}")]
    public async Task<IActionResult> Delete(Guid partnerGuid)
        => FromResult(await service.DeleteAsync(partnerGuid, CurrentUserGuid));

    [HttpPut("{partnerGuid:guid}/last-used")]
    public async Task<IActionResult> UpdateLastUsed(Guid partnerGuid)
        => FromResult(await service.UpdateLastUsedDateAsync(partnerGuid, CurrentUserGuid, DateTime.UtcNow));

    // --- STD Status ---

    [HttpGet("{partnerGuid:guid}/std")]
    public async Task<IActionResult> GetSTDHistory(Guid partnerGuid)
    {
        var result = await service.GetSTDStatusHistoryAsync(partnerGuid, CurrentUserGuid);
        if (result.IsFailure)
            return BadRequest(new ErrorResponse { Message = result.Error! });

        return Ok(result.Value!.Select(s => new STDStatusResponse
        {
            StatusGuid   = s.StatusGuid,
            PartnerGuid  = s.PartnerGuid,
            CreatedDate  = s.CreatedDate,
            ModifiedDate = s.ModifiedDate,
            DataBlob     = s.DataBlob,
        }));
    }

    [HttpPost("{partnerGuid:guid}/std")]
    public async Task<IActionResult> CreateSTD(Guid partnerGuid, [FromBody] SaveSTDStatusRequest request)
    {
        var result = await service.CreateSTDStatusAsync(partnerGuid, CurrentUserGuid, request.DataBlob);
        if (result.IsFailure)
            return BadRequest(new ErrorResponse { Message = result.Error! });

        return Ok(new STDStatusResponse
        {
            StatusGuid   = result.Value!.StatusGuid,
            PartnerGuid  = result.Value.PartnerGuid,
            CreatedDate  = result.Value.CreatedDate,
            ModifiedDate = result.Value.ModifiedDate,
            DataBlob     = result.Value.DataBlob,
        });
    }

    [HttpPut("{partnerGuid:guid}/std/{statusGuid:guid}")]
    public async Task<IActionResult> UpdateSTD(Guid partnerGuid, Guid statusGuid, [FromBody] SaveSTDStatusRequest request)
        => FromResult(await service.UpdateSTDStatusAsync(statusGuid, partnerGuid, CurrentUserGuid, request.DataBlob));

    [HttpDelete("{partnerGuid:guid}/std/{statusGuid:guid}")]
    public async Task<IActionResult> DeleteSTD(Guid partnerGuid, Guid statusGuid)
        => FromResult(await service.DeleteSTDStatusAsync(statusGuid, partnerGuid, CurrentUserGuid));
}

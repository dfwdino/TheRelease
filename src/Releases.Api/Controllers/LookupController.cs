using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Releases.Application.Interfaces.Services;
using Releases.Shared.Requests;
using Releases.Shared.Responses;

namespace Releases.Api.Controllers;

[Route("api/lookup")]
public sealed class LookupController(ILookupService service) : ApiControllerBase
{
    // Active lookup values are needed by all authenticated users to populate dropdowns.
    [HttpGet("{tableName}")]
    [Authorize]
    public async Task<IActionResult> GetActive(string tableName)
    {
        var result = await service.GetActiveAsync(tableName);
        if (result.IsFailure)
            return BadRequest(new ErrorResponse { Message = result.Error! });

        return Ok(result.Value!.Select(i => new LookupItemResponse
        {
            Id       = i.Id,
            Name     = i.Name,
            IsActive = i.IsActive,
        }));
    }

    // Admin-only: all values including inactive.
    [HttpGet("{tableName}/all")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAll(string tableName)
    {
        var result = await service.GetAllAsync(tableName);
        if (result.IsFailure)
            return BadRequest(new ErrorResponse { Message = result.Error! });

        return Ok(result.Value!.Select(i => new LookupItemResponse
        {
            Id       = i.Id,
            Name     = i.Name,
            IsActive = i.IsActive,
        }));
    }

    [HttpPost("{tableName}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(string tableName, [FromBody] LookupItemRequest request)
        => FromResult(await service.CreateAsync(tableName, request.Name));

    [HttpPut("{tableName}/{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(string tableName, int id, [FromBody] LookupItemRequest request)
        => FromResult(await service.UpdateAsync(tableName, id, request.Name));

    [HttpPut("{tableName}/{id:int}/deactivate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Deactivate(string tableName, int id)
        => FromResult(await service.DeactivateAsync(tableName, id));

    [HttpPut("{tableName}/{id:int}/reactivate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Reactivate(string tableName, int id)
        => FromResult(await service.ReactivateAsync(tableName, id));
}

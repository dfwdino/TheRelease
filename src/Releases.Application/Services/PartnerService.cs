using Releases.Application.Interfaces.Repositories;
using Releases.Application.Interfaces.Services;
using Releases.Application.Results;
using Releases.Domain.Entities;

namespace Releases.Application.Services;

public sealed class PartnerService(
    IUserPartnerRepository partnerRepo,
    IUserPartnerSTDStatusRepository stdRepo) : IPartnerService
{
    public async Task<Result<IReadOnlyList<UserPartner>>> GetAllAsync(Guid userGuid)
        => Result.Ok(await partnerRepo.GetAllAsync(userGuid));

    public async Task<Result<UserPartner?>> GetByGuidAsync(Guid partnerGuid, Guid userGuid)
    {
        var partner = await partnerRepo.GetByGuidAsync(partnerGuid, userGuid);
        return Result.Ok(partner);
    }

    public async Task<Result<UserPartner>> CreateAsync(Guid userGuid, string dataBlob)
    {
        var now = DateTime.UtcNow;
        var partner = new UserPartner
        {
            PartnerGuid  = Guid.NewGuid(),
            UserGuid     = userGuid,
            CreatedDate  = now,
            ModifiedDate = now,
            LastUsedDate = now,
            DataBlob     = dataBlob,
        };

        var result = await partnerRepo.CreateAsync(partner);
        return result.IsSuccess
            ? Result.Ok(partner)
            : Result.Fail<UserPartner>(result.Error!);
    }

    public async Task<Result> UpdateAsync(Guid partnerGuid, Guid userGuid, string dataBlob)
    {
        var partner = new UserPartner
        {
            PartnerGuid  = partnerGuid,
            UserGuid     = userGuid,
            ModifiedDate = DateTime.UtcNow,
            DataBlob     = dataBlob,
        };
        return await partnerRepo.UpdateAsync(partner, userGuid);
    }

    public async Task<Result> DeleteAsync(Guid partnerGuid, Guid userGuid)
    {
        // STD records must be deleted before the partner row.
        // Client enforces the "no delete if linked events" rule -- see IPartnerService.
        var stdResult = await stdRepo.DeleteAllForPartnerAsync(partnerGuid);
        if (stdResult.IsFailure) return stdResult;

        return await partnerRepo.DeleteAsync(partnerGuid, userGuid);
    }

    public async Task<Result> UpdateLastUsedDateAsync(Guid partnerGuid, Guid userGuid, DateTime lastUsedDate)
        => await partnerRepo.UpdateLastUsedDateAsync(partnerGuid, userGuid, lastUsedDate);

    public async Task<Result<IReadOnlyList<UserPartnerSTDStatus>>> GetSTDStatusHistoryAsync(
        Guid partnerGuid, Guid userGuid)
    {
        // Verify ownership before returning STD data.
        var partner = await partnerRepo.GetByGuidAsync(partnerGuid, userGuid);
        if (partner is null)
            return Result.Fail<IReadOnlyList<UserPartnerSTDStatus>>("Partner not found.");

        var statuses = await stdRepo.GetByPartnerAsync(partnerGuid);
        return Result.Ok(statuses);
    }

    public async Task<Result<UserPartnerSTDStatus>> CreateSTDStatusAsync(
        Guid partnerGuid, Guid userGuid, string dataBlob)
    {
        var partner = await partnerRepo.GetByGuidAsync(partnerGuid, userGuid);
        if (partner is null)
            return Result.Fail<UserPartnerSTDStatus>("Partner not found.");

        var now = DateTime.UtcNow;
        var status = new UserPartnerSTDStatus
        {
            StatusGuid   = Guid.NewGuid(),
            PartnerGuid  = partnerGuid,
            CreatedDate  = now,
            ModifiedDate = now,
            DataBlob     = dataBlob,
        };

        var result = await stdRepo.CreateAsync(status);
        return result.IsSuccess
            ? Result.Ok(status)
            : Result.Fail<UserPartnerSTDStatus>(result.Error!);
    }

    public async Task<Result> UpdateSTDStatusAsync(
        Guid statusGuid, Guid partnerGuid, Guid userGuid, string dataBlob)
    {
        var partner = await partnerRepo.GetByGuidAsync(partnerGuid, userGuid);
        if (partner is null) return Result.Fail("Partner not found.");

        var status = new UserPartnerSTDStatus
        {
            StatusGuid   = statusGuid,
            PartnerGuid  = partnerGuid,
            ModifiedDate = DateTime.UtcNow,
            DataBlob     = dataBlob,
        };
        return await stdRepo.UpdateAsync(status, partnerGuid);
    }

    public async Task<Result> DeleteSTDStatusAsync(
        Guid statusGuid, Guid partnerGuid, Guid userGuid)
    {
        var partner = await partnerRepo.GetByGuidAsync(partnerGuid, userGuid);
        if (partner is null) return Result.Fail("Partner not found.");

        return await stdRepo.DeleteAsync(statusGuid, partnerGuid);
    }
}

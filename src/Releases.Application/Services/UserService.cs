using Releases.Application.Interfaces.Repositories;
using Releases.Application.Interfaces.Services;
using Releases.Application.Results;
using Releases.Domain.Entities;

namespace Releases.Application.Services;

public sealed class UserService(
    IUserRepository userRepo,
    IUserActivityRepository activityRepo,
    IUserPartnerRepository partnerRepo,
    IUserPartnerSTDStatusRepository stdRepo,
    IUserProfileRepository profileRepo) : IUserService
{
    public async Task<Result<User>> GetByGuidAsync(Guid userGuid)
    {
        var user = await userRepo.GetByGuidAsync(userGuid);
        return user is null
            ? Result.Fail<User>("User not found.")
            : Result.Ok(user);
    }

    public async Task<Result> UpdateLastActiveDateAsync(Guid userGuid)
        => await userRepo.UpdateLastActiveDateAsync(userGuid);

    public async Task<Result> DeleteAccountAsync(Guid userGuid)
    {
        // Deletion order matters -- STD records reference partners,
        // so they must be removed before partners are removed.
        // Activities and profile are independent of each other.

        // Step 1: collect partner GUIDs so we can delete their STD records.
        var partners = await partnerRepo.GetAllAsync(userGuid);
        var partnerGuids = partners.Select(p => p.PartnerGuid);

        // Step 2: hard delete all STD status records for every partner.
        var stdResult = await stdRepo.DeleteAllForUserAsync(partnerGuids);
        if (stdResult.IsFailure) return stdResult;

        // Step 3: hard delete all partners.
        var partnerResult = await partnerRepo.DeleteAllForUserAsync(userGuid);
        if (partnerResult.IsFailure) return partnerResult;

        // Step 4: hard delete all activity events.
        var activityResult = await activityRepo.DeleteAllForUserAsync(userGuid);
        if (activityResult.IsFailure) return activityResult;

        // Step 5: hard delete profile (may not exist -- that's fine).
        await profileRepo.DeleteByUserGuidAsync(userGuid);

        // Step 6: hard delete the user row itself.
        return await userRepo.DeleteAsync(userGuid);
    }
}

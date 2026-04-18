using Releases.Application.Interfaces.Repositories;
using Releases.Application.Interfaces.Services;
using Releases.Application.Results;
using Releases.Domain.Entities;

namespace Releases.Application.Services;

public sealed class AdminService(
    IAdminRepository adminRepo,
    IUserRepository userRepo,
    IUserActivityRepository activityRepo,
    IUserPartnerRepository partnerRepo,
    IUserPartnerSTDStatusRepository stdRepo,
    IUserProfileRepository profileRepo) : IAdminService
{
    public async Task<Result<AdminDashboardStats>> GetDashboardStatsAsync()
    {
        var now = DateTime.UtcNow;
        var stats = new AdminDashboardStats
        {
            TotalUsers        = await adminRepo.GetTotalUserCountAsync(),
            ActiveLast7Days   = await adminRepo.GetActiveUserCountAsync(now.AddDays(-7)),
            // "Inactive since 30 days" = users whose LastActiveDate is older than 30 days.
            InactiveSince30Days = await adminRepo.GetTotalUserCountAsync()
                                - await adminRepo.GetActiveUserCountAsync(now.AddDays(-30)),
            InactiveSince60Days = await adminRepo.GetTotalUserCountAsync()
                                - await adminRepo.GetActiveUserCountAsync(now.AddDays(-60)),
        };
        return Result.Ok(stats);
    }

    public async Task<Result<IReadOnlyList<User>>> GetAllUsersAsync()
        => Result.Ok(await adminRepo.GetAllUsersAsync());

    public async Task<Result<IReadOnlyList<User>>> GetUsersByLastActiveDateAsync(DateTime from, DateTime to)
        => Result.Ok(await adminRepo.GetUsersByLastActiveDateRangeAsync(from, to));

    public async Task<Result> DeleteUserAsync(Guid userGuid)
    {
        // Same ordered deletion as UserService.DeleteAccountAsync.
        var partners    = await partnerRepo.GetAllAsync(userGuid);
        var partnerGuids = partners.Select(p => p.PartnerGuid);

        var r1 = await stdRepo.DeleteAllForUserAsync(partnerGuids);
        if (r1.IsFailure) return r1;

        var r2 = await partnerRepo.DeleteAllForUserAsync(userGuid);
        if (r2.IsFailure) return r2;

        var r3 = await activityRepo.DeleteAllForUserAsync(userGuid);
        if (r3.IsFailure) return r3;

        await profileRepo.DeleteByUserGuidAsync(userGuid);
        return await userRepo.DeleteAsync(userGuid);
    }

    public async Task<Result> UnlockUserAsync(Guid userGuid)
        => await userRepo.UnlockAccountAsync(userGuid);
}

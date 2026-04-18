using Releases.Application.Results;
using Releases.Domain.Entities;

namespace Releases.Application.Interfaces.Services;

public interface IAdminService
{
    Task<Result<AdminDashboardStats>> GetDashboardStatsAsync();

    Task<Result<IReadOnlyList<User>>> GetAllUsersAsync();

    // Returns users whose LastActiveDate falls within the given UTC date range.
    Task<Result<IReadOnlyList<User>>> GetUsersByLastActiveDateAsync(DateTime from, DateTime to);

    /// <summary>
    /// Hard deletes a user and all their data in the correct order.
    /// Identical deletion sequence to IUserService.DeleteAccountAsync --
    /// the admin version just doesn't require the user to be authenticated.
    /// Admin cannot see any of the deleted data -- it is all encrypted blobs.
    /// </summary>
    Task<Result> DeleteUserAsync(Guid userGuid);

    // Clears the lockout -- sets IsLocked = false, LockoutEndTime = null,
    // FailedLoginCount = 0. Only admin can do this before the 10-minute lockout expires.
    Task<Result> UnlockUserAsync(Guid userGuid);
}

public sealed class AdminDashboardStats
{
    public int TotalUsers { get; init; }
    public int ActiveLast7Days { get; init; }
    public int InactiveSince30Days { get; init; }
    public int InactiveSince60Days { get; init; }
}

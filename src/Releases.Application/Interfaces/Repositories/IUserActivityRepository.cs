using Releases.Application.Results;
using Releases.Domain.Entities;

namespace Releases.Application.Interfaces.Repositories;

public interface IUserActivityRepository
{
    // Returns activities created within the last `days` days, ordered by CreatedDate desc.
    // Default 365 days -- loaded automatically on login.
    Task<IReadOnlyList<UserActivity>> GetRecentAsync(Guid userGuid, int days = 365);

    // Returns all activities ever, ordered by CreatedDate desc.
    // Only called when the user explicitly requests full history.
    Task<IReadOnlyList<UserActivity>> GetAllAsync(Guid userGuid);

    Task<Result> CreateAsync(UserActivity activity);

    // userGuid is included in all write operations so the repository can enforce
    // ownership in the WHERE clause (prevents one user updating another's records).
    Task<Result> UpdateAsync(UserActivity activity, Guid userGuid);

    Task<Result> DeleteAsync(Guid activityGuid, Guid userGuid);

    // Hard deletes every activity for this user. Called during account deletion.
    Task<Result> DeleteAllForUserAsync(Guid userGuid);
}

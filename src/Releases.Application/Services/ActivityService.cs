using Releases.Application.Interfaces.Repositories;
using Releases.Application.Interfaces.Services;
using Releases.Application.Results;
using Releases.Domain.Entities;

namespace Releases.Application.Services;

public sealed class ActivityService(IUserActivityRepository repo) : IActivityService
{
    public async Task<Result<IReadOnlyList<UserActivity>>> GetRecentAsync(Guid userGuid, int days = 365)
    {
        var list = await repo.GetRecentAsync(userGuid, days);
        return Result.Ok(list);
    }

    public async Task<Result<IReadOnlyList<UserActivity>>> GetAllAsync(Guid userGuid)
    {
        var list = await repo.GetAllAsync(userGuid);
        return Result.Ok(list);
    }

    public async Task<Result<UserActivity>> CreateAsync(Guid userGuid, string dataBlob)
    {
        var now = DateTime.UtcNow;
        var activity = new UserActivity
        {
            ActivityGuid = Guid.NewGuid(),
            UserGuid     = userGuid,
            CreatedDate  = now,
            ModifiedDate = now,
            DataBlob     = dataBlob,
        };

        var result = await repo.CreateAsync(activity);
        return result.IsSuccess
            ? Result.Ok(activity)
            : Result.Fail<UserActivity>(result.Error!);
    }

    public async Task<Result> UpdateAsync(Guid activityGuid, Guid userGuid, string dataBlob)
    {
        var activity = new UserActivity
        {
            ActivityGuid = activityGuid,
            UserGuid     = userGuid,
            ModifiedDate = DateTime.UtcNow,
            DataBlob     = dataBlob,
        };
        return await repo.UpdateAsync(activity, userGuid);
    }

    public async Task<Result> DeleteAsync(Guid activityGuid, Guid userGuid)
        => await repo.DeleteAsync(activityGuid, userGuid);
}

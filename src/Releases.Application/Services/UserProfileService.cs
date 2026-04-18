using Releases.Application.Interfaces.Repositories;
using Releases.Application.Interfaces.Services;
using Releases.Application.Results;
using Releases.Domain.Entities;

namespace Releases.Application.Services;

public sealed class UserProfileService(IUserProfileRepository repo) : IUserProfileService
{
    public async Task<Result<UserProfile?>> GetAsync(Guid userGuid)
        => Result.Ok(await repo.GetByUserGuidAsync(userGuid));

    public async Task<Result> SaveAsync(Guid userGuid, string dataBlob)
    {
        var existing = await repo.GetByUserGuidAsync(userGuid);
        var now = DateTime.UtcNow;

        if (existing is null)
        {
            return await repo.CreateAsync(new UserProfile
            {
                ProfileGuid  = Guid.NewGuid(),
                UserGuid     = userGuid,
                CreatedDate  = now,
                ModifiedDate = now,
                DataBlob     = dataBlob,
            });
        }

        return await repo.UpdateAsync(new UserProfile
        {
            ProfileGuid  = existing.ProfileGuid,
            UserGuid     = userGuid,
            CreatedDate  = existing.CreatedDate,
            ModifiedDate = now,
            DataBlob     = dataBlob,
        });
    }
}

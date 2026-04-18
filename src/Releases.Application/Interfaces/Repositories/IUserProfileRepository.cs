using Releases.Application.Results;
using Releases.Domain.Entities;

namespace Releases.Application.Interfaces.Repositories;

public interface IUserProfileRepository
{
    // Returns null if the user has never saved a profile (valid state -- not all users will).
    Task<UserProfile?> GetByUserGuidAsync(Guid userGuid);

    Task<Result> CreateAsync(UserProfile profile);
    Task<Result> UpdateAsync(UserProfile profile);

    // Called as part of account deletion -- removes the profile row.
    Task<Result> DeleteByUserGuidAsync(Guid userGuid);
}

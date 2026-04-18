using Releases.Application.Results;
using Releases.Domain.Entities;

namespace Releases.Application.Interfaces.Services;

public interface IUserProfileService
{
    // Returns null if the user has not yet saved a profile. Not an error condition.
    Task<Result<UserProfile?>> GetAsync(Guid userGuid);

    // Creates the profile row on first save, updates it on subsequent saves.
    // The client does not need to track whether a profile exists -- this handles both.
    Task<Result> SaveAsync(Guid userGuid, string dataBlob);
}

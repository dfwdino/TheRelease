using Releases.Application.Results;
using Releases.Domain.Entities;

namespace Releases.Application.Interfaces.Services;

public interface IUserService
{
    Task<Result<User>> GetByGuidAsync(Guid userGuid);

    Task<Result> UpdateLastActiveDateAsync(Guid userGuid);

    /// <summary>
    /// Hard deletes the user and all associated data in the correct order:
    ///   1. UserPartnerSTDStatus rows for all of the user's partners
    ///   2. UserPartners rows
    ///   3. UserActivity rows
    ///   4. UserProfile row (if exists)
    ///   5. Users row
    ///
    /// This is irreversible. The encrypted blobs are gone forever -- no recovery possible.
    /// The calling controller must display an explicit confirmation before invoking this.
    /// </summary>
    Task<Result> DeleteAccountAsync(Guid userGuid);
}

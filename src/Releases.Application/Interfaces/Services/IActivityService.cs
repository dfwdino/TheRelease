using Releases.Application.Results;
using Releases.Domain.Entities;

namespace Releases.Application.Interfaces.Services;

public interface IActivityService
{
    // Returns up to 365 days of activity. The client decrypts blobs and loads them
    // into the in-memory list on login. The server never reads the blobs.
    Task<Result<IReadOnlyList<UserActivity>>> GetRecentAsync(Guid userGuid, int days = 365);

    // Full history -- only loaded on explicit user request.
    Task<Result<IReadOnlyList<UserActivity>>> GetAllAsync(Guid userGuid);

    // dataBlob is the AES-256 encrypted JSON string produced by the client.
    // The server stores it as-is without reading or validating the content.
    Task<Result<UserActivity>> CreateAsync(Guid userGuid, string dataBlob);

    // Ownership is enforced by including userGuid in the WHERE clause.
    // Returns Fail if the activityGuid does not belong to userGuid.
    Task<Result> UpdateAsync(Guid activityGuid, Guid userGuid, string dataBlob);

    Task<Result> DeleteAsync(Guid activityGuid, Guid userGuid);
}

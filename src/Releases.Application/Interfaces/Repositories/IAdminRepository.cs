using Releases.Application.Results;
using Releases.Domain.Entities;

namespace Releases.Application.Interfaces.Repositories;

public interface IAdminRepository
{
    Task<AdminUser?> GetByEmailAsync(string email);

    Task<AdminUser?> GetByGuidAsync(Guid adminGuid);

    Task<Result> UpdateEmailAsync(Guid adminGuid, string newEmail);

    // Returns all registered users -- used by admin dashboard and user management.
    // Returns only the Users table columns (never any encrypted blob data).
    Task<IReadOnlyList<User>> GetAllUsersAsync();

    // Returns users whose LastActiveDate falls within the given range (UTC).
    Task<IReadOnlyList<User>> GetUsersByLastActiveDateRangeAsync(DateTime from, DateTime to);

    // Returns count of users active since the given cutoff date.
    Task<int> GetActiveUserCountAsync(DateTime activeSince);

    // Returns total count of registered users.
    Task<int> GetTotalUserCountAsync();
}

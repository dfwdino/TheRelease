using Releases.Application.Results;
using Releases.Domain.Entities;

namespace Releases.Application.Interfaces.Services;

public interface ILookupService
{
    // Returns all active values for a single lookup table -- used to populate dropdowns.
    Task<Result<IReadOnlyList<LookupItem>>> GetActiveAsync(string tableName);

    // Returns all values including inactive -- used by admin management UI.
    Task<Result<IReadOnlyList<LookupItem>>> GetAllAsync(string tableName);

    Task<Result> CreateAsync(string tableName, string name);
    Task<Result> UpdateAsync(string tableName, int id, string name);
    Task<Result> DeactivateAsync(string tableName, int id);
    Task<Result> ReactivateAsync(string tableName, int id);
}

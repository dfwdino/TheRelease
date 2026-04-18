using Releases.Application.Results;
using Releases.Domain.Entities;

namespace Releases.Application.Interfaces.Repositories;

/// <summary>
/// Generic repository for all AppReleaseSettings lookup tables.
/// All six tables (SexualOrientations, Roles, Positions, ActivityTypes,
/// ProtectionTypes, STDTypes) share the same schema and are managed through
/// this single interface by passing the table name as a parameter.
///
/// The implementation prefixes every table name with "AppReleaseSettings."
/// and validates it against an allowlist to prevent SQL injection.
/// See LookupRepository.cs for the allowed list.
///
/// Valid table names: SexualOrientations, PartnerSex, Roles, Positions,
/// ActivityTypes, ProtectionTypes, STDTypes.
/// </summary>
public interface ILookupRepository
{
    // Returns all rows including inactive -- used by admin management UI.
    Task<IReadOnlyList<LookupItem>> GetAllAsync(string tableName);

    // Returns only IsActive = 1 rows, ordered by DisplayOrder -- used by client dropdowns.
    Task<IReadOnlyList<LookupItem>> GetActiveAsync(string tableName);

    Task<Result> CreateAsync(LookupItem item, string tableName);
    Task<Result> UpdateAsync(LookupItem item, string tableName);

    // Lookup items are never hard deleted -- they are deactivated (IsActive = 0).
    // This preserves historical references in encrypted blobs that already store the name.
    Task<Result> DeactivateAsync(int id, string tableName);
    Task<Result> ReactivateAsync(int id, string tableName);
}

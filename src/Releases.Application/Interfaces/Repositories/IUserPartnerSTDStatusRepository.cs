using Releases.Application.Results;
using Releases.Domain.Entities;

namespace Releases.Application.Interfaces.Repositories;

public interface IUserPartnerSTDStatusRepository
{
    // Returns all test visits for a partner ordered by CreatedDate desc.
    // The most recent record (index 0) represents the current STD status.
    Task<IReadOnlyList<UserPartnerSTDStatus>> GetByPartnerAsync(Guid partnerGuid);

    Task<Result> CreateAsync(UserPartnerSTDStatus status);
    Task<Result> UpdateAsync(UserPartnerSTDStatus status, Guid partnerGuid);
    Task<Result> DeleteAsync(Guid statusGuid, Guid partnerGuid);

    // Deletes all STD records for a partner. Called before deleting the partner.
    Task<Result> DeleteAllForPartnerAsync(Guid partnerGuid);

    // Deletes all STD records for all of a user's partners. Called during account deletion.
    // partnerGuids is the list of all partner GUIDs belonging to the user.
    Task<Result> DeleteAllForUserAsync(IEnumerable<Guid> partnerGuids);
}

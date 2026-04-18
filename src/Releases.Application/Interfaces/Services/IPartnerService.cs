using Releases.Application.Results;
using Releases.Domain.Entities;

namespace Releases.Application.Interfaces.Services;

public interface IPartnerService
{
    Task<Result<IReadOnlyList<UserPartner>>> GetAllAsync(Guid userGuid);
    Task<Result<UserPartner?>> GetByGuidAsync(Guid partnerGuid, Guid userGuid);

    Task<Result<UserPartner>> CreateAsync(Guid userGuid, string dataBlob);
    Task<Result> UpdateAsync(Guid partnerGuid, Guid userGuid, string dataBlob);

    /// <summary>
    /// Deletes the partner and all associated STD status records.
    ///
    /// IMPORTANT: The server cannot determine if a partner is referenced in past
    /// activity events because all event data is encrypted. The client enforces
    /// the "no delete if linked events exist" rule by checking its in-memory list
    /// before calling this endpoint. The server trusts the client on this business rule
    /// because the data belongs entirely to the user -- a user deleting their own
    /// data causes no security issue, only a personal data consistency issue.
    /// </summary>
    Task<Result> DeleteAsync(Guid partnerGuid, Guid userGuid);

    Task<Result> UpdateLastUsedDateAsync(Guid partnerGuid, Guid userGuid, DateTime lastUsedDate);

    // STD status operations -- logically part of partner management.
    Task<Result<IReadOnlyList<UserPartnerSTDStatus>>> GetSTDStatusHistoryAsync(Guid partnerGuid, Guid userGuid);
    Task<Result<UserPartnerSTDStatus>> CreateSTDStatusAsync(Guid partnerGuid, Guid userGuid, string dataBlob);
    Task<Result> UpdateSTDStatusAsync(Guid statusGuid, Guid partnerGuid, Guid userGuid, string dataBlob);
    Task<Result> DeleteSTDStatusAsync(Guid statusGuid, Guid partnerGuid, Guid userGuid);
}

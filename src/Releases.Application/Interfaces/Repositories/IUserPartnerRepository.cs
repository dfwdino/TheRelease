using Releases.Application.Results;
using Releases.Domain.Entities;

namespace Releases.Application.Interfaces.Repositories;

public interface IUserPartnerRepository
{
    // Returns all partners ordered by LastUsedDate desc.
    // LastUsedDate is stored plaintext specifically to enable server-side sorting
    // without decrypting blobs (the client cannot sort until after decryption).
    Task<IReadOnlyList<UserPartner>> GetAllAsync(Guid userGuid);

    // Returns null if the partner does not exist or does not belong to userGuid.
    Task<UserPartner?> GetByGuidAsync(Guid partnerGuid, Guid userGuid);

    Task<Result> CreateAsync(UserPartner partner);
    Task<Result> UpdateAsync(UserPartner partner, Guid userGuid);
    Task<Result> DeleteAsync(Guid partnerGuid, Guid userGuid);

    // Updates only the LastUsedDate column -- called whenever the partner is referenced
    // in a new or edited event without needing to re-send the full encrypted blob.
    Task<Result> UpdateLastUsedDateAsync(Guid partnerGuid, Guid userGuid, DateTime lastUsedDate);

    // Hard deletes all partners for this user. Called during account deletion.
    Task<Result> DeleteAllForUserAsync(Guid userGuid);
}

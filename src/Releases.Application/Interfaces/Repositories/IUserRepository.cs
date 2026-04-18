using Releases.Application.Results;
using Releases.Domain.Entities;

namespace Releases.Application.Interfaces.Repositories;

public interface IUserRepository
{
    // Returns null if email is not found -- callers should never expose this distinction
    // to the end user (always show a generic "invalid credentials" message to prevent
    // user enumeration through timing differences).
    Task<User?> GetByEmailAsync(string email);

    Task<User?> GetByGuidAsync(Guid userGuid);

    Task<Result> CreateAsync(User user);

    // Updates LastActiveDate, ModifiedDate, IsLocked, LockoutEndTime, FailedLoginCount.
    // All fields are overwritten from the passed entity -- caller owns the state.
    Task<Result> UpdateAsync(User user);

    // Hard deletes the Users row. All related data (UserActivity, UserPartners, etc.)
    // must be deleted first by the calling service -- no cascade at the DB level.
    Task<Result> DeleteAsync(Guid userGuid);

    Task<Result> IncrementFailedLoginCountAsync(Guid userGuid);
    Task<Result> ResetFailedLoginCountAsync(Guid userGuid);

    // Sets IsLocked = true and LockoutEndTime = lockoutEnd.
    Task<Result> LockAccountAsync(Guid userGuid, DateTime lockoutEnd);

    // Sets IsLocked = false, LockoutEndTime = null, FailedLoginCount = 0.
    Task<Result> UnlockAccountAsync(Guid userGuid);

    Task<Result> UpdateLastActiveDateAsync(Guid userGuid);

    // Swaps Salt, EncryptedKey2, and AuthVerifier atomically after a password change.
    // Key2 itself never changes -- only the Key1-encrypted wrapper and the salt are updated.
    Task<Result> UpdateCredentialsAsync(Guid userGuid, string newSalt, string newEncryptedKey2, string newAuthVerifier);

    Task<Result> UpdateEmailAsync(Guid userGuid, string newEmail);
}

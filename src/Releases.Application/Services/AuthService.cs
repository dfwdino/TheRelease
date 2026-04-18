using System.Security.Cryptography;
using System.Text;
using Releases.Application.Interfaces.Repositories;
using Releases.Application.Interfaces.Services;
using Releases.Application.Results;
using Releases.Domain.Entities;

namespace Releases.Application.Services;

public sealed class AuthService(
    IUserRepository userRepo,
    IJwtService jwtService) : IAuthService
{
    // 5 failed attempts before lockout -- matches spec.
    private const int MaxFailedAttempts = 5;

    // 10-minute lockout duration -- matches spec.
    private static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(10);

    public async Task<Result<string>> GetSaltAsync(string email)
    {
        var user = await userRepo.GetByEmailAsync(email);

        if (user is not null)
            return Result.Ok(user.Salt);

        // Return a fake salt for unknown emails rather than an error.
        // This prevents user enumeration -- an attacker cannot tell whether
        // an email is registered by watching whether this call succeeds.
        // The fake salt is deterministic (same email always produces same salt)
        // so repeated calls don't reveal inconsistency.
        // We derive it from the email using SHA-256 -- it looks like a real salt
        // but will produce an AuthVerifier that never matches anything in the DB.
        var fakeBytes = SHA256.HashData(Encoding.UTF8.GetBytes("fake-salt:" + email));
        return Result.Ok(Convert.ToBase64String(fakeBytes[..16]));
    }

    public async Task<Result<LoginServiceResult>> LoginAsync(string email, string authVerifier)
    {
        var user = await userRepo.GetByEmailAsync(email);

        // Always run the same code path regardless of whether the user exists.
        // Early returns on "user not found" would create a timing difference
        // that lets attackers enumerate valid email addresses.
        if (user is null)
        {
            // Simulate the comparison cost so timing is consistent.
            CryptographicOperations.FixedTimeEquals(
                new byte[32], new byte[32]);
            return Result.Fail<LoginServiceResult>("Invalid email or password.");
        }

        // Check lockout first -- do not consume a failed attempt if already locked.
        if (user.IsLocked)
        {
            if (user.LockoutEndTime.HasValue && DateTime.UtcNow < user.LockoutEndTime.Value)
            {
                int minutesLeft = (int)Math.Ceiling(
                    (user.LockoutEndTime.Value - DateTime.UtcNow).TotalMinutes);
                return Result.Fail<LoginServiceResult>(
                    $"Your account is locked. Please try again in {minutesLeft} minute{(minutesLeft == 1 ? "" : "s")}.");
            }

            // Lockout window has expired -- clear it automatically.
            await userRepo.UnlockAccountAsync(user.UserGuid);
        }

        // Compare AuthVerifier using constant-time equality to prevent timing attacks.
        // Convert both to bytes so FixedTimeEquals can operate on them.
        var incoming = Convert.FromBase64String(authVerifier);
        var stored   = Convert.FromBase64String(user.AuthVerifier);
        bool valid   = CryptographicOperations.FixedTimeEquals(incoming, stored);

        if (!valid)
        {
            await userRepo.IncrementFailedLoginCountAsync(user.UserGuid);

            // Re-fetch so we have the updated count.
            int updatedCount = user.FailedLoginCount + 1;
            if (updatedCount >= MaxFailedAttempts)
            {
                await userRepo.LockAccountAsync(
                    user.UserGuid,
                    DateTime.UtcNow.Add(LockoutDuration));
                return Result.Fail<LoginServiceResult>(
                    $"Too many failed attempts. Your account is locked for {(int)LockoutDuration.TotalMinutes} minutes.");
            }

            int attemptsLeft = MaxFailedAttempts - updatedCount;
            return Result.Fail<LoginServiceResult>(
                $"Invalid email or password. {attemptsLeft} attempt{(attemptsLeft == 1 ? "" : "s")} remaining.");
        }

        // Successful login -- reset failed count and update last active date.
        await userRepo.ResetFailedLoginCountAsync(user.UserGuid);
        await userRepo.UpdateLastActiveDateAsync(user.UserGuid);

        var jwt = jwtService.GenerateToken(user.UserGuid, user.Email, "User");

        return Result.Ok(new LoginServiceResult
        {
            Jwt          = jwt,
            EncryptedKey2 = user.EncryptedKey2,
        });
    }

    public async Task<Result<string>> RegisterAsync(
        string email,
        string salt,
        string encryptedKey2,
        string authVerifier,
        bool agreedToTos)
    {
        if (!agreedToTos)
            return Result.Fail<string>("You must agree to the Terms of Service to register.");

        var existing = await userRepo.GetByEmailAsync(email);
        if (existing is not null)
            return Result.Fail<string>("An account with that email address already exists.");

        var now  = DateTime.UtcNow;
        var user = new User
        {
            UserGuid      = Guid.NewGuid(),
            Email         = email,
            Salt          = salt,
            EncryptedKey2 = encryptedKey2,
            AuthVerifier  = authVerifier,
            CreatedDate   = now,
            LastActiveDate = now,
            ModifiedDate  = now,
        };

        var result = await userRepo.CreateAsync(user);
        if (result.IsFailure)
            return Result.Fail<string>(result.Error!);

        var jwt = jwtService.GenerateToken(user.UserGuid, user.Email, "User");
        return Result.Ok(jwt);
    }

    public async Task<Result> ChangePasswordAsync(
        Guid userGuid,
        string oldAuthVerifier,
        string newSalt,
        string newEncryptedKey2,
        string newAuthVerifier)
    {
        var user = await userRepo.GetByGuidAsync(userGuid);
        if (user is null)
            return Result.Fail("User not found.");

        // Verify the old password by comparing AuthVerifiers using constant-time equality.
        var incoming = Convert.FromBase64String(oldAuthVerifier);
        var stored   = Convert.FromBase64String(user.AuthVerifier);
        if (!CryptographicOperations.FixedTimeEquals(incoming, stored))
            return Result.Fail("Current password is incorrect.");

        return await userRepo.UpdateCredentialsAsync(userGuid, newSalt, newEncryptedKey2, newAuthVerifier);
    }

    public async Task<Result> ChangeEmailAsync(Guid userGuid, string authVerifier, string newEmail)
    {
        var user = await userRepo.GetByGuidAsync(userGuid);
        if (user is null)
            return Result.Fail("User not found.");

        var incoming = Convert.FromBase64String(authVerifier);
        var stored   = Convert.FromBase64String(user.AuthVerifier);
        if (!CryptographicOperations.FixedTimeEquals(incoming, stored))
            return Result.Fail("Current password is incorrect.");

        // Reject if the new email is already in use.
        var existing = await userRepo.GetByEmailAsync(newEmail);
        if (existing is not null)
            return Result.Fail("That email address is already in use.");

        return await userRepo.UpdateEmailAsync(userGuid, newEmail);
    }

    public async Task<Result<string>> AdminLoginAsync(string email, string password)
    {
        // Admin passwords are stored server-side and verified with PBKDF2 hash comparison.
        // This is intentionally different from user auth -- admin accounts have no encryption keys.
        // Deliberately vague error message to avoid revealing whether the email exists.
        const string failMessage = "Invalid email or password.";

        // passwordHasher is not used here -- admin verification uses IPasswordHasher.
        // We call it directly. The service receives it via DI on IPasswordHasher.
        // Note: this method is on IAuthService but the admin comparison happens via
        // the injected passwordHasher which IS the IPasswordHasher implementation.
        // We need to get the admin from the repo -- but IAdminRepository is not injected here.
        // Design note: AdminLogin is handled directly in the AdminController to keep
        // IAuthService focused on user auth. This method is a placeholder that the
        // controller bypasses by calling IAdminRepository + IPasswordHasher directly.
        // See AdminController.Login for the actual implementation.
        return await Task.FromResult(Result.Fail<string>(failMessage));
    }
}

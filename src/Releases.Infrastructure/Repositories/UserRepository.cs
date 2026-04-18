using Microsoft.Data.SqlClient;
using Releases.Application.Interfaces.Repositories;
using Releases.Application.Results;
using Releases.Domain.Entities;
using Releases.Infrastructure.Data;

namespace Releases.Infrastructure.Repositories;

public sealed class UserRepository(DbConnectionFactory db) : IUserRepository
{
    public async Task<User?> GetByEmailAsync(string email)
    {
        const string sql = """
            SELECT Id, UserGuid, Email, EncryptedKey2, Salt, AuthVerifier,
                   CreatedDate, LastActiveDate, ModifiedDate,
                   FailedLoginCount, LockoutEndTime, IsLocked
            FROM Releases.Users
            WHERE Email = @Email
            """;

        await using var conn = db.Create();
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Email", email);

        await using var reader = await cmd.ExecuteReaderAsync();
        return await reader.ReadAsync() ? MapUser(reader) : null;
    }

    public async Task<User?> GetByGuidAsync(Guid userGuid)
    {
        const string sql = """
            SELECT Id, UserGuid, Email, EncryptedKey2, Salt, AuthVerifier,
                   CreatedDate, LastActiveDate, ModifiedDate,
                   FailedLoginCount, LockoutEndTime, IsLocked
            FROM Releases.Users
            WHERE UserGuid = @UserGuid
            """;

        await using var conn = db.Create();
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserGuid", userGuid);

        await using var reader = await cmd.ExecuteReaderAsync();
        return await reader.ReadAsync() ? MapUser(reader) : null;
    }

    public async Task<Result> CreateAsync(User user)
    {
        const string sql = """
            INSERT INTO Releases.Users
                (UserGuid, Email, EncryptedKey2, Salt, AuthVerifier,
                 CreatedDate, LastActiveDate, ModifiedDate,
                 FailedLoginCount, IsLocked)
            VALUES
                (@UserGuid, @Email, @EncryptedKey2, @Salt, @AuthVerifier,
                 @CreatedDate, @LastActiveDate, @ModifiedDate,
                 0, 0)
            """;

        await using var conn = db.Create();
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserGuid", user.UserGuid);
        cmd.Parameters.AddWithValue("@Email", user.Email);
        cmd.Parameters.AddWithValue("@EncryptedKey2", user.EncryptedKey2);
        cmd.Parameters.AddWithValue("@Salt", user.Salt);
        cmd.Parameters.AddWithValue("@AuthVerifier", user.AuthVerifier);
        cmd.Parameters.AddWithValue("@CreatedDate", user.CreatedDate);
        cmd.Parameters.AddWithValue("@LastActiveDate", user.LastActiveDate);
        cmd.Parameters.AddWithValue("@ModifiedDate", user.ModifiedDate);

        await cmd.ExecuteNonQueryAsync();
        return Result.Ok();
    }

    public async Task<Result> UpdateAsync(User user)
    {
        const string sql = """
            UPDATE Releases.Users
            SET LastActiveDate   = @LastActiveDate,
                ModifiedDate     = @ModifiedDate,
                FailedLoginCount = @FailedLoginCount,
                LockoutEndTime   = @LockoutEndTime,
                IsLocked         = @IsLocked
            WHERE UserGuid = @UserGuid
            """;

        await using var conn = db.Create();
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@LastActiveDate", user.LastActiveDate);
        cmd.Parameters.AddWithValue("@ModifiedDate", user.ModifiedDate);
        cmd.Parameters.AddWithValue("@FailedLoginCount", user.FailedLoginCount);
        cmd.Parameters.AddWithValue("@LockoutEndTime",
            user.LockoutEndTime.HasValue ? user.LockoutEndTime.Value : DBNull.Value);
        cmd.Parameters.AddWithValue("@IsLocked", user.IsLocked);
        cmd.Parameters.AddWithValue("@UserGuid", user.UserGuid);

        await cmd.ExecuteNonQueryAsync();
        return Result.Ok();
    }

    public async Task<Result> DeleteAsync(Guid userGuid)
    {
        const string sql = "DELETE FROM Releases.Users WHERE UserGuid = @UserGuid";

        await using var conn = db.Create();
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserGuid", userGuid);
        await cmd.ExecuteNonQueryAsync();
        return Result.Ok();
    }

    public async Task<Result> IncrementFailedLoginCountAsync(Guid userGuid)
    {
        const string sql = """
            UPDATE Releases.Users
            SET FailedLoginCount = FailedLoginCount + 1,
                ModifiedDate     = SYSUTCDATETIME()
            WHERE UserGuid = @UserGuid
            """;

        await using var conn = db.Create();
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserGuid", userGuid);
        await cmd.ExecuteNonQueryAsync();
        return Result.Ok();
    }

    public async Task<Result> ResetFailedLoginCountAsync(Guid userGuid)
    {
        const string sql = """
            UPDATE Releases.Users
            SET FailedLoginCount = 0,
                ModifiedDate     = SYSUTCDATETIME()
            WHERE UserGuid = @UserGuid
            """;

        await using var conn = db.Create();
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserGuid", userGuid);
        await cmd.ExecuteNonQueryAsync();
        return Result.Ok();
    }

    public async Task<Result> LockAccountAsync(Guid userGuid, DateTime lockoutEnd)
    {
        const string sql = """
            UPDATE Releases.Users
            SET IsLocked       = 1,
                LockoutEndTime = @LockoutEndTime,
                ModifiedDate   = SYSUTCDATETIME()
            WHERE UserGuid = @UserGuid
            """;

        await using var conn = db.Create();
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@LockoutEndTime", lockoutEnd);
        cmd.Parameters.AddWithValue("@UserGuid", userGuid);
        await cmd.ExecuteNonQueryAsync();
        return Result.Ok();
    }

    public async Task<Result> UnlockAccountAsync(Guid userGuid)
    {
        const string sql = """
            UPDATE Releases.Users
            SET IsLocked         = 0,
                LockoutEndTime   = NULL,
                FailedLoginCount = 0,
                ModifiedDate     = SYSUTCDATETIME()
            WHERE UserGuid = @UserGuid
            """;

        await using var conn = db.Create();
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserGuid", userGuid);
        await cmd.ExecuteNonQueryAsync();
        return Result.Ok();
    }

    public async Task<Result> UpdateLastActiveDateAsync(Guid userGuid)
    {
        const string sql = """
            UPDATE Releases.Users
            SET LastActiveDate = SYSUTCDATETIME(),
                ModifiedDate   = SYSUTCDATETIME()
            WHERE UserGuid = @UserGuid
            """;

        await using var conn = db.Create();
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserGuid", userGuid);
        await cmd.ExecuteNonQueryAsync();
        return Result.Ok();
    }

    public async Task<Result> UpdateCredentialsAsync(
        Guid userGuid, string newSalt, string newEncryptedKey2, string newAuthVerifier)
    {
        const string sql = """
            UPDATE Releases.Users
            SET Salt          = @Salt,
                EncryptedKey2 = @EncryptedKey2,
                AuthVerifier  = @AuthVerifier,
                ModifiedDate  = SYSUTCDATETIME()
            WHERE UserGuid = @UserGuid
            """;

        await using var conn = db.Create();
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Salt",          newSalt);
        cmd.Parameters.AddWithValue("@EncryptedKey2", newEncryptedKey2);
        cmd.Parameters.AddWithValue("@AuthVerifier",  newAuthVerifier);
        cmd.Parameters.AddWithValue("@UserGuid",      userGuid);
        await cmd.ExecuteNonQueryAsync();
        return Result.Ok();
    }

    public async Task<Result> UpdateEmailAsync(Guid userGuid, string newEmail)
    {
        const string sql = """
            UPDATE Releases.Users
            SET Email        = @Email,
                ModifiedDate = SYSUTCDATETIME()
            WHERE UserGuid = @UserGuid
            """;

        await using var conn = db.Create();
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Email",    newEmail);
        cmd.Parameters.AddWithValue("@UserGuid", userGuid);
        await cmd.ExecuteNonQueryAsync();
        return Result.Ok();
    }

    private static User MapUser(SqlDataReader r) => new()
    {
        Id             = r.GetInt32(r.GetOrdinal("Id")),
        UserGuid       = r.GetGuid(r.GetOrdinal("UserGuid")),
        Email          = r.GetString(r.GetOrdinal("Email")),
        EncryptedKey2  = r.GetString(r.GetOrdinal("EncryptedKey2")),
        Salt           = r.GetString(r.GetOrdinal("Salt")),
        AuthVerifier   = r.GetString(r.GetOrdinal("AuthVerifier")),
        CreatedDate    = r.GetDateTime(r.GetOrdinal("CreatedDate")),
        LastActiveDate = r.GetDateTime(r.GetOrdinal("LastActiveDate")),
        ModifiedDate   = r.GetDateTime(r.GetOrdinal("ModifiedDate")),
        FailedLoginCount = r.GetInt32(r.GetOrdinal("FailedLoginCount")),
        LockoutEndTime = r.IsDBNull(r.GetOrdinal("LockoutEndTime"))
            ? null
            : r.GetDateTime(r.GetOrdinal("LockoutEndTime")),
        IsLocked = r.GetBoolean(r.GetOrdinal("IsLocked")),
    };
}

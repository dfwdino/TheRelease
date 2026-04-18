using Microsoft.Data.SqlClient;
using Releases.Application.Interfaces.Repositories;
using Releases.Application.Results;
using Releases.Domain.Entities;
using Releases.Infrastructure.Data;

namespace Releases.Infrastructure.Repositories;

public sealed class AdminRepository(DbConnectionFactory db) : IAdminRepository
{
    public async Task<AdminUser?> GetByEmailAsync(string email)
    {
        const string sql = """
            SELECT Id, AdminGuid, Email, PasswordHash, Salt, CreatedDate, ModifiedDate
            FROM AppReleaseSettings.AdminUsers
            WHERE Email = @Email
            """;

        await using var conn = db.Create();
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Email", email);

        await using var reader = await cmd.ExecuteReaderAsync();
        if (!await reader.ReadAsync()) return null;

        return new AdminUser
        {
            Id           = reader.GetInt32(reader.GetOrdinal("Id")),
            AdminGuid    = reader.GetGuid(reader.GetOrdinal("AdminGuid")),
            Email        = reader.GetString(reader.GetOrdinal("Email")),
            PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash")),
            Salt         = reader.GetString(reader.GetOrdinal("Salt")),
            CreatedDate  = reader.GetDateTime(reader.GetOrdinal("CreatedDate")),
            ModifiedDate = reader.GetDateTime(reader.GetOrdinal("ModifiedDate")),
        };
    }

    public async Task<AdminUser?> GetByGuidAsync(Guid adminGuid)
    {
        const string sql = """
            SELECT Id, AdminGuid, Email, PasswordHash, Salt, CreatedDate, ModifiedDate
            FROM AppReleaseSettings.AdminUsers
            WHERE AdminGuid = @AdminGuid
            """;

        await using var conn = db.Create();
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@AdminGuid", adminGuid);

        await using var reader = await cmd.ExecuteReaderAsync();
        if (!await reader.ReadAsync()) return null;

        return new AdminUser
        {
            Id           = reader.GetInt32(reader.GetOrdinal("Id")),
            AdminGuid    = reader.GetGuid(reader.GetOrdinal("AdminGuid")),
            Email        = reader.GetString(reader.GetOrdinal("Email")),
            PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash")),
            Salt         = reader.GetString(reader.GetOrdinal("Salt")),
            CreatedDate  = reader.GetDateTime(reader.GetOrdinal("CreatedDate")),
            ModifiedDate = reader.GetDateTime(reader.GetOrdinal("ModifiedDate")),
        };
    }

    public async Task<Result> UpdateEmailAsync(Guid adminGuid, string newEmail)
    {
        const string sql = """
            UPDATE AppReleaseSettings.AdminUsers
            SET Email        = @Email,
                ModifiedDate = SYSUTCDATETIME()
            WHERE AdminGuid = @AdminGuid
            """;

        await using var conn = db.Create();
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Email",     newEmail);
        cmd.Parameters.AddWithValue("@AdminGuid", adminGuid);
        await cmd.ExecuteNonQueryAsync();
        return Result.Ok();
    }

    public async Task<IReadOnlyList<User>> GetAllUsersAsync()
    {
        const string sql = """
            SELECT Id, UserGuid, Email, EncryptedKey2, Salt, AuthVerifier,
                   CreatedDate, LastActiveDate, ModifiedDate,
                   FailedLoginCount, LockoutEndTime, IsLocked
            FROM Releases.Users
            ORDER BY CreatedDate DESC
            """;

        await using var conn = db.Create();
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        return await ReadUserListAsync(cmd);
    }

    public async Task<IReadOnlyList<User>> GetUsersByLastActiveDateRangeAsync(DateTime from, DateTime to)
    {
        const string sql = """
            SELECT Id, UserGuid, Email, EncryptedKey2, Salt, AuthVerifier,
                   CreatedDate, LastActiveDate, ModifiedDate,
                   FailedLoginCount, LockoutEndTime, IsLocked
            FROM Releases.Users
            WHERE LastActiveDate >= @From
              AND LastActiveDate <= @To
            ORDER BY LastActiveDate DESC
            """;

        await using var conn = db.Create();
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@From", from);
        cmd.Parameters.AddWithValue("@To", to);
        return await ReadUserListAsync(cmd);
    }

    public async Task<int> GetActiveUserCountAsync(DateTime activeSince)
    {
        const string sql = """
            SELECT COUNT(*)
            FROM Releases.Users
            WHERE LastActiveDate >= @ActiveSince
            """;

        await using var conn = db.Create();
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@ActiveSince", activeSince);
        return (int)(await cmd.ExecuteScalarAsync())!;
    }

    public async Task<int> GetTotalUserCountAsync()
    {
        const string sql = "SELECT COUNT(*) FROM Releases.Users";

        await using var conn = db.Create();
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        return (int)(await cmd.ExecuteScalarAsync())!;
    }

    private static async Task<IReadOnlyList<User>> ReadUserListAsync(SqlCommand cmd)
    {
        var results = new List<User>();
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            results.Add(new User
            {
                Id             = reader.GetInt32(reader.GetOrdinal("Id")),
                UserGuid       = reader.GetGuid(reader.GetOrdinal("UserGuid")),
                Email          = reader.GetString(reader.GetOrdinal("Email")),
                EncryptedKey2  = reader.GetString(reader.GetOrdinal("EncryptedKey2")),
                Salt           = reader.GetString(reader.GetOrdinal("Salt")),
                AuthVerifier   = reader.GetString(reader.GetOrdinal("AuthVerifier")),
                CreatedDate    = reader.GetDateTime(reader.GetOrdinal("CreatedDate")),
                LastActiveDate = reader.GetDateTime(reader.GetOrdinal("LastActiveDate")),
                ModifiedDate   = reader.GetDateTime(reader.GetOrdinal("ModifiedDate")),
                FailedLoginCount = reader.GetInt32(reader.GetOrdinal("FailedLoginCount")),
                LockoutEndTime = reader.IsDBNull(reader.GetOrdinal("LockoutEndTime"))
                    ? null
                    : reader.GetDateTime(reader.GetOrdinal("LockoutEndTime")),
                IsLocked = reader.GetBoolean(reader.GetOrdinal("IsLocked")),
            });
        }
        return results;
    }
}

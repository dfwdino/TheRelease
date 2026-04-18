using Microsoft.Data.SqlClient;
using Releases.Application.Interfaces.Repositories;
using Releases.Application.Results;
using Releases.Domain.Entities;
using Releases.Infrastructure.Data;

namespace Releases.Infrastructure.Repositories;

public sealed class LookupRepository(DbConnectionFactory db) : ILookupRepository
{
    // Allowlist of valid lookup table names.
    // The table name is interpolated directly into SQL (cannot be parameterized),
    // so this check is the injection guard. Any name not in this set is rejected.
    private static readonly HashSet<string> AllowedTables =
    [
        "SexualOrientations",
        "PartnerSex",
        "Roles",
        "Positions",
        "ActivityTypes",
        "ProtectionTypes",
        "STDTypes",
        "TimesOfDay",
        "Climax",
    ];

    public async Task<IReadOnlyList<LookupItem>> GetAllAsync(string tableName)
    {
        ValidateTableName(tableName);
        var sql = $"""
            SELECT Id, Name, IsActive, CreatedDate, ModifiedDate
            FROM AppReleaseSettings.{tableName}
            ORDER BY Name
            """;

        return await ReadListAsync(sql, tableName);
    }

    public async Task<IReadOnlyList<LookupItem>> GetActiveAsync(string tableName)
    {
        ValidateTableName(tableName);
        var sql = $"""
            SELECT Id, Name, IsActive, CreatedDate, ModifiedDate
            FROM AppReleaseSettings.{tableName}
            WHERE IsActive = 1
            ORDER BY Name
            """;

        return await ReadListAsync(sql, tableName);
    }

    public async Task<Result> CreateAsync(LookupItem item, string tableName)
    {
        ValidateTableName(tableName);
        var sql = $"""
            INSERT INTO AppReleaseSettings.{tableName}
                (Name, IsActive, CreatedDate, ModifiedDate)
            VALUES
                (@Name, 1, SYSUTCDATETIME(), SYSUTCDATETIME())
            """;

        await using var conn = db.Create();
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Name", item.Name);
        await cmd.ExecuteNonQueryAsync();
        return Result.Ok();
    }

    public async Task<Result> UpdateAsync(LookupItem item, string tableName)
    {
        ValidateTableName(tableName);
        var sql = $"""
            UPDATE AppReleaseSettings.{tableName}
            SET Name         = @Name,
                ModifiedDate = SYSUTCDATETIME()
            WHERE Id = @Id
            """;

        await using var conn = db.Create();
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Name", item.Name);
        cmd.Parameters.AddWithValue("@Id", item.Id);
        await cmd.ExecuteNonQueryAsync();
        return Result.Ok();
    }

    public async Task<Result> DeactivateAsync(int id, string tableName)
    {
        ValidateTableName(tableName);
        var sql = $"""
            UPDATE AppReleaseSettings.{tableName}
            SET IsActive     = 0,
                ModifiedDate = SYSUTCDATETIME()
            WHERE Id = @Id
            """;

        await using var conn = db.Create();
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Id", id);
        await cmd.ExecuteNonQueryAsync();
        return Result.Ok();
    }

    public async Task<Result> ReactivateAsync(int id, string tableName)
    {
        ValidateTableName(tableName);
        var sql = $"""
            UPDATE AppReleaseSettings.{tableName}
            SET IsActive     = 1,
                ModifiedDate = SYSUTCDATETIME()
            WHERE Id = @Id
            """;

        await using var conn = db.Create();
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@Id", id);
        await cmd.ExecuteNonQueryAsync();
        return Result.Ok();
    }

    private async Task<IReadOnlyList<LookupItem>> ReadListAsync(string sql, string tableName)
    {
        await using var conn = db.Create();
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);

        var results = new List<LookupItem>();
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            results.Add(new LookupItem
            {
                Id           = reader.GetInt32(reader.GetOrdinal("Id")),
                Name         = reader.GetString(reader.GetOrdinal("Name")),
                IsActive     = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                CreatedDate  = reader.GetDateTime(reader.GetOrdinal("CreatedDate")),
                ModifiedDate = reader.GetDateTime(reader.GetOrdinal("ModifiedDate")),
                TableName    = tableName,
            });
        }
        return results;
    }

    private static void ValidateTableName(string tableName)
    {
        if (!AllowedTables.Contains(tableName))
            throw new ArgumentException(
                $"'{tableName}' is not a valid lookup table name. " +
                $"Allowed: {string.Join(", ", AllowedTables)}");
    }
}

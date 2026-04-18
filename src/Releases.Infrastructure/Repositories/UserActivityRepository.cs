using Microsoft.Data.SqlClient;
using Releases.Application.Interfaces.Repositories;
using Releases.Application.Results;
using Releases.Domain.Entities;
using Releases.Infrastructure.Data;

namespace Releases.Infrastructure.Repositories;

public sealed class UserActivityRepository(DbConnectionFactory db) : IUserActivityRepository
{
    public async Task<IReadOnlyList<UserActivity>> GetRecentAsync(Guid userGuid, int days = 365)
    {
        const string sql = """
            SELECT Id, ActivityGuid, UserGuid, CreatedDate, ModifiedDate, DataBlob
            FROM Releases.UserActivity
            WHERE UserGuid    = @UserGuid
              AND CreatedDate >= @Cutoff
            ORDER BY CreatedDate DESC
            """;

        await using var conn = db.Create();
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserGuid", userGuid);
        cmd.Parameters.AddWithValue("@Cutoff", DateTime.UtcNow.AddDays(-days));

        return await ReadListAsync(cmd);
    }

    public async Task<IReadOnlyList<UserActivity>> GetAllAsync(Guid userGuid)
    {
        const string sql = """
            SELECT Id, ActivityGuid, UserGuid, CreatedDate, ModifiedDate, DataBlob
            FROM Releases.UserActivity
            WHERE UserGuid = @UserGuid
            ORDER BY CreatedDate DESC
            """;

        await using var conn = db.Create();
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserGuid", userGuid);

        return await ReadListAsync(cmd);
    }

    public async Task<Result> CreateAsync(UserActivity activity)
    {
        const string sql = """
            INSERT INTO Releases.UserActivity
                (ActivityGuid, UserGuid, CreatedDate, ModifiedDate, DataBlob)
            VALUES
                (@ActivityGuid, @UserGuid, @CreatedDate, @ModifiedDate, @DataBlob)
            """;

        await using var conn = db.Create();
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@ActivityGuid", activity.ActivityGuid);
        cmd.Parameters.AddWithValue("@UserGuid", activity.UserGuid);
        cmd.Parameters.AddWithValue("@CreatedDate", activity.CreatedDate);
        cmd.Parameters.AddWithValue("@ModifiedDate", activity.ModifiedDate);
        cmd.Parameters.AddWithValue("@DataBlob", activity.DataBlob);

        await cmd.ExecuteNonQueryAsync();
        return Result.Ok();
    }

    public async Task<Result> UpdateAsync(UserActivity activity, Guid userGuid)
    {
        // UserGuid in WHERE clause enforces ownership -- prevents one user
        // from overwriting another user's activity even if they know the GUID.
        const string sql = """
            UPDATE Releases.UserActivity
            SET ModifiedDate = @ModifiedDate,
                DataBlob     = @DataBlob
            WHERE ActivityGuid = @ActivityGuid
              AND UserGuid     = @UserGuid
            """;

        await using var conn = db.Create();
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@ModifiedDate", activity.ModifiedDate);
        cmd.Parameters.AddWithValue("@DataBlob", activity.DataBlob);
        cmd.Parameters.AddWithValue("@ActivityGuid", activity.ActivityGuid);
        cmd.Parameters.AddWithValue("@UserGuid", userGuid);

        await cmd.ExecuteNonQueryAsync();
        return Result.Ok();
    }

    public async Task<Result> DeleteAsync(Guid activityGuid, Guid userGuid)
    {
        const string sql = """
            DELETE FROM Releases.UserActivity
            WHERE ActivityGuid = @ActivityGuid
              AND UserGuid     = @UserGuid
            """;

        await using var conn = db.Create();
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@ActivityGuid", activityGuid);
        cmd.Parameters.AddWithValue("@UserGuid", userGuid);
        await cmd.ExecuteNonQueryAsync();
        return Result.Ok();
    }

    public async Task<Result> DeleteAllForUserAsync(Guid userGuid)
    {
        const string sql = "DELETE FROM Releases.UserActivity WHERE UserGuid = @UserGuid";

        await using var conn = db.Create();
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserGuid", userGuid);
        await cmd.ExecuteNonQueryAsync();
        return Result.Ok();
    }

    private static async Task<IReadOnlyList<UserActivity>> ReadListAsync(SqlCommand cmd)
    {
        var results = new List<UserActivity>();
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            results.Add(MapActivity(reader));
        return results;
    }

    private static UserActivity MapActivity(SqlDataReader r) => new()
    {
        Id           = r.GetInt32(r.GetOrdinal("Id")),
        ActivityGuid = r.GetGuid(r.GetOrdinal("ActivityGuid")),
        UserGuid     = r.GetGuid(r.GetOrdinal("UserGuid")),
        CreatedDate  = r.GetDateTime(r.GetOrdinal("CreatedDate")),
        ModifiedDate = r.GetDateTime(r.GetOrdinal("ModifiedDate")),
        DataBlob     = r.GetString(r.GetOrdinal("DataBlob")),
    };
}

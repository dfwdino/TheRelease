using Microsoft.Data.SqlClient;
using Releases.Application.Interfaces.Repositories;
using Releases.Application.Results;
using Releases.Domain.Entities;
using Releases.Infrastructure.Data;

namespace Releases.Infrastructure.Repositories;

public sealed class UserProfileRepository(DbConnectionFactory db) : IUserProfileRepository
{
    public async Task<UserProfile?> GetByUserGuidAsync(Guid userGuid)
    {
        const string sql = """
            SELECT Id, ProfileGuid, UserGuid, CreatedDate, ModifiedDate, DataBlob
            FROM Releases.UserProfile
            WHERE UserGuid = @UserGuid
            """;

        await using var conn = db.Create();
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserGuid", userGuid);

        await using var reader = await cmd.ExecuteReaderAsync();
        return await reader.ReadAsync() ? MapProfile(reader) : null;
    }

    public async Task<Result> CreateAsync(UserProfile profile)
    {
        const string sql = """
            INSERT INTO Releases.UserProfile
                (ProfileGuid, UserGuid, CreatedDate, ModifiedDate, DataBlob)
            VALUES
                (@ProfileGuid, @UserGuid, @CreatedDate, @ModifiedDate, @DataBlob)
            """;

        await using var conn = db.Create();
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@ProfileGuid", profile.ProfileGuid);
        cmd.Parameters.AddWithValue("@UserGuid", profile.UserGuid);
        cmd.Parameters.AddWithValue("@CreatedDate", profile.CreatedDate);
        cmd.Parameters.AddWithValue("@ModifiedDate", profile.ModifiedDate);
        cmd.Parameters.AddWithValue("@DataBlob", profile.DataBlob);

        await cmd.ExecuteNonQueryAsync();
        return Result.Ok();
    }

    public async Task<Result> UpdateAsync(UserProfile profile)
    {
        const string sql = """
            UPDATE Releases.UserProfile
            SET ModifiedDate = @ModifiedDate,
                DataBlob     = @DataBlob
            WHERE UserGuid = @UserGuid
            """;

        await using var conn = db.Create();
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@ModifiedDate", profile.ModifiedDate);
        cmd.Parameters.AddWithValue("@DataBlob", profile.DataBlob);
        cmd.Parameters.AddWithValue("@UserGuid", profile.UserGuid);

        await cmd.ExecuteNonQueryAsync();
        return Result.Ok();
    }

    public async Task<Result> DeleteByUserGuidAsync(Guid userGuid)
    {
        const string sql = "DELETE FROM Releases.UserProfile WHERE UserGuid = @UserGuid";

        await using var conn = db.Create();
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserGuid", userGuid);
        await cmd.ExecuteNonQueryAsync();
        return Result.Ok();
    }

    private static UserProfile MapProfile(SqlDataReader r) => new()
    {
        Id          = r.GetInt32(r.GetOrdinal("Id")),
        ProfileGuid = r.GetGuid(r.GetOrdinal("ProfileGuid")),
        UserGuid    = r.GetGuid(r.GetOrdinal("UserGuid")),
        CreatedDate = r.GetDateTime(r.GetOrdinal("CreatedDate")),
        ModifiedDate = r.GetDateTime(r.GetOrdinal("ModifiedDate")),
        DataBlob    = r.GetString(r.GetOrdinal("DataBlob")),
    };
}

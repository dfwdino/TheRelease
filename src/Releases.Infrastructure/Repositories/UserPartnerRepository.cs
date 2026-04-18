using Microsoft.Data.SqlClient;
using Releases.Application.Interfaces.Repositories;
using Releases.Application.Results;
using Releases.Domain.Entities;
using Releases.Infrastructure.Data;

namespace Releases.Infrastructure.Repositories;

public sealed class UserPartnerRepository(DbConnectionFactory db) : IUserPartnerRepository
{
    public async Task<IReadOnlyList<UserPartner>> GetAllAsync(Guid userGuid)
    {
        const string sql = """
            SELECT Id, PartnerGuid, UserGuid, CreatedDate, ModifiedDate, LastUsedDate, DataBlob
            FROM Releases.UserPartners
            WHERE UserGuid = @UserGuid
            ORDER BY LastUsedDate DESC
            """;

        await using var conn = db.Create();
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserGuid", userGuid);

        var results = new List<UserPartner>();
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            results.Add(MapPartner(reader));
        return results;
    }

    public async Task<UserPartner?> GetByGuidAsync(Guid partnerGuid, Guid userGuid)
    {
        const string sql = """
            SELECT Id, PartnerGuid, UserGuid, CreatedDate, ModifiedDate, LastUsedDate, DataBlob
            FROM Releases.UserPartners
            WHERE PartnerGuid = @PartnerGuid
              AND UserGuid    = @UserGuid
            """;

        await using var conn = db.Create();
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@PartnerGuid", partnerGuid);
        cmd.Parameters.AddWithValue("@UserGuid", userGuid);

        await using var reader = await cmd.ExecuteReaderAsync();
        return await reader.ReadAsync() ? MapPartner(reader) : null;
    }

    public async Task<Result> CreateAsync(UserPartner partner)
    {
        const string sql = """
            INSERT INTO Releases.UserPartners
                (PartnerGuid, UserGuid, CreatedDate, ModifiedDate, LastUsedDate, DataBlob)
            VALUES
                (@PartnerGuid, @UserGuid, @CreatedDate, @ModifiedDate, @LastUsedDate, @DataBlob)
            """;

        await using var conn = db.Create();
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@PartnerGuid", partner.PartnerGuid);
        cmd.Parameters.AddWithValue("@UserGuid", partner.UserGuid);
        cmd.Parameters.AddWithValue("@CreatedDate", partner.CreatedDate);
        cmd.Parameters.AddWithValue("@ModifiedDate", partner.ModifiedDate);
        cmd.Parameters.AddWithValue("@LastUsedDate", partner.LastUsedDate);
        cmd.Parameters.AddWithValue("@DataBlob", partner.DataBlob);

        await cmd.ExecuteNonQueryAsync();
        return Result.Ok();
    }

    public async Task<Result> UpdateAsync(UserPartner partner, Guid userGuid)
    {
        const string sql = """
            UPDATE Releases.UserPartners
            SET ModifiedDate = @ModifiedDate,
                DataBlob     = @DataBlob
            WHERE PartnerGuid = @PartnerGuid
              AND UserGuid    = @UserGuid
            """;

        await using var conn = db.Create();
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@ModifiedDate", partner.ModifiedDate);
        cmd.Parameters.AddWithValue("@DataBlob", partner.DataBlob);
        cmd.Parameters.AddWithValue("@PartnerGuid", partner.PartnerGuid);
        cmd.Parameters.AddWithValue("@UserGuid", userGuid);

        await cmd.ExecuteNonQueryAsync();
        return Result.Ok();
    }

    public async Task<Result> DeleteAsync(Guid partnerGuid, Guid userGuid)
    {
        const string sql = """
            DELETE FROM Releases.UserPartners
            WHERE PartnerGuid = @PartnerGuid
              AND UserGuid    = @UserGuid
            """;

        await using var conn = db.Create();
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@PartnerGuid", partnerGuid);
        cmd.Parameters.AddWithValue("@UserGuid", userGuid);
        await cmd.ExecuteNonQueryAsync();
        return Result.Ok();
    }

    public async Task<Result> UpdateLastUsedDateAsync(Guid partnerGuid, Guid userGuid, DateTime lastUsedDate)
    {
        const string sql = """
            UPDATE Releases.UserPartners
            SET LastUsedDate = @LastUsedDate,
                ModifiedDate = @ModifiedDate
            WHERE PartnerGuid = @PartnerGuid
              AND UserGuid    = @UserGuid
            """;

        await using var conn = db.Create();
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@LastUsedDate", lastUsedDate);
        cmd.Parameters.AddWithValue("@ModifiedDate", DateTime.UtcNow);
        cmd.Parameters.AddWithValue("@PartnerGuid", partnerGuid);
        cmd.Parameters.AddWithValue("@UserGuid", userGuid);
        await cmd.ExecuteNonQueryAsync();
        return Result.Ok();
    }

    public async Task<Result> DeleteAllForUserAsync(Guid userGuid)
    {
        const string sql = "DELETE FROM Releases.UserPartners WHERE UserGuid = @UserGuid";

        await using var conn = db.Create();
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@UserGuid", userGuid);
        await cmd.ExecuteNonQueryAsync();
        return Result.Ok();
    }

    private static UserPartner MapPartner(SqlDataReader r) => new()
    {
        Id           = r.GetInt32(r.GetOrdinal("Id")),
        PartnerGuid  = r.GetGuid(r.GetOrdinal("PartnerGuid")),
        UserGuid     = r.GetGuid(r.GetOrdinal("UserGuid")),
        CreatedDate  = r.GetDateTime(r.GetOrdinal("CreatedDate")),
        ModifiedDate = r.GetDateTime(r.GetOrdinal("ModifiedDate")),
        LastUsedDate = r.GetDateTime(r.GetOrdinal("LastUsedDate")),
        DataBlob     = r.GetString(r.GetOrdinal("DataBlob")),
    };
}

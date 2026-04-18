using Microsoft.Data.SqlClient;
using Releases.Application.Interfaces.Repositories;
using Releases.Application.Results;
using Releases.Domain.Entities;
using Releases.Infrastructure.Data;

namespace Releases.Infrastructure.Repositories;

public sealed class UserPartnerSTDStatusRepository(DbConnectionFactory db) : IUserPartnerSTDStatusRepository
{
    public async Task<IReadOnlyList<UserPartnerSTDStatus>> GetByPartnerAsync(Guid partnerGuid)
    {
        const string sql = """
            SELECT Id, StatusGuid, PartnerGuid, CreatedDate, ModifiedDate, DataBlob
            FROM Releases.UserPartnerSTDStatus
            WHERE PartnerGuid = @PartnerGuid
            ORDER BY CreatedDate DESC
            """;

        await using var conn = db.Create();
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@PartnerGuid", partnerGuid);

        var results = new List<UserPartnerSTDStatus>();
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            results.Add(MapStatus(reader));
        return results;
    }

    public async Task<Result> CreateAsync(UserPartnerSTDStatus status)
    {
        const string sql = """
            INSERT INTO Releases.UserPartnerSTDStatus
                (StatusGuid, PartnerGuid, CreatedDate, ModifiedDate, DataBlob)
            VALUES
                (@StatusGuid, @PartnerGuid, @CreatedDate, @ModifiedDate, @DataBlob)
            """;

        await using var conn = db.Create();
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@StatusGuid", status.StatusGuid);
        cmd.Parameters.AddWithValue("@PartnerGuid", status.PartnerGuid);
        cmd.Parameters.AddWithValue("@CreatedDate", status.CreatedDate);
        cmd.Parameters.AddWithValue("@ModifiedDate", status.ModifiedDate);
        cmd.Parameters.AddWithValue("@DataBlob", status.DataBlob);

        await cmd.ExecuteNonQueryAsync();
        return Result.Ok();
    }

    public async Task<Result> UpdateAsync(UserPartnerSTDStatus status, Guid partnerGuid)
    {
        const string sql = """
            UPDATE Releases.UserPartnerSTDStatus
            SET ModifiedDate = @ModifiedDate,
                DataBlob     = @DataBlob
            WHERE StatusGuid  = @StatusGuid
              AND PartnerGuid = @PartnerGuid
            """;

        await using var conn = db.Create();
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@ModifiedDate", status.ModifiedDate);
        cmd.Parameters.AddWithValue("@DataBlob", status.DataBlob);
        cmd.Parameters.AddWithValue("@StatusGuid", status.StatusGuid);
        cmd.Parameters.AddWithValue("@PartnerGuid", partnerGuid);

        await cmd.ExecuteNonQueryAsync();
        return Result.Ok();
    }

    public async Task<Result> DeleteAsync(Guid statusGuid, Guid partnerGuid)
    {
        const string sql = """
            DELETE FROM Releases.UserPartnerSTDStatus
            WHERE StatusGuid  = @StatusGuid
              AND PartnerGuid = @PartnerGuid
            """;

        await using var conn = db.Create();
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@StatusGuid", statusGuid);
        cmd.Parameters.AddWithValue("@PartnerGuid", partnerGuid);
        await cmd.ExecuteNonQueryAsync();
        return Result.Ok();
    }

    public async Task<Result> DeleteAllForPartnerAsync(Guid partnerGuid)
    {
        const string sql = """
            DELETE FROM Releases.UserPartnerSTDStatus
            WHERE PartnerGuid = @PartnerGuid
            """;

        await using var conn = db.Create();
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@PartnerGuid", partnerGuid);
        await cmd.ExecuteNonQueryAsync();
        return Result.Ok();
    }

    public async Task<Result> DeleteAllForUserAsync(IEnumerable<Guid> partnerGuids)
    {
        var guidList = partnerGuids.ToList();

        // Nothing to delete if the user has no partners -- skip the query entirely
        // because IN () is invalid SQL and would cause a runtime error.
        if (guidList.Count == 0)
            return Result.Ok();

        // Build a parameterized IN list. SqlClient does not natively support
        // passing a collection as a single parameter, so we build named params.
        var paramNames = guidList.Select((_, i) => $"@p{i}").ToList();
        var sql = $"""
            DELETE FROM Releases.UserPartnerSTDStatus
            WHERE PartnerGuid IN ({string.Join(", ", paramNames)})
            """;

        await using var conn = db.Create();
        await conn.OpenAsync();
        await using var cmd = new SqlCommand(sql, conn);
        for (int i = 0; i < guidList.Count; i++)
            cmd.Parameters.AddWithValue(paramNames[i], guidList[i]);

        await cmd.ExecuteNonQueryAsync();
        return Result.Ok();
    }

    private static UserPartnerSTDStatus MapStatus(SqlDataReader r) => new()
    {
        Id          = r.GetInt32(r.GetOrdinal("Id")),
        StatusGuid  = r.GetGuid(r.GetOrdinal("StatusGuid")),
        PartnerGuid = r.GetGuid(r.GetOrdinal("PartnerGuid")),
        CreatedDate = r.GetDateTime(r.GetOrdinal("CreatedDate")),
        ModifiedDate = r.GetDateTime(r.GetOrdinal("ModifiedDate")),
        DataBlob    = r.GetString(r.GetOrdinal("DataBlob")),
    };
}

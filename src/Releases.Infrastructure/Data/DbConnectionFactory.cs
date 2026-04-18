using Microsoft.Data.SqlClient;

namespace Releases.Infrastructure.Data;

/// <summary>
/// Creates SqlConnection instances using the configured connection string.
/// ADO.NET connection pooling is handled transparently by SqlClient --
/// calling Create() is cheap; the underlying TCP connection is reused from the pool.
/// Each repository method opens a connection, uses it, and disposes it so the
/// connection returns to the pool promptly.
/// </summary>
public sealed class DbConnectionFactory(string connectionString)
{
    public SqlConnection Create() => new(connectionString);
}

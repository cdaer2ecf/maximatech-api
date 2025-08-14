using MySqlConnector;

namespace Ecommerce.Api.Data;

public interface IMySqlConnectionFactory
{
    Task<MySqlConnection> CreateOpenConnectionAsync(CancellationToken ct = default);
}

public sealed class MySqlConnectionFactory(string connectionString) : IMySqlConnectionFactory
{
    public async Task<MySqlConnection> CreateOpenConnectionAsync(CancellationToken ct = default)
    {
        var conn = new MySqlConnection(connectionString);
        await conn.OpenAsync(ct);
        return conn;
    }
}

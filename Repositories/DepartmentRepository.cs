using Ecommerce.Api.Data;
using Ecommerce.Api.Domain;
using MySqlConnector;

namespace Ecommerce.Api.Repositories;

public sealed class DepartmentRepository(IMySqlConnectionFactory factory) : IDepartmentRepository
{
    public async Task<IEnumerable<Department>> GetAllAsync(CancellationToken ct)
    {
        const string sql = "SELECT code, description FROM departments ORDER BY code;";
        using var conn = await factory.CreateOpenConnectionAsync(ct);
        using var cmd = new MySqlCommand(sql, conn);
        using var rdr = await cmd.ExecuteReaderAsync(ct);
        var list = new List<Department>();
        while (await rdr.ReadAsync(ct))
        {
            list.Add(new Department
            {
                Code = rdr.GetString("code"),
                Description = rdr.GetString("description")
            });
        }
        return list;
    }
}

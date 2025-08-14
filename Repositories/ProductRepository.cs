using Ecommerce.Api.Data;
using Ecommerce.Api.Domain;
using MySqlConnector;

namespace Ecommerce.Api.Repositories;

public sealed class ProductRepository(IMySqlConnectionFactory factory) : IProductRepository
{
    public async Task<IEnumerable<Product>> GetAllAsync(CancellationToken ct)
    {
        const string sql = """
    SELECT CAST(id AS CHAR(36)) AS id, code, description, department_code, price,
           is_active, is_deleted, created_at, updated_at
    FROM products
    WHERE is_deleted = FALSE
    ORDER BY created_at DESC
""";


        using var conn = await factory.CreateOpenConnectionAsync(ct);
        using var cmd = new MySqlCommand(sql, conn);
        using var rdr = await cmd.ExecuteReaderAsync(ct);
        var list = new List<Product>();
        while (await rdr.ReadAsync(ct))
        {
            list.Add(new Product
            {
                Id = rdr.GetString("id"),
                Code = rdr.GetString("code"),
                Description = rdr.GetString("description"),
                DepartmentCode = rdr.GetString("department_code"),
                Price = rdr.GetDecimal("price"),
                IsActive = rdr.GetBoolean("is_active"),
                IsDeleted = rdr.GetBoolean("is_deleted"),
                CreatedAt = rdr.GetDateTime("created_at"),
                UpdatedAt = rdr.GetDateTime("updated_at")
            });
        }
        return list;
    }

    public async Task<Product?> GetByIdAsync(string id, CancellationToken ct)
    {
        const string sql = """
    SELECT CAST(id AS CHAR(36)) AS id, code, description, department_code, price,
           is_active, is_deleted, created_at, updated_at
    FROM products
    WHERE id = @id AND is_deleted = FALSE
    LIMIT 1
""";

        using var conn = await factory.CreateOpenConnectionAsync(ct);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);
        using var rdr = await cmd.ExecuteReaderAsync(ct);
        if (await rdr.ReadAsync(ct))
        {
            return new Product
            {
                Id = rdr.GetString("id"),
                Code = rdr.GetString("code"),
                Description = rdr.GetString("description"),
                DepartmentCode = rdr.GetString("department_code"),
                Price = rdr.GetDecimal("price"),
                IsActive = rdr.GetBoolean("is_active"),
                IsDeleted = rdr.GetBoolean("is_deleted"),
                CreatedAt = rdr.GetDateTime("created_at"),
                UpdatedAt = rdr.GetDateTime("updated_at")
            };
        }
        return null;
    }

    public async Task<string> InsertAsync(Product p, CancellationToken ct)
    {
        const string sql = """
            INSERT INTO products
              (id, code, description, department_code, price, is_active)
            VALUES
              (@id, @code, @description, @department_code, @price, @is_active);
        """;

        using var conn = await factory.CreateOpenConnectionAsync(ct);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", p.Id);
        cmd.Parameters.AddWithValue("@code", p.Code);
        cmd.Parameters.AddWithValue("@description", p.Description);
        cmd.Parameters.AddWithValue("@department_code", p.DepartmentCode);
        cmd.Parameters.AddWithValue("@price", p.Price);
        cmd.Parameters.AddWithValue("@is_active", p.IsActive);
        var rows = await cmd.ExecuteNonQueryAsync(ct);
        if (rows != 1) throw new InvalidOperationException("Falha ao inserir produto");
        return p.Id;
    }

    public async Task<bool> UpdateAsync(Product p, CancellationToken ct)
    {
        const string sql = """
            UPDATE products
               SET code = @code,
                   description = @description,
                   department_code = @department_code,
                   price = @price,
                   is_active = @is_active
             WHERE id = @id AND is_deleted = FALSE;
        """;

        using var conn = await factory.CreateOpenConnectionAsync(ct);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", p.Id);
        cmd.Parameters.AddWithValue("@code", p.Code);
        cmd.Parameters.AddWithValue("@description", p.Description);
        cmd.Parameters.AddWithValue("@department_code", p.DepartmentCode);
        cmd.Parameters.AddWithValue("@price", p.Price);
        cmd.Parameters.AddWithValue("@is_active", p.IsActive);
        var rows = await cmd.ExecuteNonQueryAsync(ct);
        return rows == 1;
    }

    public async Task<bool> SoftDeleteAsync(string id, CancellationToken ct)
    {
        const string sql = """
            UPDATE products
               SET is_deleted = TRUE
             WHERE id = @id AND is_deleted = FALSE;
        """;

        using var conn = await factory.CreateOpenConnectionAsync(ct);
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);
        var rows = await cmd.ExecuteNonQueryAsync(ct);
        return rows == 1;
    }
}

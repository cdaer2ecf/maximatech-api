using Ecommerce.Api.Domain;

namespace Ecommerce.Api.Repositories;

public interface IProductRepository
{
    Task<IEnumerable<Product>> GetAllAsync(CancellationToken ct);
    Task<Product?> GetByIdAsync(string id, CancellationToken ct);
    Task<string> InsertAsync(Product p, CancellationToken ct);
    Task<bool> UpdateAsync(Product p, CancellationToken ct);
    Task<bool> SoftDeleteAsync(string id, CancellationToken ct);
}

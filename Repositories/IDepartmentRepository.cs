using Ecommerce.Api.Domain;

namespace Ecommerce.Api.Repositories;

public interface IDepartmentRepository
{
    Task<IEnumerable<Department>> GetAllAsync(CancellationToken ct);
}

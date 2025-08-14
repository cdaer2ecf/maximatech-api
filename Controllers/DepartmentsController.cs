using Ecommerce.Api.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class DepartmentsController(IDepartmentRepository repo) : ControllerBase
{
   
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => Ok(await repo.GetAllAsync(ct));
}

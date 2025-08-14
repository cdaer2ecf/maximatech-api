using Ecommerce.Api.Domain;
using Ecommerce.Api.Dtos;
using Ecommerce.Api.Repositories;
using Microsoft.AspNetCore.Mvc;
using MySqlConnector;

namespace Ecommerce.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ProductsController(IProductRepository repo) : ControllerBase
{

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Product>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct) => Ok(await repo.GetAllAsync(ct));


    [HttpGet("{id}")]
    [ProducesResponseType(typeof(Product), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(string id, CancellationToken ct)
    {
        var p = await repo.GetByIdAsync(id, ct);
        return p is null ? NotFound() : Ok(p);
    }


    [HttpPost]
    [ProducesResponseType(typeof(Product), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] ProductCreateDto dto, CancellationToken ct)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        var entity = new Product
        {
            Id = Guid.NewGuid().ToString(),
            Code = dto.Code.Trim(),
            Description = dto.Description.Trim(),
            DepartmentCode = dto.DepartmentCode,
            Price = dto.Price,
            IsActive = dto.IsActive,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        var id = await repo.InsertAsync(entity, ct);
        return CreatedAtAction(nameof(GetById), new { id }, entity);
    }

  
  
  [ProducesResponseType(StatusCodes.Status204NoContent)]
  [ProducesResponseType(StatusCodes.Status404NotFound)]
  [HttpPut("{id}")]
public async Task<IActionResult> Update(string id, [FromBody] ProductUpdateDto dto, CancellationToken ct)
{
    if (!ModelState.IsValid) return ValidationProblem(ModelState);
    var existing = await repo.GetByIdAsync(id, ct);
    if (existing is null) return NotFound();

    existing.Code = dto.Code.Trim();
    existing.Description = dto.Description.Trim();
    existing.DepartmentCode = dto.DepartmentCode;
    existing.Price = dto.Price;
    existing.IsActive = dto.IsActive;
    existing.UpdatedAt = DateTime.UtcNow;

    try
    {
        var ok = await repo.UpdateAsync(existing, ct);
        return ok ? NoContent() : NotFound();
    }
    catch (MySqlException ex) when (ex.Number == 1452) 
    {
        return BadRequest(new { message = "departmentCode inválido. Use 010, 020, 030 ou 040." });
    }
    catch (MySqlException ex) when (ex.Number == 1062) 
    {
        return Conflict(new { message = "Já existe produto com esse code." });
    }
}



[HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SoftDelete(string id, CancellationToken ct)
    {
        var ok = await repo.SoftDeleteAsync(id, ct);
        return ok ? NoContent() : NotFound();
    }
}

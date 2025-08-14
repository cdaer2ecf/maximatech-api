namespace Ecommerce.Api.Domain;

public sealed class Product
{
    public string Id { get; init; } = default!;        
    public string Code { get; set; } = default!;
    public string Description { get; set; } = default!;
    public string DepartmentCode { get; set; } = default!; 
    public decimal Price { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsDeleted { get; set; } = false;
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; set; }
}

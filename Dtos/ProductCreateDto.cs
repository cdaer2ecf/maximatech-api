using System.ComponentModel.DataAnnotations;

namespace Ecommerce.Api.Dtos;

public sealed class ProductCreateDto
{
    [Required, MaxLength(50)] public string Code { get; set; } = default!;
    [Required, MaxLength(255)] public string Description { get; set; } = default!;
    [Required, StringLength(3, MinimumLength = 3)] public string DepartmentCode { get; set; } = default!;
    [Range(0, double.MaxValue)] public decimal Price { get; set; }
    public bool IsActive { get; set; } = true;
}

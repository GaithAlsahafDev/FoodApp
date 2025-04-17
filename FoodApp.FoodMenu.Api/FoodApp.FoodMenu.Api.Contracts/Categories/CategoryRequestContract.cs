using System.ComponentModel.DataAnnotations;

namespace FoodApp.FoodMenu.Api.Contracts;

public record CategoryRequestContract
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = default!;
}

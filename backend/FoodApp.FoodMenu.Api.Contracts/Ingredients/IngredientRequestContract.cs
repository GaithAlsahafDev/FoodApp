using System.ComponentModel.DataAnnotations;

namespace FoodApp.FoodMenu.Api.Contracts;

public record IngredientRequestContract
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = default!;
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace FoodApp.FoodMenu.Api.Contracts;

public class DishRequestContract
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = default!;

    [MaxLength(500)]
    public string? Description { get; set; }

    [Required]
    public int CategoryId { get; set; }

    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0.")]
    public decimal Price { get; set; }

    public IFormFile? Image { get; set; }

    [Required]
    [MinLength(1, ErrorMessage = "At least one ingredient must be selected.")]
    public List<int> IngredientIds { get; set; } = new();
    [Required]
    public bool IsAvailable { get; set; } = true;
}

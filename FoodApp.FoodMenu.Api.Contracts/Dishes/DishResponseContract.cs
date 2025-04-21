using System;

namespace FoodApp.FoodMenu.Api.Contracts;

public record DishResponseContract(
    int Id,
    string Name,
    string? Description,
    string Category,
    decimal Price,
    string? ImageUrl,
    bool IsAvailable,
    List<string> Ingredients
);


using System;

namespace FoodApp.FoodMenu.Storage.Contracts;

public record DishStorageContract(
        int Id,
        string Name,
        string? Description,
        string Category,
        decimal Price,
        string? ImageUrl,
        List<string> Ingredients,
        bool IsAvailable
    );

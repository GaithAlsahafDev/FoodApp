using System;
using FoodApp.FoodMenu.Api.Contracts;
using FoodApp.FoodMenu.Api.Contracts.Ingredients;
using FoodApp.FoodMenu.Domain;
using FoodApp.FoodMenu.Storage.Contracts;

namespace FoodApp.FoodMenu.Service;

public static class DishMappingExtensions
{
    //=====================================================================================================
    //Dish
    public static DishStorageContract FromEntityToStorageContract(this Dish dish)
    {
        return new DishStorageContract(
            dish.Id,
            dish.Name,
            dish.Description,
            dish.Category.Name,
            dish.Price,
            dish.ImageUrl,
            dish.Ingredients.Select(i => i.Name).ToList(),
            dish.IsAvailable
        );
    }
    public static DishResponseContract FromStorageToResponseContract(this DishStorageContract dish)
    {
        return new DishResponseContract(
            dish.Id,
            dish.Name,
            dish.Description,
            dish.Category,
            dish.Price,
            dish.ImageUrl,
            dish.IsAvailable,
            dish.Ingredients
        );
    }
    //=====================================================================================================
    // Category
    public static Category ToEntity(this CategoryRequestContract contract)
    {
        return new Category { Name = contract.Name };
    }
    public static CategoryResponseContract ToResponseContract(this Category category)
    {
        return new CategoryResponseContract(category.Id, category.Name);
    }
    //=====================================================================================================
    // Ingredient
    public static Ingredient ToEntity(this IngredientRequestContract contract)
    {
        return new Ingredient { Name = contract.Name };
    }
    public static IngredientResponseContract ToResponseContract(this Ingredient ingredient)
    {
        return new IngredientResponseContract(ingredient.Id, ingredient.Name);
    }
    //=====================================================================================================




}


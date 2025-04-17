using System;
using FoodApp.FoodMenu.Api.Contracts;
using FoodApp.FoodMenu.Domain;
using FoodApp.FoodMenu.Storage;
using FoodApp.FoodMenu.Storage.Contracts;
using FoodApp.Shared.BlobStorage;
using Microsoft.AspNetCore.Http;

namespace FoodApp.FoodMenu.Service;

public interface IDishService
{
    Task<DishResponseContract> CreateAsync(DishRequestContract request, IFormFile? imageFile);
    Task<List<DishResponseContract>> GetAllAsync();
    Task<DishResponseContract?> GetByIdAsync(int id);
    Task<DishResponseContract> UpdateAsync(int id, DishRequestContract request, IFormFile? imageFile);
    Task DeleteAsync(int id);
}

public class DishService(
    IDishRepository dishRepository,
    IDishImageBlobRepository blobRepository
) : IDishService
{
    public async Task<DishResponseContract> CreateAsync(DishRequestContract request, IFormFile? imageFile)
    {
        try
        {
            Category? category = await dishRepository.GetCategoryByIdAsync(request.CategoryId)
                           ?? throw new ApplicationException("Invalid category ID.");

            List<Ingredient> ingredients = await dishRepository.GetIngredientsByIdsAsync(request.IngredientIds);
            if (ingredients.Count != request.IngredientIds.Count)
                throw new ApplicationException("One or more ingredient IDs are invalid.");

            string? imageUrl = null;
            if (imageFile is not null)
                imageUrl = await blobRepository.UploadImageAsync(imageFile, request.Name);

            Dish? dish = new Dish
            {
                Name = request.Name,
                Description = request.Description ?? "",
                Category = category,
                Price = request.Price,
                ImageUrl = imageUrl,
                Ingredients = ingredients,
                IsAvailable = request.IsAvailable

            };

            await dishRepository.AddAsync(dish);

            return dish.ToStorageContract().ToResponseContract();
        }
        catch (Exception ex)
        {
            throw new ApplicationException("An error occurred while creating the dish.", ex);
        }
    }

    public async Task<List<DishResponseContract>> GetAllAsync()
    {
        try
        {
            List<Dish> dishes = await dishRepository.GetAllAsync();
            return dishes.Select(d => d.ToStorageContract().ToResponseContract()).ToList();
        }
        catch (Exception ex)
        {
            throw new ApplicationException("An error occurred while retrieving dishes.", ex);
        }
    }

    public async Task<DishResponseContract?> GetByIdAsync(int id)
    {
        try
        {
            Dish? dish = await dishRepository.GetByIdAsync(id);
            return dish?.ToStorageContract().ToResponseContract();
        }
        catch (Exception ex)
        {
            throw new ApplicationException($"An error occurred while retrieving dish with ID {id}.", ex);
        }
    }

    public async Task<DishResponseContract> UpdateAsync(int id, DishRequestContract request, IFormFile? imageFile)
    {
        try
        {
            Category? category = await dishRepository.GetCategoryByIdAsync(request.CategoryId)
                           ?? throw new ApplicationException("Invalid category ID.");

            List<Ingredient> ingredients = await dishRepository.GetIngredientsByIdsAsync(request.IngredientIds);
            if (ingredients.Count != request.IngredientIds.Count)
                throw new ApplicationException("One or more ingredient IDs are invalid.");

            string? newImageUrl = null;
            if (imageFile is not null)
                newImageUrl = await blobRepository.UploadImageAsync(imageFile, request.Name);

            Dish? updatedDish = new Dish
            {
                Name = request.Name,
                Description = request.Description ?? "",
                Category = category,
                Price = request.Price,
                ImageUrl = newImageUrl,
                IsAvailable = request.IsAvailable,
                Ingredients = ingredients
            };

            string? oldImageUrl = await dishRepository.UpdateAsync(id, updatedDish);

            if (newImageUrl is not null && oldImageUrl is not null)
                await blobRepository.DeleteImageAsync(oldImageUrl);

            updatedDish.Id = id;
            return updatedDish
                .ToStorageContract()
                .ToResponseContract();


        }
        catch (Exception ex)
        {
            throw new ApplicationException($"An error occurred while updating dish {id}.", ex);
        }
    }

    public async Task DeleteAsync(int id)
    {
        try
        {
            string? imageUrl = await dishRepository.DeleteAsync(id);
            if (imageUrl is not null)
                await blobRepository.DeleteImageAsync(imageUrl);
        }
        catch (Exception ex)
        {
            throw new ApplicationException($"An error occurred while deleting dish {id}.", ex);
        }
    }
}

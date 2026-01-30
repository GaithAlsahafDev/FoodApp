using FoodApp.FoodMenu.Api.Contracts;
using FoodApp.FoodMenu.Api.Contracts.Ingredients;
using FoodApp.FoodMenu.Domain;
using FoodApp.FoodMenu.Storage.Repositories;

namespace FoodApp.FoodMenu.Service.Services;

public interface IIngredientService
{
    Task<IngredientResponseContract> CreateAsync(IngredientRequestContract contract);
    Task<List<IngredientResponseContract>> GetAllAsync();
    Task<IngredientResponseContract?> GetByIdAsync(int id);
    Task<IngredientResponseContract> UpdateAsync(int id, IngredientRequestContract contract);
    Task DeleteAsync(int id);
}

public class IngredientService(IIngredientRepository repo) : IIngredientService
{
    //================================================================================================
    public async Task<IngredientResponseContract> CreateAsync(IngredientRequestContract contract)
    {
        Ingredient? ingredient = contract.ToEntity();
        Ingredient? saved = await repo.CreateAsync(ingredient);
        return saved.ToResponseContract();
    }
    //================================================================================================
    public async Task<List<IngredientResponseContract>> GetAllAsync()
    {
        List<Ingredient> ingredients = await repo.GetAllAsync();
        return ingredients.Select(i => i.ToResponseContract()).ToList();
    }
    //================================================================================================
    public async Task<IngredientResponseContract?> GetByIdAsync(int id)
    {
        Ingredient? ingredient = await repo.GetByIdAsync(id)
                        ?? throw new ApplicationException("Ingredient not found.");
        return ingredient?.ToResponseContract();
    }
    //================================================================================================
    public async Task<IngredientResponseContract> UpdateAsync(int id, IngredientRequestContract contract)
    {
        Ingredient? ingredient = await repo.GetByIdAsync(id)
                        ?? throw new ApplicationException("Ingredient not found.");

        ingredient.Name = contract.Name;
        await repo.UpdateAsync(ingredient);
        return ingredient.ToResponseContract();
    }
    //================================================================================================
    public async Task DeleteAsync(int id)
    {
        Ingredient? ingredient = await repo.GetByIdAsync(id)
                        ?? throw new ApplicationException("Ingredient not found.");
        await repo.DeleteAsync(ingredient);
    }
    //================================================================================================
}

using FoodApp.FoodMenu.Domain;
using Microsoft.EntityFrameworkCore;

namespace FoodApp.FoodMenu.Storage.Repositories;

public interface IIngredientRepository
{
    Task<Ingredient> CreateAsync(Ingredient ingredient);
    Task<List<Ingredient>> GetAllAsync();
    Task<Ingredient?> GetByIdAsync(int id);
    Task UpdateAsync(Ingredient ingredient);
    Task DeleteAsync(Ingredient ingredient);
}

public class IngredientRepository(FoodMenuDbContext db) : IIngredientRepository
{
    //================================================================================================
    public async Task<Ingredient> CreateAsync(Ingredient ingredient)
    {
        db.Ingredients.Add(ingredient);
        await db.SaveChangesAsync();
        return ingredient;
    }
    //================================================================================================
    public async Task<List<Ingredient>> GetAllAsync() => await db.Ingredients.ToListAsync();
    //================================================================================================
    public async Task<Ingredient?> GetByIdAsync(int id) => await db.Ingredients.FirstOrDefaultAsync(i => i.Id == id);
    //================================================================================================
    public async Task UpdateAsync(Ingredient ingredient)
    {
        db.Ingredients.Update(ingredient);
        await db.SaveChangesAsync();
    }
    //================================================================================================
    public async Task DeleteAsync(Ingredient ingredient)
    {
        db.Ingredients.Remove(ingredient);
        await db.SaveChangesAsync();
    }
    //================================================================================================
}


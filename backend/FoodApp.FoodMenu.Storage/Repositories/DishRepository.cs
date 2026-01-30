using FoodApp.FoodMenu.Domain;
using Microsoft.EntityFrameworkCore;

namespace FoodApp.FoodMenu.Storage;

public interface IDishRepository
{
    Task CreateAsync(Dish dish);
    Task<List<Dish>> GetAllAsync();
    Task<Dish?> GetByIdAsync(int id);
    Task<List<Ingredient>> GetIngredientsByIdsAsync(List<int> ids);
    Task<string?> UpdateAsync(int id, Dish updatedDish);
    Task<string?> DeleteAsync(int id);
}

public class DishRepository(FoodMenuDbContext dbContext) : IDishRepository
{
    //================================================================================================
    public async Task CreateAsync(Dish dish)
    {
        dbContext.Dishes.Add(dish);
        await dbContext.SaveChangesAsync();
    }
    //================================================================================================
    public async Task<List<Dish>> GetAllAsync()
    {
        return await dbContext.Dishes
            .Include(d => d.Category)
            .Include(d => d.Ingredients)
            .ToListAsync();
    }
    //================================================================================================
    public async Task<Dish?> GetByIdAsync(int id)
    {
        return await dbContext.Dishes
            .Include(d => d.Category)
            .Include(d => d.Ingredients)
            .FirstOrDefaultAsync(d => d.Id == id);
    }
    //================================================================================================
    public async Task<List<Ingredient>> GetIngredientsByIdsAsync(List<int> ids)
    {
        return await dbContext.Ingredients
            .Where(i => ids.Contains(i.Id))
            .ToListAsync();
    }
    //================================================================================================
    public async Task<string?> UpdateAsync(int id, Dish updatedDish)
    {
        Dish? existingDish = await dbContext.Dishes
            .Include(d => d.Ingredients)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (existingDish is null)
            throw new ApplicationException($"Dish with ID {id} not found.");

        string? oldImage = existingDish.ImageUrl;

        existingDish.Name = updatedDish.Name;
        existingDish.Description = updatedDish.Description;
        existingDish.Price = updatedDish.Price;
        existingDish.Category = updatedDish.Category;
        existingDish.ImageUrl = updatedDish.ImageUrl;
        existingDish.IsAvailable = updatedDish.IsAvailable;
        existingDish.Ingredients = updatedDish.Ingredients;

        await dbContext.SaveChangesAsync();

        return oldImage;
    }
    //================================================================================================
    public async Task<string?> DeleteAsync(int id)
    {
        Dish? dish = await dbContext.Dishes.FindAsync(id);
        if (dish is null)
            throw new ApplicationException($"Dish with ID {id} not found.");

        dbContext.Dishes.Remove(dish);
        await dbContext.SaveChangesAsync();

        return dish.ImageUrl;
    }
}
//================================================================================================}

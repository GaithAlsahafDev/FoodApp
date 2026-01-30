using FoodApp.FoodMenu.Domain;
using Microsoft.EntityFrameworkCore;

namespace FoodApp.FoodMenu.Storage.Repositories;

public interface ICategoryRepository
{
    Task<Category> CreateAsync(Category category);
    Task<List<Category>> GetAllAsync();
    Task<Category> GetByIdAsync(int id);
    Task<Category> UpdateAsync(int id, string newName);
    Task DeleteAsync(int id);
}

public class CategoryRepository(FoodMenuDbContext db) : ICategoryRepository
{
    //================================================================================================
    public async Task<Category> CreateAsync(Category category)
    {
        db.Categories.Add(category);
        await db.SaveChangesAsync();
        return category;
    }
    //================================================================================================
    public async Task<List<Category>> GetAllAsync()
    {
        return await db.Categories.ToListAsync();
    }
    //================================================================================================
    public async Task<Category> GetByIdAsync(int id)
    {
        Category? category = await db.Categories.FirstOrDefaultAsync(c => c.Id == id);
        if (category is null)
            throw new ApplicationException($"Category with ID {id} not found.");
        return category;
    }
    //================================================================================================
    public async Task<Category> UpdateAsync(int id, string newName)
    {
        Category? category = await db.Categories.FirstOrDefaultAsync(c => c.Id == id);
        if (category is null)
            throw new ApplicationException($"Category with ID {id} not found.");

        category.Name = newName;
        await db.SaveChangesAsync();
        return category;
    }
    //================================================================================================
    public async Task DeleteAsync(int id)
    {
        Category? category = await db.Categories.FirstOrDefaultAsync(c => c.Id == id);
        if (category is null)
            throw new ApplicationException($"Category with ID {id} not found.");

        db.Categories.Remove(category);
        await db.SaveChangesAsync();
    }
    //================================================================================================
}

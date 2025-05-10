using FoodApp.FoodMenu.Api.Contracts;
using FoodApp.FoodMenu.Domain;
using FoodApp.FoodMenu.Storage.Repositories;

namespace FoodApp.FoodMenu.Service.Services;

public interface ICategoryService
{
    Task<CategoryResponseContract> CreateAsync(CategoryRequestContract contract);
    Task<List<CategoryResponseContract>> GetAllAsync();
    Task<CategoryResponseContract> GetByIdAsync(int id);
    Task<CategoryResponseContract> UpdateAsync(int id, CategoryRequestContract contract);
    Task DeleteAsync(int id);
}

public class CategoryService(ICategoryRepository repo) : ICategoryService
{
    //================================================================================================
    public async Task<CategoryResponseContract> CreateAsync(CategoryRequestContract contract)
    {
        try
        {
            Category? category = contract.ToEntity();
            Category? saved = await repo.CreateAsync(category);
            return saved.ToResponseContract();
        }
        catch (Exception ex)
        {
            throw new ApplicationException("Failed to add category", ex);
        }
    }
    //================================================================================================
    public async Task<List<CategoryResponseContract>> GetAllAsync()
    {
        try
        {
            List<Category> categories = await repo.GetAllAsync();
            return categories.Select(c => c.ToResponseContract()).ToList();
        }
        catch (Exception ex)
        {
            throw new ApplicationException("Failed to get categories", ex);
        }
    }
    //================================================================================================
    public async Task<CategoryResponseContract> GetByIdAsync(int id)
    {
        try
        {
            Category? category = await repo.GetByIdAsync(id);
            return category.ToResponseContract();
        }
        catch (Exception ex)
        {
            throw new ApplicationException("Failed to get category by id", ex);
        }
    }
    //================================================================================================
    public async Task<CategoryResponseContract> UpdateAsync(int id, CategoryRequestContract contract)
    {
        try
        {
            Category? updated = await repo.UpdateAsync(id, contract.Name);
            return updated.ToResponseContract();
        }
        catch (Exception ex)
        {
            throw new ApplicationException("Failed to update category", ex);
        }
    }
    //================================================================================================
    public async Task DeleteAsync(int id)
    {
        try
        {
            await repo.DeleteAsync(id);
        }
        catch (Exception ex)
        {
            throw new ApplicationException("Failed to delete category", ex);
        }
    }
    //================================================================================================
}

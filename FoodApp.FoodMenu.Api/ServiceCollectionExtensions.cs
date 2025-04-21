using System;
using System.Threading.RateLimiting;
using FoodApp.FoodMenu.Service;
using FoodApp.FoodMenu.Service.Services;
using FoodApp.FoodMenu.Storage;
using FoodApp.FoodMenu.Storage.Repositories;
using FoodApp.Shared.BlobStorage;
using Microsoft.AspNetCore.RateLimiting;

namespace FoodApp.FoodMenu.Api;

public static class ServiceCollectionExtensions
{

    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        //==================
        // Dish
        services.AddScoped<IDishRepository, DishRepository>();
        services.AddScoped<IDishImageBlobRepository, DishImageBlobRepository>();
        services.AddScoped<IDishService, DishService>();
        //==================
        // Category
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<ICategoryService, CategoryService>();
        //==================
        // Ingredient
        services.AddScoped<IIngredientRepository, IngredientRepository>();
        services.AddScoped<IIngredientService, IngredientService>();
        //==================
        //حقن الدي بي كونتكتس مال السكول 
        services.AddDbContext<FoodMenuDbContext>();
        //==================

        return services;
    }
    //===============================================================================================
    public static IServiceCollection AddRateLimiterFoodApp(this IServiceCollection services)
    {
        services.AddRateLimiter(_ => _.AddFixedWindowLimiter(
            policyName: "FoodMenu-creation-limiter", options =>
            {
                options.PermitLimit = 3;
                options.Window = TimeSpan.FromSeconds(10);
                options.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                options.QueueLimit = 0;
            }));
        return services;
    }
    //===============================================================================================
    public static IServiceCollection AddFoodAppControllers(this IServiceCollection services)
    {
        services.AddControllers().AddMvcOptions(options => { options.SuppressAsyncSuffixInActionNames = false; });
        return services;
    }
    //===============================================================================================
    public static IServiceCollection ConfigureFoodApp(this IServiceCollection services, WebApplicationBuilder builder)
    {
        services.Configure<BlobStorageOptions>(builder.Configuration.GetSection(nameof(BlobStorageOptions)));
        //==================
        // لتحديد الكونكشن سترنج مال البلوب ستورج
        services.Configure<BlobStorageOptions>(builder.Configuration.GetSection("BlobStorage"));

        return services;
    }




}

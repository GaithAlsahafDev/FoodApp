using System.Threading.RateLimiting;
using FoodApp.FoodMenu.Service;
using FoodApp.FoodMenu.Service.Services;
using FoodApp.FoodMenu.Storage;
using FoodApp.FoodMenu.Storage.Repositories;
using FoodApp.Shared.BlobStorage;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace FoodApp.FoodMenu.Api;

public static class ServiceCollectionExtensions
{
    //===============================================================================================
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
        //===================
        // Sql server conn
        builder.Services.AddDbContext<FoodMenuDbContext>(options => options
        .UseSqlServer(builder.Configuration.GetConnectionString("SqlDatabase")));
        //===================
        // BlobStorage conn
        services.Configure<BlobStorageOptions>(builder.Configuration.GetSection("BlobStorage"));
        return services;
    }
    //===============================================================================================
    //Authentication
    public static IServiceCollection AddFoodAppAuthentication(this IServiceCollection services, IConfiguration config)
    {
        services.AddAuthentication()
            .AddJwtBearer(options =>
            {
                var authority = config.GetValue<string>("IdentityServerHost") ?? throw new Exception("Authority not configured.");
                options.Authority = authority;
                options.TokenValidationParameters.ValidateAudience = false;
            });

        return services;
    }
    //===============================================================================================
    //Authorization
    public static IServiceCollection AddFoodAppAuthorization(this IServiceCollection services)
    {
        services.AddAuthorizationBuilder()
            .AddPolicy("WritePolicy", policy =>
            {
                policy.RequireAuthenticatedUser();
                policy.RequireClaim("scope", "foodapp.foodmenu.api.write");
            });

        return services;
    }
    //===============================================================================================
    //Cors
    public static IServiceCollection AddFoodAppCors(this IServiceCollection services, IConfiguration config)
    {
        var frontendHost = config.GetValue<string>("FrontendHost")
                           ?? throw new Exception("FrontendHost is missing in configuration.");

        services.AddCors(options =>
        {
            options.AddPolicy("AllowReactApp", policy =>
            {
                policy
                    .WithOrigins(frontendHost)
                    .AllowAnyHeader()
                    .AllowAnyMethod();
            });
        });

        return services;
    }
    //===============================================================================================
}

using System;
using FoodApp.FoodMenu.Domain;
using Microsoft.EntityFrameworkCore;

namespace FoodApp.FoodMenu.Storage;

public class FoodMenuDbContext : DbContext
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Dish> Dishes => Set<Dish>();
    public DbSet<Ingredient> Ingredients => Set<Ingredient>();


    private string connectionString = "Server=tcp:foodapp-pg3-sql-server.database.windows.net,1433;Initial Catalog=foodapp-sql-db;Persist Security Info=False;User ID=foodapp-admin;Password=Pb2RUdND@d@TCD3;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";
    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlServer(connectionString, sqlOptions =>
        {
            sqlOptions.EnableRetryOnFailure(); // 💡 يحل مشاكل الاتصال المؤقتة
        });
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Many-to-Many: Dish <-> Ingredient
        modelBuilder.Entity<Dish>()
            .HasMany(d => d.Ingredients)
            .WithMany(i => i.Dishes)
            .UsingEntity<Dictionary<string, object>>(
                "DishIngredients",//هنا تم اضافة جدول العلاقة بدون ما يحتاج نضيفه احنا يدويا
                j => j.HasOne<Ingredient>().WithMany().HasForeignKey("IngredientId"),
                j => j.HasOne<Dish>().WithMany().HasForeignKey("DishId")
            );
    }
}
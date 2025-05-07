using System;
using FoodApp.FoodMenu.Domain;
using Microsoft.EntityFrameworkCore;

namespace FoodApp.FoodMenu.Storage;

public class FoodMenuDbContext : DbContext
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Dish> Dishes => Set<Dish>();
    public DbSet<Ingredient> Ingredients => Set<Ingredient>();


    private string connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=FoodAppTestDb;Trusted_Connection=True;";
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
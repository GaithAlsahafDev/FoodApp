using System;
using System.ComponentModel.DataAnnotations;

namespace FoodApp.FoodMenu.Domain;

public class Dish
{
    public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = default!;

        [MaxLength(500)]
        public string Description { get; set; } = default!;

        [Required]
        public int CategoryId { get; set; }
        public Category Category { get; set; } = default!;

        [Required]
        [Range(0.01, double.MaxValue)]// السعر لازم يكون أكبر من 0
        public decimal Price { get; set; }

        [MaxLength(500)]
        public string? ImageUrl { get; set; }

        public bool IsAvailable { get; set; } = true;

        public ICollection<Ingredient> Ingredients { get; set; } = new List<Ingredient>();
}

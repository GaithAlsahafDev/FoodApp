using System;
using System.ComponentModel.DataAnnotations;

namespace FoodApp.FoodMenu.Domain;

public class Category
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = default!;

        public ICollection<Dish> Dishes { get; set; } = new List<Dish>();
    }
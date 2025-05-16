using System;
using FoodApp.Shared;

namespace FoodApp.OrderProcessing.Service.Models;

public class OrderQuoteModel
{
    public required string Id { get; set; }
    public required List<OrderedDishModel> Dishes { get; set; }
    public required decimal TotalPrice { get; set; }
    public required OrderType Type { get; set; }
    public string? Note { get; set; }
}

public class OrderedDishModel
{
    public required int DishId { get; set; }
    public string? DishName { get; set; }
    public required string DishFotoUrl { get; set; }
    public required int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}


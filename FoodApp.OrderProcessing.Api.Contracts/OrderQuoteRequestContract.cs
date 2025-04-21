using System.ComponentModel.DataAnnotations;
using FoodApp.Shared;

namespace FoodApp.OrderProcessing.Api.Contracts;

public class OrderQuoteRequestContract
{
    public required List<OrderedDishRequest> Dishes { get; set; }
    public required OrderType Type { get; set; }
    [MaxLength(250)]
    public string? Note { get; set; }

}
public class OrderedDishRequest
{
    public required int DishId { get; set; }

    [Range(1, int.MaxValue)]
    public required int Quantity { get; set; }
}


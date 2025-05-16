using FoodApp.Shared;

namespace FoodApp.OrderProcessing.Api.Contracts;

public record OrderResponseContract(
    string QuoteId,
    List<OrderedDishResponse> Dishes,
    decimal TotalPrice,
    OrderType Type,
    string? Note
);

public record OrderedDishResponse(
    int DishId,
    string DishName,
    string DishFotoUrl,
    int Quantity,
    decimal UnitPrice
);


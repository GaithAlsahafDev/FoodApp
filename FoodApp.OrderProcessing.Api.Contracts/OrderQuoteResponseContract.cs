using FoodApp.Shared;

namespace FoodApp.OrderProcessing.Api.Contracts;

public record OrderQuoteResponseContract(
    string QuoteId,
    List<OrderedDishResponse> Dishes,
    decimal TotalPrice,
    OrderType Type,
    string? Note
);

public record OrderedDishResponse(
    int DishId,
    string DishName,
    int Quantity,
    decimal UnitPrice
);


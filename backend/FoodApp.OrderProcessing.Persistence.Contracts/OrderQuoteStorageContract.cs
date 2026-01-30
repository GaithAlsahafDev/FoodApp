namespace FoodApp.OrderProcessing.Persistence.Contracts;

public record OrderQuoteStorageContract(
    string id,
    List<OrderedDishStorageRecord> Dishes,
    decimal TotalPrice,
    string Type,
    string? Note,
    string? InvoiceUrl,
    DateTime? PaidAt
);

public record OrderedDishStorageRecord(
    int DishId,
    string DishName,
    int Quantity,
    decimal UnitPrice
);


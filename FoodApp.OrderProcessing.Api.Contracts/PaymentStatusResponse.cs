namespace FoodApp.OrderProcessing.Api.Contracts;

public record PaymentStatusResponse(
    string Status,
    bool IsPaid,
    decimal TotalAmount,
    string OrderId,
    string? Message,
    string? InvoiceUrl // ✨ أضف هذا السطر
);


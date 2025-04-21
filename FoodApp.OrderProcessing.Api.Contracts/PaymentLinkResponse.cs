namespace FoodApp.OrderProcessing.Api.Contracts;

public record PaymentLinkResponse(
    string PaymentId,
    string Url
);

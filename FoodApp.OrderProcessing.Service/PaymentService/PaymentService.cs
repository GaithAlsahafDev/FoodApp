using FoodApp.OrderProcessing.Api.Contracts;
using FoodApp.OrderProcessing.Persistence;
using FoodApp.OrderProcessing.Persistence.Contracts;
using Microsoft.Extensions.Configuration;
using Mollie.Api.Client;
using Mollie.Api.Models;
using Mollie.Api.Models.Payment;
using Mollie.Api.Models.Payment.Request;
using Mollie.Api.Models.Payment.Response;
using QuestPDF.Fluent;

namespace FoodApp.OrderProcessing.Service;

public interface IPaymentService
{
    Task<PaymentLinkResponse> CreatePaymentAsync(string quoteId);
    Task<PaymentStatusResponse> FinalizePaymentAsync(string paymentId);
}

public class PaymentService(IOrderCosmosRepository cosmosRepo, IInvoiceBlobRepository blobRepo, IConfiguration config) : IPaymentService
{
    //=====================================================================================
    public async Task<PaymentLinkResponse> CreatePaymentAsync(string quoteId)
    {
        try
        {
            OrderQuoteStorageContract? quote = await cosmosRepo.GetAsync(quoteId);
            if (quote is null)
                throw new Exception($"Quote with ID {quoteId} not found in temporary container.");

            PaymentClient? mollieClient = new PaymentClient(config["Mollie:ApiKey"]);
            PaymentRequest? paymentRequest = new PaymentRequest
            {
                Amount = new Amount(Currency.EUR, quote.TotalPrice),
                Description = $"ID:{quote.id}",
                RedirectUrl = config["Frontend:RedirectUrl"]
            };

            PaymentResponse? payment = await mollieClient.CreatePaymentAsync(paymentRequest);

            return new PaymentLinkResponse(payment.Links.Checkout.Href, payment.Id);
        }
        catch (Exception ex)
        {
            throw new Exception($"Error while creating Mollie payment: {ex.Message}", ex);
        }
    }
    //=====================================================================================
    public async Task<PaymentStatusResponse> FinalizePaymentAsync(string paymentId)
{
    PaymentClient mollieClient = new PaymentClient(config["Mollie:ApiKey"]);
    PaymentResponse payment;

    try
    {
        payment = await mollieClient.GetPaymentAsync(paymentId);
    }
    catch
    {
        throw new InvalidOperationException($"Payment with ID {paymentId} was not found.");
    }

    string status = payment.Status.ToString();
    bool isPaid = payment.Status == PaymentStatus.Paid;

    string? quoteId = TryExtractQuoteId(payment.Description ?? "");
    if (string.IsNullOrWhiteSpace(quoteId))
        throw new InvalidOperationException("Quote ID not found in payment description.");

    // إذا الدفع فشل، نرجع مباشرة بدون ما نحاول نجيب الـ quote
    if (!isPaid)
    {
        return new PaymentStatusResponse(
            Status: status,
            IsPaid: false,
            TotalAmount: 0,
            OrderId: quoteId,
            Message: "Payment not successful",
            InvoiceUrl: null
        );
    }

    // التحقق من null قبل الاستخدام
    OrderQuoteStorageContract? quote = await cosmosRepo.GetAsync(quoteId);
    if (quote is null)
        throw new InvalidOperationException($"Quote with ID {quoteId} not found in temporary container.");

    byte[]? pdf = new InvoiceDocument(quote).GeneratePdf();
    string blobName = $"Receipt_{quote.id}.pdf";
    var pdfUrl = await blobRepo.UploadPdfAsync(blobName, pdf);

    OrderQuoteStorageContract updatedQuote = quote with
    {
        InvoiceUrl = pdfUrl,
        PaidAt = payment.PaidAt
    };

    await cosmosRepo.MoveToPaidContainerAsync(updatedQuote);

    return new PaymentStatusResponse(
        Status: status,
        IsPaid: true,
        TotalAmount: quote.TotalPrice,
        OrderId: quote.id,
        Message: "Payment confirmed",
        InvoiceUrl: pdfUrl
    );
}


    //=====================================================================================
    private string? TryExtractQuoteId(string description)
    {
        string? marker = "ID:";
        int index = description.IndexOf(marker);
        return index != -1 ? description[(index + marker.Length)..].Trim() : null; //  حذف المسافات
    }
}

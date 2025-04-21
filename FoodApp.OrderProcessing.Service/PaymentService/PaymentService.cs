using FoodApp.OrderProcessing.Api.Contracts;
using FoodApp.OrderProcessing.Persistence;
using Microsoft.Extensions.Configuration;
using Mollie.Api.Client;
using Mollie.Api.Models;
using Mollie.Api.Models.Payment;
using Mollie.Api.Models.Payment.Request;
using QuestPDF.Fluent;

namespace FoodApp.OrderProcessing.Service;

public interface IPaymentService
{
    Task<PaymentLinkResponse> CreatePaymentAsync(string quoteId);
    Task<PaymentStatusResponse> FinalizePaymentAsync(string paymentId);
}

public class PaymentService(IOrderCosmosRepository orderRepo, IInvoiceBlobRepository blobRepo, IConfiguration config) : IPaymentService
{
    //=====================================================================================
    public async Task<PaymentLinkResponse> CreatePaymentAsync(string quoteId)
    {
        try
        {
            var quote = await orderRepo.GetAsync(quoteId);

            var client = new PaymentClient(config["Mollie:ApiKey"]);
            var paymentRequest = new PaymentRequest
            {
                Amount = new Amount(Currency.EUR, quote.TotalPrice),
                Description = $"ID:{quote.id}",
                RedirectUrl = "https://www.google.com/" // نختاره لاحقا
            };

            var payment = await client.CreatePaymentAsync(paymentRequest);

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
        var client = new PaymentClient(config["Mollie:ApiKey"]);
        var payment = await client.GetPaymentAsync(paymentId);

        var status = payment.Status.ToString();
        var isPaid = payment.Status == PaymentStatus.Paid;

        var quoteId = TryExtractQuoteId(payment.Description ?? "");
        if (string.IsNullOrWhiteSpace(quoteId))
            throw new Exception("Quote ID not found in payment description.");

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

        var quote = await orderRepo.GetAsync(quoteId);

        byte[]? pdf = new InvoiceDocument(quote).GeneratePdf();
        string? blobName = $"Receipt_{quote.id}.pdf";
        var pdfUrl = await blobRepo.UploadPdfAsync(blobName, pdf);

        var updatedQuote = quote with { InvoiceUrl = pdfUrl, PaidAt = payment.PaidAt };


        await orderRepo.MoveToPaidContainerAsync(updatedQuote);

        return new PaymentStatusResponse(
            Status: status,
            IsPaid: true,
            TotalAmount: quote.TotalPrice,
            OrderId: quote.id,
            Message: "Payment confirmed ✅",
            InvoiceUrl: pdfUrl
        );
    }
    //=====================================================================================
    private string? TryExtractQuoteId(string description)
    {
        string? marker = "ID:";
        int index = description.IndexOf(marker);
        return index != -1 ? description[(index + marker.Length)..].Trim() : null; // ✅ حذف المسافات
    }
}

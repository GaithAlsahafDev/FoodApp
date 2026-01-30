using System;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using FoodApp.OrderProcessing.Api.Contracts;
using FoodApp.OrderProcessing.Persistence;
using FoodApp.OrderProcessing.Service;
using FoodApp.Shared.BlobStorage;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.RateLimiting;
using QuestPDF.Infrastructure;

namespace FoodApp.OrderProcessing.Api;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        //==================
        services.AddScoped<IOrderCosmosRepository, OrderCosmosRepository>();
        services.AddScoped<IOrderService, OrderService>();
        //==================
        services.AddHttpClient(); // لأرسال طلبات للخدمه الاولى
        services.AddScoped<IMenuApiClient, MenuApiClient>();
        //==================
        services.AddScoped<IInvoiceBlobRepository, InvoiceBlobRepository>();
        services.AddScoped<IPaymentService, PaymentService>();


        return services;
    }
    //===============================================================================================

    // RateLimiter
    public static IServiceCollection AddRateLimiterOrderProcessing(this IServiceCollection services)
    {
        services.AddRateLimiter(_ => _.AddFixedWindowLimiter(
            policyName: "OrderProcessing-limiter", options =>
            {
                options.PermitLimit = 3;
                options.Window = TimeSpan.FromSeconds(10);
                options.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                options.QueueLimit = 0;
            }));
        return services;
    }
    //===============================================================================================

    // App Controllers
    public static IServiceCollection AddOrderProcessingControllers(this IServiceCollection services)
    {
        // Enum
        services.AddControllers()
            .AddJsonOptions(opt =>
            {
                opt.JsonSerializerOptions.Converters.Add(
                    new JsonStringEnumConverter());
            })
        // Async
            .AddMvcOptions(options =>
            {
                options.SuppressAsyncSuffixInActionNames = false;
            });
        return services;
    }
    //===============================================================================================
    //Configure
    public static IServiceCollection ConfigureOrderProcessing(this IServiceCollection services, WebApplicationBuilder builder)
    {
        // Cosmos information
        services.Configure<CosmosDbOptions>(builder.Configuration.GetSection(nameof(CosmosDbOptions)));
        //=============================================================================================
        // Blob information
        services.Configure<BlobStorageOptions>(builder.Configuration.GetSection("BlobStorage"));
        services.Configure<CosmosDbOptions>(builder.Configuration.GetSection("CosmosDb"));
        //=============================================================================================
        //QuestPDF License
        QuestPDF.Settings.License = LicenseType.Community;
        //=============================================================================================
        return services;
    }
    //===============================================================================================

    // Minimal APIs controllers
    public static WebApplication MapOrderProcessingEndpoints(this WebApplication app)
    {
        //Post Choose the dishes
        app.MapPost("api/orders/quote", async (
            IOrderService service,
            OrderRequestContract request) =>
        {
            try
            {
                var result = await service.CreateOrderAsync(request);
                return Results.Ok(result);
            }
            catch (Exception ex)
            {
                return Results.BadRequest(ex.Message);
            }
        }).RequireRateLimiting("OrderProcessing-limiter");

        //===================================================
        // Post start the payment
        app.MapPost("/api/orders/payment/{quoteId}", async (string quoteId, IPaymentService paymentService) =>
        {
            try
            {
                var result = await paymentService.CreatePaymentAsync(quoteId);
                return Results.Ok(result);
            }
            catch (Exception ex)
            {
                return Results.BadRequest(ex.Message);
            }
        }).RequireRateLimiting("OrderProcessing-limiter");

        //===================================================
        // Get payment status
        app.MapGet("api/orders/payment/{paymentId}", async (string paymentId, IPaymentService service) =>
        {
            PaymentStatusResponse? result;

            try
            {
                result = await service.FinalizePaymentAsync(paymentId);
            }
            catch (InvalidOperationException ex)
            {
                return Results.NotFound(new { message = ex.Message });
            }

            return Results.Ok(result);
        });
        
        //===================================================
        // Errors
        app.UseExceptionHandler("/error");

        if (app.Environment.IsDevelopment())
        {
            app.Map("/error-development", (HttpContext http) =>
            {
                var feature = http.Features.Get<IExceptionHandlerFeature>();
                var exception = feature?.Error;

                return Results.Problem(
                    detail: exception?.InnerException?.ToString() ?? exception?.StackTrace,
                    title: exception?.Message
                );
            });
        }
        else
        {
            app.Map("/error", (HttpContext http) =>
            {
                var feature = http.Features.Get<IExceptionHandlerFeature>();
                var exception = feature?.Error;

                return Results.Problem(
                    title: exception?.Message,
                    detail: exception?.InnerException?.Message ?? "An unexpected error occurred."
                );
            });
        }
        //===================================================
        return app;
    }
}


using FoodApp.OrderProcessing.Api;
using Scalar.AspNetCore;

WebApplicationBuilder? builder = WebApplication.CreateBuilder(args);


builder.Services.ConfigureOrderProcessing(builder); // اضافة الكونكشن سترنج و كلاس الاوبشن مال بلوب ستورجفي الخدمة الاولى 
//============================================================================================
builder.Services.AddRateLimiterOrderProcessing(); // اضافة الليميتر لكن لم يتم تطبيقه حتى الان
//============================================================================================
builder.Services.AddOpenApi(); // لتفعيل الدكيومنتيشن مال اوبن اي بي اي
//============================================================================================
builder.Services.AddServices(); // اضافة خدمات
//============================================================================================
builder.Services.AddOrderProcessingControllers(); //  لمنع مشاكل الدوال التي تنتهي بكلمة آسنك، ولتحويل الانوم الى نص
//============================================================================================

WebApplication? app = builder.Build();
app.UseRateLimiter();
app.MapControllers();
app.MapOpenApi();
app.MapScalarApiReference();
app.MapOrderProcessingEndpoints();


if (app.Environment.IsDevelopment())
    app.UseExceptionHandler("/error-development");
else
    app.UseExceptionHandler("/error");

app.Run();

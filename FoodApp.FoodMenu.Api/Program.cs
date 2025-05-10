using FoodApp.FoodMenu.Api;
using Scalar.AspNetCore;


WebApplicationBuilder? builder = WebApplication.CreateBuilder(args);


builder.Services.ConfigureFoodApp(builder); // اضافة الكونكشن سترنج و كلاس الاوبشن مال بلوب ستورج
//============================================================================================
builder.Services.AddRateLimiterFoodApp(); // اضافة الليميتر لكن لم يتم تطبيقه حتى الان
//============================================================================================
builder.Services.AddOpenApi(); // لتفعيل الدكيومنتيشن مال اوبن اي بي اي
//============================================================================================
builder.Services.AddServices(); // اضافة خدمات
//============================================================================================
builder.Services.AddFoodAppControllers(); //  لمنع مشاكل الدوال التي تنتهي بكلمة آسنك
//============================================================================================
builder.Services.AddFoodAppAuthentication(builder.Configuration);// نضيف الايدينتيتي سيرفر
//============================================================================================
builder.Services.AddFoodAppAuthorization();// نضيف حق الكتابة فقط
//============================================================================================
builder.Services.AddFoodAppCors(builder.Configuration);// علمود الفرونت ايند


WebApplication? app = builder.Build();
app.UseRateLimiter();
app.UseCors("AllowReactApp");
app.MapControllers();
app.MapOpenApi();
app.MapScalarApiReference();


if (app.Environment.IsDevelopment())
    app.UseExceptionHandler("/error-development");
else
    app.UseExceptionHandler("/error");
app.Run();
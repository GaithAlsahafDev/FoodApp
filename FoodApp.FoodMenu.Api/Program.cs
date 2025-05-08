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
builder.Services.AddAuthentication()
    .AddJwtBearer(options => 
    {
        var authority = builder.Configuration.GetValue<string>("IdentityServerHost") ?? throw new Exception("Authority not configured.");
        options.Authority = authority;
        options.TokenValidationParameters.ValidateAudience = false;
    });

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("ReadPolicy", policy =>
        {
            policy.RequireAuthenticatedUser();
            policy.RequireClaim("scope", "foodapp.foodmenu.api.read");
        })
    .AddPolicy("WritePolicy", policy =>
        {
            policy.RequireAuthenticatedUser();
            policy.RequireClaim("scope", "foodapp.foodmenu.api.write");
        });





WebApplication? app = builder.Build();
app.UseRateLimiter();
app.MapControllers();
app.MapOpenApi();
app.MapScalarApiReference();


if (app.Environment.IsDevelopment()) 
    app.UseExceptionHandler("/error-development");
else
    app.UseExceptionHandler("/error");
app.Run();
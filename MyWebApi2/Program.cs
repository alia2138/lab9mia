using FluentValidation;
using FluentValidation.AspNetCore;
using FoodDeliveryAPI.Models;
using FoodDeliveryAPI.Validators;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

var port = Environment.GetEnvironmentVariable("PORT") ?? "5000";

builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(Int32.Parse(port));
});

// Add services
builder.Services.AddControllers();

// Реєстрація валідаторів
builder.Services.AddScoped<IValidator<User>, UserValidator>();
builder.Services.AddScoped<IValidator<Order>, OrderValidator>();
builder.Services.AddScoped<IValidator<Restaurant>, RestaurantValidator>();

// FluentValidation — обов’язково після AddControllers!
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "FoodDeliveryAPI", Version = "v1" });
});

var app = builder.Build();

// Pipeline в режимі розробки
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "FoodDeliveryAPI v1"));
}

app.UseHttpsRedirection();
app.UseAuthorization();       // проміжне прогрмне забезпечення авторизації
app.MapControllers();

app.Run();

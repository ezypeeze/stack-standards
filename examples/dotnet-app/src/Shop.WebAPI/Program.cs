using FluentValidation;
using Shop.AI;
using Shop.Gateways.Alpha;
using Shop.Messaging;
using Shop.Persistence;
using Shop.WebAPI.ExceptionHandling;
using Shop.WebAPI.Orders;
using Shop.WebAPI.Payments;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddOrderPublisher();
builder.Services.AddShopAI();
builder.Services.AddAlphaGateway();
builder.Services.AddValidatorsFromAssemblyContaining<CreateOrderRequestValidator>();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<BusinessExceptionHandler>();
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapOrderEndpoints();
app.MapPaymentEndpoints();

await app.RunAsync();

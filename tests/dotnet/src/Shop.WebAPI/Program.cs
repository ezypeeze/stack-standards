using FluentValidation;
using Shop.AI;
using Shop.Gateways.Alpha;
using Shop.Infrastructure;
using Shop.WebAPI.ExceptionHandling;
using Shop.WebAPI.Orders;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddShopAI();
builder.Services.AddAlphaGateway();
builder.Services.AddValidatorsFromAssemblyContaining<CreateOrderRequestValidator>();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<BusinessExceptionHandler>();

var app = builder.Build();

app.UseExceptionHandler();
app.MapOrderEndpoints();

await app.RunAsync();

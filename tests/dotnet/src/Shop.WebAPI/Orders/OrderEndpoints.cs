using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using Shop.Application.Orders;

namespace Shop.WebAPI.Orders;

public static class OrderEndpoints
{
    /// <summary>
    /// Maps the order endpoints under /orders.
    /// </summary>
    public static IEndpointRouteBuilder MapOrderEndpoints(this IEndpointRouteBuilder source)
    {
        var group = source.MapGroup("/orders");

        group.MapPost("/", CreateAsync);

        return source;
    }

    /// <summary>
    /// Creates an order for a customer.
    /// </summary>
    private static async Task<Created<OrderResponse>> CreateAsync(
        CreateOrderRequest request,
        IValidator<CreateOrderRequest> validator,
        OrderService orders,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        var result = await orders.CreateAsync(request.ToData(), cancellationToken);

        return TypedResults.Created($"/orders/{result.Id}", result.ToResponse());
    }
}

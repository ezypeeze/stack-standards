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
        var group = source.MapGroup("/orders").WithTags("Orders");

        group.MapPost("/", CreateAsync);
        group.MapGet("/", ListAsync);
        group.MapGet("/{id}", GetAsync);
        group.MapPost("/{id}/cancel", CancelAsync);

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

    /// <summary>
    /// Lists one page of orders, newest first.
    /// </summary>
    private static async Task<Ok<OrderListResponse>> ListAsync(
        [AsParameters] ListOrdersRequest request,
        IValidator<ListOrdersRequest> validator,
        OrderService orders,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        var result = await orders.ListAsync(request.ToCriteria(), cancellationToken);

        return TypedResults.Ok(result.ToResponse());
    }

    /// <summary>
    /// Gets an order by its id.
    /// </summary>
    private static async Task<Results<Ok<OrderResponse>, NotFound>> GetAsync(
        string id,
        OrderService orders,
        CancellationToken cancellationToken)
    {
        var result = await orders.GetAsync(id, cancellationToken);

        return result is null ? TypedResults.NotFound() : TypedResults.Ok(result.ToResponse());
    }

    /// <summary>
    /// Cancels an open order.
    /// </summary>
    private static async Task<Results<Ok<OrderResponse>, NotFound>> CancelAsync(
        string id,
        OrderService orders,
        CancellationToken cancellationToken)
    {
        var result = await orders.CancelAsync(id, cancellationToken);

        return result is null ? TypedResults.NotFound() : TypedResults.Ok(result.ToResponse());
    }
}

namespace Shop.WebAPI.Orders;

public sealed record CreateOrderRequest
{
    public required string CustomerId { get; init; }
}

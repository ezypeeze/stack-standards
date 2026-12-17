namespace Shop.Application.Orders;

public sealed record CreateOrderData
{
    public required string CustomerId { get; init; }
}

namespace Shop.Application.Orders;

// Added only by the violation run: an API contract type outside a host.
public sealed record CancelOrderRequest
{
    public required string OrderId { get; init; }
}

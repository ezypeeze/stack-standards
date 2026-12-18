namespace Shop.WebAPI.Orders;

public sealed record CreateOrderRequest
{
    public required string CustomerId { get; init; }

    public required IReadOnlyList<Line> Lines { get; init; }

    // Only this contract uses it: nested, without the prefix.
    public sealed record Line
    {
        public required string ProductId { get; init; }

        public required int Quantity { get; init; }
    }
}

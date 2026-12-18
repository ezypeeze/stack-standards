namespace Shop.Application.Orders;

public sealed record CreateOrderData
{
    public required string CustomerId { get; init; }

    public required IReadOnlyList<Line> Lines { get; init; }

    public sealed record Line
    {
        public required string ProductId { get; init; }

        public required int Quantity { get; init; }
    }
}

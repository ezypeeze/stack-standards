using Shop.Domain.Enums;

namespace Shop.WebAPI.Orders;

public sealed record OrderResponse
{
    public required string Id { get; init; }

    public required OrderStatus Status { get; init; }

    public required DateTimeOffset CreatedAt { get; init; }

    public required IReadOnlyList<Line> Lines { get; init; }

    public sealed record Line
    {
        public required string ProductId { get; init; }

        public required int Quantity { get; init; }
    }
}

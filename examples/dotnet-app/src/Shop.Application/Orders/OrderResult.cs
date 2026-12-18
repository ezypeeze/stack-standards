using Shop.Domain.Enums;

namespace Shop.Application.Orders;

public sealed record OrderResult
{
    public required string Id { get; init; }

    public required string CustomerId { get; init; }

    public required OrderStatus Status { get; init; }

    public required DateTimeOffset CreatedAt { get; init; }

    public required IReadOnlyList<Line> Lines { get; init; }

    public sealed record Line
    {
        public required string ProductId { get; init; }

        public required int Quantity { get; init; }
    }
}

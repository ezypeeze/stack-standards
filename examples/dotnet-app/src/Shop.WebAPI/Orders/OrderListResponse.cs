namespace Shop.WebAPI.Orders;

public sealed record OrderListResponse
{
    public required IReadOnlyList<OrderResponse> Items { get; init; }

    public required int Page { get; init; }

    public required bool HasMore { get; init; }
}

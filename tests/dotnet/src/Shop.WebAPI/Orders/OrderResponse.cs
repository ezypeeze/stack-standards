namespace Shop.WebAPI.Orders;

public sealed record OrderResponse
{
    public required string Id { get; init; }

    public required DateTimeOffset CreatedAt { get; init; }
}

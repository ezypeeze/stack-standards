namespace Shop.Application.Orders;

public sealed record OrderResult
{
    public required string Id { get; init; }

    public required string CustomerId { get; init; }

    public required DateTimeOffset CreatedAt { get; init; }
}

namespace Shop.Messaging.Contracts;

public sealed record CancelOrderMessage
{
    public required string OrderId { get; init; }
}

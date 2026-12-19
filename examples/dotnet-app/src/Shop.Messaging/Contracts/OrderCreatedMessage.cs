namespace Shop.Messaging.Contracts;

public sealed record OrderCreatedMessage
{
    public required string OrderId { get; init; }
}

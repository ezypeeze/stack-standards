namespace Shop.Messaging.Contracts.Commands;

// A command: imperative name, sent to one queue, handled once.
public sealed record CancelOrderCommand
{
    public required string OrderId { get; init; }
}

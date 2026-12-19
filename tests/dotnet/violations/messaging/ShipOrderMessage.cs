namespace Shop.Messaging.Contracts.Commands;

// Added only in the violation run: a command's name must say it is a command (ShipOrderCommand).
public sealed record ShipOrderMessage
{
    public required string OrderId { get; init; }
}

namespace Shop.Messaging.Contracts.Events;

// An event: past-tense name, published to a topic, any number of subscribers.
public sealed record OrderCreatedEvent
{
    public required string OrderId { get; init; }
}

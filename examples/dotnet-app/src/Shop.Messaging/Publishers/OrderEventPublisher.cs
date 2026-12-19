using Shop.Application.Orders;
using Shop.Messaging.Contracts.Events;
using System.Collections.Concurrent;

namespace Shop.Messaging.Publishers;

// In-memory demonstration transport only: a real adapter publishes the event to a topic (publish/subscribe).
internal sealed class OrderEventPublisher(ConcurrentQueue<OrderCreatedEvent> events) : IOrderEventPublisher
{
    private readonly ConcurrentQueue<OrderCreatedEvent> _events = events;

    /// <inheritdoc />
    public Task PublishCreatedAsync(string orderId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        _events.Enqueue(new OrderCreatedEvent { OrderId = orderId });

        return Task.CompletedTask;
    }
}

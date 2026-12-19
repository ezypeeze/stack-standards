using Shop.Application.Orders;
using Shop.Messaging.Contracts;
using System.Collections.Concurrent;

namespace Shop.Messaging.Publishers;

// In-memory demonstration transport only: a real adapter sends the wire contract via its broker.
internal sealed class OrderEventPublisher(ConcurrentQueue<OrderCreatedMessage> messages) : IOrderEventPublisher
{
    private readonly ConcurrentQueue<OrderCreatedMessage> _messages = messages;

    /// <inheritdoc />
    public Task PublishCreatedAsync(string orderId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        _messages.Enqueue(new OrderCreatedMessage { OrderId = orderId });

        return Task.CompletedTask;
    }
}

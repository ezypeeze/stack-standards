using Shop.Application.Orders;
using Shop.Messaging.Contracts;

namespace Shop.Messaging.Consumers;

public sealed class OrderCancellationConsumer(OrderService orders)
{
    private readonly OrderService _orders = orders;

    public async Task ConsumeAsync(CancelOrderMessage message, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(message.OrderId);

        await _orders.CancelAsync(message.OrderId, cancellationToken);
    }
}

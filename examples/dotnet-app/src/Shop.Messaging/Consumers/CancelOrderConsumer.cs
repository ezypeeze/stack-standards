using Shop.Application.Orders;
using Shop.Messaging.Contracts.Commands;

namespace Shop.Messaging.Consumers;

// A command has one owner: this consumer reads it from its queue (point-to-point).
public sealed class CancelOrderConsumer(OrderService orders)
{
    private readonly OrderService _orders = orders;

    public async Task ConsumeAsync(CancelOrderCommand command, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(command.OrderId);

        await _orders.CancelAsync(command.OrderId, cancellationToken);
    }
}

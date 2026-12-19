namespace Shop.Application.Orders;

// One publisher per feature, one method per event. A single IEventPublisher in Common/ or one per scope is fine too.
public interface IOrderEventPublisher
{
    /// <summary>
    /// Publishes that an order was created, to every subscriber.
    /// </summary>
    Task PublishCreatedAsync(string orderId, CancellationToken cancellationToken);
}

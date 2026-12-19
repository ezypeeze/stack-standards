namespace Shop.Application.Orders;

public interface IOrderEventPublisher
{
    /// <summary>
    /// Publishes a notification that an order was created.
    /// </summary>
    Task PublishCreatedAsync(string orderId, CancellationToken cancellationToken);
}

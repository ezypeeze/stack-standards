using Shop.Application.Common;
using Shop.Domain.Criterias;
using Shop.Domain.Models;

namespace Shop.Application.Orders;

// One service per feature, several methods; business rules only, the input's shape is trusted.
public sealed class OrderService(IOrderRepository orders, IOrderEventPublisher publisher, TimeProvider timeProvider)
{
    private const int MaxOpenOrders = 5;

    private readonly IOrderRepository _orders = orders;

    private readonly IOrderEventPublisher _publisher = publisher;

    private readonly TimeProvider _timeProvider = timeProvider;

    public async Task<OrderResult> CreateAsync(CreateOrderData data, CancellationToken cancellationToken)
    {
        var openOrders = await _orders.CountOpenByCustomerAsync(data.CustomerId, cancellationToken);

        if (openOrders >= MaxOpenOrders)
        {
            throw new BusinessException("orders.too-many-open");
        }

        var now = _timeProvider.GetUtcNow();
        var order = new Order
        {
            Id = Guid.CreateVersion7(now).ToString("N"),
            CustomerId = data.CustomerId,
            CreatedAt = now,
            Lines = [.. data.Lines.Select(line => new OrderLine { ProductId = line.ProductId, Quantity = line.Quantity })],
        };

        await _orders.CreateAsync(order, cancellationToken);

        // Published after the write. When the write and the event must agree, store an outbox entry in the same
        // transaction instead and let Messaging deliver it.
        await _publisher.PublishCreatedAsync(order.Id, cancellationToken);

        return order.ToResult();
    }

    public async Task<OrderResult?> GetAsync(string id, CancellationToken cancellationToken)
    {
        var order = await _orders.GetAsync(id, cancellationToken);

        return order?.ToResult();
    }

    public async Task<PagedResult<OrderResult>> ListAsync(OrderCriteria criteria, CancellationToken cancellationToken)
    {
        var orders = await _orders.ListAsync(criteria, cancellationToken);

        return new PagedResult<OrderResult>
        {
            Items = [.. orders.Take(criteria.PageSize).Select(order => order.ToResult())],
            Page = criteria.Page,
            PageSize = criteria.PageSize,
            HasMore = orders.Count > criteria.PageSize,
        };
    }

    public async Task<OrderResult?> CancelAsync(string id, CancellationToken cancellationToken)
    {
        var order = await _orders.GetAsync(id, cancellationToken);

        if (order is null)
        {
            return null;
        }

        if (!order.IsOpen)
        {
            throw new BusinessException("orders.not-open");
        }

        order.Cancel();

        await _orders.UpdateStatusAsync(order, cancellationToken);

        return order.ToResult();
    }
}

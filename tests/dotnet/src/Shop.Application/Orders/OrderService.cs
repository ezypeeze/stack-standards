using Shop.Application.Common;
using Shop.Domain.Models;

namespace Shop.Application.Orders;

public sealed class OrderService(IOrderRepository orders, TimeProvider timeProvider)
{
    private const int MaxOpenOrders = 5;

    private readonly IOrderRepository _orders = orders;

    private readonly TimeProvider _timeProvider = timeProvider;

    public async Task<OrderResult> CreateAsync(CreateOrderData data, CancellationToken cancellationToken)
    {
        var openOrders = await _orders.CountOpenByCustomerAsync(data.CustomerId, cancellationToken);

        if (openOrders >= MaxOpenOrders)
        {
            throw new BusinessException("orders.too-many-open");
        }

        var order = new Order { Id = Guid.NewGuid().ToString("N"), CustomerId = data.CustomerId, CreatedAt = _timeProvider.GetUtcNow() };

        await _orders.CreateAsync(order, cancellationToken);

        return order.ToResult();
    }
}

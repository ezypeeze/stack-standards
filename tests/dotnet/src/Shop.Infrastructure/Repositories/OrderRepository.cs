using Shop.Application.Orders;
using Shop.Domain.Enums;
using Shop.Domain.Models;
using System.Collections.Concurrent;

namespace Shop.Infrastructure.Repositories;

// In memory so the fixture needs no database; a real one wraps the repo's persistence package.
public sealed class OrderRepository : IOrderRepository
{
    private readonly ConcurrentDictionary<string, Order> _orders = new();

    public Task<int> CountOpenByCustomerAsync(string customerId, CancellationToken cancellationToken)
    {
        var count = _orders.Values.Count(order => order.CustomerId == customerId && order.Status == OrderStatus.Open);

        return Task.FromResult(count);
    }

    public Task<bool> CreateAsync(Order model, CancellationToken cancellationToken = default)
    {
        _orders[model.Id] = model;

        return Task.FromResult(true);
    }
}

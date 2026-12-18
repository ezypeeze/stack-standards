using Shop.Application.Orders;
using Shop.Domain.Criterias;
using Shop.Domain.Enums;
using Shop.Domain.Models;
using System.Collections.Concurrent;

namespace Shop.Infrastructure.Repositories;

// In memory so the example needs no database. A real one wraps the repo's persistence package, filters and
// pages in the query (never in a loop), and indexes CustomerId and CreatedAt, the filter and the sort used here.
public sealed class OrderRepository : IOrderRepository
{
    private readonly ConcurrentDictionary<string, Order> _orders = new();

    public Task<Order?> GetAsync(string id, CancellationToken cancellationToken)
    {
        return Task.FromResult(_orders.GetValueOrDefault(id));
    }

    public Task CreateAsync(Order model, CancellationToken cancellationToken)
    {
        _orders[model.Id] = model;

        return Task.CompletedTask;
    }

    public Task<int> CountOpenByCustomerAsync(string customerId, CancellationToken cancellationToken)
    {
        var count = _orders.Values.Count(order => order.CustomerId == customerId && order.Status == OrderStatus.Open);

        return Task.FromResult(count);
    }

    public Task<IReadOnlyList<Order>> ListAsync(OrderCriteria criteria, CancellationToken cancellationToken)
    {
        IReadOnlyList<Order> page =
        [
            .. _orders.Values
                .Where(order => criteria.CustomerId is null || order.CustomerId == criteria.CustomerId)
                .Where(order => criteria.Status is null || order.Status == criteria.Status)
                .OrderByDescending(order => order.CreatedAt)
                .Skip((criteria.Page - 1) * criteria.PageSize)
                .Take(criteria.PageSize + 1),
        ];

        return Task.FromResult(page);
    }

    public Task UpdateStatusAsync(Order order, CancellationToken cancellationToken)
    {
        _orders[order.Id] = order;

        return Task.CompletedTask;
    }
}

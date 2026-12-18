using Shop.Application.Common;
using Shop.Domain.Criterias;
using Shop.Domain.Models;

namespace Shop.Application.Orders;

public interface IOrderRepository : IRepository<Order>
{
    /// <summary>
    /// Counts the customer's orders that are still open.
    /// </summary>
    Task<int> CountOpenByCustomerAsync(string customerId, CancellationToken cancellationToken);

    /// <summary>
    /// Gets one page of the orders that match the criteria, newest first, and one more to tell whether
    /// another page follows.
    /// </summary>
    Task<IReadOnlyList<Order>> ListAsync(OrderCriteria criteria, CancellationToken cancellationToken);

    /// <summary>
    /// Saves the order's changed status.
    /// </summary>
    Task UpdateStatusAsync(Order order, CancellationToken cancellationToken);
}

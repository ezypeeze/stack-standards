using Shop.Application.Common;
using Shop.Domain.Models;

namespace Shop.Application.Orders;

public interface IOrderRepository : IRepository<Order>
{
    /// <summary>
    /// Counts the customer's orders that are still open.
    /// </summary>
    Task<int> CountOpenByCustomerAsync(string customerId, CancellationToken cancellationToken);
}

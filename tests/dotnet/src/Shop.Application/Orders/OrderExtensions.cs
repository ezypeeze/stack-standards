using Shop.Domain.Models;

namespace Shop.Application.Orders;

public static class OrderExtensions
{
    public static OrderResult ToResult(this Order source)
    {
        return new OrderResult { Id = source.Id, CustomerId = source.CustomerId, CreatedAt = source.CreatedAt };
    }
}

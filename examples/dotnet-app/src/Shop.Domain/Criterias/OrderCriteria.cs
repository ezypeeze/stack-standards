using Shop.Domain.Enums;

namespace Shop.Domain.Criterias;

public class OrderCriteria
{
    public string? CustomerId { get; set; }

    public OrderStatus? Status { get; set; }

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 20;
}

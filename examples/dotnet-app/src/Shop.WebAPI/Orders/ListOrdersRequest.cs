using Shop.Domain.Enums;

namespace Shop.WebAPI.Orders;

// Bound from the query string with [AsParameters]; every list is paged.
public sealed record ListOrdersRequest
{
    public string? CustomerId { get; init; }

    public OrderStatus? Status { get; init; }

    public int Page { get; init; } = 1;

    public int PageSize { get; init; } = 20;
}

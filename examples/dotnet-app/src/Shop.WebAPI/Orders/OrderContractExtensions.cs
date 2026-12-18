using Shop.Application.Common;
using Shop.Application.Orders;
using Shop.Domain.Criterias;

namespace Shop.WebAPI.Orders;

// The host converts its contract to service types and back; the service never sees a request.
public static class OrderContractExtensions
{
    public static CreateOrderData ToData(this CreateOrderRequest source)
    {
        return new CreateOrderData
        {
            CustomerId = source.CustomerId,
            Lines = [.. source.Lines.Select(line => new CreateOrderData.Line { ProductId = line.ProductId, Quantity = line.Quantity })],
        };
    }

    public static OrderCriteria ToCriteria(this ListOrdersRequest source)
    {
        return new OrderCriteria { CustomerId = source.CustomerId, Status = source.Status, Page = source.Page, PageSize = source.PageSize };
    }

    public static OrderResponse ToResponse(this OrderResult source)
    {
        return new OrderResponse
        {
            Id = source.Id,
            Status = source.Status,
            CreatedAt = source.CreatedAt,
            Lines = [.. source.Lines.Select(line => new OrderResponse.Line { ProductId = line.ProductId, Quantity = line.Quantity })],
        };
    }

    public static OrderListResponse ToResponse(this PagedResult<OrderResult> source)
    {
        return new OrderListResponse
        {
            Items = [.. source.Items.Select(order => order.ToResponse())],
            Page = source.Page,
            HasMore = source.HasMore,
        };
    }
}

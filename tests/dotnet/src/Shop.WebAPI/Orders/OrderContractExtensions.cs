using Shop.Application.Orders;

namespace Shop.WebAPI.Orders;

public static class OrderContractExtensions
{
    public static CreateOrderData ToData(this CreateOrderRequest source)
    {
        return new CreateOrderData { CustomerId = source.CustomerId };
    }

    public static OrderResponse ToResponse(this OrderResult source)
    {
        return new OrderResponse { Id = source.Id, CreatedAt = source.CreatedAt };
    }
}

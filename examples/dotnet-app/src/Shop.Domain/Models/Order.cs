using Shop.Domain.Enums;

namespace Shop.Domain.Models;

public class Order
{
    public string Id { get; set; } = string.Empty;

    public string CustomerId { get; set; } = string.Empty;

    public OrderStatus Status { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public List<OrderLine> Lines { get; set; } = [];

    public bool IsOpen => Status == OrderStatus.Open;

    public void Cancel()
    {
        Status = OrderStatus.Cancelled;
    }
}

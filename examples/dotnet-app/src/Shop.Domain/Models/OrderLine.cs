namespace Shop.Domain.Models;

public class OrderLine
{
    public string ProductId { get; set; } = string.Empty;

    public int Quantity { get; set; }
}

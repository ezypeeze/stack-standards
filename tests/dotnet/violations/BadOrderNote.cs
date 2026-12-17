namespace Shop.Application.Orders;

// Added only by the violation run: RCS0012 and MA0191 on line 7, RS0030 on line 8.
// The run also makes Shop.Application reference Shop.AI, which the architecture tests forbid.
public sealed class BadOrderNote
{
    public string Text { get; set; } = null!;
    public DateTime CreatedAt { get; } = DateTime.UtcNow;

    public Type Leak => typeof(Shop.AI.ServiceCollectionExtensions);
}

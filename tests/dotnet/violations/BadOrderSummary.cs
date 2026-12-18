namespace Shop.Application.Orders;

// Added only by the violation run: SA1204 on line 8, a static method after an instance one.
public sealed class BadOrderSummary
{
    public string Describe() => "summary";

    public static BadOrderSummary Empty() => new();
}

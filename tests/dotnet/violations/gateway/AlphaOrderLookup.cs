namespace Shop.Gateways.Alpha;

// Added only by the violation run, with a reference from Shop.Gateways.Alpha to Shop.Infrastructure,
// which the architecture tests forbid: a gateway depends only on Application and Domain.
internal static class AlphaOrderLookup
{
    public static Type Leak => typeof(Shop.Infrastructure.Repositories.OrderRepository);
}

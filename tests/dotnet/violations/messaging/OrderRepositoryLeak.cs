namespace Shop.Messaging.Consumers;

// Added only in the violation run: a consumer must delegate to Application, not reach into Persistence.
internal static class OrderRepositoryLeak
{
    public static Type Leak => typeof(Shop.Persistence.Repositories.OrderRepository);
}

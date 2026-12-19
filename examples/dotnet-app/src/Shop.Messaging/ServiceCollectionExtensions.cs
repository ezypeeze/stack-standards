using Microsoft.Extensions.DependencyInjection;
using Shop.Application.Orders;
using Shop.Messaging.Consumers;
using Shop.Messaging.Contracts;
using Shop.Messaging.Publishers;
using System.Collections.Concurrent;

namespace Shop.Messaging;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers the outbound adapter without registering any incoming message handlers.
    /// </summary>
    public static IServiceCollection AddOrderPublisher(this IServiceCollection services)
    {
        services.AddSingleton<ConcurrentQueue<OrderCreatedMessage>>();
        services.AddSingleton<IOrderEventPublisher, OrderEventPublisher>();

        return services;
    }

    /// <summary>
    /// Registers the cancellation handler for a host that opts into it.
    /// </summary>
    public static IServiceCollection AddOrderCancellationConsumer(this IServiceCollection services)
    {
        services.AddScoped<OrderCancellationConsumer>();

        return services;
    }
}

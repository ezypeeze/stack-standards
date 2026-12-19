using Microsoft.Extensions.DependencyInjection;
using Shop.Application.Orders;
using Shop.Messaging.Consumers;
using Shop.Messaging.Contracts.Events;
using Shop.Messaging.Publishers;
using System.Collections.Concurrent;

namespace Shop.Messaging;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers the event publisher without registering any incoming consumer.
    /// </summary>
    public static IServiceCollection AddOrderPublisher(this IServiceCollection services)
    {
        services.AddSingleton<ConcurrentQueue<OrderCreatedEvent>>();
        services.AddSingleton<IOrderEventPublisher, OrderEventPublisher>();

        return services;
    }

    /// <summary>
    /// Registers the consumer of the cancel-order command for a host that opts into it.
    /// </summary>
    public static IServiceCollection AddCancelOrderConsumer(this IServiceCollection services)
    {
        services.AddScoped<CancelOrderConsumer>();

        return services;
    }
}

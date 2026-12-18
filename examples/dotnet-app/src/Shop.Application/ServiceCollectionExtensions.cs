using Microsoft.Extensions.DependencyInjection;
using Shop.Application.Orders;
using Shop.Application.Payments;

namespace Shop.Application;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers the feature services, nothing else.
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<OrderService>();
        services.AddScoped<PaymentService>();

        return services;
    }
}

using Microsoft.Extensions.DependencyInjection;
using Shop.Application.Orders;

namespace Shop.Application;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers the feature services.
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        return services.AddScoped<OrderService>();
    }
}

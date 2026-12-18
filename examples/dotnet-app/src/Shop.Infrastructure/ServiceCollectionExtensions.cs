using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shop.Application;
using Shop.Application.Orders;
using Shop.Infrastructure.Repositories;

namespace Shop.Infrastructure;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers the repositories and the Application services, so a host needs this one call.
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddSingleton<IOrderRepository, OrderRepository>();

        return services.AddApplication();
    }
}

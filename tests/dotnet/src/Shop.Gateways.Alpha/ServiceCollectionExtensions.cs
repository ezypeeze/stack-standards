using Microsoft.Extensions.DependencyInjection;
using Shop.Application.Payments;

namespace Shop.Gateways.Alpha;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers the Alpha payment gateway as one of the IPaymentGateway implementations.
    /// </summary>
    public static IServiceCollection AddAlphaGateway(this IServiceCollection services)
    {
        // Typed client on the concrete type: AddHttpClient<IPaymentGateway, ...> names the client after
        // the interface, so every gateway would share one HttpClient configuration.
        services.AddHttpClient<AlphaPaymentGateway>();
        services.AddTransient<IPaymentGateway>(sp => sp.GetRequiredService<AlphaPaymentGateway>());

        return services;
    }
}

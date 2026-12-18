using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Shop.Application.Payments;

namespace Shop.Gateways.Alpha;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers the Alpha payment gateway as one of the IPaymentGateway implementations.
    /// </summary>
    public static IServiceCollection AddAlphaGateway(this IServiceCollection services)
    {
        services.AddOptionsWithValidateOnStart<AlphaOptions>()
            .BindConfiguration(AlphaOptions.SectionName)
            .ValidateDataAnnotations();

        // Typed client on the concrete type: AddHttpClient<IPaymentGateway, ...> names the client after
        // the interface, so every gateway would share one HttpClient configuration.
        services.AddHttpClient<AlphaPaymentGateway>((provider, client) =>
            {
                client.BaseAddress = provider.GetRequiredService<IOptions<AlphaOptions>>().Value.BaseAddress;
            })
            .AddStandardResilienceHandler();
        services.AddTransient<IPaymentGateway>(provider => provider.GetRequiredService<AlphaPaymentGateway>());

        return services;
    }
}

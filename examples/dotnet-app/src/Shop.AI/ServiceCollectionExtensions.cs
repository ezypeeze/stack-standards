using Microsoft.Extensions.DependencyInjection;

namespace Shop.AI;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers the AI agents.
    /// </summary>
    public static IServiceCollection AddShopAI(this IServiceCollection services)
    {
        return services;
    }
}

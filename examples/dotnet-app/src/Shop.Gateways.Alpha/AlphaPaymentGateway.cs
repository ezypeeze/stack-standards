using Shop.Application.Payments;
using Shop.Domain.Enums;
using System.Net.Http.Json;

namespace Shop.Gateways.Alpha;

// The provider's API is a placeholder; the base address comes from AlphaOptions.
internal sealed class AlphaPaymentGateway(HttpClient httpClient) : IPaymentGateway
{
    private static readonly Uri s_charges = new("charges", UriKind.Relative);

    private readonly HttpClient _httpClient = httpClient;

    public PaymentProvider Provider => PaymentProvider.Alpha;

    /// <inheritdoc />
    public async Task<GatewayChargeResult> ChargeAsync(GatewayChargeData data, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.PostAsJsonAsync(s_charges, data, cancellationToken);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<GatewayChargeResult>(cancellationToken)
            ?? throw new InvalidOperationException("The provider returned an empty charge.");
    }
}

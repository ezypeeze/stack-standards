using Shop.Domain.Enums;

namespace Shop.Application.Payments;

public interface IPaymentGateway
{
    /// <summary>
    /// The provider this gateway talks to; the service picks the gateway by it.
    /// </summary>
    PaymentProvider Provider { get; }

    /// <summary>
    /// Charges the amount and returns the provider's reference; throws when the provider refuses the charge.
    /// </summary>
    Task<GatewayChargeResult> ChargeAsync(GatewayChargeData data, CancellationToken cancellationToken);
}

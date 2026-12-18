using Shop.Application.Common;

namespace Shop.Application.Payments;

// Several providers behind one port: every gateway the host added, picked by its Provider.
public sealed class PaymentService(IEnumerable<IPaymentGateway> gateways)
{
    private readonly IEnumerable<IPaymentGateway> _gateways = gateways;

    public async Task<ChargeResult> ChargeAsync(ChargeData data, CancellationToken cancellationToken)
    {
        var gateway = _gateways.FirstOrDefault(candidate => candidate.Provider == data.Provider)
            ?? throw new BusinessException("payments.provider-unavailable");

        var result = await gateway.ChargeAsync(new GatewayChargeData { Amount = data.Amount, Currency = data.Currency }, cancellationToken);

        return new ChargeResult { ExternalId = result.ExternalId };
    }
}

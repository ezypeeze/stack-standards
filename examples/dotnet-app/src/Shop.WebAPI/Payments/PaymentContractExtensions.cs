using Shop.Application.Payments;

namespace Shop.WebAPI.Payments;

public static class PaymentContractExtensions
{
    public static ChargeData ToData(this ChargeRequest source)
    {
        return new ChargeData { Provider = source.Provider, Amount = source.Amount, Currency = source.Currency };
    }

    public static ChargeResponse ToResponse(this ChargeResult source)
    {
        return new ChargeResponse { ExternalId = source.ExternalId };
    }
}

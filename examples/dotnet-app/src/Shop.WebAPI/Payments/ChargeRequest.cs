using Shop.Domain.Enums;

namespace Shop.WebAPI.Payments;

public sealed record ChargeRequest
{
    public required PaymentProvider Provider { get; init; }

    public required decimal Amount { get; init; }

    public required string Currency { get; init; }
}

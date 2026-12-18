using Shop.Domain.Enums;

namespace Shop.Application.Payments;

public sealed record ChargeData
{
    public required PaymentProvider Provider { get; init; }

    public required decimal Amount { get; init; }

    public required string Currency { get; init; }
}

namespace Shop.Application.Payments;

public sealed record GatewayChargeData
{
    public required decimal Amount { get; init; }

    public required string Currency { get; init; }
}

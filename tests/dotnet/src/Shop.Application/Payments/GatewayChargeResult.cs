namespace Shop.Application.Payments;

public sealed record GatewayChargeResult
{
    public required string ExternalId { get; init; }
}

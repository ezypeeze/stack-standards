namespace Shop.Application.Payments;

public sealed record ChargeResult
{
    public required string ExternalId { get; init; }
}

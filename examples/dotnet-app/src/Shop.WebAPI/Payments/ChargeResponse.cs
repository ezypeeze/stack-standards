namespace Shop.WebAPI.Payments;

public sealed record ChargeResponse
{
    public required string ExternalId { get; init; }
}

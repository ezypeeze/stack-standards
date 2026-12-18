using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using Shop.Application.Payments;

namespace Shop.WebAPI.Payments;

public static class PaymentEndpoints
{
    /// <summary>
    /// Maps the payment endpoints under /payments.
    /// </summary>
    public static IEndpointRouteBuilder MapPaymentEndpoints(this IEndpointRouteBuilder source)
    {
        source.MapGroup("/payments").WithTags("Payments").MapPost("/", ChargeAsync);

        return source;
    }

    /// <summary>
    /// Charges an amount through the chosen provider.
    /// </summary>
    private static async Task<Ok<ChargeResponse>> ChargeAsync(
        ChargeRequest request,
        IValidator<ChargeRequest> validator,
        PaymentService payments,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        var result = await payments.ChargeAsync(request.ToData(), cancellationToken);

        return TypedResults.Ok(result.ToResponse());
    }
}

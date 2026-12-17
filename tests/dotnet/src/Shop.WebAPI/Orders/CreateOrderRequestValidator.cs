using FluentValidation;

namespace Shop.WebAPI.Orders;

public sealed class CreateOrderRequestValidator : AbstractValidator<CreateOrderRequest>
{
    public CreateOrderRequestValidator()
    {
        RuleFor(request => request.CustomerId).NotEmpty().MaximumLength(64);
    }
}

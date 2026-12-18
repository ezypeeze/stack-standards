using FluentValidation;

namespace Shop.WebAPI.Orders;

public sealed class CreateOrderRequestValidator : AbstractValidator<CreateOrderRequest>
{
    public CreateOrderRequestValidator()
    {
        RuleFor(request => request.CustomerId).NotEmpty().MaximumLength(64);
        RuleFor(request => request.Lines).NotEmpty();
        RuleForEach(request => request.Lines).ChildRules(line =>
        {
            line.RuleFor(item => item.ProductId).NotEmpty().MaximumLength(64);
            line.RuleFor(item => item.Quantity).InclusiveBetween(1, 100);
        });
    }
}

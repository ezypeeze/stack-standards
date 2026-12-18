using FluentValidation;

namespace Shop.WebAPI.Payments;

public sealed class ChargeRequestValidator : AbstractValidator<ChargeRequest>
{
    public ChargeRequestValidator()
    {
        RuleFor(request => request.Provider).IsInEnum();
        RuleFor(request => request.Amount).GreaterThan(0);
        RuleFor(request => request.Currency).NotEmpty().Length(3);
    }
}

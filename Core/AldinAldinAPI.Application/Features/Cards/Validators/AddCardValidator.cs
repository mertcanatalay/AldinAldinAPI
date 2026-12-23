using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.Features.Cards.Commands;
using FluentValidation;

namespace AldinAldinAPI.Application.Features.Cards.Validators;

public class AddCardValidator : AbstractValidator<AddCardCommand>
{
    public AddCardValidator()
    {
        RuleFor(x => x.Holder).NotEmpty().WithMessage("Kart sahibi zorunludur.").MaximumLength(100);
        RuleFor(x => x.Number).NotEmpty().WithMessage("Kart numarası zorunludur.")
            .Must(ValidationRules.IsLuhnValid).WithMessage("Kart numarası geçersiz.");
        RuleFor(x => x.Expiry).NotEmpty().WithMessage("Son kullanma tarihi zorunludur.")
            .Must(ValidationRules.IsValidExpiry).WithMessage("Son kullanma tarihi geçersiz veya geçmiş (AA/YY).");
        RuleFor(x => x.Cvc).NotEmpty().WithMessage("CVC zorunludur.")
            .Matches(@"^\d{3,4}$").WithMessage("CVC 3 veya 4 haneli olmalıdır.");
    }
}

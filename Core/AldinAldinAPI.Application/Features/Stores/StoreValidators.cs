using AldinAldinAPI.Application.Common;
using FluentValidation;

namespace AldinAldinAPI.Application.Features.Stores;

public class UpdateMyStoreValidator : AbstractValidator<UpdateMyStoreCommand>
{
    public UpdateMyStoreValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("Mağaza adı zorunludur.").MaximumLength(100);
        RuleFor(x => x.City).NotEmpty().WithMessage("İl zorunludur.").MaximumLength(50);
        RuleFor(x => x.Description).MaximumLength(1000);
        RuleFor(x => x.ResponseTime).MaximumLength(50);
        RuleFor(x => x.Iban).TurkishIban();
    }
}

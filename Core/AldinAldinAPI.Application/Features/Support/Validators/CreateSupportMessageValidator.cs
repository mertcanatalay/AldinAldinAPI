using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.Features.Support.Commands;
using FluentValidation;

namespace AldinAldinAPI.Application.Features.Support.Validators;

public class CreateSupportMessageValidator : AbstractValidator<CreateSupportMessageCommand>
{
    public CreateSupportMessageValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("Ad soyad zorunludur.").MaximumLength(100);
        RuleFor(x => x.Email).ValidEmail();
        RuleFor(x => x.Topic).NotEmpty().WithMessage("Konu zorunludur.").MaximumLength(100);
        RuleFor(x => x.Message).NotEmpty().WithMessage("Mesaj zorunludur.")
            .MinimumLength(10).WithMessage("Mesaj en az 10 karakter olmalıdır.").MaximumLength(2000);
        RuleFor(x => x.OrderNo).MaximumLength(30);
    }
}

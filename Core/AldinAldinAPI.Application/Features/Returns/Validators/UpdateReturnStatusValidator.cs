using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.Features.Returns.Commands;
using FluentValidation;

namespace AldinAldinAPI.Application.Features.Returns.Validators;

public class UpdateReturnStatusValidator : AbstractValidator<UpdateReturnStatusCommand>
{
    public UpdateReturnStatusValidator()
    {
        RuleFor(x => x.Status).Must(EnumText.IsReturnStatus).WithMessage("Geçersiz iade durumu.");
        RuleFor(x => x.SellerNote).MaximumLength(1000);
    }
}

using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.Features.Auth.Commands;
using AldinAldinAPI.Application.Repositories;
using FluentValidation;

namespace AldinAldinAPI.Application.Features.Auth.Validators;

public class ResetPasswordValidator : AbstractValidator<ResetPasswordCommand>
{
    public ResetPasswordValidator()
    {
        RuleFor(x => x.Email).ValidEmail();
        RuleFor(x => x.Code).NotEmpty().WithMessage("Doğrulama kodu zorunludur.").MaximumLength(20);
        RuleFor(x => x.Password).StrongPassword();
    }
}

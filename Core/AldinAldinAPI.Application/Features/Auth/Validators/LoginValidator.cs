using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.Features.Auth.Commands;
using AldinAldinAPI.Application.Repositories;
using FluentValidation;

namespace AldinAldinAPI.Application.Features.Auth.Validators;

public class LoginValidator : AbstractValidator<LoginCommand>
{
    public LoginValidator()
    {
        RuleFor(x => x.Email).ValidEmail();
        RuleFor(x => x.Password).NotEmpty().WithMessage("Şifre zorunludur.");
    }
}

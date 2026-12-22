using AldinAldinAPI.Application.Common;
using FluentValidation;

using AldinAldinAPI.Application.Features.Auth.Commands;

namespace AldinAldinAPI.Application.Features.Auth;

public class LoginValidator : AbstractValidator<LoginCommand>
{
    public LoginValidator()
    {
        RuleFor(x => x.Email).ValidEmail();
        RuleFor(x => x.Password).NotEmpty().WithMessage("Şifre zorunludur.");
    }
}

public class RegisterValidator : AbstractValidator<RegisterCommand>
{
    public RegisterValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().WithMessage("Ad zorunludur.").MaximumLength(50);
        RuleFor(x => x.LastName).NotEmpty().WithMessage("Soyad zorunludur.").MaximumLength(50);
        RuleFor(x => x.Email).ValidEmail();
        RuleFor(x => x.Phone).NotEmpty().WithMessage("Telefon zorunludur.").TurkishPhone();
        RuleFor(x => x.Password).StrongPassword();
        RuleFor(x => x.Password2).Equal(x => x.Password).WithMessage("Şifreler eşleşmiyor.")
            .When(x => x.Password2 is not null);
        RuleFor(x => x.Role).Must(r => r is not null && (r.Equals("buyer", StringComparison.OrdinalIgnoreCase)
                                                        || r.Equals("seller", StringComparison.OrdinalIgnoreCase)))
            .WithMessage("Geçersiz hesap tipi.");

        When(x => string.Equals(x.Role, "seller", StringComparison.OrdinalIgnoreCase), () =>
        {
            RuleFor(x => x.StoreName).NotEmpty().WithMessage("Mağaza adı zorunludur.").MaximumLength(100);
            RuleFor(x => x.City).NotEmpty().WithMessage("İl zorunludur.").MaximumLength(50);
            RuleFor(x => x.StoreDescription).MaximumLength(1000);
            RuleFor(x => x.TaxNo).Matches(@"^\d{10,11}$").WithMessage("Vergi / TC kimlik no 10 veya 11 haneli olmalıdır.")
                .When(x => !string.IsNullOrWhiteSpace(x.TaxNo));
        });
    }
}

public class RefreshTokenValidator : AbstractValidator<RefreshTokenCommand>
{
    public RefreshTokenValidator() => RuleFor(x => x.RefreshToken).NotEmpty();
}

public class ForgotPasswordValidator : AbstractValidator<ForgotPasswordCommand>
{
    public ForgotPasswordValidator() => RuleFor(x => x.Email).ValidEmail();
}

public class VerifyResetCodeValidator : AbstractValidator<VerifyResetCodeCommand>
{
    public VerifyResetCodeValidator()
    {
        RuleFor(x => x.Email).ValidEmail();
        RuleFor(x => x.Code).NotEmpty().WithMessage("Doğrulama kodu zorunludur.").MaximumLength(20);
    }
}

public class ResetPasswordValidator : AbstractValidator<ResetPasswordCommand>
{
    public ResetPasswordValidator()
    {
        RuleFor(x => x.Email).ValidEmail();
        RuleFor(x => x.Code).NotEmpty().WithMessage("Doğrulama kodu zorunludur.").MaximumLength(20);
        RuleFor(x => x.Password).StrongPassword();
    }
}

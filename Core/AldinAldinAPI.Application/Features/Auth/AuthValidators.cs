using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.Repositories;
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
    public RegisterValidator(ICityReadRepository cities, IDistrictReadRepository districts, ICategoryReadRepository categories)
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
            RuleFor(x => x.City).NotEmpty().WithMessage("İl zorunludur.").ExistingCity(cities);
            RuleFor(x => x.District).ExistingDistrict(x => x.City, districts);
            RuleFor(x => x.StoreDescription).MaximumLength(1000);
            RuleFor(x => x.StoreType).NotEmpty().WithMessage("Mağaza türü zorunludur.").ValidStoreType(categories);
            RuleFor(x => x.Website).MaximumLength(200);
            RuleFor(x => x.CompanyType).Must(t => t is null or "Şahıs" or "Limited" or "Anonim").WithMessage("Geçersiz şirket türü.");
            RuleFor(x => x.CompanyTitle).MaximumLength(200);
            RuleFor(x => x.TaxOffice).MaximumLength(100);
            RuleFor(x => x.TaxNo).Matches(@"^\d{10,11}$").WithMessage("Vergi / TC kimlik no 10 veya 11 haneli olmalıdır.")
                .When(x => !string.IsNullOrWhiteSpace(x.TaxNo));
            RuleFor(x => x.Mersis).Matches(@"^\d{16}$").WithMessage("MERSİS no 16 haneli olmalıdır.")
                .When(x => !string.IsNullOrWhiteSpace(x.Mersis));
            RuleFor(x => x.CompanyAddress).MaximumLength(500);
            RuleFor(x => x.PostalCode).Matches(@"^\d{5}$").WithMessage("Posta kodu 5 haneli olmalıdır.")
                .When(x => !string.IsNullOrWhiteSpace(x.PostalCode));
            RuleFor(x => x.Iban).TurkishIban();
            RuleFor(x => x.AccountHolder).MaximumLength(200);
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

using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.Features.Addresses.Commands;
using AldinAldinAPI.Application.Repositories;
using FluentValidation;

namespace AldinAldinAPI.Application.Features.Addresses.Validators;

public class SaveAddressValidator : AbstractValidator<SaveAddressCommand>
{
    public SaveAddressValidator(ICityReadRepository cities, IDistrictReadRepository districts)
    {
        RuleFor(x => x.Type).Must(EnumText.IsAddressType).WithMessage("Geçersiz adres tipi.");
        RuleFor(x => x.Title).NotEmpty().WithMessage("Adres başlığı zorunludur.").MaximumLength(50);
        RuleFor(x => x.FullName).NotEmpty().WithMessage("Ad soyad zorunludur.").MaximumLength(100);
        RuleFor(x => x.Phone).NotEmpty().WithMessage("Telefon zorunludur.").TurkishPhone();
        RuleFor(x => x.City).NotEmpty().WithMessage("İl zorunludur.").ExistingCity(cities);
        RuleFor(x => x.District).NotEmpty().WithMessage("İlçe zorunludur.").ExistingDistrict(x => x.City, districts);
        RuleFor(x => x.PostalCode).Matches(@"^\d{5}$").WithMessage("Posta kodu 5 haneli olmalıdır.")
            .When(x => !string.IsNullOrWhiteSpace(x.PostalCode));
        RuleFor(x => x.Line).NotEmpty().WithMessage("Açık adres zorunludur.")
            .MinimumLength(10).WithMessage("Açık adres en az 10 karakter olmalıdır.").MaximumLength(500);
    }
}

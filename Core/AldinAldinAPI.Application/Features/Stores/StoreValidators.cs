using AldinAldinAPI.Application.Abstractions.Storage;
using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.Features.Stores.Commands;
using AldinAldinAPI.Application.Repositories;
using FluentValidation;

namespace AldinAldinAPI.Application.Features.Stores;

public class UpdateMyStoreValidator : AbstractValidator<UpdateMyStoreCommand>
{
    public UpdateMyStoreValidator(ICityReadRepository cities, IDistrictReadRepository districts, ICategoryReadRepository categories)
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("Mağaza adı zorunludur.").MaximumLength(100);
        RuleFor(x => x.City).NotEmpty().WithMessage("İl zorunludur.").ExistingCity(cities);
        RuleFor(x => x.Description).MaximumLength(1000);
        RuleFor(x => x.StoreType).NotEmpty().WithMessage("Mağaza türü zorunludur.").ValidStoreType(categories);
        RuleFor(x => x.Website).MaximumLength(200);
        RuleFor(x => x.ResponseTime).MaximumLength(50);

        RuleFor(x => x.CompanyType).Must(t => string.IsNullOrWhiteSpace(t) || t is "Şahıs" or "Limited" or "Anonim")
            .WithMessage("Geçersiz şirket türü.");
        RuleFor(x => x.CompanyTitle).MaximumLength(200);
        RuleFor(x => x.TaxOffice).MaximumLength(100);
        RuleFor(x => x.TaxNumber).Matches(@"^\d{10,11}$").WithMessage("Vergi / TC kimlik no 10 veya 11 haneli olmalıdır.")
            .When(x => !string.IsNullOrWhiteSpace(x.TaxNumber));
        RuleFor(x => x.MersisNo).Matches(@"^\d{16}$").WithMessage("MERSİS no 16 haneli olmalıdır.")
            .When(x => !string.IsNullOrWhiteSpace(x.MersisNo));
        RuleFor(x => x.CompanyAddress).MaximumLength(500);
        RuleFor(x => x.CompanyDistrict).ExistingDistrict(x => x.City, districts);
        RuleFor(x => x.CompanyPostalCode).Matches(@"^\d{5}$").WithMessage("Posta kodu 5 haneli olmalıdır.")
            .When(x => !string.IsNullOrWhiteSpace(x.CompanyPostalCode));

        RuleFor(x => x.Iban).TurkishIban();
        RuleFor(x => x.AccountHolder).MaximumLength(200);
    }
}

public class UpdateMyStoreLogoValidator : AbstractValidator<UpdateMyStoreLogoCommand>
{
    // Sadece kendi depomuza yüklenmiş mağaza görselleri kabul edilir
    public UpdateMyStoreLogoValidator(IFileStorage storage) =>
        RuleFor(x => x.LogoUrl)
            .Must(u => string.IsNullOrWhiteSpace(u) || storage.IsOwnUrl(u, "stores"))
            .WithMessage("Logo önce yüklenmelidir.");
}

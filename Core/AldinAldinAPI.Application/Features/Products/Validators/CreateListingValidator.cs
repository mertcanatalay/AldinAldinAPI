using AldinAldinAPI.Application.Abstractions.Storage;
using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.Features.Products.Commands;
using FluentValidation;

namespace AldinAldinAPI.Application.Features.Products.Validators;

public class CreateListingValidator : AbstractValidator<CreateListingCommand>
{
    public CreateListingValidator()
    {
        RuleFor(x => x.ProductId).NotEmpty().WithMessage("Ürün seçilmelidir.");
        RuleFor(x => x.Sku).NotEmpty().WithMessage("Stok kodu (SKU) zorunludur.").MaximumLength(50);
        RuleFor(x => x.Price).GreaterThan(0).WithMessage("Fiyat 0'dan büyük olmalıdır.");
        RuleFor(x => x.OldPrice).GreaterThan(x => x.Price).WithMessage("Eski fiyat, satış fiyatından büyük olmalıdır.")
            .When(x => x.OldPrice is not null);
        RuleFor(x => x.Stock).GreaterThanOrEqualTo(0).WithMessage("Stok negatif olamaz.");
        RuleFor(x => x.Status).Must(s => s is null || SaveProductValidator.Statuses.Contains(s)).WithMessage("Geçersiz ürün durumu.");
    }
}

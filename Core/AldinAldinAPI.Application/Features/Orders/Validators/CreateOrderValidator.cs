using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.Features.Orders.Commands;
using FluentValidation;

namespace AldinAldinAPI.Application.Features.Orders.Validators;

public class CreateOrderValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderValidator()
    {
        RuleFor(x => x.AddressId).NotEmpty().WithMessage("Teslimat adresi seçin.");
        RuleFor(x => x.Shipping).Must(s => s is "standard" or "sameDay").WithMessage("Geçersiz kargo seçeneği.");
        RuleFor(x => x.Items).NotEmpty().WithMessage("Sepetiniz boş.");
        RuleForEach(x => x.Items).ChildRules(i =>
        {
            i.RuleFor(x => x).Must(x => x.ListingId is not null || x.ProductId is not null).WithMessage("Ürün seçilmelidir.");
            i.RuleFor(x => x.Quantity).InclusiveBetween(1, 99).WithMessage("Adet 1 ile 99 arasında olmalıdır.");
            i.RuleFor(x => x.Color).MaximumLength(50);
        });
    }
}

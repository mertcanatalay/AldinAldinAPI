using AldinAldinAPI.Application.Features.Cart.Commands;
using FluentValidation;

namespace AldinAldinAPI.Application.Features.Cart.Validators;

public class AddCartItemValidator : AbstractValidator<AddCartItemCommand>
{
    public AddCartItemValidator()
    {
        RuleFor(x => x).Must(x => x.ListingId is not null || x.ProductId is not null).WithMessage("Ürün seçilmelidir.");
        RuleFor(x => x.Quantity).InclusiveBetween(1, CartRules.MaxQuantity).WithMessage($"Adet 1 ile {CartRules.MaxQuantity} arasında olmalıdır.");
        RuleFor(x => x.Color).MaximumLength(50);
    }
}

using AldinAldinAPI.Application.Features.Cart.Commands;
using FluentValidation;

namespace AldinAldinAPI.Application.Features.Cart;

internal static class CartRules
{
    public const int MaxQuantity = 99;
}

public class AddCartItemValidator : AbstractValidator<AddCartItemCommand>
{
    public AddCartItemValidator()
    {
        RuleFor(x => x).Must(x => x.ListingId is not null || x.ProductId is not null).WithMessage("Ürün seçilmelidir.");
        RuleFor(x => x.Quantity).InclusiveBetween(1, CartRules.MaxQuantity).WithMessage($"Adet 1 ile {CartRules.MaxQuantity} arasında olmalıdır.");
        RuleFor(x => x.Color).MaximumLength(50);
    }
}

public class UpdateCartItemValidator : AbstractValidator<UpdateCartItemCommand>
{
    public UpdateCartItemValidator()
    {
        RuleFor(x => x).Must(x => x.ListingId is not null || x.ProductId is not null).WithMessage("Ürün seçilmelidir.");
        RuleFor(x => x.Quantity).InclusiveBetween(0, CartRules.MaxQuantity).WithMessage($"Adet 0 ile {CartRules.MaxQuantity} arasında olmalıdır.");
        RuleFor(x => x.Color).MaximumLength(50);
    }
}

public class MergeCartValidator : AbstractValidator<MergeCartCommand>
{
    public MergeCartValidator()
    {
        RuleFor(x => x.Items).NotNull().Must(i => i.Count <= 100).WithMessage("Sepette en fazla 100 satır olabilir.");
        RuleForEach(x => x.Items).ChildRules(i =>
        {
            i.RuleFor(x => x).Must(x => x.ListingId is not null || x.ProductId is not null).WithMessage("Ürün seçilmelidir.");
            i.RuleFor(x => x.Quantity).InclusiveBetween(1, CartRules.MaxQuantity);
            i.RuleFor(x => x.Color).MaximumLength(50);
        });
    }
}

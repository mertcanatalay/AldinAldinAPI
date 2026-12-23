using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.Features.Returns.Commands;
using FluentValidation;

namespace AldinAldinAPI.Application.Features.Returns.Validators;

public class CreateReturnValidator : AbstractValidator<CreateReturnCommand>
{
    public CreateReturnValidator()
    {
        RuleFor(x => x.OrderNo).NotEmpty().WithMessage("Sipariş no zorunludur.").MaximumLength(30);
        RuleFor(x => x.ProductId).NotEmpty().WithMessage("İade edilecek ürünü seçin.");
        RuleFor(x => x.Reason).Must(EnumText.IsReturnReason).WithMessage("Geçersiz iade nedeni.");
        RuleFor(x => x.Note).MaximumLength(1000);
    }
}

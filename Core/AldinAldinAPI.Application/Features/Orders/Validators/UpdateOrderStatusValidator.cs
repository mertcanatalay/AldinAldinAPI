using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.Features.Orders.Commands;
using FluentValidation;

namespace AldinAldinAPI.Application.Features.Orders.Validators;

public class UpdateOrderStatusValidator : AbstractValidator<UpdateOrderStatusCommand>
{
    public UpdateOrderStatusValidator()
    {
        RuleFor(x => x.Status).Must(EnumText.IsOrderStatus).WithMessage("Geçersiz sipariş durumu.");
        RuleFor(x => x.CargoCompany).MaximumLength(50);
        RuleFor(x => x.TrackingNo).MaximumLength(50);
    }
}

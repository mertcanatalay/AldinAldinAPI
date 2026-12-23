using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.Features.Orders.Commands;
using FluentValidation;

namespace AldinAldinAPI.Application.Features.Orders.Validators;

public class CancelOrderValidator : AbstractValidator<CancelOrderCommand>
{
    public CancelOrderValidator() => RuleFor(x => x.OrderNo).NotEmpty().MaximumLength(30);
}

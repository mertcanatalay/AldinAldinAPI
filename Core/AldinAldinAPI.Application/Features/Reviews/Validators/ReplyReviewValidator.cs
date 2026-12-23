using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.Features.Reviews.Commands;
using FluentValidation;

namespace AldinAldinAPI.Application.Features.Reviews.Validators;

public class ReplyReviewValidator : AbstractValidator<ReplyReviewCommand>
{
    public ReplyReviewValidator() =>
        RuleFor(x => x.Reply).NotEmpty().WithMessage("Yanıt boş olamaz.").MaximumLength(1000);
}

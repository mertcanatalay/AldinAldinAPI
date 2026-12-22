using AldinAldinAPI.Application.Common;
using FluentValidation;

namespace AldinAldinAPI.Application.Features.Reviews;

public class CreateReviewValidator : AbstractValidator<CreateReviewCommand>
{
    public CreateReviewValidator()
    {
        RuleFor(x => x.Rating).InclusiveBetween(1, 5).WithMessage("Puan 1 ile 5 arasında olmalıdır.");
        RuleFor(x => x.Comment).NotEmpty().WithMessage("Yorum zorunludur.")
            .MinimumLength(10).WithMessage("Yorum en az 10 karakter olmalıdır.").MaximumLength(1000);
    }
}

public class ReplyReviewValidator : AbstractValidator<ReplyReviewCommand>
{
    public ReplyReviewValidator() =>
        RuleFor(x => x.Reply).NotEmpty().WithMessage("Yanıt boş olamaz.").MaximumLength(1000);
}

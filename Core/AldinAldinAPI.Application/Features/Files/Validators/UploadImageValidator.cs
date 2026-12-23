using AldinAldinAPI.Application.Features.Files.Commands;
using FluentValidation;

namespace AldinAldinAPI.Application.Features.Files.Validators;

public class UploadImageValidator : AbstractValidator<UploadImageCommand>
{
    public UploadImageValidator()
    {
        RuleFor(x => x.Length).GreaterThan(0).WithMessage("Dosya boş.")
            .LessThanOrEqualTo(ImageRules.MaxBytes).WithMessage("Fotoğraf en fazla 5 MB olabilir.");
        RuleFor(x => x.Folder).Must(f => ImageRules.Folders.Contains(f)).WithMessage("Geçersiz klasör.");
    }
}

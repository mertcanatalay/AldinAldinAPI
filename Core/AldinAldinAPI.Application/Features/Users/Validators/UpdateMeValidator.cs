using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.Features.Users.Commands;
using FluentValidation;

namespace AldinAldinAPI.Application.Features.Users.Validators;

// Null gelen alanlar değiştirilmez; gönderilenler boş olamaz
public class UpdateMeValidator : AbstractValidator<UpdateMeCommand>
{
    public UpdateMeValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().WithMessage("Ad boş olamaz.").MaximumLength(50).When(x => x.FirstName is not null);
        RuleFor(x => x.LastName).NotEmpty().WithMessage("Soyad boş olamaz.").MaximumLength(50).When(x => x.LastName is not null);
        RuleFor(x => x.Phone).TurkishPhone().When(x => !string.IsNullOrWhiteSpace(x.Phone));
    }
}

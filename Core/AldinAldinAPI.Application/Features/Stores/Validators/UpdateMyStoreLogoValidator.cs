using AldinAldinAPI.Application.Abstractions.Storage;
using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.Features.Stores.Commands;
using AldinAldinAPI.Application.Repositories;
using FluentValidation;

namespace AldinAldinAPI.Application.Features.Stores.Validators;

public class UpdateMyStoreLogoValidator : AbstractValidator<UpdateMyStoreLogoCommand>
{
    // Sadece kendi depomuza yüklenmiş mağaza görselleri kabul edilir
    public UpdateMyStoreLogoValidator(IFileStorage storage) =>
        RuleFor(x => x.LogoUrl)
            .Must(u => string.IsNullOrWhiteSpace(u) || storage.IsOwnUrl(u, "stores"))
            .WithMessage("Logo önce yüklenmelidir.");
}

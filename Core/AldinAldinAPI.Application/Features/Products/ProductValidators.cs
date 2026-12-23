using AldinAldinAPI.Application.Abstractions.Storage;
using AldinAldinAPI.Application.Common;
using FluentValidation;

namespace AldinAldinAPI.Application.Features.Products;

public class SaveProductValidator : AbstractValidator<SaveProductCommand>
{
    private static readonly string[] Statuses = ["Taslak", "Yayında", "Arşivlendi", "Kritik Stok", "Tükeniyor"];

    public SaveProductValidator(IFileStorage storage)
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("Ürün adı zorunludur.").MaximumLength(200);
        RuleFor(x => x.Sku).NotEmpty().WithMessage("Stok kodu (SKU) zorunludur.").MaximumLength(50);
        RuleFor(x => x.Brand).NotEmpty().WithMessage("Marka zorunludur.").MaximumLength(100);
        RuleFor(x => x.Category).NotEmpty().WithMessage("Kategori zorunludur.");
        RuleFor(x => x.SubCategory).NotEmpty().WithMessage("Alt kategori zorunludur.");
        RuleFor(x => x.Description).NotEmpty().WithMessage("Açıklama zorunludur.").MaximumLength(5000);
        RuleFor(x => x.Price).GreaterThan(0).WithMessage("Fiyat 0'dan büyük olmalıdır.");
        RuleFor(x => x.OldPrice).GreaterThan(x => x.Price).WithMessage("Eski fiyat, satış fiyatından büyük olmalıdır.")
            .When(x => x.OldPrice is not null);
        RuleFor(x => x.Stock).GreaterThanOrEqualTo(0).WithMessage("Stok negatif olamaz.");
        // Görsel ya POST /files ile bizim depoya yüklenmiş olmalı ya da UI'daki hazır görsellerden biri (/images/...)
        RuleFor(x => x.Image).MaximumLength(500)
            .Must(i => string.IsNullOrWhiteSpace(i) || storage.IsOwnUrl(i, "products") || i.StartsWith("/images/"))
            .WithMessage("Ürün görseli önce yüklenmelidir.");
        RuleFor(x => x.Status).Must(s => s is null || Statuses.Contains(s)).WithMessage("Geçersiz ürün durumu.");

        RuleForEach(x => x.Colors).ChildRules(c =>
        {
            c.RuleFor(x => x.Name).NotEmpty().WithMessage("Renk adı zorunludur.").MaximumLength(50);
            c.RuleFor(x => x.Hex).Matches("^#([0-9a-fA-F]{3}|[0-9a-fA-F]{6})$").WithMessage("Renk kodu #RRGGBB formatında olmalıdır.");
        });
        RuleForEach(x => x.Specs).ChildRules(s =>
        {
            s.RuleFor(x => x.Label).NotEmpty().WithMessage("Özellik adı zorunludur.").MaximumLength(100);
            s.RuleFor(x => x.Value).NotEmpty().WithMessage("Özellik değeri zorunludur.").MaximumLength(500);
        });
    }
}

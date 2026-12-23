using AldinAldinAPI.Application.Abstractions.Storage;
using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.Features.Products.Commands;
using FluentValidation;

namespace AldinAldinAPI.Application.Features.Products;

public class SaveProductValidator : AbstractValidator<SaveProductCommand>
{
    internal static readonly string[] Statuses = ["Taslak", "Yayında", "Arşivlendi", "Kritik Stok", "Tükeniyor"];

    public SaveProductValidator(IFileStorage storage)
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("Ürün adı zorunludur.").MaximumLength(200);
        RuleFor(x => x.Sku).NotEmpty().WithMessage("Stok kodu (SKU) zorunludur.").MaximumLength(50);
        RuleFor(x => x.Barcode).Matches("^[0-9A-Za-z-]{6,50}$").WithMessage("Barkod 6-50 karakter olmalı (rakam, harf, tire).")
            .When(x => !string.IsNullOrWhiteSpace(x.Barcode));
        RuleFor(x => x.WarrantyMonths).InclusiveBetween(0, 120).WithMessage("Garanti süresi 0-120 ay arasında olmalı.")
            .When(x => x.WarrantyMonths is not null);
        RuleFor(x => x.Brand).NotEmpty().WithMessage("Marka zorunludur.").MaximumLength(100);
        RuleFor(x => x.Category).NotEmpty().WithMessage("Kategori zorunludur.");
        RuleFor(x => x.SubCategory).NotEmpty().WithMessage("Alt kategori zorunludur.");
        RuleFor(x => x.Description).NotEmpty().WithMessage("Açıklama zorunludur.").MaximumLength(5000);
        RuleFor(x => x.Price).GreaterThan(0).WithMessage("Fiyat 0'dan büyük olmalıdır.");
        RuleFor(x => x.OldPrice).GreaterThan(x => x.Price).WithMessage("Eski fiyat, satış fiyatından büyük olmalıdır.")
            .When(x => x.OldPrice is not null);
        RuleFor(x => x.Stock).GreaterThanOrEqualTo(0).WithMessage("Stok negatif olamaz.");
        // En fazla 3 görsel; her biri ya bu istekle gelen dosya ("new:i") ya da ürünün mevcut / hazır görseli
        RuleFor(x => x.Images)
            .Must(i => i is null || i.Count <= SaveProductCommand.MaxImages)
            .WithMessage($"En fazla {SaveProductCommand.MaxImages} görsel ekleyebilirsiniz.")
            .Must(i => i is null || i.Distinct().Count() == i.Count).WithMessage("Aynı görsel birden fazla eklenemez.");
        RuleForEach(x => x.Images)
            .Must((cmd, entry) => IsNewImageRef(cmd, entry) || storage.IsOwnUrl(entry, "products") || entry.StartsWith("/images/"))
            .WithMessage("Geçersiz ürün görseli.");
        RuleFor(x => x.NewImages)
            .Must((cmd, files) => files.Count == (cmd.Images ?? []).Count(e => e.StartsWith(SaveProductCommand.NewImagePrefix)))
            .WithMessage("Gönderilen fotoğraflar görsel listesiyle eşleşmiyor.");
        RuleForEach(x => x.NewImages).ChildRules(f =>
            f.RuleFor(x => x.Length).GreaterThan(0).WithMessage("Fotoğraf boş.")
                .LessThanOrEqualTo(ImageFiles.MaxBytes).WithMessage("Her fotoğraf en fazla 5 MB olabilir."));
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

    private static bool IsNewImageRef(SaveProductCommand cmd, string entry) =>
        entry.StartsWith(SaveProductCommand.NewImagePrefix)
        && int.TryParse(entry[SaveProductCommand.NewImagePrefix.Length..], out var i) && i >= 0 && i < cmd.NewImages.Count;
}

public class CreateListingValidator : AbstractValidator<CreateListingCommand>
{
    public CreateListingValidator()
    {
        RuleFor(x => x.ProductId).NotEmpty().WithMessage("Ürün seçilmelidir.");
        RuleFor(x => x.Sku).NotEmpty().WithMessage("Stok kodu (SKU) zorunludur.").MaximumLength(50);
        RuleFor(x => x.Price).GreaterThan(0).WithMessage("Fiyat 0'dan büyük olmalıdır.");
        RuleFor(x => x.OldPrice).GreaterThan(x => x.Price).WithMessage("Eski fiyat, satış fiyatından büyük olmalıdır.")
            .When(x => x.OldPrice is not null);
        RuleFor(x => x.Stock).GreaterThanOrEqualTo(0).WithMessage("Stok negatif olamaz.");
        RuleFor(x => x.Status).Must(s => s is null || SaveProductValidator.Statuses.Contains(s)).WithMessage("Geçersiz ürün durumu.");
    }
}

using AldinAldinAPI.Application.Abstractions.Storage;
using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Exceptions;
using AldinAldinAPI.Application.Mapping;
using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AldinAldinAPI.Application.Features.Products;

// ---- POST /products  &  PUT /products/{id}   (UI ProductFormPage payload'ı)
public record SaveProductCommand(
    string Name, string Sku, string Brand, string Category, string? SubCategory, string Description, decimal Price, decimal? OldPrice,
    int Stock, string? Image, string? Status, bool FreeShipping, bool ShipsToday,
    List<ColorDto>? Colors, List<SpecDto>? Specs) : IRequest<ProductDto>
{
    public Guid? Id { get; init; }      // null -> yeni ürün
}

public class SaveProductHandler(
    IProductReadRepository productRead, IProductWriteRepository productWrite,
    ICategoryReadRepository categoryRead, IBrandReadRepository brandRead, IBrandWriteRepository brandWrite,
    IStoreReadRepository storeRead, ICurrentUserService current, IFileStorage storage) : IRequestHandler<SaveProductCommand, ProductDto>
{
    public async Task<ProductDto> Handle(SaveProductCommand r, CancellationToken ct)
    {
        if (r.Price <= 0) throw new BusinessException("Fiyat 0'dan büyük olmalı.");
        if (r.Stock < 0) throw new BusinessException("Stok negatif olamaz.");
        if (r.OldPrice is not null && r.OldPrice <= r.Price) throw new BusinessException("Eski fiyat, satış fiyatından büyük olmalı.");

        // tracking: true -> ürünle birlikte yüklenen aynı mağaza/kategori nesnesi kullanılır (çift takip hatası olmaz)
        var store = await storeRead.GetByOwnerAsync(current.RequiredUserId, tracking: true, ct: ct);

        if (await productRead.AnyAsync(p => p.Sku == r.Sku && p.Id != r.Id, ct))
            throw new BusinessException($"'{r.Sku}' SKU kodu başka bir üründe kullanılıyor.");

        // ürün her zaman bir alt kategoriye eklenir; ana kategori mağaza türüne uymalı
        var category = await categoryRead.GetWhere(c => c.Name == r.SubCategory && c.Parent != null && c.Parent.Name == r.Category)
                           .Include(c => c.Parent).FirstOrDefaultAsync(ct)
                       ?? throw new BusinessException($"'{r.Category} > {r.SubCategory}' kategorisi bulunamadı.");
        if (!CategoryRules.AllowsCategory(store.StoreType, category.Parent!.Name))
            throw new BusinessException($"Mağaza türünüz '{store.StoreType}' olduğu için yalnızca bu kategorinin alt kategorilerine ürün ekleyebilirsiniz.");

        // marka yoksa oluştur
        var brandName = r.Brand.Trim();
        var brand = await brandRead.GetSingleAsync(b => b.Name.ToLower() == brandName.ToLower(), true, ct);
        if (brand is null)
        {
            brand = new Brand { Name = brandName, Slug = Slug.Unique(brandName) };
            await brandWrite.AddAsync(brand, ct);
        }

        Product product;
        if (r.Id is null)
        {
            product = new Product { StoreId = store.Id, Slug = Slug.Unique(r.Name) };
            await productWrite.AddAsync(product, ct);
        }
        else
        {
            product = await productRead.GetWhere(p => p.Id == r.Id).WithDetails().FirstOrDefaultAsync(ct)
                      ?? throw new NotFoundException("Ürün bulunamadı.");
            if (product.StoreId != store.Id) throw new ForbiddenException("Bu ürün sizin mağazanıza ait değil.");
        }

        product.Name = r.Name.Trim();
        product.Sku = r.Sku.Trim();
        product.Description = r.Description;
        product.Price = r.Price;
        product.OldPrice = r.OldPrice;
        product.Stock = r.Stock;
        product.Status = EnumText.ToProductStatus(r.Status);
        product.FreeShipping = r.FreeShipping;
        product.ShipsToday = r.ShipsToday;
        product.Category = category;
        product.Brand = brand;
        product.Store = store;

        // görsel değiştiyse ana görseli yenile
        var image = string.IsNullOrWhiteSpace(r.Image) ? Mappings.DefaultImage : r.Image.Trim();
        var replacedFiles = new List<string>();
        if (product.Images.FirstOrDefault(i => i.IsMain)?.Url != image)
        {
            foreach (var old in product.Images.ToList())
            {
                if (FileUrls.ToStoragePath(old.Url) is { } path) replacedFiles.Add(path);
                product.Images.Remove(old);
            }
            product.Images.Add(new ProductImage { Url = image, IsMain = true });
        }

        // renk ve özellikleri baştan yaz
        foreach (var c in product.Colors.ToList()) product.Colors.Remove(c);
        foreach (var c in r.Colors ?? []) product.Colors.Add(new ProductColor { Name = c.Name, Hex = c.Hex });

        foreach (var s in product.Specifications.ToList()) product.Specifications.Remove(s);
        var order = 0;
        foreach (var s in r.Specs ?? [])
            product.Specifications.Add(new ProductSpecification { Label = s.Label, Value = s.Value, DisplayOrder = order++ });

        await productWrite.SaveAsync(ct);

        // eski görsel SFTP'den kaldırılır (kayıt başarılı olduktan sonra)
        foreach (var path in replacedFiles) await storage.DeleteAsync(path, ct);
        return product.ToDto();
    }
}

// ---- DELETE /products/{id}  (soft delete)
public record DeleteProductCommand(Guid Id) : IRequest;

public class DeleteProductHandler(
    IProductReadRepository read, IProductWriteRepository write, IStoreReadRepository storeRead, ICurrentUserService current)
    : IRequestHandler<DeleteProductCommand>
{
    public async Task Handle(DeleteProductCommand r, CancellationToken ct)
    {
        var store = await storeRead.GetByOwnerAsync(current.RequiredUserId, ct: ct);
        var product = await read.GetByIdAsync(r.Id, true, ct) ?? throw new NotFoundException("Ürün bulunamadı.");
        if (product.StoreId != store.Id) throw new ForbiddenException("Bu ürün sizin mağazanıza ait değil.");

        product.Status = ProductStatus.Archived;
        write.Remove(product);
        await write.SaveAsync(ct);
    }
}

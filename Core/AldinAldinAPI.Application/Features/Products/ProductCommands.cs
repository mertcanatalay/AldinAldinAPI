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

/// Ürünle birlikte gelen yeni fotoğraf (multipart dosyası)
public record NewProductImage(Stream Content, long Length);

// ---- POST /products  &  PUT /products/{id}   multipart: data (bu komutun JSON'ı) + files (yeni fotoğraflar)
// POST: kataloğa YENİ ürün ekler ve satıcının ilk teklifini açar (katalog sahibi bu mağaza olur).
// PUT : satıcının bu üründeki teklifini (fiyat/stok/SKU/durum/kargo) günceller; mağaza ürünün katalog sahibiyse
//       katalog bilgileri (ad, marka, kategori, açıklama, görseller, renkler, özellikler, barkod) de güncellenir,
//       değilse bu alanlar yok sayılır.
// Images: sıralı görsel listesi, ilki kapak. Her eleman ya mevcut görselin URL'i ya da "new:{i}" (files[i]).
// Görseller yalnızca ürün bilgileri doğrulandıktan sonra depoya yüklenir; kayıt başarısız olursa geri silinir.
public record SaveProductCommand(
    string Name, string Sku, string Brand, string Category, string? SubCategory, string Description, decimal Price, decimal? OldPrice,
    int Stock, List<string>? Images, string? Status, bool FreeShipping, bool ShipsToday,
    List<ColorDto>? Colors, List<SpecDto>? Specs, string? Barcode = null, int? WarrantyMonths = null) : IRequest<ProductDto>
{
    public const int MaxImages = 3;
    public const string NewImagePrefix = "new:";

    public Guid? Id { get; init; }      // null -> yeni ürün
    [System.Text.Json.Serialization.JsonIgnore]
    public List<NewProductImage> NewImages { get; init; } = [];
}

public class SaveProductHandler(
    IProductReadRepository productRead, IProductWriteRepository productWrite, IListingReadRepository listingRead,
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

        // mevcut ürün ve satıcının bu üründeki teklifi
        Product product;
        Listing listing;
        if (r.Id is null)
        {
            product = new Product { OwnerStoreId = store.Id, OwnerStore = store, Slug = Slug.Unique(r.Name) };
            listing = new Listing { Store = store };
            product.Listings.Add(listing);
        }
        else
        {
            product = await productRead.GetWhere(p => p.Id == r.Id).WithDetails().FirstOrDefaultAsync(ct)
                      ?? throw new NotFoundException("Ürün bulunamadı.");
            listing = product.Listings.FirstOrDefault(l => l.StoreId == store.Id)
                      ?? throw new ForbiddenException("Bu ürün için mağazanızda bir teklif yok.");
        }
        var editCatalog = product.OwnerStoreId == store.Id;

        var sku = r.Sku.Trim();
        if (await listingRead.AnyAsync(l => l.StoreId == store.Id && l.Sku == sku && l.Id != listing.Id, ct))
            throw new BusinessException($"'{sku}' stok kodu mağazanızda başka bir üründe kullanılıyor.");

        // ---- satıcı teklifi
        listing.Sku = sku;
        listing.Price = r.Price;
        listing.OldPrice = r.OldPrice;
        listing.Stock = r.Stock;
        listing.Status = EnumText.ToProductStatus(r.Status);
        listing.FreeShipping = r.FreeShipping;
        listing.ShipsToday = r.ShipsToday;

        if (!editCatalog)
        {
            // katalog sahibi başka mağaza: yalnızca teklif güncellenir, görsel yüklenmez
            await productWrite.SaveAsync(ct);
            return product.ToDto(listing, store.Id);
        }

        // ---- katalog bilgileri (yalnızca katalog sahibi)
        var barcode = string.IsNullOrWhiteSpace(r.Barcode) ? null : r.Barcode.Trim();
        if (barcode is not null && await productRead.AnyAsync(p => p.Barcode == barcode && p.Id != product.Id, ct))
            throw new BusinessException($"'{barcode}' barkodlu ürün katalogda zaten var. Yeni ürün açmak yerine o ürüne teklif verin.");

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

        if (r.Id is null) await productWrite.AddAsync(product, ct);

        product.Name = r.Name.Trim();
        product.Barcode = barcode;
        product.WarrantyMonths = r.WarrantyMonths is > 0 ? r.WarrantyMonths : null;
        product.Description = r.Description;
        product.Category = category;
        product.Brand = brand;

        // tüm kontroller geçti: yeni fotoğraflar şimdi depoya yüklenir (sıra korunur, ilki kapak)
        var uploaded = new List<string>();
        var urls = new List<string>();
        try
        {
            foreach (var entry in r.Images ?? [])
            {
                if (!entry.StartsWith(SaveProductCommand.NewImagePrefix)) { urls.Add(entry.Trim()); continue; }
                var file = r.NewImages[int.Parse(entry[SaveProductCommand.NewImagePrefix.Length..])];
                var (content, ext) = await ImageFiles.PrepareAsync(file.Content, ct);
                var url = await storage.UploadAsync("products", ext, content, ct);
                uploaded.Add(url);
                urls.Add(url);
            }
        }
        catch
        {
            await DeleteAllAsync(uploaded, ct);
            throw;
        }
        if (urls.Count == 0) urls.Add(Mappings.DefaultImage);

        // listeden çıkarılan eski görseller kayıttan sonra depodan silinir
        var replacedFiles = product.Images.Select(i => i.Url).Where(u => !urls.Contains(u) && storage.IsOwnUrl(u)).ToList();
        foreach (var old in product.Images.ToList()) product.Images.Remove(old);
        for (var i = 0; i < urls.Count; i++)
            product.Images.Add(new ProductImage { Url = urls[i], DisplayOrder = i, IsMain = i == 0 });

        // renk ve özellikleri baştan yaz
        foreach (var c in product.Colors.ToList()) product.Colors.Remove(c);
        foreach (var c in r.Colors ?? []) product.Colors.Add(new ProductColor { Name = c.Name, Hex = c.Hex });

        foreach (var s in product.Specifications.ToList()) product.Specifications.Remove(s);
        var order = 0;
        foreach (var s in r.Specs ?? [])
            product.Specifications.Add(new ProductSpecification { Label = s.Label, Value = s.Value, DisplayOrder = order++ });

        try
        {
            await productWrite.SaveAsync(ct);
        }
        catch
        {
            // kayıt olmadıysa yeni yüklenen görseller depoda sahipsiz kalmasın
            await DeleteAllAsync(uploaded, ct);
            throw;
        }

        await DeleteAllAsync(replacedFiles, ct);
        return product.ToDto(listing, store.Id);
    }

    private async Task DeleteAllAsync(IEnumerable<string> urls, CancellationToken ct)
    {
        foreach (var url in urls) await storage.DeleteAsync(url, CancellationToken.None);
    }
}

// ---- DELETE /products/{id}  (satıcı bu ürünü satmayı bırakır: teklifi silinir, soft delete)
// Katalog ürünü başka satıcılar satmaya devam ediyorsa kalır; katalog sahipliği en eski teklif sahibine geçer.
// Ürünü satan kimse kalmadıysa katalog ürünü de silinir.
public record DeleteProductCommand(Guid Id) : IRequest;

public class DeleteProductHandler(
    IProductReadRepository read, IProductWriteRepository write, IStoreReadRepository storeRead, ICurrentUserService current)
    : IRequestHandler<DeleteProductCommand>
{
    public async Task Handle(DeleteProductCommand r, CancellationToken ct)
    {
        var store = await storeRead.GetByOwnerAsync(current.RequiredUserId, ct: ct);
        var product = await read.GetWhere(p => p.Id == r.Id).Include(p => p.Listings).FirstOrDefaultAsync(ct)
                      ?? throw new NotFoundException("Ürün bulunamadı.");
        var listing = product.Listings.FirstOrDefault(l => l.StoreId == store.Id)
                      ?? throw new ForbiddenException("Bu ürün sizin mağazanızda satılmıyor.");

        listing.Status = ProductStatus.Archived;
        listing.IsDeleted = true;

        var others = product.Listings.Where(l => l.Id != listing.Id).OrderBy(l => l.CreatedAt).ToList();
        if (others.Count == 0) write.Remove(product);
        else if (product.OwnerStoreId == store.Id) product.OwnerStoreId = others[0].StoreId;

        await write.SaveAsync(ct);
    }
}

// ---- POST /seller/listings   { productId, sku, price, oldPrice?, stock, status?, freeShipping, shipsToday }
// Katalogda zaten olan bir ürünü satıcının kendi fiyatı ve stoğuyla satmaya başlaması (yeni ürün açmadan).
public record CreateListingCommand(
    Guid ProductId, string Sku, decimal Price, decimal? OldPrice, int Stock, string? Status, bool FreeShipping, bool ShipsToday)
    : IRequest<ProductDto>;

public class CreateListingHandler(
    IProductReadRepository productRead, IProductWriteRepository productWrite, IListingReadRepository listingRead,
    IStoreReadRepository storeRead, ICurrentUserService current) : IRequestHandler<CreateListingCommand, ProductDto>
{
    public async Task<ProductDto> Handle(CreateListingCommand r, CancellationToken ct)
    {
        var store = await storeRead.GetByOwnerAsync(current.RequiredUserId, tracking: true, ct: ct);
        var product = await productRead.GetWhere(p => p.Id == r.ProductId).WithDetails().FirstOrDefaultAsync(ct)
                      ?? throw new NotFoundException("Ürün bulunamadı.");

        if (product.Listings.Any(l => l.StoreId == store.Id))
            throw new BusinessException("Bu ürünü zaten satıyorsunuz. Fiyat ve stoğu Ürünler sayfasından güncelleyebilirsiniz.");
        var parent = product.Category.Parent?.Name ?? product.Category.Name;
        if (!CategoryRules.AllowsCategory(store.StoreType, parent))
            throw new BusinessException($"Mağaza türünüz '{store.StoreType}' olduğu için '{parent}' kategorisinde satış yapamazsınız.");

        var sku = r.Sku.Trim();
        if (await listingRead.AnyAsync(l => l.StoreId == store.Id && l.Sku == sku, ct))
            throw new BusinessException($"'{sku}' stok kodu mağazanızda başka bir üründe kullanılıyor.");

        var listing = new Listing
        {
            Product = product, Store = store, Sku = sku, Price = r.Price, OldPrice = r.OldPrice, Stock = r.Stock,
            Status = EnumText.ToProductStatus(r.Status), FreeShipping = r.FreeShipping, ShipsToday = r.ShipsToday
        };
        product.Listings.Add(listing);
        await productWrite.SaveAsync(ct);
        return product.ToDto(listing, store.Id);
    }
}

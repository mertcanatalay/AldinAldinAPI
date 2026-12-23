using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Domain.Entities;

namespace AldinAldinAPI.Application.Mapping;

public static partial class Mappings
{
    public static string MainImage(this Product p) =>
        p.Images.OrderByDescending(i => i.IsMain).ThenBy(i => i.DisplayOrder).FirstOrDefault()?.Url ?? DefaultImage;

    // Include: Brand, Category(+Parent), Listings(+Store), Images, Colors, Specifications (bkz. QueryExtensions.WithDetails)
    // Category = ana kategori, SubCategory = alt kategori (eski ürünlerde null olabilir)
    // listing: fiyat/stok alanlarının alınacağı teklif; verilmezse öne çıkan teklif.
    // viewerStoreId: satıcı panelinde katalog düzenleme yetkisini (CanEditCatalog) hesaplamak için.
    public static ProductDto ToDto(this Product p, Listing? listing = null, Guid? viewerStoreId = null)
    {
        var l = listing ?? p.Featured();
        var offers = p.Ranked();
        return new ProductDto(
            p.Id, p.Name, p.Brand.Name, l?.Sku ?? "", p.Category.Parent?.Name ?? p.Category.Name,
            l?.Price ?? 0, l?.OldPrice, p.Rating, p.ReviewCount,
            p.MainImage(), l?.Stock ?? 0, l?.StatusText() ?? "Taslak", l?.FreeShipping ?? false, l?.ShipsToday ?? false,
            p.Description, l?.StoreId ?? p.OwnerStoreId, l?.Store?.Name ?? "",
            p.Colors.Select(c => new ColorDto(c.Name, c.Hex)).ToList(),
            p.Specifications.OrderBy(s => s.DisplayOrder).Select(s => new SpecDto(s.Label, s.Value)).ToList(),
            p.Category.Parent is null ? null : p.Category.Name,
            p.Images.OrderByDescending(i => i.IsMain).ThenBy(i => i.DisplayOrder).Select(i => i.Url).ToList(),
            l?.Id, p.Barcode, offers.Count, offers.Select(o => o.ToOfferDto()).ToList(),
            viewerStoreId is null ? null : p.OwnerStoreId == viewerStoreId,
            p.WarrantyMonths);
    }

    // Include: Store
    public static OfferDto ToOfferDto(this Listing l) => new(
        l.Id, l.StoreId, l.Store?.Name ?? "", l.Store?.Rating ?? 0, l.Price, l.OldPrice, l.Stock, l.FreeShipping, l.ShipsToday);
}

using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Domain.Entities.Identity;
using AldinAldinAPI.Domain.Enums;

namespace AldinAldinAPI.Application.Mapping;

// Elle mapping: AutoMapper'ın yeni sürümleri ücretli lisanslı ve burada çok basit dönüşümler var.
public static class Mappings
{
    public const string DefaultImage = "/images/products/placeholder.png";

    public static UserDto ToDto(this User u, IList<string> roles) => new(
        u.Id, u.FirstName, u.LastName, u.Email!, u.PhoneNumber ?? "",
        (roles.FirstOrDefault() ?? "Buyer").ToLowerInvariant());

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

    public static CategoryDto ToDto(this Category c) => new(c.Id, c.Name, c.Slug, c.ParentId);
    public static BrandDto ToDto(this Brand b) => new(b.Id, b.Name, b.Slug);

    // Include: User
    public static ReviewDto ToDto(this Review r) =>
        new(r.Id, AuthorName(r.User), r.Rating, r.Comment, r.CreatedAt, r.SellerReply);

    // Include: User, Product.Images
    public static ProductReviewDto ToProductReviewDto(this Review r) => new(
        r.Id, r.ProductId, r.Product.Name, r.Product.MainImage(), AuthorName(r.User), r.Rating, r.Comment,
        r.CreatedAt, r.SellerReply);

    /// Include: User, Items, Shipments(+Store), TrackingEvents (bkz. QueryExtensions.WithDetails).
    /// storeId verilirse (satıcı paneli) yalnızca o mağazanın gönderimi ve kalemleri döner.
    public static OrderDto ToDto(this Order o, Guid? storeId = null)
    {
        var shipments = o.Shipments.Where(s => storeId is null || s.StoreId == storeId).OrderBy(s => s.CreatedAt).ToList();
        var dtos = shipments.Select(s => s.ToDto(o)).ToList();
        var items = dtos.SelectMany(s => s.Items).ToList();
        var events = o.TrackingEvents
            .Where(t => t.ShipmentId is null || shipments.Any(s => s.Id == t.ShipmentId))
            .OrderByDescending(t => t.EventDate).Select(t => t.ToDto(o)).ToList();

        // satıcı: kendi gönderimi; alıcı: genel durum (+ tek gönderimliyse onun kargo bilgisi)
        var own = storeId is null ? (shipments.Count(s => s.Status != OrderStatus.Cancelled) == 1
            ? shipments.First(s => s.Status != OrderStatus.Cancelled) : null) : shipments.FirstOrDefault();
        return new OrderDto(
            o.OrderNo, o.CreatedAt, o.ShippingFullName, o.User.Email!,
            $"{o.ShippingLine}, {o.ShippingDistrict}/{o.ShippingCity}",
            items,
            storeId is null ? o.Total : items.Sum(i => i.UnitPrice * i.Quantity),
            storeId is null ? o.Status.ToText() : (own?.Status ?? o.Status).ToText(),
            o.EstimatedDelivery,
            storeId is null ? o.DeliveredAt : own?.DeliveredAt,
            own?.CargoCompany, own?.TrackingNo, events, dtos, o.ShippingPhone);
    }

    private static ShipmentDto ToDto(this Shipment s, Order o) => new(
        s.Id, s.StoreId, s.Store?.Name ?? "", s.Status.ToText(), s.CargoCompany, s.TrackingNo, s.ShippedAt, s.DeliveredAt,
        o.Items.Where(i => i.ShipmentId == s.Id).Select(i => new OrderItemDto(
            i.ProductId, i.ProductName, i.ImageUrl, i.Quantity, i.UnitPrice, i.ListingId, i.StoreId, s.Store?.Name, s.Status.ToText())).ToList(),
        o.TrackingEvents.Where(t => t.ShipmentId == s.Id).OrderByDescending(t => t.EventDate).Select(t => t.ToDto(o)).ToList());

    // gönderim olaylarında hangi satıcıya ait olduğu başlığa eklenir (çok satıcılı siparişte ayırt edilsin)
    private static TrackingEventDto ToDto(this TrackingEvent t, Order o)
    {
        var store = t.ShipmentId is null || o.Shipments.Count < 2 ? null : o.Shipments.FirstOrDefault(s => s.Id == t.ShipmentId)?.Store?.Name;
        return new TrackingEventDto(store is null ? t.Title : $"{t.Title} ({store})", t.EventDate, t.Location);
    }

    public static AddressDto ToDto(this Address a) => new(
        a.Id, a.Type.ToText(), a.Title, a.FullName, a.Phone, a.City, a.District, a.PostalCode, a.Line, a.IsDefault);

    public static StoreDto ToDto(this Store s, int productCount) => new(
        s.Id, s.Name, s.Description, s.City, s.Rating, s.ReviewCount, productCount, s.CreatedAt, s.ResponseTime, s.LogoUrl);

    // Mağaza sahibine özel: şirket ve IBAN bilgileri dahil
    public static SellerStoreDto ToOwnerDto(this Store s, int productCount) => new(
        s.Id, s.Name, s.Description, s.LogoUrl, s.StoreType, s.Website, s.City, s.ResponseTime,
        s.Rating, s.ReviewCount, productCount, s.CreatedAt,
        s.CompanyType, s.CompanyTitle, s.TaxOffice, s.TaxNumber, s.MersisNo,
        s.CompanyAddress, s.CompanyDistrict, s.CompanyPostalCode, s.Iban, s.AccountHolder);

    // Include: OrderItem.Order, User
    public static ReturnRequestDto ToDto(this ReturnRequest r) => new(
        r.Id, r.OrderItem.Order.OrderNo, r.OrderItem.ProductId, r.OrderItem.ProductName, r.OrderItem.ImageUrl,
        $"{r.User.FirstName} {r.User.LastName}", r.Reason.ToText(), r.Note, r.Amount, r.Status.ToText(), r.CreatedAt);

    public static SavedCardDto ToDto(this SavedCard c) =>
        new(c.Id, c.Holder, c.Last4, c.Brand.ToString(), c.Expiry, c.IsDefault);

    public static NotificationDto ToDto(this Notification n) =>
        new(n.Id, n.Type.ToText(), n.Title, n.Message, n.CreatedAt, n.IsRead, n.Link);

    public static NotificationPreferencesDto ToDto(this NotificationPreference p) =>
        new(p.OrderEmail, p.OrderSms, p.CampaignEmail, p.CampaignSms, p.PriceAlerts);

    // "Zeynep K." şeklinde kısaltılmış isim
    private static string AuthorName(User u) =>
        string.IsNullOrEmpty(u.LastName) ? u.FirstName : $"{u.FirstName} {u.LastName[0]}.";
}

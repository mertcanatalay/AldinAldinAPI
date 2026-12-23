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

    // Include: Brand, Category(+Parent), Store, Images, Colors, Specifications (bkz. QueryExtensions.WithDetails)
    // Category = ana kategori, SubCategory = alt kategori (eski ürünlerde null olabilir)
    public static ProductDto ToDto(this Product p) => new(
        p.Id, p.Name, p.Brand.Name, p.Sku, p.Category.Parent?.Name ?? p.Category.Name, p.Price, p.OldPrice, p.Rating, p.ReviewCount,
        p.MainImage(), p.Stock, p.StatusText(), p.FreeShipping, p.ShipsToday, p.Description,
        p.StoreId, p.Store.Name,
        p.Colors.Select(c => new ColorDto(c.Name, c.Hex)).ToList(),
        p.Specifications.OrderBy(s => s.DisplayOrder).Select(s => new SpecDto(s.Label, s.Value)).ToList(),
        p.Category.Parent is null ? null : p.Category.Name,
        p.Images.OrderByDescending(i => i.IsMain).ThenBy(i => i.DisplayOrder).Select(i => i.Url).ToList());

    public static CategoryDto ToDto(this Category c) => new(c.Id, c.Name, c.Slug, c.ParentId);
    public static BrandDto ToDto(this Brand b) => new(b.Id, b.Name, b.Slug);

    // Include: User
    public static ReviewDto ToDto(this Review r) =>
        new(r.Id, AuthorName(r.User), r.Rating, r.Comment, r.CreatedAt, r.SellerReply);

    // Include: User, Product.Images
    public static ProductReviewDto ToProductReviewDto(this Review r) => new(
        r.Id, r.ProductId, r.Product.Name, r.Product.MainImage(), AuthorName(r.User), r.Rating, r.Comment,
        r.CreatedAt, r.SellerReply);

    /// Include: User, Items, TrackingEvents. storeId verilirse sadece o mağazanın kalemleri döner.
    public static OrderDto ToDto(this Order o, Guid? storeId = null)
    {
        var items = o.Items.Where(i => storeId is null || i.StoreId == storeId).ToList();
        var total = storeId is null ? o.Total : items.Sum(i => i.UnitPrice * i.Quantity);
        return new OrderDto(
            o.OrderNo, o.CreatedAt, o.ShippingFullName, o.User.Email!,
            $"{o.ShippingLine}, {o.ShippingDistrict}/{o.ShippingCity}",
            items.Select(i => new OrderItemDto(i.ProductId, i.ProductName, i.ImageUrl, i.Quantity, i.UnitPrice)).ToList(),
            total, o.Status.ToText(), o.EstimatedDelivery, o.DeliveredAt, o.CargoCompany, o.TrackingNo,
            o.TrackingEvents.OrderByDescending(t => t.EventDate)
                .Select(t => new TrackingEventDto(t.Title, t.EventDate, t.Location)).ToList());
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

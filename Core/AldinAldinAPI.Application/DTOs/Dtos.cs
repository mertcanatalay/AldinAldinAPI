namespace AldinAldinAPI.Application.DTOs;

// Alan adları UI'daki src/types/index.ts ile birebir (JSON camelCase).

public record UserDto(Guid Id, string FirstName, string LastName, string Email, string Phone, string Role);

public record AuthResponse(string Token, DateTime Expiration, string RefreshToken, UserDto User);

public record ColorDto(string Name, string Hex);
public record SpecDto(string Label, string Value);

/// <summary>
/// Katalog ürünü + bir satıcı teklifi. Fiyat/stok/satıcı/SKU/durum alanları <c>ListingId</c> ile belirtilen teklife aittir
/// (katalogda öne çıkan teklif, mağaza sayfasında o mağazanınki, satıcı panelinde satıcının kendi teklifi, sepette sepetteki teklif).
/// Offers: ürünün yayındaki tüm teklifleri (öne çıkma sırasıyla).
/// </summary>
public record ProductDto(
    Guid Id, string Name, string Brand, string Sku, string Category, decimal Price, decimal? OldPrice,
    decimal Rating, int ReviewCount, string Image, int Stock, string Status, bool FreeShipping, bool ShipsToday,
    string Description, Guid SellerId, string SellerName, List<ColorDto> Colors, List<SpecDto> Specs,
    string? SubCategory, List<string> Images,
    Guid? ListingId, string? Barcode, int OfferCount, List<OfferDto> Offers, bool? CanEditCatalog = null,
    int? WarrantyMonths = null);

/// Bir satıcının ürün için teklifi (ürün detayındaki "Diğer satıcılar")
public record OfferDto(
    Guid ListingId, Guid SellerId, string SellerName, decimal SellerRating, decimal Price, decimal? OldPrice,
    int Stock, bool FreeShipping, bool ShipsToday);

/// Satıcının "Ürün Ekle" adımında katalog araması sonucu
public record CatalogMatchDto(
    Guid Id, string Name, string Brand, string Category, string? SubCategory, string Image, string? Barcode,
    int OfferCount, decimal? LowestPrice, bool AlreadySelling);

public record CategoryDto(Guid Id, string Name, string Slug, Guid? ParentId);

/// Ana kategori ve alt kategorileri (satıcının ürün ekleyebileceği ağaç)
public record CategoryTreeDto(Guid Id, string Name, string Slug, List<CategoryDto> Children);
public record BrandDto(Guid Id, string Name, string Slug);

public record ReviewDto(Guid Id, string Author, int Rating, string Comment, DateTime Date, string? Reply);

public record ProductReviewDto(
    Guid Id, Guid ProductId, string ProductName, string Image, string Author, int Rating, string Comment,
    DateTime Date, string? Reply);

/// Status: kalemin içinde bulunduğu gönderimin durumu (iade / değerlendirme bu duruma göre açılır)
public record OrderItemDto(Guid ProductId, string Name, string Image, int Quantity, decimal UnitPrice, Guid ListingId, Guid SellerId, string? SellerName, string Status);

/// Siparişin bir mağazaya düşen paketi: kendi durumu, kargosu ve takip numarasıyla
public record ShipmentDto(
    Guid Id, Guid SellerId, string SellerName, string Status, string? CargoCompany, string? TrackingNo,
    DateTime? ShippedAt, DateTime? DeliveredAt, List<OrderItemDto> Items, List<TrackingEventDto> TrackingEvents);
public record TrackingEventDto(string Title, DateTime Date, string Location);

/// <summary>
/// Alıcıya: Status siparişin genel durumu, Shipments tüm satıcı paketleri. CargoCompany/TrackingNo yalnızca
/// tek gönderimli siparişte doludur (eski istemciler için).
/// Satıcıya (storeId ile): kalemler, toplam, durum ve kargo bilgisi yalnızca o mağazanın gönderimine aittir.
/// </summary>
public record OrderDto(
    string OrderNo, DateTime Date, string CustomerName, string CustomerEmail, string Address,
    List<OrderItemDto> Items, decimal Total, string Status, DateTime? EstimatedDelivery, DateTime? DeliveredAt,
    string? CargoCompany, string? TrackingNo, List<TrackingEventDto> TrackingEvents, List<ShipmentDto> Shipments,
    string CustomerPhone);

public record AddressDto(
    Guid Id, string Type, string Title, string FullName, string Phone, string City, string District,
    string? PostalCode, string Line, bool IsDefault);

public record StoreDto(
    Guid Id, string Name, string? Description, string City, decimal Rating, int ReviewCount, int ProductCount,
    DateTime JoinedAt, string? ResponseTime, string? LogoUrl);

// Sadece mağaza sahibine (GET/PUT /seller/store): vitrin + şirket + ödeme bilgileri
public record SellerStoreDto(
    Guid Id, string Name, string? Description, string? LogoUrl, string? StoreType, string? Website, string City, string? ResponseTime,
    decimal Rating, int ReviewCount, int ProductCount, DateTime JoinedAt,
    string? CompanyType, string? CompanyTitle, string? TaxOffice, string? TaxNumber, string? MersisNo,
    string? CompanyAddress, string? CompanyDistrict, string? CompanyPostalCode, string? Iban, string? AccountHolder);

public record CityDto(Guid Id, int PlateCode, string Name);
public record DistrictDto(Guid Id, string Name);

public record ReturnRequestDto(
    Guid Id, string OrderNo, Guid ProductId, string ProductName, string Image, string CustomerName,
    string Reason, string? Note, decimal Amount, string Status, DateTime CreatedAt);

public record SavedCardDto(Guid Id, string Holder, string Last4, string Brand, string Expiry, bool IsDefault);

public record NotificationDto(Guid Id, string Type, string Title, string Message, DateTime Date, bool Read, string? Link);

public record NotificationPreferencesDto(
    bool OrderEmail, bool OrderSms, bool CampaignEmail, bool CampaignSms, bool PriceAlerts);

public record WeeklyRevenueDto(string Day, decimal Value);

public record DashboardDto(
    decimal MonthlyRevenue, decimal RevenueChange, int ActiveOrders, int PreparingOrders, int CatalogCount,
    int CriticalStockCount, decimal AverageBasket, decimal BasketChange, List<WeeklyRevenueDto> WeeklyRevenue);

/// Sayfalı liste: Items = istenen sayfa, Total = filtreye uyan toplam kayıt.
/// Counts: (satıcı listeleri) sekme sayıları, "Tümü" dahil. Average: (yorumlar) ortalama puan.
public record PagedResult<T>(List<T> Items, int Total, int Page, int PageSize,
    Dictionary<string, int>? Counts = null, decimal? Average = null);

/// Satıcı menü rozetleri ve bildirim zili
public record SellerSummaryDto(int PendingOrders, int PendingReturns, int UnansweredReviews, int UnreadNotifications);

/// Katalog filtre paneli: seçenek + o seçenekteki ürün sayısı
public record FacetCountDto(string Name, int Count);

/// Total: kategori/alt kategori/arama kapsamındaki ürün sayısı (diğer filtreler hariç)
public record CatalogFacetsDto(int Total, List<FacetCountDto> Categories, List<FacetCountDto> SubCategories, List<FacetCountDto> Brands);

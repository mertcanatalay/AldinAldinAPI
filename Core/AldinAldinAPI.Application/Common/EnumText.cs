using AldinAldinAPI.Application.Exceptions;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Domain.Enums;

namespace AldinAldinAPI.Application.Common;

// UI Türkçe metinlerle çalışıyor ('Kargoda', 'Talep Alındı'...). Veritabanında enum, API'de metin.
public static class EnumText
{
    private static readonly Dictionary<OrderStatus, string> Order = new()
    {
        [OrderStatus.Preparing] = "Hazırlanıyor", [OrderStatus.Shipped] = "Kargoda",
        [OrderStatus.Delivered] = "Teslim Edildi", [OrderStatus.Cancelled] = "İptal"
    };
    private static readonly Dictionary<ReturnStatus, string> Return = new()
    {
        [ReturnStatus.Requested] = "Talep Alındı", [ReturnStatus.Approved] = "Onaylandı",
        [ReturnStatus.Rejected] = "Reddedildi", [ReturnStatus.Refunded] = "İade Edildi"
    };
    private static readonly Dictionary<ReturnReason, string> Reason = new()
    {
        [ReturnReason.Damaged] = "Hasarlı ürün", [ReturnReason.WrongItem] = "Yanlış ürün",
        [ReturnReason.NotAsExpected] = "Beklentimi karşılamadı", [ReturnReason.SizeOrColor] = "Beden / renk uymadı",
        [ReturnReason.Other] = "Diğer"
    };
    private static readonly Dictionary<AddressType, string> Address = new()
    {
        [AddressType.Home] = "Ev", [AddressType.Work] = "İş", [AddressType.Other] = "Diğer"
    };

    public static string ToText(this OrderStatus s) => Order[s];
    public static string ToText(this ReturnStatus s) => Return[s];
    public static string ToText(this ReturnReason s) => Reason[s];
    public static string ToText(this AddressType s) => Address[s];
    public static string ToText(this NotificationType s) => s.ToString().ToLowerInvariant();

    public static OrderStatus ToOrderStatus(string text) => Parse(Order, text, "sipariş durumu");
    public static ReturnStatus ToReturnStatus(string text) => Parse(Return, text, "iade durumu");
    public static ReturnReason ToReturnReason(string text) => Parse(Reason, text, "iade nedeni");
    public static AddressType ToAddressType(string text) => Parse(Address, text, "adres tipi");

    // 'Kritik Stok' ve 'Tükeniyor' kayıtlı değil, stoktan hesaplanır
    public static string StatusText(this Product p) => p.Status switch
    {
        ProductStatus.Draft => "Taslak",
        ProductStatus.Archived => "Arşivlendi",
        _ when p.Stock <= 3 => "Tükeniyor",
        _ when p.Stock <= p.CriticalStockLevel => "Kritik Stok",
        _ => "Yayında"
    };

    public static ProductStatus ToProductStatus(string? text) => text switch
    {
        "Taslak" => ProductStatus.Draft,
        "Arşivlendi" => ProductStatus.Archived,
        _ => ProductStatus.Published       // Yayında / Kritik Stok / Tükeniyor
    };

    // Validator'lar için: istisna fırlatmadan geçerlilik kontrolü
    public static bool IsOrderStatus(string? text) => IsValid(Order, text);
    public static bool IsReturnStatus(string? text) => IsValid(Return, text);
    public static bool IsReturnReason(string? text) => IsValid(Reason, text);
    public static bool IsAddressType(string? text) => IsValid(Address, text);

    private static bool IsValid<T>(Dictionary<T, string> map, string? text) where T : struct, Enum =>
        !string.IsNullOrWhiteSpace(text)
        && (map.Values.Any(v => string.Equals(v, text, StringComparison.OrdinalIgnoreCase))
            || (Enum.TryParse<T>(text, true, out var e) && Enum.IsDefined(e)));

    private static T Parse<T>(Dictionary<T, string> map, string text, string label) where T : struct, Enum
    {
        foreach (var (key, value) in map)
            if (string.Equals(value, text, StringComparison.OrdinalIgnoreCase)) return key;
        if (Enum.TryParse<T>(text, true, out var parsed)) return parsed;   // 'Shipped' gibi İngilizce de kabul
        throw new BusinessException($"Geçersiz {label}: {text}");
    }
}

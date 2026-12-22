namespace AldinAldinAPI.Application.Common;

/// Sipariş ve sepette ortak kargo kuralı
public static class ShippingRules
{
    public const decimal FreeShippingLimit = 500m;
    public const decimal StandardFee = 49.90m;
    public const decimal SameDayFee = 99.90m;

    /// Standart kargo: tüm ürünler ücretsiz kargolu ya da tutar limit üstündeyse bedava
    public static decimal StandardFeeFor(decimal subTotal, bool allFreeShipping, bool empty = false) =>
        empty || allFreeShipping || subTotal >= FreeShippingLimit ? 0 : StandardFee;
}

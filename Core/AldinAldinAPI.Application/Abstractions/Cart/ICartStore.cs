namespace AldinAldinAPI.Application.Abstractions.Cart;

/// Sepet satırı: yalnızca satıcı teklifi (listing), renk ve adet saklanır; fiyat/ad gibi bilgiler her zaman veritabanından okunur.
public record CartEntry(Guid ListingId, string? Color, int Quantity);

/// Kullanıcı sepetinin saklandığı yer (Redis). Ulaşılamazsa ServiceUnavailableException fırlatır.
public interface ICartStore
{
    Task<IReadOnlyList<CartEntry>> GetAsync(Guid userId, CancellationToken ct = default);
    /// Adedi delta kadar artırır, yeni adedi döner
    Task<int> IncrementAsync(Guid userId, Guid listingId, string? color, int delta, CancellationToken ct = default);
    /// 0 veya altı satırı siler
    Task SetQuantityAsync(Guid userId, Guid listingId, string? color, int quantity, CancellationToken ct = default);
    Task RemoveAsync(Guid userId, Guid listingId, string? color, CancellationToken ct = default);
    Task ClearAsync(Guid userId, CancellationToken ct = default);
}

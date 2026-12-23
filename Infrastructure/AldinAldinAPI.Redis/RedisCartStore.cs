using AldinAldinAPI.Application.Abstractions.Cart;
using AldinAldinAPI.Application.Exceptions;
using Microsoft.Extensions.Options;
using StackExchange.Redis;

namespace AldinAldinAPI.Redis;

/// Sepet = Redis hash'i:  {prefix}cart:{userId}  ->  { "{listingId}:{color}": adet }  (eski satırlarda listingId = productId; geçişte teklif Id = ürün Id)
public class RedisCartStore(IConnectionMultiplexer redis, IOptions<RedisOptions> options) : ICartStore
{
    private readonly RedisOptions _o = options.Value;
    private IDatabase Db => redis.GetDatabase();
    private TimeSpan Ttl => TimeSpan.FromDays(_o.CartTtlDays);

    private RedisKey Key(Guid userId) => $"{_o.KeyPrefix}cart:{userId:N}";
    private static RedisValue Field(Guid listingId, string? color) => $"{listingId:N}:{color}";

    public Task<IReadOnlyList<CartEntry>> GetAsync(Guid userId, CancellationToken ct = default) => Run(async () =>
    {
        var entries = await Db.HashGetAllAsync(Key(userId));
        return (IReadOnlyList<CartEntry>)entries.Select(Parse).OfType<CartEntry>().ToList();
    });

    public Task<int> IncrementAsync(Guid userId, Guid listingId, string? color, int delta, CancellationToken ct = default) => Run(async () =>
    {
        var key = Key(userId);
        var tx = Db.CreateTransaction();
        var total = tx.HashIncrementAsync(key, Field(listingId, color), delta);
        _ = tx.KeyExpireAsync(key, Ttl);
        await tx.ExecuteAsync();
        return (int)await total;
    });

    public Task SetQuantityAsync(Guid userId, Guid listingId, string? color, int quantity, CancellationToken ct = default) => Run(async () =>
    {
        if (quantity <= 0) { await Db.HashDeleteAsync(Key(userId), Field(listingId, color)); return true; }
        var key = Key(userId);
        var tx = Db.CreateTransaction();
        _ = tx.HashSetAsync(key, Field(listingId, color), quantity);
        _ = tx.KeyExpireAsync(key, Ttl);
        await tx.ExecuteAsync();
        return true;
    });

    public Task RemoveAsync(Guid userId, Guid listingId, string? color, CancellationToken ct = default) =>
        Run(() => Db.HashDeleteAsync(Key(userId), Field(listingId, color)));

    public Task ClearAsync(Guid userId, CancellationToken ct = default) => Run(() => Db.KeyDeleteAsync(Key(userId)));

    private static CartEntry? Parse(HashEntry e)
    {
        var field = e.Name.ToString();
        var sep = field.IndexOf(':');
        if (sep < 0 || !Guid.TryParse(field[..sep], out var id) || !e.Value.TryParse(out int qty) || qty <= 0) return null;
        var color = field[(sep + 1)..];
        return new CartEntry(id, color.Length == 0 ? null : color, qty);
    }

    /// Redis'e ulaşılamazsa uygulama hatası (503) olarak yansıt
    private static async Task<T> Run<T>(Func<Task<T>> action)
    {
        try { return await action(); }
        catch (Exception ex) when (ex is RedisConnectionException or RedisTimeoutException)
        {
            throw new ServiceUnavailableException("Sepet servisine şu an ulaşılamıyor, lütfen biraz sonra tekrar deneyin.");
        }
    }
}

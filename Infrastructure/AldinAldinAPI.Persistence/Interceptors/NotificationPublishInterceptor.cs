using AldinAldinAPI.Application.Abstractions.Realtime;
using AldinAldinAPI.Application.Mapping;
using AldinAldinAPI.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace AldinAldinAPI.Persistence.Interceptors;

/// Kaydedilen her yeni Notification'ı, kayıt başarılı olduktan sonra kullanıcıya anlık gönderir.
/// Böylece bildirim üreten handler'ların (sipariş, stok, iade, yorum) SignalR'ı bilmesi gerekmez.
public class NotificationPublishInterceptor(IRealtimeNotifier notifier) : SaveChangesInterceptor
{
    private List<Notification> _pending = [];

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken ct = default)
    {
        _pending = eventData.Context?.ChangeTracker.Entries<Notification>()
            .Where(e => e.State == EntityState.Added).Select(e => e.Entity).ToList() ?? [];
        return base.SavingChangesAsync(eventData, result, ct);
    }

    public override async ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken ct = default)
    {
        var sent = _pending;
        _pending = [];
        foreach (var n in sent) await notifier.NotificationCreatedAsync(n.UserId, n.ToDto(), ct);
        return await base.SavedChangesAsync(eventData, result, ct);
    }

    public override Task SaveChangesFailedAsync(DbContextErrorEventData eventData, CancellationToken ct = default)
    {
        _pending = [];
        return base.SaveChangesFailedAsync(eventData, ct);
    }
}

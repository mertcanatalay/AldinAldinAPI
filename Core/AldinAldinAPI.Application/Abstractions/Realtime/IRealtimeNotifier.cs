using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Features.Cart;

namespace AldinAldinAPI.Application.Abstractions.Realtime;

/// Kullanıcının açık oturumlarına (web + mobil) anlık olay gönderir.
/// Gönderim hatası asıl işlemi bozmaz: uygulama hatayı loglayıp devam eder.
public interface IRealtimeNotifier
{
    /// Veritabanına yeni bildirim kaydedildi (sipariş, stok, iade, yorum...)
    Task NotificationCreatedAsync(Guid userId, NotificationDto notification, CancellationToken ct = default);
    /// Alıcının siparişinin durumu değişti
    Task OrderUpdatedAsync(Guid userId, string orderNo, string status, CancellationToken ct = default);
    /// Sepet başka bir cihazda/sekmede değişti: güncel sepet gönderilir
    Task CartChangedAsync(Guid userId, CartDto cart, CancellationToken ct = default);
}

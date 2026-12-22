namespace AldinAldinAPI.Domain.Enums;

public enum OrderStatus
{
    Preparing = 1,    // Hazırlanıyor
    Shipped = 2,      // Kargoda
    Delivered = 3,    // Teslim Edildi
    Cancelled = 4     // İptal
}

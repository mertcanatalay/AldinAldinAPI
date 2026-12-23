namespace AldinAldinAPI.Application.DTOs;

/// Sayfalı liste: Items = istenen sayfa, Total = filtreye uyan toplam kayıt.
/// Counts: (satıcı listeleri) sekme sayıları, "Tümü" dahil. Average: (yorumlar) ortalama puan.
public record PagedResult<T>(List<T> Items, int Total, int Page, int PageSize,
    Dictionary<string, int>? Counts = null, decimal? Average = null);

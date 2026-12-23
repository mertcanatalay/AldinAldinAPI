using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Features.Reviews;
using AldinAldinAPI.Application.Mapping;
using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AldinAldinAPI.Application.Features.Seller;

// Satıcı paneli listeleri: filtre + arama + sayfalama sunucuda.
// Counts: sekme/filtre düğmelerindeki sayılar (arama dikkate alınır, sekme filtresi alınmaz). "Tümü" anahtarı toplamdır.

public static class SellerPaging
{
    public const int DefaultPageSize = 20;
    public const int MaxPageSize = 100;
    public const string All = "Tümü";

    internal static (int Page, int Size) Normalize(int page, int size) => (Math.Max(1, page), Math.Clamp(size, 1, MaxPageSize));

    internal static string? Term(string? search) => string.IsNullOrWhiteSpace(search) ? null : search.Trim().ToLower();

    internal static Dictionary<string, int> WithAll(this Dictionary<string, int> counts)
    {
        counts[All] = counts.Values.Sum();
        return counts;
    }
}

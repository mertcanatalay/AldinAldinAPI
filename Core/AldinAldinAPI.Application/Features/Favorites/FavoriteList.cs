using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Exceptions;
using AldinAldinAPI.Application.Mapping;
using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AldinAldinAPI.Application.Features.Favorites;

internal static class FavoriteList
{
    /// Kalp ikonları için: satışta olan favori ürünlerin Id'leri (en son eklenen önce)
    public static Task<List<Guid>> IdsAsync(IFavoriteReadRepository favRead, Guid userId, CancellationToken ct) =>
        favRead.GetWhere(f => f.UserId == userId && f.Product.Listings.Any(l => l.Status == ProductStatus.Published), false)
            .OrderByDescending(f => f.CreatedAt).Select(f => f.ProductId).ToListAsync(ct);

    /// (UserId, ProductId) benzersiz ve kayıtlar soft-delete edildiği için: daha önce kaldırılmış favori yeniden canlandırılır.
    public static async Task AddAsync(
        IFavoriteReadRepository favRead, IFavoriteWriteRepository favWrite, Guid userId, List<Guid> productIds, CancellationToken ct)
    {
        var rows = await favRead.GetAll().IgnoreQueryFilters()
            .Where(f => f.UserId == userId && productIds.Contains(f.ProductId)).ToListAsync(ct);

        foreach (var id in productIds)
        {
            var row = rows.FirstOrDefault(f => f.ProductId == id);
            if (row is null) await favWrite.AddAsync(new Favorite { UserId = userId, ProductId = id }, ct);
            else if (row.IsDeleted)
            {
                row.IsDeleted = false;
                row.CreatedAt = DateTime.UtcNow; // listede en üste çıksın
            }
        }
    }
}

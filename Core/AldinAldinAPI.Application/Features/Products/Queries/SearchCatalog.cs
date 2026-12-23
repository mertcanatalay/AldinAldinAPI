using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Exceptions;
using AldinAldinAPI.Application.Mapping;
using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AldinAldinAPI.Application.Features.Products.Queries;

// ---- GET /seller/catalog?q=   (Ürün Ekle: önce katalogda ara; ürün varsa yeni ürün açmak yerine teklif ver)
// Barkod tam eşleşmesi önce gelir; ad / marka içinde arama yapılır. Satıcının zaten sattıkları işaretlenir.
public record SearchCatalogQuery(string Q) : IRequest<List<CatalogMatchDto>>;

public class SearchCatalogHandler(IProductReadRepository read, IStoreReadRepository storeRead, ICurrentUserService current)
    : IRequestHandler<SearchCatalogQuery, List<CatalogMatchDto>>
{
    private const int MaxResults = 20;

    public async Task<List<CatalogMatchDto>> Handle(SearchCatalogQuery r, CancellationToken ct)
    {
        var term = r.Q?.Trim() ?? "";
        if (term.Length < 2) return [];
        var store = await storeRead.GetByOwnerAsync(current.RequiredUserId, ct: ct);

        var s = term.ToLower();
        var list = await read.GetWhere(p => p.Barcode == term || p.Name.ToLower().Contains(s) || p.Brand.Name.ToLower().Contains(s), false)
            .Include(p => p.Brand).Include(p => p.Category).ThenInclude(c => c!.Parent)
            .Include(p => p.Images).Include(p => p.Listings)
            .OrderByDescending(p => p.Barcode == term).ThenBy(p => p.Name)
            .Take(MaxResults).ToListAsync(ct);

        return list.Select(p =>
        {
            var published = p.Listings.Where(l => l.Status == ProductStatus.Published).ToList();
            return new CatalogMatchDto(
                p.Id, p.Name, p.Brand.Name, p.Category.Parent?.Name ?? p.Category.Name,
                p.Category.Parent is null ? null : p.Category.Name, p.MainImage(), p.Barcode,
                published.Count, published.Count == 0 ? null : published.Min(l => l.Price),
                p.Listings.Any(l => l.StoreId == store.Id));
        }).ToList();
    }
}

using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Mapping;
using AldinAldinAPI.Application.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AldinAldinAPI.Application.Features.Catalog.Queries;

// ---- GET /seller/categories : satıcının mağaza türüne göre ürün ekleyebileceği kategori ağacı
public record GetSellerCategoriesQuery : IRequest<List<CategoryTreeDto>>;

public class GetSellerCategoriesHandler(ICategoryReadRepository read, IStoreReadRepository stores, ICurrentUserService current)
    : IRequestHandler<GetSellerCategoriesQuery, List<CategoryTreeDto>>
{
    public async Task<List<CategoryTreeDto>> Handle(GetSellerCategoriesQuery r, CancellationToken ct)
    {
        var store = await stores.GetByOwnerAsync(current.RequiredUserId, ct: ct);
        var roots = await read.GetWhere(c => c.ParentId == null, false).Include(c => c.Children)
            .OrderBy(c => c.DisplayOrder).ToListAsync(ct);
        return roots.Where(c => CategoryRules.AllowsCategory(store.StoreType, c.Name))
            .Select(c => new CategoryTreeDto(c.Id, c.Name, c.Slug,
                c.Children.OrderBy(x => x.DisplayOrder).Select(x => x.ToDto()).ToList()))
            .ToList();
    }
}

using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Mapping;
using AldinAldinAPI.Application.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AldinAldinAPI.Application.Features.Catalog;

// ---- GET /categories
public record GetCategoriesQuery : IRequest<List<CategoryDto>>;

public class GetCategoriesHandler(ICategoryReadRepository read) : IRequestHandler<GetCategoriesQuery, List<CategoryDto>>
{
    public async Task<List<CategoryDto>> Handle(GetCategoriesQuery r, CancellationToken ct) =>
        (await read.GetAll(false).OrderBy(c => c.DisplayOrder).ThenBy(c => c.Name).ToListAsync(ct))
        .Select(c => c.ToDto()).ToList();
}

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

// ---- GET /brands
public record GetBrandsQuery : IRequest<List<BrandDto>>;

public class GetBrandsHandler(IBrandReadRepository read) : IRequestHandler<GetBrandsQuery, List<BrandDto>>
{
    public async Task<List<BrandDto>> Handle(GetBrandsQuery r, CancellationToken ct) =>
        (await read.GetAll(false).OrderBy(b => b.Name).ToListAsync(ct)).Select(b => b.ToDto()).ToList();
}

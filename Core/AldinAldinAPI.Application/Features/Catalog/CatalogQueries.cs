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

// ---- GET /brands
public record GetBrandsQuery : IRequest<List<BrandDto>>;

public class GetBrandsHandler(IBrandReadRepository read) : IRequestHandler<GetBrandsQuery, List<BrandDto>>
{
    public async Task<List<BrandDto>> Handle(GetBrandsQuery r, CancellationToken ct) =>
        (await read.GetAll(false).OrderBy(b => b.Name).ToListAsync(ct)).Select(b => b.ToDto()).ToList();
}

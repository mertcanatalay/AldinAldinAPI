using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Mapping;
using AldinAldinAPI.Application.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AldinAldinAPI.Application.Features.Catalog.Queries;

// ---- GET /brands
public record GetBrandsQuery : IRequest<List<BrandDto>>;

public class GetBrandsHandler(IBrandReadRepository read) : IRequestHandler<GetBrandsQuery, List<BrandDto>>
{
    public async Task<List<BrandDto>> Handle(GetBrandsQuery r, CancellationToken ct) =>
        (await read.GetAll(false).OrderBy(b => b.Name).ToListAsync(ct)).Select(b => b.ToDto()).ToList();
}

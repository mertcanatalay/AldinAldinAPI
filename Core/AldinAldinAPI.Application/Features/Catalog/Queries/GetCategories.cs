using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Mapping;
using AldinAldinAPI.Application.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AldinAldinAPI.Application.Features.Catalog.Queries;

// ---- GET /categories
public record GetCategoriesQuery : IRequest<List<CategoryDto>>;

public class GetCategoriesHandler(ICategoryReadRepository read) : IRequestHandler<GetCategoriesQuery, List<CategoryDto>>
{
    public async Task<List<CategoryDto>> Handle(GetCategoriesQuery r, CancellationToken ct) =>
        (await read.GetAll(false).OrderBy(c => c.DisplayOrder).ThenBy(c => c.Name).ToListAsync(ct))
        .Select(c => c.ToDto()).ToList();
}

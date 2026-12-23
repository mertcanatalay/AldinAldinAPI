using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Mapping;
using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace AldinAldinAPI.Application.Features.Products.Queries;

// ---- GET /products/facets?category=&subCategory=&search=
// Filtre panelindeki seçenekler ve sayıları: kategoriler (aramaya göre), alt kategoriler (seçili ana kategori), markalar
public record GetCatalogFacetsQuery(string? Category, string? SubCategory, string? Search) : IRequest<CatalogFacetsDto>;

public class GetCatalogFacetsHandler(IProductReadRepository read) : IRequestHandler<GetCatalogFacetsQuery, CatalogFacetsDto>
{
    public async Task<CatalogFacetsDto> Handle(GetCatalogFacetsQuery r, CancellationToken ct)
    {
        var searched = Catalog.Base(read).Apply(new CatalogFilter { Search = r.Search });

        var categories = await searched
            .GroupBy(p => p.Category.Parent != null ? p.Category.Parent.Name : p.Category.Name)
            .Select(g => new FacetCountDto(g.Key, g.Count()))
            .ToListAsync(ct);

        var inCategory = searched.Apply(new CatalogFilter { Category = r.Category });
        var subCategories = string.IsNullOrWhiteSpace(r.Category)
            ? []
            : await inCategory.Where(p => p.Category.Parent != null)
                .GroupBy(p => p.Category.Name)
                .Select(g => new FacetCountDto(g.Key, g.Count()))
                .ToListAsync(ct);

        var scoped = inCategory.Apply(new CatalogFilter { SubCategory = r.SubCategory, Category = r.Category });
        var brands = await scoped.GroupBy(p => p.Brand.Name).Select(g => new FacetCountDto(g.Key, g.Count())).ToListAsync(ct);

        return new CatalogFacetsDto(
            await scoped.CountAsync(ct),
            categories.OrderByDescending(c => c.Count).ThenBy(c => c.Name).ToList(),
            subCategories.OrderByDescending(c => c.Count).ThenBy(c => c.Name).ToList(),
            brands.OrderBy(b => b.Name, StringComparer.Create(new System.Globalization.CultureInfo("tr-TR"), true)).ToList());
    }
}

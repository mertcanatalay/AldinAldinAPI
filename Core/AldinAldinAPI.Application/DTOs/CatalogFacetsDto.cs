namespace AldinAldinAPI.Application.DTOs;

/// Total: kategori/alt kategori/arama kapsamındaki ürün sayısı (diğer filtreler hariç)
public record CatalogFacetsDto(int Total, List<FacetCountDto> Categories, List<FacetCountDto> SubCategories, List<FacetCountDto> Brands);

namespace AldinAldinAPI.Application.DTOs;

/// Ana kategori ve alt kategorileri (satıcının ürün ekleyebileceği ağaç)
public record CategoryTreeDto(Guid Id, string Name, string Slug, List<CategoryDto> Children);

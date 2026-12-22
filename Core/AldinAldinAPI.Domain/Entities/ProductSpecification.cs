using AldinAldinAPI.Domain.Entities.Common;
using AldinAldinAPI.Domain.Enums;

namespace AldinAldinAPI.Domain.Entities;

public class ProductSpecification : BaseEntity
{
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public string Label { get; set; } = null!;
    public string Value { get; set; } = null!;
    public int DisplayOrder { get; set; }
}

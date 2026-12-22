using AldinAldinAPI.Domain.Entities.Common;
using AldinAldinAPI.Domain.Enums;

namespace AldinAldinAPI.Domain.Entities;

public class ProductImage : BaseEntity
{
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public string Url { get; set; } = null!;
    public int DisplayOrder { get; set; }
    public bool IsMain { get; set; }
}

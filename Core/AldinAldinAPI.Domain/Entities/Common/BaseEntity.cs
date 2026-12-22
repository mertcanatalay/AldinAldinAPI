namespace AldinAldinAPI.Domain.Entities.Common;

public abstract class BaseEntity : IAuditableEntity
{
    // Id EF tarafından eklenirken üretilir. Burada Guid.NewGuid() verilirse, var olan bir kayda
    // navigation üzerinden eklenen yeni alt kayıtlar (ör. order.TrackingEvents.Add) "mevcut kayıt" sanılır.
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
}

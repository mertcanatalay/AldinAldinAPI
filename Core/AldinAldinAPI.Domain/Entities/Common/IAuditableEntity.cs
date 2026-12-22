namespace AldinAldinAPI.Domain.Entities.Common;

// BaseEntity ve Identity sınıfları (User) ortak kullanır
public interface IAuditableEntity
{
    DateTime CreatedAt { get; set; }
    DateTime? UpdatedAt { get; set; }
    bool IsDeleted { get; set; }
}

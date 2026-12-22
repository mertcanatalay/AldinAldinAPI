using AldinAldinAPI.Domain.Entities.Common;

namespace AldinAldinAPI.Domain.Entities;

// İlçe (973 ilçe, migration ile seed edilir)
public class District : BaseEntity
{
    public Guid CityId { get; set; }
    public City City { get; set; } = null!;
    public string Name { get; set; } = null!;
}

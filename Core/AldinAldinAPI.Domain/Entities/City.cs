using AldinAldinAPI.Domain.Entities.Common;

namespace AldinAldinAPI.Domain.Entities;

// İl (81 il, migration ile seed edilir)
public class City : BaseEntity
{
    public int PlateCode { get; set; }          // 34 = İstanbul
    public string Name { get; set; } = null!;

    public ICollection<District> Districts { get; set; } = new List<District>();
}

using AldinAldinAPI.Domain.Entities.Common;

namespace AldinAldinAPI.Application.Repositories;

public interface IWriteRepository<T> : IRepository<T> where T : BaseEntity
{
    Task AddAsync(T model, CancellationToken ct = default);
    Task AddRangeAsync(IEnumerable<T> models, CancellationToken ct = default);
    void Update(T model);
    void Remove(T model);
    void RemoveRange(IEnumerable<T> models);
    Task<bool> RemoveAsync(Guid id, CancellationToken ct = default);

    // Tek DbContext (scoped) olduğu için bu çağrı o istekteki tüm değişiklikleri kaydeder.
    Task<int> SaveAsync(CancellationToken ct = default);
}

using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities.Common;
using AldinAldinAPI.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace AldinAldinAPI.Persistence.Repositories;

public class WriteRepository<T>(AldinAldinDbContext context) : IWriteRepository<T> where T : BaseEntity
{
    public DbSet<T> Table => context.Set<T>();

    public async Task AddAsync(T model, CancellationToken ct = default) => await Table.AddAsync(model, ct);
    public Task AddRangeAsync(IEnumerable<T> models, CancellationToken ct = default) => Table.AddRangeAsync(models, ct);
    public void Update(T model) => Table.Update(model);
    public void Remove(T model) => Table.Remove(model);          // DbContext soft delete'e çevirir
    public void RemoveRange(IEnumerable<T> models) => Table.RemoveRange(models);

    public async Task<bool> RemoveAsync(Guid id, CancellationToken ct = default)
    {
        var model = await Table.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (model is null) return false;
        Table.Remove(model);
        return true;
    }

    public Task<int> SaveAsync(CancellationToken ct = default) => context.SaveChangesAsync(ct);
}

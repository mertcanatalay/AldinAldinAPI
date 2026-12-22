using System.Linq.Expressions;
using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities.Common;
using AldinAldinAPI.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace AldinAldinAPI.Persistence.Repositories;

public class ReadRepository<T>(AldinAldinDbContext context) : IReadRepository<T> where T : BaseEntity
{
    public DbSet<T> Table => context.Set<T>();

    public IQueryable<T> GetAll(bool tracking = true)
        => tracking ? Table : Table.AsNoTracking();

    public IQueryable<T> GetWhere(Expression<Func<T, bool>> predicate, bool tracking = true)
        => GetAll(tracking).Where(predicate);

    public Task<T?> GetSingleAsync(Expression<Func<T, bool>> predicate, bool tracking = true, CancellationToken ct = default)
        => GetAll(tracking).FirstOrDefaultAsync(predicate, ct);

    public Task<T?> GetByIdAsync(Guid id, bool tracking = true, CancellationToken ct = default)
        => GetAll(tracking).FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default)
        => Table.AnyAsync(predicate, ct);
}

using AldinAldinAPI.Domain.Entities.Common;
using Microsoft.EntityFrameworkCore;

namespace AldinAldinAPI.Application.Repositories;

public interface IRepository<T> where T : BaseEntity
{
    DbSet<T> Table { get; }
}

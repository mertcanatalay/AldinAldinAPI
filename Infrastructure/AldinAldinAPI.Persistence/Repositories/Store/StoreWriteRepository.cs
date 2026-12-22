using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Persistence.Contexts;

namespace AldinAldinAPI.Persistence.Repositories;

public class StoreWriteRepository(AldinAldinDbContext context) : WriteRepository<Store>(context), IStoreWriteRepository { }

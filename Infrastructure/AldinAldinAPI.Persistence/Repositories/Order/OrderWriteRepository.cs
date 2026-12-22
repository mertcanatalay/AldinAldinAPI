using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Persistence.Contexts;

namespace AldinAldinAPI.Persistence.Repositories;

public class OrderWriteRepository(AldinAldinDbContext context) : WriteRepository<Order>(context), IOrderWriteRepository { }

using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Persistence.Contexts;

namespace AldinAldinAPI.Persistence.Repositories;

public class OrderReadRepository(AldinAldinDbContext context) : ReadRepository<Order>(context), IOrderReadRepository { }

using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Persistence.Contexts;

namespace AldinAldinAPI.Persistence.Repositories;

public class ProductReadRepository(AldinAldinDbContext context) : ReadRepository<Product>(context), IProductReadRepository { }

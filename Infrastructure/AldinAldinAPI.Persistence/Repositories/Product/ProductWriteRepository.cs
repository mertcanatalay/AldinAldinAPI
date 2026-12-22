using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Persistence.Contexts;

namespace AldinAldinAPI.Persistence.Repositories;

public class ProductWriteRepository(AldinAldinDbContext context) : WriteRepository<Product>(context), IProductWriteRepository { }

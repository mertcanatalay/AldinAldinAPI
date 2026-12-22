using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Persistence.Contexts;

namespace AldinAldinAPI.Persistence.Repositories;

public class ProductImageReadRepository(AldinAldinDbContext context) : ReadRepository<ProductImage>(context), IProductImageReadRepository { }

using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Persistence.Contexts;

namespace AldinAldinAPI.Persistence.Repositories;

public class ProductImageWriteRepository(AldinAldinDbContext context) : WriteRepository<ProductImage>(context), IProductImageWriteRepository { }

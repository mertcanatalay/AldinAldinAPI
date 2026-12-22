using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Persistence.Contexts;

namespace AldinAldinAPI.Persistence.Repositories;

public class ProductColorWriteRepository(AldinAldinDbContext context) : WriteRepository<ProductColor>(context), IProductColorWriteRepository { }

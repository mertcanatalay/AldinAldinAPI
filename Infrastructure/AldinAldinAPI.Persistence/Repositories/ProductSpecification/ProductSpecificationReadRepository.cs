using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Persistence.Contexts;

namespace AldinAldinAPI.Persistence.Repositories;

public class ProductSpecificationReadRepository(AldinAldinDbContext context) : ReadRepository<ProductSpecification>(context), IProductSpecificationReadRepository { }

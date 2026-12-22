using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Persistence.Contexts;

namespace AldinAldinAPI.Persistence.Repositories;

public class BrandReadRepository(AldinAldinDbContext context) : ReadRepository<Brand>(context), IBrandReadRepository { }

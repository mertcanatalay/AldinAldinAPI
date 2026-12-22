using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Persistence.Contexts;

namespace AldinAldinAPI.Persistence.Repositories;

public class CategoryReadRepository(AldinAldinDbContext context) : ReadRepository<Category>(context), ICategoryReadRepository { }

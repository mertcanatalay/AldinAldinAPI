using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Persistence.Contexts;

namespace AldinAldinAPI.Persistence.Repositories;

public class CategoryWriteRepository(AldinAldinDbContext context) : WriteRepository<Category>(context), ICategoryWriteRepository { }

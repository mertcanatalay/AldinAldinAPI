using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Persistence.Contexts;

namespace AldinAldinAPI.Persistence.Repositories;

public class BrandWriteRepository(AldinAldinDbContext context) : WriteRepository<Brand>(context), IBrandWriteRepository { }

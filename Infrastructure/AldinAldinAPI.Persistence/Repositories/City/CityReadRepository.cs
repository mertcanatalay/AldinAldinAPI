using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Persistence.Contexts;

namespace AldinAldinAPI.Persistence.Repositories;

public class CityReadRepository(AldinAldinDbContext context) : ReadRepository<City>(context), ICityReadRepository { }

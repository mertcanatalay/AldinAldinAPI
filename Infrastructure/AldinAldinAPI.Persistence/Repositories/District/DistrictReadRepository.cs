using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Persistence.Contexts;

namespace AldinAldinAPI.Persistence.Repositories;

public class DistrictReadRepository(AldinAldinDbContext context) : ReadRepository<District>(context), IDistrictReadRepository { }

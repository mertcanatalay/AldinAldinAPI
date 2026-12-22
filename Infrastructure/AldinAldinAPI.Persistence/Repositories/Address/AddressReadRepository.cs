using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Persistence.Contexts;

namespace AldinAldinAPI.Persistence.Repositories;

public class AddressReadRepository(AldinAldinDbContext context) : ReadRepository<Address>(context), IAddressReadRepository { }

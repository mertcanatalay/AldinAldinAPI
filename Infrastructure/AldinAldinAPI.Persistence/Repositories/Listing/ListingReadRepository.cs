using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Persistence.Contexts;

namespace AldinAldinAPI.Persistence.Repositories;

public class ListingReadRepository(AldinAldinDbContext context) : ReadRepository<Listing>(context), IListingReadRepository { }

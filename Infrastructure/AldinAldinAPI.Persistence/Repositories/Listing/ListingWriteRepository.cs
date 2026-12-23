using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Persistence.Contexts;

namespace AldinAldinAPI.Persistence.Repositories;

public class ListingWriteRepository(AldinAldinDbContext context) : WriteRepository<Listing>(context), IListingWriteRepository { }

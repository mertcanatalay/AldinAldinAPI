using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Persistence.Contexts;

namespace AldinAldinAPI.Persistence.Repositories;

public class ReturnRequestReadRepository(AldinAldinDbContext context) : ReadRepository<ReturnRequest>(context), IReturnRequestReadRepository { }

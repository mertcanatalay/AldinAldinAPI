using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Persistence.Contexts;

namespace AldinAldinAPI.Persistence.Repositories;

public class ReturnRequestWriteRepository(AldinAldinDbContext context) : WriteRepository<ReturnRequest>(context), IReturnRequestWriteRepository { }
